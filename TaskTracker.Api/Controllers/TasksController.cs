using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Models;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Controllers;

/// <summary>
/// REST endpoints for managing tasks. The controller only handles HTTP
/// concerns (status codes, binding); the real work lives in
/// <see cref="ITaskService"/>.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>Lists tasks, newest first, with optional filters and paging.</summary>
    /// <param name="status">Optional status filter: Todo, InProgress or Done.</param>
    /// <param name="priority">Optional priority filter: Low, Medium or High.</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Items per page, between 1 and 100.</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TaskResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TaskResponse>>> GetTasks(
        [FromQuery] TaskItemStatus? status,
        [FromQuery] TaskPriority? priority,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _taskService.GetTasksAsync(status, priority, page, pageSize);
        return Ok(result);
    }

    /// <summary>Gets a single task by id.</summary>
    /// <param name="id">The task id.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> GetTask(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>Creates a new task. New tasks always start in the Todo status.</summary>
    /// <param name="request">Title, description, priority and optional due date.</param>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskResponse>> CreateTask([FromBody] CreateTaskRequest request)
    {
        var created = await _taskService.CreateTaskAsync(request);
        return CreatedAtAction(nameof(GetTask), new { id = created.Id }, created);
    }

    /// <summary>Replaces an existing task, including its status.</summary>
    /// <param name="id">The task id.</param>
    /// <param name="request">The new field values.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> UpdateTask(
        int id, [FromBody] UpdateTaskRequest request)
    {
        var updated = await _taskService.UpdateTaskAsync(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Deletes a task.</summary>
    /// <param name="id">The task id.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var deleted = await _taskService.DeleteTaskAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
