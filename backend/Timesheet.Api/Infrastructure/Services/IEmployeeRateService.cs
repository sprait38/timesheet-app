using Timesheet.Api.Models;

namespace Timesheet.Api.Infrastructure.Services;

public interface IEmployeeRateService
{
    decimal? GetRateForDate(Employee? employee, DateTime date);
}