using Xunit;
using DtsDeveloperChallenge.API.Models;
using DtsDeveloperChallenge.API.Services;
using DtsDeveloperChallenge.API.Repositories;
using DtsDeveloperChallenge.API.Data;
using Microsoft.EntityFrameworkCore;

namespace DtsDeveloperChallenge.Tests;

public class TaskServiceTests
{
    private readonly ITaskRepository _repository;
    private readonly ITaskService _taskService;
    private readonly AppDbContext _db;

    public TaskServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"tasks_{Guid.NewGuid()}")
            .Options;

        _db = new AppDbContext(options);
        _repository = new TaskRepository(_db);
        _taskService = new TaskService(_repository);
    }

    [Fact]
    public async Task CreateTask_ShouldAddTaskToRepository()
    {
        // Arrange
        var task = new TaskItem 
        { 
            Title = "Test Task", 
            Description = "Test Description",
            Status = "Pending",
            DueDate = DateTime.UtcNow.AddDays(5)
        };

        // Act
        var createdTask = await _taskService.CreateTaskAsync(task);

        // Assert
        Assert.NotNull(createdTask);
        Assert.Equal("Test Task", createdTask.Title);
        Assert.Equal("Test Description", createdTask.Description);
        Assert.Equal("Pending", createdTask.Status);
        Assert.NotEqual(Guid.Empty, createdTask.Id);
    }

    [Fact]
    public async Task GetAllTasks_ShouldReturnAllTasksFromRepository()
    {
        // Arrange
        var task1 = new TaskItem { Title = "Task 1", Description = "Desc 1", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(1) };
        var task2 = new TaskItem { Title = "Task 2", Description = "Desc 2", Status = "In Progress", DueDate = DateTime.UtcNow.AddDays(2) };

        await _taskService.CreateTaskAsync(task1);
        await _taskService.CreateTaskAsync(task2);

        // Act
        var tasks = await _taskService.GetAllTasksAsync();

        // Assert
        Assert.NotNull(tasks);
        Assert.Equal(2, tasks.Count);
    }

    [Fact]
    public async Task GetTaskById_ShouldReturnCorrectTaskFromRepository()
    {
        // Arrange
        var task = new TaskItem { Title = "Test Task", Description = "Test", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(3) };
        var createdTask = await _taskService.CreateTaskAsync(task);

        // Act
        var retrievedTask = await _taskService.GetTaskByIdAsync(createdTask.Id);

        // Assert
        Assert.NotNull(retrievedTask);
        Assert.Equal(createdTask.Id, retrievedTask!.Id);
        Assert.Equal("Test Task", retrievedTask!.Title);
    }

    [Fact]
    public async Task UpdateTaskStatus_ShouldOnlyChangeStatusInRepository()
    {
        // Arrange
        var task = new TaskItem { Title = "Task", Description = "Description", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(2) };
        var createdTask = await _taskService.CreateTaskAsync(task);

        // Act
        var result = await _taskService.UpdateTaskStatusAsync(createdTask.Id, "Completed");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Completed", result!.Status);
        Assert.Equal("Task", result!.Title);
        Assert.Equal("Description", result!.Description);
    }

    [Fact]
    public async Task DeleteTask_ShouldRemoveTaskFromRepository()
    {
        // Arrange
        var task = new TaskItem { Title = "To Delete", Description = "Will be deleted", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(1) };
        var createdTask = await _taskService.CreateTaskAsync(task);

        // Act
        var result = await _taskService.DeleteTaskAsync(createdTask.Id);
        var deletedTask = await _taskService.GetTaskByIdAsync(createdTask.Id);

        // Assert
        Assert.True(result);
        Assert.Null(deletedTask);
    }

    [Fact]
    public async Task CreateTask_WithInvalidStatus_ShouldThrowArgumentException()
    {
        // Arrange
        var task = new TaskItem { Title = "Bad Task", Status = "InvalidStatus", DueDate = DateTime.UtcNow.AddDays(1) };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _taskService.CreateTaskAsync(task));
    }

    [Fact]
    public async Task GetTaskById_WithNonExistentId_ShouldReturnNull()
    {
        // Act
        var result = await _taskService.GetTaskByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteTask_WithNonExistentId_ShouldReturnFalse()
    {
        // Act
        var result = await _taskService.DeleteTaskAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task UpdateTaskStatus_WithInvalidStatus_ShouldThrowArgumentException()
    {
        // Arrange
        var task = new TaskItem { Title = "Task", Status = "Pending", DueDate = DateTime.UtcNow.AddDays(1) };
        var createdTask = await _taskService.CreateTaskAsync(task);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _taskService.UpdateTaskStatusAsync(createdTask.Id, "NotAStatus"));
    }
}
