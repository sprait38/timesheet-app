using MediatR;
using MongoDB.Driver;
using Timesheet.Api.DTOs;
using Timesheet.Api.Models;

namespace Timesheet.Api.Features.Reports.GetProjectReport;

public class GetProjectReportHandler : IRequestHandler<GetProjectReportQuery, IEnumerable<ProjectReportRowDto>>
{
    private readonly IMongoDatabase _database;

    public GetProjectReportHandler(IMongoDatabase database)
    {
        _database = database;
    }

    public async Task<IEnumerable<ProjectReportRowDto>> Handle(GetProjectReportQuery request, CancellationToken ct)
    {
        var startDate = new DateTime(request.Year, request.Month, 1);
        var endDate = startDate.AddMonths(1);

        var timeEntriesCollection = _database.GetCollection<TimeEntry>("time_entries");
        var employeesCollection = _database.GetCollection<Employee>("employees");
        var projectsCollection = _database.GetCollection<Project>("projects");

        // 1. Получаем записи за месяц
        var entries = await timeEntriesCollection
            .Find(e => e.Date >= startDate && e.Date < endDate)
            .ToListAsync(ct);

        if (!entries.Any())
        {
            return Enumerable.Empty<ProjectReportRowDto>();
        }

        // 2. Получаем сотрудников и проекты
        var employeeIds = entries.Select(e => e.EmployeeId).Distinct().ToList();
        var projectIds = entries.Select(e => e.ProjectId).Distinct().ToList();

        var employees = await employeesCollection
            .Find(e => e.Id != null && employeeIds.Contains(e.Id))
            .ToListAsync(ct);

        var projects = await projectsCollection
            .Find(p => p.Id != null && projectIds.Contains(p.Id))
            .ToListAsync(ct);

        var empDict = employees
            .Where(e => e.Id != null)
            .ToDictionary(e => e.Id!);
        var projDict = projects
            .Where(p => p.Id != null)
            .ToDictionary(p => p.Id!);

        // 3. Группируем по проектам
        var result = new Dictionary<string, ProjectReportRowDto>();

        foreach (var entry in entries)
        {
            var employee = empDict.GetValueOrDefault(entry.EmployeeId);
            var project = projDict.GetValueOrDefault(entry.ProjectId);

            if (employee == null || project == null)
                continue;

            // Находим ставку на дату записи
            var rate = employee.Rates
                .Where(r => r.From <= entry.Date)
                .OrderByDescending(r => r.From)
                .FirstOrDefault();

            if (rate == null)
                continue;

            var amount = Math.Round(entry.Hours * rate.Value, 2, MidpointRounding.AwayFromZero);

            if (!result.ContainsKey(project.Id!))
            {
                result[project.Id!] = new ProjectReportRowDto
                {
                    ProjectId = project.Id!,
                    ProjectName = project.Name,
                    Budget = project.Budget,
                    Hours = 0,
                    Amount = 0
                };
            }

            result[project.Id!].Hours += entry.Hours;
            result[project.Id!].Amount += amount;
        }

        // 4. Вычисляем проценты
        foreach (var row in result.Values)
        {
            if (row.Budget > 0)
            {
                row.Percent = Math.Round(row.Amount / row.Budget * 100, 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                row.Percent = 0;
            }
            row.Overspent = row.Percent > 100;
            row.Risk = row.Percent > 80 && row.Percent <= 100;
        }

        return result.Values.OrderBy(r => r.ProjectName).ToList();
    }
}