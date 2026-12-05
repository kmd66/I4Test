using I4Test.Core.Domain.Models;

namespace I4Test.Core.Domain;

public interface ISensorRecordWrite
{
    Task<Result> AddReadings(List<SensorRecord> items, CancellationToken cancellationToken = default);
    Task<Result> SaveProcessingResults(
        List<RuleResult> ruleResults,
        List<Alarm> alarms,
        CancellationToken cancellationToken = default);
}
