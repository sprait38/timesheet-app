using MediatR;
using Timesheet.Api.DTOs;

namespace Timesheet.Api.Features.TimeEntries.GetTimeEntries;

public class GetTimeEntriesQuery : IRequest<PaginatedResult<TimeEntryDto>>
{
    public int? Year { get; set; }
    public int? Month { get; set; }
    public string? EmployeeId { get; set; }
    public string? ProjectId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}