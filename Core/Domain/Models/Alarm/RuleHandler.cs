namespace I4Terst.Core.Domain.Models;

public abstract class RuleHandler
{
    protected RuleHandler Next;

    public RuleHandler SetNext(RuleHandler next)
    {
        Next = next;
        return next;
    }

    public virtual void Handle(SensorRecordWithRules model)
    {
        Next?.Handle(model);
    }
}
