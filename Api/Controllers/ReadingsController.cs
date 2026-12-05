using I4Test.Core.Application;
using I4Test.Core.Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace I4Test.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReadingsController(IMediator mediator) : ControllerBase
{
    [HttpGet(Name = "GetWeatherForecast")]
    public Task<Result> StartReadReadingsFile(CancellationToken cancellationToken)
        =>  mediator.Send(new StartReadReadingsFileCommand(), cancellationToken);
 
    
    //[HttpGet(Name = "Aggregation")]
    //public Task<Result> Aggregation(CancellationToken cancellationToken)
    //    => mediator.Send(new StartReadReadingsFileCommand(), cancellationToken);
}
