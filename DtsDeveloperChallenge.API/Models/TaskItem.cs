using System.ComponentModel.DataAnnotations;

namespace DtsDeveloperChallenge.API.Models;

public class TaskItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public string Status { get; set; } = TaskStatusValues.Pending;

    [Required]
    public DateTime DueDate { get; set; }
}
