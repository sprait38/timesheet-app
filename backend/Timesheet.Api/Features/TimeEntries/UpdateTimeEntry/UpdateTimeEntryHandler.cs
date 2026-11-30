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
        // 1. Существование записи
        var existing = await _timeEntries.Find(e => e.Id == request.Id).FirstOrDefaultAsync(ct);
        if (existing == null)
            throw new NotFoundException("Запись не найдена");

        // 2. Проверка закрытого периода: нельзя редактировать запись из закрытого месяца
        if (await _periodService.IsPeriodClosedAsync(existing.Date.Year, existing.Date.Month, ct))
            throw new BusinessException("Нельзя редактировать запись из закрытого периода");

        // 3. Нельзя перенести запись в закрытый месяц
        TimeEntryPolicy.EnsurePeriodOpen(
            await _periodService.IsPeriodClosedAsync(request.Date.Year, request.Date.Month, ct));

        // 4. Оптимистичная блокировка
        if (existing.Version != request.Version)
            throw new ConcurrencyException("Запись была изменена другим пользователем. Обновите страницу.");

        // 5. Проверка сотрудника и ставки
        var employee = await _employees.Find(e => e.Id == request.EmployeeId).FirstOrDefaultAsync(ct);
        if (employee == null)
            throw new NotFoundException("Сотрудник не найден");
        var rate = _rateService.GetRateForDate(employee, request.Date);
        TimeEntryPolicy.EnsureRateExists(rate);

        // 6. Проверка проекта
        var project = await _projects.Find(p => p.Id == request.ProjectId).FirstOrDefaultAsync(ct);
        if (project == null)
            throw new NotFoundException("Проект не найден");
        TimeEntryPolicy.EnsureProjectDate(project, request.Date);

        // 7. Часы
        TimeEntryPolicy.EnsureHoursValid(request.Hours);

        // 8. Суммарный лимит за день (исключая текущую запись)
        var dayStart = request.Date.Date;
        var dayEnd = dayStart.AddDays(1);
        var otherHours = await _timeEntries
            .Find(e => e.EmployeeId == request.EmployeeId && e.Date >= dayStart && e.Date < dayEnd && e.Id != request.Id)
            .Project(e => e.Hours)
            .ToListAsync(ct);
        TimeEntryPolicy.EnsureDailyLimit(otherHours.Sum(), request.Hours);

        // 9. Обновление
        existing.EmployeeId = request.EmployeeId;
        existing.ProjectId = request.ProjectId;
        existing.Date = request.Date;
        existing.Hours = request.Hours;
        existing.Comment = request.Comment;
        existing.Amount = TimeEntryPolicy.CalculateAmount(request.Hours, rate!.Value);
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

        // 10. Пересчёт переработки
        var isOvertime = TimeEntryPolicy.IsOvertime(otherHours.Sum() + request.Hours);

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