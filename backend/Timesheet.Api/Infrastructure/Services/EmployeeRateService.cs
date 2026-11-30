using Timesheet.Api.Models;

namespace Timesheet.Api.Infrastructure.Services;

public class EmployeeRateService : IEmployeeRateService
{
    public decimal? GetRateForDate(Employee? employee, DateTime date)
    {
        if (employee?.Rates is not { Count: > 0 })
            return null;

        var rate = employee.Rates
            .Where(r => r.From <= date)
            .OrderByDescending(r => r.From)
            .FirstOrDefault();

        return rate?.Value;
    }
}