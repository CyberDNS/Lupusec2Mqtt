using Lupusec2Mqtt.Lupusec.Dtos;
using Lupusec2Mqtt.Mqtt.Homeassistant.Devices;
using Lupusec2Mqtt.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lupusec2Mqtt.Tests;

public class ThermostatTests
{
    private const string Id = "ZS:abc123";

    private static (Thermostat, FakeLupusecService) Create(string status, string? deviceGetTemp = null)
    {
        var sensor = new Sensor { SensorId = Id, Name = "Thermostat", TypeId = 79, Status = status };
        var service = new FakeLupusecService();
        service.SensorList.Sensors.Add(sensor);
        service.SensorList2.Sensors.Add(new Sensor { SensorId = Id, Name = "Thermostat", TypeId = 79, Temperature = deviceGetTemp });
        return (new Thermostat(sensor), service);
    }

    [Fact]
    public async Task OldFirmwareStatus_IsParsed()
    {
        var (thermostat, service) = Create("{WEB_MSG_TRV_AUTO}\t{WEB_MSG_TS_DEGREE}\t16.56\t{WEB_MSG_TRV_SETPOINT}\t17.79");

        Assert.Equal("auto", await thermostat.GetModeState(NullLogger.Instance, service));
        Assert.Equal("17.7", await thermostat.GetDestinationTemp(NullLogger.Instance, service));
        Assert.Equal("16.56", await thermostat.GetCurrentTemp(NullLogger.Instance, service));
    }

    [Fact]
    public async Task NewFirmwareStatus_ModeAndSetpointUnknown()
    {
        var (thermostat, service) = Create("{WEB_MSG_TS_DEGREE}\t16.5", "16.5");

        Assert.Null(await thermostat.GetModeState(NullLogger.Instance, service));
        Assert.Null(await thermostat.GetDestinationTemp(NullLogger.Instance, service));
        Assert.Equal("16.5", await thermostat.GetCurrentTemp(NullLogger.Instance, service));
    }

    [Fact]
    public async Task EmptyStatus_CurrentTempFromDeviceGet()
    {
        var (thermostat, service) = Create("", "16.5");

        Assert.Equal("16.5", await thermostat.GetCurrentTemp(NullLogger.Instance, service));
    }

    [Fact]
    public async Task EmptyStatus_NoDeviceGetTemp_CurrentTempUnknown()
    {
        var (thermostat, service) = Create("");

        Assert.Null(await thermostat.GetCurrentTemp(NullLogger.Instance, service));
    }

    [Fact]
    public async Task DeviceMissingFromResponse_AllUnknown()
    {
        var (thermostat, service) = Create("{WEB_MSG_TRV_AUTO}");
        service.SensorList.Sensors.Clear();
        service.SensorList2.Sensors.Clear();

        Assert.Null(await thermostat.GetModeState(NullLogger.Instance, service));
        Assert.Null(await thermostat.GetDestinationTemp(NullLogger.Instance, service));
        Assert.Null(await thermostat.GetCurrentTemp(NullLogger.Instance, service));
    }
}
