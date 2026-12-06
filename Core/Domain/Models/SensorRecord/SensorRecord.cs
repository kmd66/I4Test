namespace I4Test.Core.Domain.Models;

public class SensorRecord
{
    public Guid Id { get; set; } = Guid.Empty;

    public string DeviceId { get; set; } 
    
    public MetricType Metric { get; set; } 
    
    public DateTime Ts { get; set; }

    public double Value { get; set; }

    public long Seq { get; set; }

    public bool Processing { get; set; } = false;

    public AcceptType Accept { get; set; } = AcceptType.Undefined;

}

