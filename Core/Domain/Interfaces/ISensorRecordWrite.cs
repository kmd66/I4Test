namespace I4Test.Core.Domain;

public interface ISensorRecordWrite
{
    Task<Result> AddReadings(CancellationToken cancellationToken = default);
    Task<Result> AddRuleResults(CancellationToken cancellationToken = default);
    Task<Result> AddAlarms(CancellationToken cancellationToken = default);
}
