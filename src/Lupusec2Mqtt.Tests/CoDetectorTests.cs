using Lupusec2Mqtt.Lupusec.Dtos;
using Lupusec2Mqtt.Mqtt.Homeassistant.Devices;
using Lupusec2Mqtt.Tests.Fakes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lupusec2Mqtt.Tests;

public class CoDetectorTests
{
    private static Sensor Co(string alarmStatus) =>
        new() { SensorId = "ZS:co1", Name = "CO", TypeId = 13, AlarmStatus = alarmStatus };

    [Fact]
    public async Task Factory_ReturnsOnlyType13()
    {
        var service = new FakeLupusecService();
        service.SensorList.Sensors.Add(Co(""));
        service.SensorList.Sensors.Add(new Sensor { SensorId = "ZS:s1", Name = "Smoke", TypeId = 11 });
        service.SensorList.Sensors.Add(new Sensor { SensorId = "ZS:s2", Name = "Door", TypeId = 4 });
        var factory = new CoDetectorFactory(new ConfigurationBuilder().Build(), service);

        var device = Assert.Single(await factory.GenerateDevicesAsync());

        Assert.Equal("carbon_monoxide", ((CoDetector)device).GetStaticValue<string>("device_class"));
        Assert.Equal("CO Detector", device.DeviceInfo.Single(v => v.Name == "model").Value);
    }

    [Theory]
    [InlineData("CO", "ON")]
    [InlineData("something else", "ON")]
    [InlineData("", "OFF")]
    [InlineData(null, "OFF")]
    public async Task State_FollowsAlarmStatus(string alarmStatus, string expected)
    {
        var service = new FakeLupusecService();
        service.SensorList.Sensors.Add(Co(alarmStatus));

        Assert.Equal(expected, await new CoDetector(Co(alarmStatus)).GetState(NullLogger.Instance, service));
    }

    [Fact]
    public async Task State_IsNullWhenSensorIsGone()
    {
        Assert.Null(await new CoDetector(Co("")).GetState(NullLogger.Instance, new FakeLupusecService()));
    }
}
