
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
[Route("api/v{version:apiVersion}/categories")]
[Authorize]
public class CategoriesController(TaskFlowDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Categories.AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .ToListAsync());

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] NameWriteDto dto)
    {
        var name = dto.Name.Trim();

        if (await db.Categories.AnyAsync(c => c.CategoryName == name))
            throw new ArgumentException("That category already exists.");

        var category = new Category { CategoryName = name };

        db.Categories.Add(category);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetAll),
            new { version = "1.0" },
            category);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] NameWriteDto dto)
    {
        var item = await db.Categories.FindAsync(id)
            ?? throw new KeyNotFoundException("Category not found.");

        var name = dto.Name.Trim();

        if (await db.Categories.AnyAsync(c =>
            c.CategoryName == name && c.CategoryId != id))
            throw new ArgumentException("That category already exists.");

        item.CategoryName = name;
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Categories.FindAsync(id)
            ?? throw new KeyNotFoundException("Category not found.");

        if (await db.Tasks.AnyAsync(t => t.CategoryId == id))
            throw new ArgumentException(
                "This category is used by tasks. Reassign those tasks before deleting it.");

        db.Categories.Remove(item);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
