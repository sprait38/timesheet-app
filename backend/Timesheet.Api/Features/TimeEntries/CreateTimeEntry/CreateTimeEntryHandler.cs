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
        if (await _periodService.IsPeriodClosedAsync(request.Date.Year, request.Date.Month, ct))
            throw new BusinessException("Период закрыт для редактирования");

        // 2. Проверка существования сотрудника и ставки на дату
        var employee = await _employees.Find(e => e.Id == request.EmployeeId).FirstOrDefaultAsync(ct);
        if (employee == null)
            throw new NotFoundException("Сотрудник не найден");

        var rate = _rateService.GetRateForDate(employee, request.Date);
        if (!rate.HasValue)
            throw new BusinessException("На дату записи у сотрудника нет действующей ставки");

        // 3. Проверка проекта и периода
        var project = await _projects.Find(p => p.Id == request.ProjectId).FirstOrDefaultAsync(ct);
        if (project == null)
            throw new NotFoundException("Проект не найден");
        if (request.Date < project.StartDate || (project.EndDate.HasValue && request.Date > project.EndDate.Value))
            throw new BusinessException("Дата вне периода проекта");

        // 4. Валидация часов: кратность 0.5, положительные, <= 24
        if (request.Hours <= 0 || request.Hours % 0.5m != 0)
            throw new BusinessException("Часы должны быть положительными и кратными 0.5");
        if (request.Hours > 24)
            throw new BusinessException("За одну запись не более 24 часов");

        // 5. Проверка суммарного лимита за день (не более 24)
        var dayStart = request.Date.Date;
        var dayEnd = dayStart.AddDays(1);
        var dailyHours = await _timeEntries
            .Find(e => e.EmployeeId == request.EmployeeId && e.Date >= dayStart && e.Date < dayEnd)
            .Project(e => e.Hours)
            .ToListAsync(ct);
        var totalDaily = dailyHours.Sum() + request.Hours;
        if (totalDaily > 24)
            throw new BusinessException($"Суммарно за день не более 24 часов (текущий итог: {totalDaily})");

        // 6. Создание записи
        var amount = Math.Round(request.Hours * rate.Value, 2, MidpointRounding.AwayFromZero);
        var isOvertime = totalDaily > 12; // переработка, если за день больше 12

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