namespace I4Test.Core.Domain.Models;

public class Alarm
{
    public long Id { get; set; }

    public string RuleId { get; set; } = null!;

    public string DeviceId { get; set; } = null!;

    public DateTime StartTs { get; set; }

    public DateTime EndTs { get; set; }

    public double MaxValue { get; set; }

    public double MinValue { get; set; }

    public DateTime CreatedAt { get; set; }
}