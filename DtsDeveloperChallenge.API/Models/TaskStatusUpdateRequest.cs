using System.ComponentModel.DataAnnotations;

namespace DtsDeveloperChallenge.API.Models;

public class TaskStatusUpdateRequest
{
    [Required]
    public string Status { get; set; } = TaskStatusValues.Pending;
}
