using Lupusec2Mqtt.Lupusec.Dtos;
using Lupusec2Mqtt.Mqtt.Homeassistant.Devices;
using Lupusec2Mqtt.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lupusec2Mqtt.Tests;

public class SensorTests
{
    private static FakeLupusecService WithSensor(string status)
    {
        var service = new FakeLupusecService();
        service.SensorList.Sensors.Add(new Sensor { SensorId = "ZS:s1", Name = "Sensor", TypeId = 54, Status = status });
        return service;
    }

    private static FakeLupusecService WithSwitch(string status)
    {
        var service = new FakeLupusecService();
        service.PowerSwitchList.PowerSwitches = new[] { new PowerSwitch { Id = "ZS:p1", Name = "Switch", Type = 48, Status = status } };
        return service;
    }

    [Fact]
    public async Task TemperatureSensor()
    {
        var device = new TemperatureSensor(WithSensor("").SensorList.Sensors[0]);
        Assert.Equal("-2.5", await device.GetState(NullLogger.Instance, WithSensor("{WEB_MSG_TS_DEGREE}\t-2.5")));
        Assert.Null(await device.GetState(NullLogger.Instance, WithSensor("garbage")));
        Assert.Null(await device.GetState(NullLogger.Instance, new FakeLupusecService()));
    }

    [Fact]
    public async Task HumiditySensor()
    {
        var device = new HumiditySensor(WithSensor("").SensorList.Sensors[0]);
        Assert.Equal("45", await device.GetState(NullLogger.Instance, WithSensor("{WEB_MSG_RH_HUMIDITY}\t45")));
        Assert.Null(await device.GetState(NullLogger.Instance, WithSensor("garbage")));
    }

    [Fact]
    public async Task SwitchPowerSensor()
    {
        var device = new SwitchPowerSensor(WithSwitch("").PowerSwitchList.PowerSwitches[0]);
        Assert.Equal("12.3", await device.GetState(NullLogger.Instance, WithSwitch("{WEB_MSG_PSM_POWER}\t12.3")));
        Assert.Null(await device.GetState(NullLogger.Instance, WithSwitch("garbage")));
        Assert.Null(await device.GetState(NullLogger.Instance, new FakeLupusecService()));
    }

    [Fact]
    public async Task SwitchEnergySensor()
    {
        var device = new SwitchEnergySensor(WithSwitch("").PowerSwitchList.PowerSwitches[0]);
        Assert.Equal("4.56", await device.GetState(NullLogger.Instance, WithSwitch("{WEB_MSG_POWER_METER_ENERGY}\t4.56")));
        Assert.Null(await device.GetState(NullLogger.Instance, WithSwitch("garbage")));
    }
}
