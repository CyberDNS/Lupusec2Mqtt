using Lupusec2Mqtt.Lupusec;
using Lupusec2Mqtt.Lupusec.Dtos;
using Lupusec2Mqtt.Mqtt.Homeassistant.Model;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;

namespace Lupusec2Mqtt.Mqtt.Homeassistant.Devices
{
    public class CoDetector : Device
    {
        public override string Component => "binary_sensor";

        public CoDetector(Sensor sensor)
        {
            DeclareStaticValue("name", null);
            DeclareStaticValue("unique_id", sensor.SensorId);
            DeclareStaticValue("device_class", "carbon_monoxide");

            DeclareLupusecSubDevice(sensor.SensorId, sensor.Name, sensor.TypeId);

            DeclareQuery("state_topic", $"homeassistant/{Component}/lupusec/{GetStaticValue<string>("unique_id")}/state", GetState);
        }

        public Task<string> GetState(ILogger logger, ILupusecService lupusecService)
        {
            var sensor = lupusecService.SensorList.Sensors.FirstOrDefault(s => s.SensorId == GetStaticValue<string>("unique_id"));
            if (sensor == null)
                return Task.FromResult<string>(null);

            // Any non-empty alarm_status counts as a CO alarm. The exact text is not verified on real hardware,
            // and a false alarm is better than a missed one.
            return Task.FromResult(!string.IsNullOrEmpty(sensor.AlarmStatus) ? "ON" : "OFF");
        }
    }
}
