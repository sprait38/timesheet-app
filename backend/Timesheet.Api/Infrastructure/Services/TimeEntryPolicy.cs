using Timesheet.Api.Infrastructure.Filters;
using Timesheet.Api.Models;

namespace Timesheet.Api.Infrastructure.Services;

/// <summary>
/// Бизнес-правила учёта трудозатрат, вынесенные из обработчиков,
/// чтобы их можно было покрыть юнит-тестами без обращения к MongoDB.
/// </summary>
public static class TimeEntryPolicy
{
    public const decimal HoursStep = 0.5m;
    public const decimal MaxHoursPerEntry = 24m;
    public const decimal MaxHoursPerDay = 24m;
    public const decimal OvertimeThreshold = 12m;

    public static void EnsurePeriodOpen(bool isClosed)
    {
        if (isClosed)
            throw new BusinessException("Период закрыт для редактирования");
    }

    public static void EnsureRateExists(decimal? rate)
    {
        if (!rate.HasValue)
            throw new BusinessException("На дату записи у сотрудника нет действующей ставки");
    }

    public static void EnsureProjectDate(Project project, DateTime date)
    {
        if (date < project.StartDate || (project.EndDate.HasValue && date > project.EndDate.Value))
            throw new BusinessException("Дата вне периода проекта");
    }

    public static void EnsureHoursValid(decimal hours)
    {
        if (hours <= 0 || hours % HoursStep != 0)
            throw new BusinessException("Часы должны быть положительными и кратными 0.5");
        if (hours > MaxHoursPerEntry)
            throw new BusinessException($"За одну запись не более {MaxHoursPerEntry:0} часов");
    }

    public static void EnsureDailyLimit(decimal otherHoursForDay, decimal newHours)
    {
        var total = otherHoursForDay + newHours;
        if (total > MaxHoursPerDay)
            throw new BusinessException($"Суммарно за день не более {MaxHoursPerDay:0} часов (текущий итог: {total})");
    }

    public static decimal CalculateAmount(decimal hours, decimal rate) =>
        Math.Round(hours * rate, 2, MidpointRounding.AwayFromZero);

    public static bool IsOvertime(decimal totalHoursForDay) => totalHoursForDay > OvertimeThreshold;
}
