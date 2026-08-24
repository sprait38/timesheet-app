namespace Timesheet.Api.DTOs;

public class ProjectReportRowDto
{
    public string ProjectId { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public decimal Hours { get; set; }
    public decimal Amount { get; set; }
    public decimal Budget { get; set; }
    public decimal Percent { get; set; }
    public bool Overspent { get; set; }
    public bool Risk { get; set; }
}