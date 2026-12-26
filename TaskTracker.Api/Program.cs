using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TaskTracker.Api.Data;
using TaskTracker.Api.Middleware;
using TaskTracker.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON options. Enums are sent as readable strings
// ("InProgress") instead of numbers.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// EF Core with SQL Server. The connection string comes from configuration
// (appsettings.json locally, environment variable in Docker).
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Dependency injection: the controller asks for ITaskService and the
// container supplies TaskService. Scoped = one instance per HTTP request.
builder.Services.AddScoped<ITaskService, TaskService>();

// Swagger / OpenAPI documentation, including XML comments from controllers.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TaskTracker API",
        Version = "v1",
        Description = "A small task management REST API built with ASP.NET Core 8 and EF Core."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Make sure the database and tables exist. EnsureCreated is convenient for
// a portfolio/demo project; a production app would use EF Core migrations.
await EnsureDatabaseCreatedAsync(app);

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger UI is enabled in every environment here so the API is easy to
// explore. In production it is usually restricted to Development.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskTracker API v1");
    options.RoutePrefix = "swagger";
});

app.MapControllers();

// Simple health endpoint, handy for Docker and uptime checks.
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
    .WithTags("Health");

app.Run();

// SQL Server in Docker can take a few seconds to accept connections, so
// retry a few times before giving up instead of crashing on first start.
static async Task EnsureDatabaseCreatedAsync(WebApplication app)
{
    const int maxAttempts = 10;

    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.EnsureCreatedAsync();
            app.Logger.LogInformation("Database is ready.");
            return;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            app.Logger.LogWarning(
                "Database not ready yet (attempt {Attempt}/{MaxAttempts}): {Message}",
                attempt, maxAttempts, ex.Message);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}
