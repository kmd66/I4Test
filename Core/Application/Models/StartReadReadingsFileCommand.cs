using I4Terst.Core.Domain;
using MediatR;

namespace I4Terst.Core.Application;

public record StartReadReadingsFileCommand : IRequest<Result>;