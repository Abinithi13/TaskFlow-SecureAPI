
using System.Data;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.API.Data;
using TaskFlow.API.DTOs;
using TaskFlow.API.Models;

namespace TaskFlow.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tasks")]
[Authorize]
public class TasksController(TaskFlowDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskReadDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] int? statusId,
        [FromQuery] string? sort = "newest")
    {
        var query = db.Tasks.AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.Status)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Title.Contains(search) ||
                (t.Description != null && t.Description.Contains(search)));

        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId);

        if (statusId.HasValue)
            query = query.Where(t => t.StatusId == statusId);

        query = sort?.ToLowerInvariant() switch
        {
            "title" => query.OrderBy(t => t.Title),
            "due" => query.OrderBy(t => t.DueDate),
            "oldest" => query.OrderBy(t => t.CreatedDate),
            _ => query.OrderByDescending(t => t.CreatedDate)
        };

        var result = await query.Select(t => new TaskReadDto(
            t.TaskId, t.Title, t.Description,
            t.CategoryId, t.Category!.CategoryName,
            t.StatusId, t.Status!.StatusName,
            t.DueDate, t.CreatedDate)).ToListAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskReadDto>> GetById(int id)
    {
        var t = await db.Tasks.AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Status)
            .FirstOrDefaultAsync(x => x.TaskId == id);

        if (t is null)
            throw new KeyNotFoundException("Task not found.");

        return Ok(new TaskReadDto(
            t.TaskId, t.Title, t.Description,
            t.CategoryId, t.Category!.CategoryName,
            t.StatusId, t.Status!.StatusName,
            t.DueDate, t.CreatedDate));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Create(TaskWriteDto dto)
    {
        await ValidateReferences(dto.CategoryId, dto.StatusId);

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            CategoryId = dto.CategoryId,
            StatusId = dto.StatusId,
            DueDate = dto.DueDate
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { version = "1.0", id = task.TaskId },
            new { task.TaskId });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, TaskWriteDto dto)
    {
        var task = await db.Tasks.FindAsync(id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        await ValidateReferences(dto.CategoryId, dto.StatusId);

        task.Title = dto.Title.Trim();
        task.Description = dto.Description?.Trim();
        task.CategoryId = dto.CategoryId;
        task.StatusId = dto.StatusId;
        task.DueDate = dto.DueDate;

        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await db.Tasks.FindAsync(id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        db.Tasks.Remove(task);
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var totals = await db.Tasks.AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                Pending = g.Count(t => t.Status!.StatusName == "Pending"),
                InProgress = g.Count(t => t.Status!.StatusName == "In Progress"),
                Completed = g.Count(t => t.Status!.StatusName == "Completed")
            })
            .FirstOrDefaultAsync();

        return Ok(totals ?? new
        {
            Total = 0,
            Pending = 0,
            InProgress = 0,
            Completed = 0
        });
    }

    [HttpGet("by-status/{statusId:int}")]
    public async Task<ActionResult<IEnumerable<TaskReadDto>>> GetTasksByStatus(
        int statusId)
    {
        var results = new List<TaskReadDto>();
        var connection = db.Database.GetDbConnection();

        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "dbo.usp_GetTasksByStatus";
            command.CommandType = CommandType.StoredProcedure;

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@StatusId";
            parameter.Value = statusId;
            command.Parameters.Add(parameter);

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    results.Add(new TaskReadDto(
                        reader.GetInt32(reader.GetOrdinal("TaskId")),
                        reader.GetString(reader.GetOrdinal("Title")),
                        reader.IsDBNull(reader.GetOrdinal("Description"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("Description")),
                        reader.GetInt32(reader.GetOrdinal("CategoryId")),
                        reader.GetString(reader.GetOrdinal("CategoryName")),
                        reader.GetInt32(reader.GetOrdinal("StatusId")),
                        reader.GetString(reader.GetOrdinal("StatusName")),
                        reader.IsDBNull(reader.GetOrdinal("DueDate"))
                            ? null
                            : reader.GetDateTime(reader.GetOrdinal("DueDate")),
                        reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                    ));
                }
            }
        }

        return Ok(results);
    }

    private async Task ValidateReferences(int categoryId, int statusId)
    {
        if (!await db.Categories.AnyAsync(c => c.CategoryId == categoryId))
            throw new ArgumentException("Select a valid category.");

        if (!await db.Statuses.AnyAsync(s => s.StatusId == statusId))
            throw new ArgumentException("Select a valid status.");
    }
}
