using System.ComponentModel.DataAnnotations;

namespace TaskFlow.API.DTOs;

public class ProjectCreateDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string ProjectName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    [Required]
    [RegularExpression("^(Active|Completed|On Hold)$")]
    public string Status { get; set; } = "Active";
}

public class ProjectUpdateDto : ProjectCreateDto
{
}

public class ProjectReadDto
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
}