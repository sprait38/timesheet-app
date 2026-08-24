using MediatR;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Api.Features.Periods.ClosePeriod;
using Timesheet.Api.Features.Periods.OpenPeriod;

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/periods")]
public class PeriodsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PeriodsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("close")]
    public async Task<IActionResult> Close(ClosePeriodCommand command)
    {
        await _mediator.Send(command);
        return Ok();
    }

    [HttpPost("open")]
    public async Task<IActionResult> Open(OpenPeriodCommand command)
    {
        await _mediator.Send(command);
        return Ok();
    }
}