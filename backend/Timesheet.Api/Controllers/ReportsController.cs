using MediatR;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Api.DTOs;
using Timesheet.Api.Features.Reports.GetProjectReport;

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("projects")]
    public async Task<ActionResult<IEnumerable<ProjectReportRowDto>>> GetProjectReport(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        var query = new GetProjectReportQuery { Year = year, Month = month };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}