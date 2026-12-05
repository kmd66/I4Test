using I4Test.Core.Domain.Models;

namespace I4Test.Core.Domain;

public interface ISensorRecordWrite
{
    Task<Result> AddReadings(List<SensorRecord> items, CancellationToken cancellationToken = default);
    Task<Result> AddRuleResults(CancellationToken cancellationToken = default);
    Task<Result> AddAlarms(CancellationToken cancellationToken = default);
}
