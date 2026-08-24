using FluentValidation;

namespace Timesheet.Api.Features.TimeEntries.CreateTimeEntry;

public class CreateTimeEntryValidator : AbstractValidator<CreateTimeEntryCommand>
{
    public CreateTimeEntryValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.Hours).GreaterThan(0);
        RuleFor(x => x.Hours).Must(h => h % 0.5m == 0).WithMessage("Часы должны быть кратны 0.5");
        RuleFor(x => x.Hours).LessThanOrEqualTo(24);
    }
}