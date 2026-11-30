using MediatR;
using MongoDB.Driver;
using Timesheet.Api.DTOs;
using Timesheet.Api.Infrastructure.Filters;
using Timesheet.Api.Infrastructure.Services;
using Timesheet.Api.Models;

namespace Timesheet.Api.Features.TimeEntries.CreateTimeEntry;

public class CreateTimeEntryHandler : IRequestHandler<CreateTimeEntryCommand, TimeEntryDto>
{
    private readonly IMongoCollection<TimeEntry> _timeEntries;
    private readonly IMongoCollection<Employee> _employees;
    private readonly IMongoCollection<Project> _projects;
    private readonly IMongoCollection<ClosedPeriod> _closedPeriods;
    private readonly IEmployeeRateService _rateService;
    private readonly IPeriodService _periodService;

    public CreateTimeEntryHandler(IMongoDatabase database, IEmployeeRateService rateService, IPeriodService periodService)
    {
        _timeEntries = database.GetCollection<TimeEntry>("time_entries");
        _employees = database.GetCollection<Employee>("employees");
        _projects = database.GetCollection<Project>("projects");
        _closedPeriods = database.GetCollection<ClosedPeriod>("closed_periods");
        _rateService = rateService;
        _periodService = periodService;
    }

    public async Task<TimeEntryDto> Handle(CreateTimeEntryCommand request, CancellationToken ct)
    {
        // 1. Проверка закрытого периода
        TimeEntryPolicy.EnsurePeriodOpen(
            await _periodService.IsPeriodClosedAsync(request.Date.Year, request.Date.Month, ct));

        // 2. Проверка существования сотрудника и ставки на дату
        var employee = await _employees.Find(e => e.Id == request.EmployeeId).FirstOrDefaultAsync(ct);
        if (employee == null)
            throw new NotFoundException("Сотрудник не найден");

        var rate = _rateService.GetRateForDate(employee, request.Date);
        TimeEntryPolicy.EnsureRateExists(rate);

        // 3. Проверка проекта и периода
        var project = await _projects.Find(p => p.Id == request.ProjectId).FirstOrDefaultAsync(ct);
        if (project == null)
            throw new NotFoundException("Проект не найден");
        TimeEntryPolicy.EnsureProjectDate(project, request.Date);

        // 4. Валидация часов
        TimeEntryPolicy.EnsureHoursValid(request.Hours);

        // 5. Проверка суммарного лимита за день
        var dayStart = request.Date.Date;
        var dayEnd = dayStart.AddDays(1);
        var dailyHours = await _timeEntries
            .Find(e => e.EmployeeId == request.EmployeeId && e.Date >= dayStart && e.Date < dayEnd)
            .Project(e => e.Hours)
            .ToListAsync(ct);
        var otherHours = dailyHours.Sum();
        TimeEntryPolicy.EnsureDailyLimit(otherHours, request.Hours);

        // 6. Создание записи
        var totalDaily = otherHours + request.Hours;
        var amount = TimeEntryPolicy.CalculateAmount(request.Hours, rate!.Value);
        var isOvertime = TimeEntryPolicy.IsOvertime(totalDaily);

        var entry = new TimeEntry
        {
            EmployeeId = request.EmployeeId,
            ProjectId = request.ProjectId,
            Date = request.Date,
            Hours = request.Hours,
            Amount = amount,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "system", // без аутентификации
            Version = 1
        };

        await _timeEntries.InsertOneAsync(entry, cancellationToken: ct);

        return MapToDto(entry, employee.Name, project.Name, rate.Value, isOvertime);
    }

    private static TimeEntryDto MapToDto(TimeEntry entry, string employeeName, string projectName, decimal rate, bool isOvertime)
    {
        return new TimeEntryDto
        {
            Id = entry.Id!,
            EmployeeId = entry.EmployeeId,
            EmployeeName = employeeName,
            ProjectId = entry.ProjectId,
            ProjectName = projectName,
            Date = entry.Date.ToString("yyyy-MM-dd"),
            Hours = entry.Hours,
            Amount = entry.Amount,
            RateApplied = rate,
            IsOvertime = isOvertime,
            Comment = entry.Comment,
            Version = entry.Version
        };
    }
}