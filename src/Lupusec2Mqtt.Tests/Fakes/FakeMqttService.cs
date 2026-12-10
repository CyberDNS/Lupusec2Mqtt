using Lupusec2Mqtt.Mqtt;

namespace Lupusec2Mqtt.Tests.Fakes;

public class FakeMqttService : IMqttService
{
    public List<(string Topic, string Payload)> Published { get; } = new();

    public Task StartAsync() => Task.CompletedTask;
    public void Register(string topic, Func<string, Task> callback) { }
    public Task PublishAsync(string topic, string payload)
    {
        Published.Add((topic, payload));
        return Task.CompletedTask;
    }
    public Task StopAsync() => Task.CompletedTask;
}
