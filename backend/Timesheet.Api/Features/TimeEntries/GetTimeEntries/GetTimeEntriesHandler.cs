using MediatR;
using MongoDB.Driver;
using Timesheet.Api.DTOs;
using Timesheet.Api.Infrastructure.Services;
using Timesheet.Api.Models;

namespace Timesheet.Api.Features.TimeEntries.GetTimeEntries;

public class GetTimeEntriesHandler : IRequestHandler<GetTimeEntriesQuery, PaginatedResult<TimeEntryDto>>
{
    private readonly IMongoCollection<TimeEntry> _timeEntries;
    private readonly IMongoCollection<Employee> _employees;
    private readonly IMongoCollection<Project> _projects;
    private readonly IEmployeeRateService _rateService;

    public GetTimeEntriesHandler(IMongoDatabase database, IEmployeeRateService rateService)
    {
        _timeEntries = database.GetCollection<TimeEntry>("time_entries");
        _employees = database.GetCollection<Employee>("employees");
        _projects = database.GetCollection<Project>("projects");
        _rateService = rateService;
    }

    public async Task<PaginatedResult<TimeEntryDto>> Handle(GetTimeEntriesQuery request, CancellationToken ct)
    {
        var filterBuilder = Builders<TimeEntry>.Filter;
        var filter = filterBuilder.Empty;

        if (request.Year.HasValue && request.Month.HasValue)
        {
            var start = new DateTime(request.Year.Value, request.Month.Value, 1);
            var end = start.AddMonths(1);
            filter &= filterBuilder.Gte(e => e.Date, start) & filterBuilder.Lt(e => e.Date, end);
        }
        if (!string.IsNullOrEmpty(request.EmployeeId))
            filter &= filterBuilder.Eq(e => e.EmployeeId, request.EmployeeId);
        if (!string.IsNullOrEmpty(request.ProjectId))
            filter &= filterBuilder.Eq(e => e.ProjectId, request.ProjectId);

        var total = await _timeEntries.CountDocumentsAsync(filter, cancellationToken: ct);

        var entries = await _timeEntries
            .Find(filter)
            .Sort(Builders<TimeEntry>.Sort.Descending(e => e.Date).Ascending(e => e.Id))
            .Skip((request.Page - 1) * request.PageSize)
            .Limit(request.PageSize)
            .ToListAsync(ct);

        // Загрузка сотрудников и проектов для подстановки имён
        var employeeIds = entries.Select(e => e.EmployeeId).Distinct().ToList();
        var projectIds = entries.Select(e => e.ProjectId).Distinct().ToList();
        var employees = await _employees.Find(e => e.Id != null && employeeIds.Contains(e.Id)).ToListAsync(ct);
        var projects = await _projects.Find(p => p.Id != null && projectIds.Contains(p.Id)).ToListAsync(ct);
        var empDict = employees
            .Where(e => e.Id != null)
            .ToDictionary(e => e.Id!);
        var projDict = projects
            .Where(p => p.Id != null)
            .ToDictionary(p => p.Id!);

        // Для расчёта переработки за день нужны суммарные часы по каждому дню для каждого сотрудника
        // Сделаем один дополнительный запрос для группировки по дню и сотруднику
        var dailyHours = await _timeEntries
            .Aggregate()
            .Match(filter) // те же фильтры, но можно ограничить только текущим месяцем
            .Group(
                e => new { e.EmployeeId, Date = e.Date.Date },
                g => new { g.Key.EmployeeId, g.Key.Date, Total = g.Sum(e => e.Hours) }
            )
            .ToListAsync(ct);
        var dailyDict = dailyHours.ToDictionary(x => (x.EmployeeId, x.Date), x => x.Total);

        var dtos = entries.Select(e =>
        {
            var emp = empDict.GetValueOrDefault(e.EmployeeId);
            var proj = projDict.GetValueOrDefault(e.ProjectId);
            var rate = _rateService.GetRateForDate(emp, e.Date) ?? 0;
            var dayTotal = dailyDict.GetValueOrDefault((e.EmployeeId, e.Date.Date), 0);
            var isOvertime = dayTotal > 12;

            return new TimeEntryDto
            {
                Id = e.Id!,
                EmployeeId = e.EmployeeId,
                EmployeeName = emp?.Name,
                ProjectId = e.ProjectId,
                ProjectName = proj?.Name,
                Date = e.Date.ToString("yyyy-MM-dd"),
                Hours = e.Hours,
                Amount = e.Amount,
                RateApplied = rate,
                IsOvertime = isOvertime,
                Comment = e.Comment,
                Version = e.Version
            };
        }).ToList();

        return new PaginatedResult<TimeEntryDto>
        {
            Items = dtos,
            TotalCount = (int)total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}