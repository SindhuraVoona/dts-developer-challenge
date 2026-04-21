using DtsDeveloperChallenge.API.Models;
using DtsDeveloperChallenge.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace DtsDeveloperChallenge.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TaskItem>>> GetAllTasks()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItem>> GetTask(Guid id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItem>> CreateTask([FromBody] TaskCreateRequest request)
    {
        if (!TaskStatusValues.IsValid(request.Status))
            return BadRequest(new { error = "Status must be one of: Pending, In Progress, Completed." });

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Status = request.Status,
            DueDate = request.DueDate
        };

        try
        {
            var createdTask = await _taskService.CreateTaskAsync(task);
            return CreatedAtAction(nameof(GetTask), new { id = createdTask.Id }, createdTask);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<TaskItem>> UpdateTaskStatus(Guid id, [FromBody] TaskStatusUpdateRequest request)
    {
        if (!TaskStatusValues.IsValid(request.Status))
            return BadRequest(new { error = "Status must be one of: Pending, In Progress, Completed." });

        try
        {
            var updatedTask = await _taskService.UpdateTaskStatusAsync(id, request.Status);
            if (updatedTask == null)
                return NotFound();
            return Ok(updatedTask);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var success = await _taskService.DeleteTaskAsync(id);
        if (!success)
            return NotFound();
        return NoContent();
    }
}
