using FluentValidation;

namespace Timesheet.Api.Features.Periods.OpenPeriod;

public class OpenPeriodValidator : AbstractValidator<OpenPeriodCommand>
{
    public OpenPeriodValidator()
    {
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
        RuleFor(x => x.Month).InclusiveBetween(1, 12);
    }
}
