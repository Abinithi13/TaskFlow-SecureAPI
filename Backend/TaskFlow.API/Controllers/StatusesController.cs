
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
[Route("api/v{version:apiVersion}/statuses")]
[Authorize]
public class StatusesController(TaskFlowDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Statuses.AsNoTracking()
            .OrderBy(s => s.StatusId)
            .ToListAsync());

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] NameWriteDto dto)
    {
        var name = dto.Name.Trim();

        if (await db.Statuses.AnyAsync(s => s.StatusName == name))
            throw new ArgumentException("That status already exists.");

        var status = new TaskStatusValue { StatusName = name };

        db.Statuses.Add(status);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetAll),
            new { version = "1.0" },
            status);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] NameWriteDto dto)
    {
        var item = await db.Statuses.FindAsync(id)
            ?? throw new KeyNotFoundException("Status not found.");

        var name = dto.Name.Trim();

        if (await db.Statuses.AnyAsync(s =>
            s.StatusName == name && s.StatusId != id))
            throw new ArgumentException("That status already exists.");

        item.StatusName = name;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Statuses.FindAsync(id)
            ?? throw new KeyNotFoundException("Status not found.");

        if (await db.Tasks.AnyAsync(t => t.StatusId == id))
            throw new ArgumentException(
                "This status is used by tasks. Reassign those tasks before deleting it.");

        db.Statuses.Remove(item);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
