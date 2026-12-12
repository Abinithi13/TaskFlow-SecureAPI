using System.ComponentModel.DataAnnotations;

namespace TaskFlow.API.DTOs;

public record TaskReadDto(
    int TaskId, string Title, string? Description, int CategoryId,
    string CategoryName, int StatusId, string StatusName,
    DateTime? DueDate, DateTime CreatedDate);

public class TaskWriteDto
{
    [Required, StringLength(120, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int StatusId { get; set; }

    public DateTime? DueDate { get; set; }
}

public class NameWriteDto
{
    [Required, StringLength(60, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}
