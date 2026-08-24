using FluentValidation;

namespace Timesheet.Api.Features.Reports.GetProjectReport;

public class GetProjectReportValidator : AbstractValidator<GetProjectReportQuery>
{
    public GetProjectReportValidator()
    {
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
        RuleFor(x => x.Month).InclusiveBetween(1, 12);
    }
}