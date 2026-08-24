using MediatR;
using Timesheet.Api.DTOs;

namespace Timesheet.Api.Features.TimeEntries.UpdateTimeEntry;

public class UpdateTimeEntryCommand : IRequest<TimeEntryDto>
{
    public string Id { get; set; } = null!;
    public string EmployeeId { get; set; } = null!;
    public string ProjectId { get; set; } = null!;
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string? Comment { get; set; }
    public int Version { get; set; }
}