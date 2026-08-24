using MediatR;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Api.DTOs;
using Timesheet.Api.Features.TimeEntries.CreateTimeEntry;
using Timesheet.Api.Features.TimeEntries.DeleteTimeEntry;
using Timesheet.Api.Features.TimeEntries.GetTimeEntries;
using Timesheet.Api.Features.TimeEntries.UpdateTimeEntry;

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/time-entries")]
public class TimeEntriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TimeEntriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResult<TimeEntryDto>>> Get(
        [FromQuery] int? year,
        [FromQuery] int? month,
        [FromQuery] string? employeeId,
        [FromQuery] string? projectId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new GetTimeEntriesQuery
        {
            Year = year,
            Month = month,
            EmployeeId = employeeId,
            ProjectId = projectId,
            Page = page,
            PageSize = pageSize
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<TimeEntryDto>> Create(CreateTimeEntryCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TimeEntryDto>> Update(string id, UpdateTimeEntryCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _mediator.Send(new DeleteTimeEntryCommand { Id = id });
        return NoContent();
    }
}