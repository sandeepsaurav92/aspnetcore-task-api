using TaskTracker.Api.DTOs;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services;

/// <summary>
/// Business operations for tasks. The controller depends on this interface,
/// not on the concrete class, which keeps the code easy to test and change.
/// </summary>
public interface ITaskService
{
    Task<PagedResult<TaskResponse>> GetTasksAsync(
        TaskItemStatus? status, TaskPriority? priority, int page, int pageSize);

    Task<TaskResponse?> GetTaskByIdAsync(int id);

    Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request);

    /// <returns>The updated task, or null when no task with that id exists.</returns>
    Task<TaskResponse?> UpdateTaskAsync(int id, UpdateTaskRequest request);

    /// <returns>True when a task was deleted, false when the id was not found.</returns>
    Task<bool> DeleteTaskAsync(int id);
}
