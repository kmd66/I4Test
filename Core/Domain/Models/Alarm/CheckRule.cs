namespace I4Terst.Core.Domain.Models;


public class CheckRule(Rule rule) : RuleHandler
{
    public Rule Rule { get; } = rule;

    public override void Handle(SensorRecordWithRules model)
    {

        if (model.Metric == Rule.Metric)
        {
            Check(model);
        }


        base.Handle(model);
    }

    void Check(SensorRecordWithRules model)
    {

        if (model.Metric == Rule.Metric)
        {

        }


        base.Handle(model);

        var alarmType = AlarmType.Acceptable;

        if (Rule.Max > 0)
        {
            if (model.Value >= Rule.Max)
                alarmType = AlarmType.Unacceptable;
        }
        else
        {
            if (model.Value <= Rule.Min)
                alarmType = AlarmType.Unacceptable;
        }

        if (alarmType != AlarmType.Acceptable && Rule.Seconds > 0)
            alarmType = AlarmType.NeedsReview;

        if (alarmType != AlarmType.Acceptable)
        {
            model.Alarms.Add(new AlarmWithRules
            {
                RuleId = Rule.Id,
                DeviceId = model.DeviceId,
                Value = model.Value,
                Type = alarmType
            });
        }
    }
}

