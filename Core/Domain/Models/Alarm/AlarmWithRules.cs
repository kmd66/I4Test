namespace I4Test.Core.Domain.Models;

public class AlarmWithRules
{
    public Guid SensorId { get; set; } 
    public string RuleId { get; set; }
    public string DeviceId { get; set; }
    public double Value { get; set; }
    public AlarmType Type { get; set; }
    public bool HasCheck { get; set; } = false;
    public DateTime Ts { get; set; }
}
