using FluentValidation;

namespace Timesheet.Api.Features.TimeEntries.GetTimeEntries;

public class GetTimeEntriesValidator : AbstractValidator<GetTimeEntriesQuery>
{
    public GetTimeEntriesValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100).When(x => x.Year.HasValue);
        RuleFor(x => x.Month).InclusiveBetween(1, 12).When(x => x.Month.HasValue);
    }
}