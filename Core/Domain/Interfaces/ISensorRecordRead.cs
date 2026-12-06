using I4Test.Core.Domain.Models;

namespace I4Test.Core.Domain;

public interface ISensorRecordRead
{
    Task<Result<ListRecordWithRules>> ListUnprocessedReadings(CancellationToken cancellationToken = default);
    Task<Result<ListAggregation>> ListAggregation(GetSensorAggregationQuery model, CancellationToken cancellationToken = default);
}
