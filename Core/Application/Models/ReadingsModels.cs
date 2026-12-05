using I4Test.Core.Domain;
using MediatR;

namespace I4Test.Core.Application;

public record StartReadReadingsFileCommand : IRequest<Result>;

public record ReadingsProcessingFailedEvent(DateTime OccurredAt) : INotification;