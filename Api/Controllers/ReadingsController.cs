using I4Test.Core.Application;
using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace I4Test.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReadingsController(IMediator mediator) : ControllerBase
{
    [HttpGet("startReadFile", Name = "StartReadReadingsFile")]
    public Task<Result> StartReadReadingsFile(CancellationToken cancellationToken)
        => mediator.Send(new StartReadReadingsFileCommand(), cancellationToken);

    [HttpGet("aggregation", Name = "Aggregation")]
    public Task<Result<ListAggregation>> Aggregation(
        [FromQuery] GetSensorAggregationQuery query,
        CancellationToken cancellationToken)
        => mediator.Send(query, cancellationToken);
}
