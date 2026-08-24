using Xunit;
using Timesheet.Api.Models;
using Timesheet.Api.Infrastructure.Services;

namespace Timesheet.Tests.UnitTests;

public class RateSelectionTests
{
    private readonly EmployeeRateService _service = new();

    [Fact]
    public void GetRateForDate_WhenNoRates_ReturnsNull()
    {
        var employee = new Employee { Rates = new List<Rate>() };
        var rate = _service.GetRateForDate(employee, DateTime.Today);
        Assert.Null(rate);
    }

    [Fact]
    public void GetRateForDate_WhenRateExists_ReturnsCorrect()
    {
        var employee = new Employee
        {
            Rates = new List<Rate>
            {
                new Rate { From = new DateTime(2026, 1, 1), Value = 500 },
                new Rate { From = new DateTime(2026, 3, 1), Value = 600 }
            }
        };
        var rate = _service.GetRateForDate(employee, new DateTime(2026, 2, 15));
        Assert.Equal(500, rate);
    }

    [Fact]
    public void GetRateForDate_WhenDateAfterAllRates_ReturnsLatest()
    {
        var employee = new Employee
        {
            Rates = new List<Rate>
            {
                new Rate { From = new DateTime(2026, 1, 1), Value = 500 },
                new Rate { From = new DateTime(2026, 3, 1), Value = 600 }
            }
        };
        var rate = _service.GetRateForDate(employee, new DateTime(2026, 4, 1));
        Assert.Equal(600, rate);
    }

    [Fact]
    public void GetRateForDate_WhenDateBeforeAnyRate_ReturnsNull()
    {
        var employee = new Employee
        {
            Rates = new List<Rate>
            {
                new Rate { From = new DateTime(2026, 3, 1), Value = 600 }
            }
        };
        var rate = _service.GetRateForDate(employee, new DateTime(2026, 2, 1));
        Assert.Null(rate);
    }
}