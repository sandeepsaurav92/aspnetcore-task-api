using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Data;

/// <summary>
/// EF Core database context. EF Core maps the <see cref="TaskItem"/> class
/// to a "Tasks" table in SQL Server and translates LINQ queries to SQL.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tasks");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Description).HasMaxLength(2000);

            // Small seed set so the API returns something useful on first run.
            // Fixed dates are required for seed data.
            var seedDate = new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
            entity.HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Learn Docker basics",
                    Description = "Understand images, containers and how to run this API with docker compose.",
                    Status = TaskItemStatus.InProgress,
                    Priority = TaskPriority.High,
                    DueDate = seedDate.AddDays(14),
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new TaskItem
                {
                    Id = 2,
                    Title = "Write README for portfolio",
                    Description = "Explain the project, how to run it and the API endpoints.",
                    Status = TaskItemStatus.Todo,
                    Priority = TaskPriority.Medium,
                    DueDate = seedDate.AddDays(7),
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new TaskItem
                {
                    Id = 3,
                    Title = "Set up GitHub profile",
                    Description = "Profile photo, bio and pinned repositories.",
                    Status = TaskItemStatus.Done,
                    Priority = TaskPriority.Low,
                    DueDate = null,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                });
        });
    }
}
