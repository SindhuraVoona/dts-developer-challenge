using DtsDeveloperChallenge.API.Models;
using DtsDeveloperChallenge.API.Repositories;

namespace DtsDeveloperChallenge.API.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        ValidateStatus(task.Status);
        if (task.Id == Guid.Empty)
            task.Id = Guid.NewGuid();
        return await _repository.AddAsync(task);
    }

    public async Task<TaskItem?> UpdateTaskStatusAsync(Guid id, string status)
    {
        ValidateStatus(status);
        var existingTask = await _repository.GetByIdAsync(id);
        if (existingTask == null)
            return null;

        existingTask.Status = status;
        return await _repository.UpdateAsync(id, existingTask);
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static void ValidateStatus(string? status)
    {
        if (!TaskStatusValues.IsValid(status))
            throw new ArgumentException("Status must be one of: Pending, In Progress, Completed.", nameof(status));
    }
}
