using MediatR;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;                    // ← добавлено
using Timesheet.Api.DTOs;
using Timesheet.Api.Models;              // ← добавлено

namespace Timesheet.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IMongoCollection<Project> _projects;

    public ProjectsController(IMongoDatabase database)
    {
        _projects = database.GetCollection<Project>("projects");
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> Get()
    {
        var projects = await _projects.Find(_ => true)
            .Project(p => new ProjectDto { Id = p.Id!, Code = p.Code, Name = p.Name })
            .ToListAsync();
        return Ok(projects);
    }
}