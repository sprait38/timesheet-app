namespace Timesheet.Api.DTOs;

public class TimeEntryDto
{
    public string Id { get; set; } = null!;
    public string EmployeeId { get; set; } = null!;
    public string? EmployeeName { get; set; }
    public string ProjectId { get; set; } = null!;
    public string? ProjectName { get; set; }
    public string Date { get; set; } = null!; // ISO
    public decimal Hours { get; set; }
    public decimal Amount { get; set; }
    public decimal RateApplied { get; set; }
    public bool IsOvertime { get; set; }
    public string? Comment { get; set; }
    public int Version { get; set; }
}