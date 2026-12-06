using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using MediatR;

namespace I4Test.Core.Application;

public record StartReadReadingsFileCommand : IRequest<Result>;

public record ReadingsProcessingFailedEvent(DateTime OccurredAt) : INotification;
