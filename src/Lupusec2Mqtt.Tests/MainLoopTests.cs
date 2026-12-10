using Lupusec2Mqtt.Lupusec;
using Lupusec2Mqtt.Mqtt.Homeassistant.Model;
using Lupusec2Mqtt.Tests.Fakes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lupusec2Mqtt.Tests;

public class MainLoopTests
{
    private class ScriptedDevice : Device
    {
        public override string Component => "sensor";
        public string? NextValue { get; set; }

        public ScriptedDevice()
        {
            DeclareStaticValue("name", "Test");
            DeclareStaticValue("unique_id", "ZS:t1");
            DeclareQuery("state_topic", "homeassistant/sensor/lupusec/ZS:t1/state", (_, _) => Task.FromResult(NextValue)!);
        }
    }

    private const string Topic = "homeassistant/sensor/lupusec/ZS_t1/state";

    [Fact]
    public async Task NullValue_IsNotPublished_AndLastValueIsKept()
    {
        var mqtt = new FakeMqttService();
        var mainLoop = new MainLoop(
            NullLogger<MainLoop>.Instance,
            new ConfigurationBuilder().Build(),
            new FakeLupusecService(),
            Array.Empty<IDeviceFactory>(),
            mqtt);
        var device = new ScriptedDevice();

        device.NextValue = "auto";
        await mainLoop.UpdateStates(device);

        device.NextValue = null;
        await mainLoop.UpdateStates(device);
        await mainLoop.UpdateStates(device);

        // Same value as before the unknown phase: nothing changed, nothing to publish.
        device.NextValue = "auto";
        await mainLoop.UpdateStates(device);

        device.NextValue = "heat";
        await mainLoop.UpdateStates(device);

        Assert.Equal(new[] { (Topic, "auto"), (Topic, "heat") }, mqtt.Published);
    }

    [Fact]
    public async Task NullValue_BeforeAnyValue_IsNotPublished()
    {
        var mqtt = new FakeMqttService();
        var mainLoop = new MainLoop(
            NullLogger<MainLoop>.Instance,
            new ConfigurationBuilder().Build(),
            new FakeLupusecService(),
            Array.Empty<IDeviceFactory>(),
            mqtt);
        var device = new ScriptedDevice { NextValue = null };

        await mainLoop.UpdateStates(device);
        device.NextValue = "21.5";
        await mainLoop.UpdateStates(device);

        Assert.Equal(new[] { (Topic, "21.5") }, mqtt.Published);
    }
}
