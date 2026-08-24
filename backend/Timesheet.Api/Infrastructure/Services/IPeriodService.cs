namespace Timesheet.Api.Infrastructure.Services;

public interface IPeriodService
{
    Task<bool> IsPeriodClosedAsync(int year, int month, CancellationToken ct);
}