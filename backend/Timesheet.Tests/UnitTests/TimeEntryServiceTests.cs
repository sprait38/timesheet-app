using Xunit;
using Timesheet.Api.Infrastructure.Filters;
using Timesheet.Api.Infrastructure.Services;
using Timesheet.Api.Models;

namespace Timesheet.Tests.UnitTests;

public class TimeEntryServiceTests
{
    private static readonly Project OpenProject = new()
    {
        Id = "p1",
        Name = "Test",
        StartDate = new DateTime(2026, 1, 1),
        EndDate = new DateTime(2026, 12, 31)
    };

    [Fact]
    public void EnsureRateExists_WhenNoRate_ThrowsBusinessException()
    {
        var ex = Assert.Throws<BusinessException>(() => TimeEntryPolicy.EnsureRateExists(null));
        Assert.Contains("нет действующей ставки", ex.Message);
    }

    [Fact]
    public void EnsureRateExists_WhenRatePresent_DoesNotThrow()
    {
        TimeEntryPolicy.EnsureRateExists(500m);
    }

    [Fact]
    public void EnsureHoursValid_WhenExceeds24_ThrowsBusinessException()
    {
        var ex = Assert.Throws<BusinessException>(() => TimeEntryPolicy.EnsureHoursValid(25m));
        Assert.Contains("не более 24 часов", ex.Message);
    }

    [Fact]
    public void EnsureHoursValid_WhenNotMultipleOfHalf_ThrowsBusinessException()
    {
        var ex = Assert.Throws<BusinessException>(() => TimeEntryPolicy.EnsureHoursValid(3.3m));
        Assert.Contains("кратными 0.5", ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void EnsureHoursValid_WhenNotPositive_ThrowsBusinessException(decimal hours)
    {
        Assert.Throws<BusinessException>(() => TimeEntryPolicy.EnsureHoursValid(hours));
    }

    [Theory]
    [InlineData(0.5)]
    [InlineData(8)]
    [InlineData(24)]
    public void EnsureHoursValid_WhenValid_DoesNotThrow(decimal hours)
    {
        TimeEntryPolicy.EnsureHoursValid(hours);
    }

    [Fact]
    public void EnsureDailyLimit_WhenTotalExceeds24_ThrowsBusinessException()
    {
        var ex = Assert.Throws<BusinessException>(() => TimeEntryPolicy.EnsureDailyLimit(20m, 8m));
        Assert.Contains("не более 24 часов", ex.Message);
    }

    [Fact]
    public void EnsureDailyLimit_WhenTotalWithinLimit_DoesNotThrow()
    {
        TimeEntryPolicy.EnsureDailyLimit(16m, 8m);
    }

    [Fact]
    public void EnsureProjectDate_WhenBeforeStart_ThrowsBusinessException()
    {
        var ex = Assert.Throws<BusinessException>(
            () => TimeEntryPolicy.EnsureProjectDate(OpenProject, new DateTime(2025, 12, 31)));
        Assert.Contains("вне периода проекта", ex.Message);
    }

    [Fact]
    public void EnsureProjectDate_WhenAfterEnd_ThrowsBusinessException()
    {
        Assert.Throws<BusinessException>(
            () => TimeEntryPolicy.EnsureProjectDate(OpenProject, new DateTime(2027, 1, 1)));
    }

    [Fact]
    public void EnsureProjectDate_WhenWithinPeriod_DoesNotThrow()
    {
        TimeEntryPolicy.EnsureProjectDate(OpenProject, new DateTime(2026, 6, 15));
    }

    [Fact]
    public void EnsurePeriodOpen_WhenClosed_ThrowsBusinessException()
    {
        var ex = Assert.Throws<BusinessException>(() => TimeEntryPolicy.EnsurePeriodOpen(true));
        Assert.Contains("Период закрыт", ex.Message);
    }

    [Fact]
    public void CalculateAmount_RoundsToTwoDecimalsAwayFromZero()
    {
        Assert.Equal(5200.00m, TimeEntryPolicy.CalculateAmount(8m, 650m));
        Assert.Equal(3.34m, TimeEntryPolicy.CalculateAmount(1m, 3.335m));
    }

    [Fact]
    public void IsOvertime_WhenDayTotalAbove12_ReturnsTrue()
    {
        Assert.True(TimeEntryPolicy.IsOvertime(12.5m));
        Assert.False(TimeEntryPolicy.IsOvertime(12m));
    }
}