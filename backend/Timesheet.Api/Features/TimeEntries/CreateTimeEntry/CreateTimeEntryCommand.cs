using MediatR;
using Timesheet.Api.DTOs;

namespace Timesheet.Api.Features.TimeEntries.CreateTimeEntry;

public class CreateTimeEntryCommand : IRequest<TimeEntryDto>
{
    public string EmployeeId { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string? Comment { get; set; }
}