
using Microsoft.EntityFrameworkCore;
using TaskFlow.API.Data;
using TaskFlow.API.DTOs;
using TaskFlow.API.Models;

namespace TaskFlow.API.Services;

public class ProjectService(TaskFlowDbContext db)
{
    public async Task<List<ProjectReadDto>> GetAllAsync()
    {
        return await db.Projects
            .Select(p => new ProjectReadDto
            {
                ProjectId = p.ProjectId,
                ProjectName = p.ProjectName,
                Description = p.Description,
                CreatedAt = p.CreatedAt,
                DueDate = p.DueDate,
                Status = p.Status
            })
            .ToListAsync();
    }

    public async Task<ProjectReadDto?> GetByIdAsync(int id)
    {
        var project = await db.Projects.FindAsync(id);

        if (project == null)
            return null;

        return MapToDto(project);
    }

    public async Task<ProjectReadDto> CreateAsync(ProjectCreateDto dto)
    {
        var project = new Project
        {
            ProjectName = dto.ProjectName,
            Description = dto.Description,
            DueDate = dto.DueDate,
            Status = dto.Status
        };

        db.Projects.Add(project);
        await db.SaveChangesAsync();

        return MapToDto(project);
    }

    public async Task<ProjectReadDto?> UpdateAsync(
        int id, ProjectUpdateDto dto)
    {
        var project = await db.Projects.FindAsync(id);

        if (project == null)
            return null;

        project.ProjectName = dto.ProjectName;
        project.Description = dto.Description;
        project.DueDate = dto.DueDate;
        project.Status = dto.Status;

        await db.SaveChangesAsync();

        return MapToDto(project);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await db.Projects.FindAsync(id);

        if (project == null)
            return false;

        db.Projects.Remove(project);
        await db.SaveChangesAsync();

        return true;
    }

    private static ProjectReadDto MapToDto(Project project)
    {
        return new ProjectReadDto
        {
            ProjectId = project.ProjectId,
            ProjectName = project.ProjectName,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            DueDate = project.DueDate,
            Status = project.Status
        };
    }
}
