using MediatR;
using Timesheet.Api.DTOs;

namespace Timesheet.Api.Features.Reports.GetProjectReport;

public class GetProjectReportQuery : IRequest<IEnumerable<ProjectReportRowDto>>
{
    public int Year { get; set; }
    public int Month { get; set; }
}