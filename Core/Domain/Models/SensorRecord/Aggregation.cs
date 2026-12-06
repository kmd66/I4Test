
using MediatR;

namespace I4Test.Core.Domain.Models;

public class Aggregation
{
    public DateTime BucketStart { get; set; }
    public int Count { get; set; }
    public double Average { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
}

public class ListAggregation(List<Aggregation> list)
{
    public List<Aggregation> List { get; set; } = list;
}

public record GetSensorAggregationQuery(
    string DeviceId,
    MetricType Metric,
    DateTime From,
    DateTime To,
    int BucketSize
) : IRequest<Result<ListAggregation>>;
