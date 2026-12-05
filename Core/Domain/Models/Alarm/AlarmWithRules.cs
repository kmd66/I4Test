namespace I4Terst.Core.Domain.Models;

public class AlarmWithRules
{
    public Guid Id { get; } = Guid.NewGuid();
    public string RuleId { get; set; }
    public string DeviceId { get; set; }
    public double Value { get; set; }
    public AlarmType Type { get; set; }
}
