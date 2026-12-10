using Lupusec2Mqtt.Lupusec;
using Lupusec2Mqtt.Lupusec.Dtos;

namespace Lupusec2Mqtt.Tests.Fakes;

public class FakeLupusecService : ILupusecService
{
    public SensorList SensorList { get; set; } = new SensorList();
    public SensorList SensorList2 { get; set; } = new SensorList();
    public RecordList RecordList { get; set; } = new RecordList();
    public PowerSwitchList PowerSwitchList { get; set; } = new PowerSwitchList();
    public PanelCondition PanelCondition { get; set; } = new PanelCondition();

    public Task<SensorList> GetSensorsAsync() => Task.FromResult(SensorList);
    public Task<SensorList> GetSensors2Async() => Task.FromResult(SensorList2);
    public Task<RecordList> GetRecordsAsync() => Task.FromResult(RecordList);
    public Task<PowerSwitchList> GetPowerSwitches() => Task.FromResult(PowerSwitchList);
    public Task<PanelCondition> GetPanelConditionAsync() => Task.FromResult(PanelCondition);
    public Task PollAllAsync() => Task.CompletedTask;
    public Task<string> GetRawAsync(string path) => Task.FromResult<string>("{}");

    public Task<LupusecResponseBody> SetAlarmMode(int area, AlarmMode mode) => throw new NotSupportedException();
    public Task<LupusecResponseBody> SetSwitch(string uniqueId, bool onOff) => throw new NotSupportedException();
    public Task<LupusecResponseBody> SetCoverPosition(byte area, byte zone, string command) => throw new NotSupportedException();
    public Task<LupusecResponseBody> SetThermostatMode(string uniqueId, ThermostateMode mode) => throw new NotSupportedException();
    public Task<LupusecResponseBody> SetThermostatTemperature(string uniqueId, int destinationtTemperature) => throw new NotSupportedException();
}
