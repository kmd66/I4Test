namespace I4Test.Core.Domain.Models;

public class RuleResult
{
    public Guid Id { get; set; }

    public Guid ReadingId { get; set; }

    public string RuleId { get; set; } = null!;

    public bool IsViolated { get; set; }
    public string Reason { get; set; }

}
