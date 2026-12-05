using System.Text.Json.Serialization;

namespace I4Test.Core.Domain.Models;

public class SensorRecord
{
    [JsonIgnore]
    public Guid Id { get; set; } 

    public string DeviceId { get; set; } 
    
    public MetricType Metric { get; set; } 
    
    public DateTime Ts { get; set; }

    public double Value { get; set; }

    public long Seq { get; set; }

}

