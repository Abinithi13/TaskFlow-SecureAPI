
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.DTOs;
using TaskFlow.API.Services;

namespace TaskFlow.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Authorize]
public class ProjectsController(ProjectService projectService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProjectReadDto>>> GetAll()
    {
        var projects = await projectService.GetAllAsync();
        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectReadDto>> GetById(int id)
    {
        var project = await projectService.GetByIdAsync(id);

        if (project == null)
            return NotFound(new { message = "Project not found." });

        return Ok(project);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProjectReadDto>> Create(
        [FromBody] ProjectCreateDto dto)
    {
        var project = await projectService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { version = "1.0", id = project.ProjectId },
            project);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProjectReadDto>> Update(
        int id, [FromBody] ProjectUpdateDto dto)
    {
        var project = await projectService.UpdateAsync(id, dto);

        if (project == null)
            return NotFound(new { message = "Project not found." });

        return Ok(project);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await projectService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Project not found." });

        return NoContent();
    }
}
