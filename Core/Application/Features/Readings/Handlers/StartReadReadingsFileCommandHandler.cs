using I4Terst.Core.Domain;
using I4Terst.Core.Domain.Models;
using MediatR;

namespace I4Terst.Core.Application;

public class StartReadReadingsFileCommandHandler
   : IRequestHandler<StartReadReadingsFileCommand, Result>
{
    private readonly SensorList _sensorList;
    public StartReadReadingsFileCommandHandler(SensorList sensorList)
        => _sensorList = sensorList;

    public async Task<Result> Handle(
        StartReadReadingsFileCommand request,
        CancellationToken cancellationToken)
    {
        var pathReadings = Path.Combine(
            AppSetings.BaseDirectory,
            "readings.jsonl"
        );
        var jsonReadings = File.ReadAllText(pathReadings);
        _sensorList.SetList(jsonReadings);

        return Result.Successful();
    }
}