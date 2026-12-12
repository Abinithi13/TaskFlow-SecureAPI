
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.API.Models;

public class TaskStatusValue
{
    [Key]
    public int StatusId { get; set; }

    [Required, StringLength(40, MinimumLength = 2)]
    public string StatusName { get; set; } = string.Empty;

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
