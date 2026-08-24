using MediatR;

namespace Timesheet.Api.Features.Periods.ClosePeriod;

public class ClosePeriodCommand : IRequest
{
    public int Year { get; set; }
    public int Month { get; set; }
}