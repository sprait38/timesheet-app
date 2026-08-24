using MediatR;
using MongoDB.Driver;
using Timesheet.Api.DTOs;
using Timesheet.Api.Infrastructure.Filters;
using Timesheet.Api.Infrastructure.Services;
using Timesheet.Api.Models;

namespace Timesheet.Api.Features.TimeEntries.UpdateTimeEntry;

public class UpdateTimeEntryHandler : IRequestHandler<UpdateTimeEntryCommand, TimeEntryDto>
{
    private readonly IMongoCollection<TimeEntry> _timeEntries;
    private readonly IMongoCollection<Employee> _employees;
    private readonly IMongoCollection<Project> _projects;
    private readonly IEmployeeRateService _rateService;
    private readonly IPeriodService _periodService;

    public UpdateTimeEntryHandler(IMongoDatabase database, IEmployeeRateService rateService, IPeriodService periodService)
    {
        _timeEntries = database.GetCollection<TimeEntry>("time_entries");
        _employees = database.GetCollection<Employee>("employees");
        _projects = database.GetCollection<Project>("projects");
        _rateService = rateService;
        _periodService = periodService;
    }

    public async Task<TimeEntryDto> Handle(UpdateTimeEntryCommand request, CancellationToken ct)
    {
        // 1. Проверка закрытого периода
        if (await _periodService.IsPeriodClosedAsync(request.Date.Year, request.Date.Month, ct))
            throw new BusinessException("Период закрыт для редактирования");

        // 2. Существование записи
        var existing = await _timeEntries.Find(e => e.Id == request.Id).FirstOrDefaultAsync(ct);
        if (existing == null)
            throw new NotFoundException("Запись не найдена");

        // 3. Оптимистичная блокировка
        if (existing.Version != request.Version)
            throw new ConcurrencyException("Запись была изменена другим пользователем. Обновите страницу.");

        // 4. Проверка сотрудника и ставки
        var employee = await _employees.Find(e => e.Id == request.EmployeeId).FirstOrDefaultAsync(ct);
        if (employee == null)
            throw new NotFoundException("Сотрудник не найден");
        var rate = _rateService.GetRateForDate(employee, request.Date);
        if (!rate.HasValue)
            throw new BusinessException("На дату записи у сотрудника нет действующей ставки");

        // 5. Проверка проекта
        var project = await _projects.Find(p => p.Id == request.ProjectId).FirstOrDefaultAsync(ct);
        if (project == null)
            throw new NotFoundException("Проект не найден");
        if (request.Date < project.StartDate || (project.EndDate.HasValue && request.Date > project.EndDate.Value))
            throw new BusinessException("Дата вне периода проекта");

        // 6. Часы
        if (request.Hours <= 0 || request.Hours % 0.5m != 0)
            throw new BusinessException("Часы должны быть положительными и кратными 0.5");
        if (request.Hours > 24)
            throw new BusinessException("За одну запись не более 24 часов");

        // 7. Суммарный лимит за день (исключая текущую запись)
        var dayStart = request.Date.Date;
        var dayEnd = dayStart.AddDays(1);
        var otherHours = await _timeEntries
            .Find(e => e.EmployeeId == request.EmployeeId && e.Date >= dayStart && e.Date < dayEnd && e.Id != request.Id)
            .Project(e => e.Hours)
            .ToListAsync(ct);
        var totalDaily = otherHours.Sum() + request.Hours;
        if (totalDaily > 24)
            throw new BusinessException($"Суммарно за день не более 24 часов (текущий итог: {totalDaily})");

        // 8. Обновление
        existing.EmployeeId = request.EmployeeId;
        existing.ProjectId = request.ProjectId;
        existing.Date = request.Date;
        existing.Hours = request.Hours;
        existing.Comment = request.Comment;
        existing.Amount = Math.Round(request.Hours * rate.Value, 2, MidpointRounding.AwayFromZero);
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = "system";
        existing.Version += 1;

        var result = await _timeEntries.ReplaceOneAsync(
            e => e.Id == request.Id && e.Version == request.Version,
            existing,
            cancellationToken: ct
        );

        if (result.MatchedCount == 0)
            throw new ConcurrencyException("Запись была изменена другим пользователем. Обновите страницу.");

        // Пересчёт переработки (необязательно, но можем вернуть актуальный флаг)
        var dailyTotalAfter = otherHours.Sum() + request.Hours;
        var isOvertime = dailyTotalAfter > 12;

        return new TimeEntryDto
        {
            Id = existing.Id!,
            EmployeeId = existing.EmployeeId,
            EmployeeName = employee.Name,
            ProjectId = existing.ProjectId,
            ProjectName = project.Name,
            Date = existing.Date.ToString("yyyy-MM-dd"),
            Hours = existing.Hours,
            Amount = existing.Amount,
            RateApplied = rate.Value,
            IsOvertime = isOvertime,
            Comment = existing.Comment,
            Version = existing.Version
        };
    }
}