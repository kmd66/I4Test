namespace I4Terst.Core.Domain.Models;

public class Rule
{
    public string Id { get; set; }
    public string Name { get; set; }
    public MetricType Metric { get; set; }
    public string DeviceId { get; set; }
    public Double Max { get; set; }
    public Double Min { get; set; }
    public int Seconds { get; set; }
    public bool Enabled { get; set; }
}
