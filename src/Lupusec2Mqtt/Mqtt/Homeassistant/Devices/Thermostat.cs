using Lupusec2Mqtt.Lupusec.Dtos;
using Lupusec2Mqtt.Lupusec;
using Lupusec2Mqtt.Mqtt.Homeassistant.Model;
using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;


namespace Lupusec2Mqtt.Mqtt.Homeassistant.Devices
{
    public class Thermostat : Device
    {
        public override string Component => "climate";

        private const string mode_off = "off";
        private const string mode_auto = "auto";
        private const string mode_heat = "heat";

        public Thermostat(Sensor thermostat)
        {
            DeclareStaticValue("name", null);
            DeclareStaticValue("unique_id", thermostat.SensorId);                        
            DeclareStaticValue("temp_step", "0.1");            
                
            DeclareStaticValue("modes", new List<string>{mode_off, mode_heat, mode_auto});

            DeclareLupusecSubDevice(thermostat.SensorId, thermostat.Name, thermostat.TypeId);

            DeclareQuery("current_temperature_topic", $"homeassistant/{Component}/lupusec/{GetStaticValue<string>("unique_id")}/current_temperature", GetCurrentTemp);
            DeclareQuery("temperature_state_topic", $"homeassistant/{Component}/lupusec/{GetStaticValue<string>("unique_id")}/temperature_state", GetDestinationTemp);      
            DeclareQuery("mode_state_topic", $"homeassistant/{Component}/lupusec/{GetStaticValue<string>("unique_id")}/mode_state", GetModeState);                  

            DeclareCommand("mode_command_topic", $"homeassistant/{Component}/lupusec/{GetStaticValue<string>("unique_id")}/mode_command_topic", SetMode);
            DeclareCommand("temperature_command_topic", $"homeassistant/{Component}/lupusec/{GetStaticValue<string>("unique_id")}/temperature_command_topic", SetDestinationTemperature);
        }

        // All queries return null when the panel's response has no value, so the last value is kept.

        public Task<string> GetCurrentTemp(ILogger logger, ILupusecService lupusecService) {
            string uniqueId = GetStaticValue<string>("unique_id");
            var thermostat = lupusecService.SensorList?.Sensors.SingleOrDefault(s => s.SensorId == uniqueId);
            if (thermostat?.Status is not null)
            {
                var match = Regex.Match(thermostat.Status, @"{WEB_MSG_TS_DEGREE}\s*(?'temperature'\d+\.?\d*)");
                if (match.Success) { return Task.FromResult(match.Groups["temperature"].Value); }
            }

            // Some firmware versions do not include the temperature in the status, but deviceGet has it in "temp".
            var thermostat2 = lupusecService.SensorList2?.Sensors.SingleOrDefault(s => s.SensorId == uniqueId);
            if (!string.IsNullOrWhiteSpace(thermostat2?.Temperature)) { return Task.FromResult(thermostat2.Temperature.Trim()); }

            return Task.FromResult<string>(null);
        }

        public Task<string> GetDestinationTemp(ILogger logger, ILupusecService lupusecService) {
            var thermostat = lupusecService.SensorList?.Sensors.SingleOrDefault(s => s.SensorId == GetStaticValue<string>("unique_id"));
            if (thermostat?.Status is null) { return Task.FromResult<string>(null); }

            var match = Regex.Match(thermostat.Status, @"{WEB_MSG_TRV_SETPOINT}\s*(?'temperature'\d+\.?\d*)");

            if (match.Success
                && float.TryParse(match.Groups["temperature"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float temperature)) {
                // if the result returns 17.79 than HA will show 17.8 but the thermostat shows 17.7.
                return Task.FromResult(Math.Round(temperature, 1, MidpointRounding.ToZero).ToString(CultureInfo.InvariantCulture));
            }

            return Task.FromResult<string>(null);
        }

        private async Task SetMode(ILogger logger, ILupusecService lupusecService, string mode)
        {
            string unique_id = GetStaticValue<string>("unique_id");
            try
            {
                logger.LogInformation("Set device {Device} to {Mode}", unique_id, mode);
                
                ThermostateMode thermostateMode = ThermostateMode.Off;
                if(mode.Equals(mode_heat, StringComparison.OrdinalIgnoreCase)) {
                    thermostateMode = ThermostateMode.Heat;
                }
                else if(mode.Equals(mode_auto, StringComparison.OrdinalIgnoreCase)) {
                    thermostateMode = ThermostateMode.Auto;
                }

                await lupusecService.SetThermostatMode(unique_id, thermostateMode);                
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occured while setting thermostat mode for {Area} set to {Mode}", unique_id, mode);
            }
        }


        private async Task SetDestinationTemperature(ILogger logger, ILupusecService lupusecService, string destinationTemperature)
        {
            string unique_id = GetStaticValue<string>("unique_id");
            try
            {
                float dest = float.Parse(destinationTemperature);

                logger.LogInformation("Set device {device} to {destinationTemperature} temperature", unique_id, destinationTemperature);
                
                await lupusecService.SetThermostatTemperature(unique_id, (int)(dest * 100));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occured while setting thermostat mode for {device} set to {destinationTemperature}", unique_id, destinationTemperature);
            }
        }

        public Task<string> GetModeState(ILogger logger, ILupusecService lupusecService)
        {
            var thermostat = lupusecService.SensorList?.Sensors.SingleOrDefault(s => s.SensorId == GetStaticValue<string>("unique_id"));
            if (thermostat?.Status is null) { return Task.FromResult<string>(null); }

            if(thermostat.Status.Contains("{WEB_MSG_TRV_OFF}")) {
                return Task.FromResult(mode_off);
            }

            if(thermostat.Status.Contains("{WEB_MSG_TRV_MANUAL}")) {
                return Task.FromResult(mode_heat);
            }
                   
            if(thermostat.Status.Contains("{WEB_MSG_TRV_AUTO}")) {
                return Task.FromResult(mode_auto);
            }

            return Task.FromResult<string>(null);
        }
    }
}