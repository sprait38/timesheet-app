using MediatR;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;                    // ← добавлено
using Timesheet.Api.DTOs;
using Timesheet.Api.Models;              // ← добавлено
using Timesheet.Api.Infrastructure.Filters;

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IMongoCollection<Employee> _employees;

    public EmployeesController(IMongoDatabase database)
    {
        _employees = database.GetCollection<Employee>("employees");
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> Get()
    {
        var employees = await _employees.Find(_ => true)
            .Project(e => new EmployeeDto { Id = e.Id!, Name = e.Name })
            .ToListAsync();
        return Ok(employees);
    }

    // Новый метод: обновление ставок сотрудника
    [HttpPut("{id}/rates")]
    public async Task<IActionResult> UpdateRates(string id, [FromBody] List<Rate> rates)
    {
        var employee = await _employees.Find(e => e.Id == id).FirstOrDefaultAsync();
        if (employee == null)
            throw new NotFoundException("Сотрудник не найден");

        employee.Rates = rates.OrderBy(r => r.From).ToList();

        var result = await _employees.ReplaceOneAsync(e => e.Id == id, employee);
        if (result.MatchedCount == 0)
            throw new NotFoundException("Сотрудник не найден");

        return Ok(employee);
    }
}