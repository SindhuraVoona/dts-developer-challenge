using DtsDeveloperChallenge.API.Models;

namespace DtsDeveloperChallenge.API.Services;

public interface ITaskService
{
    Task<List<TaskItem>> GetAllTasksAsync();
    Task<TaskItem?> GetTaskByIdAsync(Guid id);
    Task<TaskItem> CreateTaskAsync(TaskItem task);
    Task<TaskItem?> UpdateTaskStatusAsync(Guid id, string status);
    Task<bool> DeleteTaskAsync(Guid id);
}
