
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.API.Models;

public class TaskItem
{
    [Key]
    public int TaskId { get; set; }

    [Required, StringLength(120, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public int StatusId { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public Category? Category { get; set; }

    public TaskStatusValue? Status { get; set; }
}
