# TaskTracker API

A small task management REST API built with **ASP.NET Core 8**, **Entity Framework Core** and **SQL Server**, containerised with **Docker**.

This is a portfolio / learning project. I built it to practise clean Web API structure — controllers, a service layer, DTOs, validation, global error handling and Docker — in a codebase small enough to explain end to end. It is not a production system.

## Tech stack

| Area | Technology |
|---|---|
| Language / framework | C#, ASP.NET Core 8 Web API |
| Data access | Entity Framework Core 8 (SQL Server provider) |
| Database | Microsoft SQL Server 2022 |
| API documentation | Swagger / OpenAPI (Swashbuckle) |
| Validation | Data annotations on DTOs |
| Logging | Built-in `ILogger` |
| Containers | Docker (multi-stage build) + Docker Compose |

## Architecture

```text
HTTP request
    |
    v
ExceptionHandlingMiddleware   <- catches unhandled errors, returns JSON 500
    |
    v
TasksController               <- HTTP only: routes, status codes, model binding
    |
    v
ITaskService / TaskService    <- business logic, filtering, pagination
    |
    v
AppDbContext (EF Core)        <- LINQ queries translated to SQL
    |
    v
SQL Server  (Tasks table)
```

Design choices worth noting:

- **DTOs in and out** — the database entity (`TaskItem`) is never exposed directly, so the storage shape can change without breaking clients.
- **Interface-based service layer** — the controller depends on `ITaskService`, injected through the built-in DI container (scoped lifetime).
- **Enums as strings in JSON** — clients see `"status": "InProgress"` instead of `1`.
- **Global exception middleware** — one place that logs failures and returns a consistent error body.
- **Pagination with a cap** — `pageSize` is clamped to 1–100 so a client cannot request the whole table at once.

## Project structure

```text
aspnetcore-task-api/
├── Dockerfile                  # Multi-stage build (SDK -> runtime image)
├── docker-compose.yml          # API + SQL Server together
├── TaskTracker.sln
└── TaskTracker.Api/
    ├── Controllers/            # TasksController (REST endpoints)
    ├── DTOs/                   # Create/Update requests, response, PagedResult
    ├── Data/                   # AppDbContext + seed data
    ├── Middleware/             # Global exception handling
    ├── Models/                 # TaskItem entity + status/priority enums
    ├── Services/               # ITaskService + TaskService
    ├── Program.cs              # DI, EF Core, Swagger, middleware pipeline
    └── appsettings.json        # Connection string (local placeholder)
```

## How to run

### Option 1 — Docker (recommended, no local SQL Server needed)

Requires [Docker Desktop](https://www.docker.com/products/docker-desktop/) or Docker Engine with Compose.

```bash
docker compose up --build
```

Then open:

- Swagger UI: <http://localhost:8080/swagger>
- Health check: <http://localhost:8080/health>

The database and tables are created automatically on first start (with three seed tasks). Stop everything with `docker compose down` (add `-v` to also delete the database volume).

> The SQL Server password in `docker-compose.yml` / `appsettings.json` is a local development placeholder. Change it before using this anywhere real, and never commit real secrets.

### Option 2 — Locally with the .NET SDK

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and a SQL Server instance reachable at `localhost,1433` (for example, only the database from Compose: `docker compose up sqlserver`).

```bash
dotnet run --project TaskTracker.Api
```

Then open <http://localhost:5080/swagger>.

## API endpoints

Base URL: `http://localhost:8080` (Docker) or `http://localhost:5080` (local).

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/tasks` | List tasks, newest first. Query: `status`, `priority`, `page`, `pageSize` |
| `GET` | `/api/tasks/{id}` | Get one task |
| `POST` | `/api/tasks` | Create a task (starts as `Todo`) |
| `PUT` | `/api/tasks/{id}` | Replace a task, including status |
| `DELETE` | `/api/tasks/{id}` | Delete a task |
| `GET` | `/health` | Health check |

Example — create a task:

```http
POST /api/tasks
Content-Type: application/json

{
  "title": "Prepare for .NET interview",
  "description": "Revise EF Core, dependency injection and Docker basics.",
  "priority": "High",
  "dueDate": "2027-01-15T00:00:00Z"
}
```

Example — filtered, paged list:

```http
GET /api/tasks?status=Todo&priority=High&page=1&pageSize=10
```

Response shape for the list endpoint:

```json
{
  "items": [ { "id": 1, "title": "Learn Docker basics", "status": "InProgress" } ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 3,
  "totalPages": 1
}
```

Validation errors return `400` with per-field messages; unknown ids return `404`.

## Notes and honest limitations

- The schema is created with EF Core `EnsureCreated()` for convenience. A production app would use EF Core **migrations** so schema changes are versioned.
- There is no authentication yet — adding JWT auth is the natural next step.
- No automated tests yet; the service-layer interface is there partly so unit tests can be added cleanly.

## What I practised building this

- Structuring an ASP.NET Core Web API into controllers, services, DTOs and data layers
- EF Core with SQL Server: DbContext, fluent configuration, seed data, async queries
- Dependency injection lifetimes and programming against interfaces
- Request validation, pagination and filtering in a REST API
- Swagger/OpenAPI documentation generated from XML comments
- Writing a multi-stage Dockerfile and a Compose file that runs the API with its database

## Author

**Sandeep Saurav Kumar** — Senior .NET Developer, Bengaluru, India.
[LinkedIn](https://www.linkedin.com/in/sandeep-saurav-kumar-58a0b13a/) · [GitHub](https://github.com/sandeepsaurav92)
