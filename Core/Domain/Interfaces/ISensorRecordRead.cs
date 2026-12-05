using I4Terst.Core.Domain.Models;

namespace I4Terst.Core.Domain;

public interface ISensorRecordRead
{
    Task<Result<ListRecordWithRules>> ListUnprocessedReadings(CancellationToken cancellationToken = default);
    Task<Result<ListAggregation>> ListAggregation(CancellationToken cancellationToken = default);
}
