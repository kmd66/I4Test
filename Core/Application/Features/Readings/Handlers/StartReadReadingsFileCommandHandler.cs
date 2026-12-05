using I4Test.Core.Application.Helper;
using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using MediatR;

namespace I4Test.Core.Application;

public class StartReadReadingsFileCommandHandler
    : IRequestHandler<StartReadReadingsFileCommand, Result>
{
    private readonly ISensorRecordWrite _write;
    private readonly SensorList _sensorList;
    private readonly ReadingsProcessingLock _lock;
    private readonly IMediator _mediator;

    public StartReadReadingsFileCommandHandler(
        SensorList sensorList,
        ISensorRecordWrite write,
        ReadingsProcessingLock processingLock,
        IMediator mediator)
    {
        _sensorList = sensorList;
        _write = write;
        _lock = processingLock;
        _mediator = mediator;
    }

    public async Task<Result> Handle(
        StartReadReadingsFileCommand request,
        CancellationToken cancellationToken)
    {
        await _lock.Semaphore.WaitAsync(cancellationToken);

        try
        {
            var pathReadings = Path.Combine(AppSetings.BaseDirectory, "readings.jsonl");
            var jsonReadings = await File.ReadAllTextAsync(pathReadings, cancellationToken);
            _sensorList.SetList(jsonReadings);

            var result = await _write.AddReadings(_sensorList.Items);

            if (result.Success)
                await _mediator.Publish(new ReadingsProcessingFailedEvent(DateTime.UtcNow), cancellationToken);

            return result;
        }
        catch (Exception ex)
        {
            return Result.Failure(message: ex.ToString());
        }
        finally
        {
            _sensorList.ReSetList();
            _lock.Semaphore.Release();
        }
    }
}