
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.API.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required, StringLength(60, MinimumLength = 2)]
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
