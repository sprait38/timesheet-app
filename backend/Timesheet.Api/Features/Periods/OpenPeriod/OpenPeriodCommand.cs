using MediatR;

namespace Timesheet.Api.Features.Periods.OpenPeriod;

public class OpenPeriodCommand : IRequest
{
    public int Year { get; set; }
    public int Month { get; set; }
}