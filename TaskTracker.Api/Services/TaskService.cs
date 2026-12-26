using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.DTOs;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services;

/// <summary>EF Core implementation of <see cref="ITaskService"/>.</summary>
public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TaskService> _logger;

    public TaskService(AppDbContext db, ILogger<TaskService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<PagedResult<TaskResponse>> GetTasksAsync(
        TaskItemStatus? status, TaskPriority? priority, int page, int pageSize)
    {
        // Guard against nonsense paging values coming from the query string.
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        IQueryable<TaskItem> query = _db.Tasks.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(t => t.Priority == priority.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<TaskResponse>
        {
            Items = items.Select(TaskResponse.FromEntity).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<TaskResponse?> GetTaskByIdAsync(int id)
    {
        var task = await _db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        return task is null ? null : TaskResponse.FromEntity(task);
    }

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request)
    {
        var now = DateTime.UtcNow;
        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            Status = TaskItemStatus.Todo,
            Priority = request.Priority,
            DueDate = request.DueDate,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Created task {TaskId} with title '{Title}'", task.Id, task.Title);
        return TaskResponse.FromEntity(task);
    }

    public async Task<TaskResponse?> UpdateTaskAsync(int id, UpdateTaskRequest request)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return null;
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        _logger.LogInformation("Updated task {TaskId}", task.Id);
        return TaskResponse.FromEntity(task);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return false;
        }

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Deleted task {TaskId}", id);
        return true;
    }
}
