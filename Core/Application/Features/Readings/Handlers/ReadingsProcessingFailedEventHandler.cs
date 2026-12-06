using I4Test.Core.Application.Helper;
using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using MediatR;
using System.Data.Common;

namespace I4Test.Core.Application;

public class ReadingsProcessingFailedEventHandler
    : INotificationHandler<ReadingsProcessingFailedEvent>
{
    private readonly ISensorRecordWrite _write;
    private readonly ISensorRecordRead _read;
    private readonly RuleService _ruleService;
    private readonly SensorList _sensorList;

    public ReadingsProcessingFailedEventHandler(
        SensorList sensorList,
        RuleService ruleService,
        ISensorRecordWrite write,
        ISensorRecordRead read)
    {
        _sensorList = sensorList;
        _ruleService = ruleService;
        _write = write;
        _read = read;
    }

    public async Task Handle(ReadingsProcessingFailedEvent notification, CancellationToken ct)
    {
        var result = await _read.ListUnprocessedReadings();

        var list = result.Data.List;
        if (list.Count == 0) return;

        var check = _ruleService.GetPipeline();
        foreach (var item in list)
            check.Handle(item);

        var baseAlarms = GetAlarms(list);

        var ruleResults = GetRuleResults(baseAlarms);

        List<Alarm> alarms = [];
        foreach (var alarm in baseAlarms)
        {
            var startTs = alarm.Min(a => a.Ts);

            if (alarms.Any(x =>
                x.RuleId == alarm[0].RuleId &&
                x.DeviceId == alarm[0].DeviceId &&
                Math.Abs((x.StartTs - startTs).TotalMinutes) < AppSetings.Cooldown))
                continue;

            alarms.Add(new Alarm
            {
                RuleId = alarm[0].RuleId,
                DeviceId = alarm[0].DeviceId,
                StartTs = alarm.Min(a => a.Ts),
                EndTs = alarm.Max(a => a.Ts),
                MaxValue = alarm.Max(a => a.Value),
                MinValue = alarm.Min(a => a.Value),
                CreatedAt = DateTime.Now,
            });
        }

        var readingsProcessingReport = GetReadingsProcessingReport(check.TotalChecks, list, alarms);

        await _write.SaveProcessingResults(readingsProcessingReport, ruleResults, alarms);
    }

    public List<List<AlarmWithRules>> GetAlarms(List<SensorRecordWithRules> sensorRecords)
    {
        List<List<AlarmWithRules>> alarmGroups = [];
        var groups = sensorRecords.GroupBy(x => new { x.DeviceId, x.Metric }).ToList();

        foreach (var group in groups)
        {
            foreach (var item in group)
            {

                if (item.Alarms.Count == 0) continue;
                foreach (var alarm in item.Alarms)
                {
                    if (alarm.HasCheck) continue;
                    alarm.HasCheck = true;

                    if (alarm.Type == AlarmType.Unacceptable)
                        alarmGroups.Add([alarm]);

                    if (alarm.Type != AlarmType.NeedsReview) continue;

                    var rule = _ruleService.Rules.First(x => x.Id == alarm.RuleId);
                    List<DateTime> matchingTs = [];
                    List<AlarmWithRules> matchingAlarms = [alarm];

                    var nexts = group.Where(x => x.Index > item.Index);

                    foreach (var next in nexts)
                    {
                        if (next.Alarms.Count == 0 || !next.Alarms.Any(x => x.RuleId == alarm.RuleId)) break;
                        matchingTs.Add(next.Ts);

                        foreach (var a in next.Alarms)
                        {
                            if (a.RuleId == alarm.RuleId)
                            {
                                a.HasCheck = true;
                                matchingAlarms.Add(a);
                            }
                        }
                    }

                    if (matchingAlarms.Count == 1)
                        continue;

                    if (item.Ts.AddSeconds(rule.Seconds) < matchingTs.Max())
                    {
                        matchingAlarms.Insert(0, alarm);
                        alarmGroups.Add(matchingAlarms);
                    }

                }

            }
        }

        return alarmGroups;
    }

    public List<RuleResult> GetRuleResults(List<List<AlarmWithRules>> alarms)
    {
        return alarms
            .SelectMany(x => x)
            .DistinctBy(x => new { x.SensorId, x.RuleId })
            .Select(x => new RuleResult
            {
                Id = Guid.NewGuid(),
                ReadingId = x.SensorId,
                RuleId = x.RuleId
            })
            .ToList();
    }
    
    public ReadingsProcessingReport GetReadingsProcessingReport(int ruleEvaluationsPerformed,List<SensorRecordWithRules> sensorRecords, List<Alarm> alarms)
    {
        var ruleViolations = sensorRecords.Sum(x => x.Alarms.Count);
        var acceptable = sensorRecords.Count(x => x.Alarms.Count == 0);
        var unacceptable = sensorRecords.Count(x => x.Alarms.Any(a => a.Type == AlarmType.Unacceptable));
        return new ReadingsProcessingReport
        {
            Id = Guid.NewGuid(),
            TotalLinesRead = _sensorList.TotalLines,
            ParsedReadings = _sensorList.ParsedReadings,
            StoredReadings = _sensorList.Items.Count,
            DuplicatesRemoved = _sensorList.DuplicateItems,
            InvalidRecordsRejected = _sensorList.InvalidItems,
            RulesLoaded = _ruleService.Rules.Count,
            RuleEvaluationsPerformed = ruleEvaluationsPerformed,
            AcceptableReadings = acceptable,
            UnacceptableReadings = unacceptable,
            RuleViolations = ruleViolations,
            AlertsGenerated = alarms.Count,
        };
    }
}