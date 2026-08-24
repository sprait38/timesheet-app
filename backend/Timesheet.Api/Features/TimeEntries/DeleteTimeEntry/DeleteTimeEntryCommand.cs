using MediatR;

namespace Timesheet.Api.Features.TimeEntries.DeleteTimeEntry;

public class DeleteTimeEntryCommand : IRequest
{
    public string Id { get; set; } = null!;
}