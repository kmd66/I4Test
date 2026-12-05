using I4Test.Core.Application.Helper;
using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using MediatR;
using System.Data.Common;

namespace I4Test.Core.Application;

public class ReadingsProcessingFailedEventHandler
    : INotificationHandler<ReadingsProcessingFailedEvent>
{
    private readonly ISensorRecordRead _read;
    private readonly SensorList _sensorList;
    private readonly RuleService _ruleService;

    public ReadingsProcessingFailedEventHandler(
        SensorList sensorList,
        RuleService ruleService,
        ISensorRecordRead read)
    {
        _sensorList = sensorList;
        _ruleService = ruleService;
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

        var Alarms = list.Where(x => x.Alarms.Count > 0).ToList();

    }           
}