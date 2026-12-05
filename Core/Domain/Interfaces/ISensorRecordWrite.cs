namespace I4Terst.Core.Domain;

public interface ISensorRecordWrite
{
    Task<Result> AddReadings(CancellationToken cancellationToken = default);
    Task<Result> AddRuleResults(CancellationToken cancellationToken = default);
    Task<Result> AddAlerts(CancellationToken cancellationToken = default);
}
