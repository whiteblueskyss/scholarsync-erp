# ScholarSync Backend — Learning Build Plan

Goal: rebuild the .NET backend from scratch, one small commit at a time, to learn the
ASP.NET Core pipeline (DI, middleware, EF Core, auth) in a Clean Architecture layout.

Rule: **one numbered step = one commit.** Don't jump ahead. Run and test after each step.

Layers: `Domain` (entities, enums, no dependencies) → `Application` (DTOs, service
interfaces, validation — depends on Domain) → `Infrastructure` (EF Core, repositories,
external services — depends on Application + Domain) → `API` (controllers, DI wiring,
middleware — depends on all).

---

## Phase 1 — Solution Skeleton

### 1. Create solution and projects
```
dotnet new sln -n ScholarSyncBackend
dotnet new classlib -n ScholarSync.Domain
dotnet new classlib -n ScholarSync.Application
dotnet new classlib -n ScholarSync.Infrastructure
dotnet new webapi -n ScholarSync.API
dotnet sln add **/*.csproj
```
Add project references:
```
dotnet add ScholarSync.Application reference ScholarSync.Domain
dotnet add ScholarSync.Infrastructure reference ScholarSync.Application ScholarSync.Domain
dotnet add ScholarSync.API reference ScholarSync.Application ScholarSync.Infrastructure ScholarSync.Domain
```
**Why:** dependencies point inward — Domain knows nothing about the others. This is
what "Clean Architecture" means in practice.
**Commit:** `chore: solution and project skeleton`

### 2. Clean template cruft
Delete `WeatherForecast.cs`, `WeatherForecastController.cs`, default `Class1.cs` files.
Add a root `.gitignore` (`bin/`, `obj/`, `.vs/`) and `.editorconfig`.
**Commit:** `chore: remove template files, add gitignore/editorconfig`

### 3. First entity
In `ScholarSync.Domain/Entities/BaseEntity.cs`:
```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
```
Then `Student.cs` : `BaseEntity` with `FirstName`, `LastName`, `DateOfBirth`, `Email`.
**Why:** start with one entity, no relations — keep the first DB step simple.
**Commit:** `feat: add BaseEntity and Student entity`

---

## Phase 2 — Database Pipeline

### 4. DbContext
Add packages to Infrastructure:
```
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL   # or SqlServer
```
`ApplicationDbContext : DbContext` with `public DbSet<Student> Students => Set<Student>();`
**Commit:** `feat: add ApplicationDbContext with Student DbSet`

### 5. Wire DbContext into the API
`appsettings.json`:
```json
"ConnectionStrings": { "Default": "Host=localhost;Database=scholarsync;Username=postgres;Password=..." }
```
`Program.cs`:
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
```
**Why:** this is your first look at the DI container — `AddDbContext` registers the
context with a scoped lifetime.
**Commit:** `feat: register DbContext with connection string`

### 6. First migration
```
dotnet ef migrations add InitialCreate -p ScholarSync.Infrastructure -s ScholarSync.API
dotnet ef database update -p ScholarSync.Infrastructure -s ScholarSync.API
```
**Why:** `-p` is where the migration files live, `-s` is the startup project EF uses to
read configuration/DI.
**Commit:** `feat: add initial migration`

---

## Phase 3 — Minimal API Pipeline

### 7. First controller (hardcoded, no DB)
```csharp
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(new[] { "Alice", "Bob" });
}
```
**Why:** learn routing/attribute-based controllers before touching persistence.
**Commit:** `feat: add StudentsController with placeholder endpoint`

### 8. Swagger + pipeline order
```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// ...
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();
```
**Why:** the ordering of `Use*` calls IS the middleware pipeline — each request flows
through them top-to-bottom, response flows back bottom-to-top. Try reordering
`UseRouting`/`MapControllers` and see what breaks.
**Commit:** `feat: add Swagger and inspect middleware pipeline order`

### 9. Connect controller to DbContext (temporary)
Inject `ApplicationDbContext` directly into the controller, replace the hardcoded array
with `await _db.Students.ToListAsync()`.
**Why:** confirm the whole path (DI → DbContext → DB → controller) works before adding
layers on top of it.
**Commit:** `feat: return real Student rows from the database`

---

## Phase 4 — Middleware

### 10. Global exception middleware
`Helper/Middlewares/ExceptionMiddleware.cs`:
```csharp
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    public ExceptionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
    }
}
```
Register early in `Program.cs`: `app.UseMiddleware<ExceptionMiddleware>();` — before
`UseRouting`.
**Why:** custom middleware = a class with `InvokeAsync(HttpContext, RequestDelegate next)`.
Placing it early means it wraps everything after it.
**Commit:** `feat: add global exception-handling middleware`

### 11. Request logging middleware
Add Serilog (`Serilog.AspNetCore`) and `app.UseSerilogRequestLogging();` right after the
exception middleware. Compare log output when you move it before vs. after
`UseRouting`.
**Commit:** `feat: add Serilog request logging middleware`

### 12. Standard API response wrapper
`Common/ApiResponse.cs`:
```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
}
```
Use it in the exception middleware's error output and in one controller action.
**Commit:** `feat: introduce ApiResponse wrapper`

---

## Phase 5 — Clean Layering (repository + service)

### 13. Repository abstraction
`Application/Abstractions/Repositories/IStudentRepository.cs` (GetAllAsync, GetByIdAsync,
AddAsync...). Implement in `Infrastructure/Repositories/StudentRepository.cs` using
`ApplicationDbContext`.
**Commit:** `feat: add IStudentRepository and EF implementation`

### 14. DI registration per layer
`Infrastructure/DependencyInjection.cs`:
```csharp
public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
{
    services.AddDbContext<ApplicationDbContext>(...);
    services.AddScoped<IStudentRepository, StudentRepository>();
    return services;
}
```
Call `builder.Services.AddInfrastructure(builder.Configuration);` from `Program.cs`.
**Why:** keeps `Program.cs` thin; each layer owns its own registrations.
**Commit:** `feat: extract Infrastructure DI registration`

### 15. Application service
`Application/Services/StudentService.cs` using `IStudentRepository`. Controller calls
the service instead of the repository directly.
**Commit:** `feat: add StudentService, controller depends on service not repo`

### 16. DTOs
`StudentDto`, `CreateStudentDto`. Map manually in the service (`new StudentDto { ... }`)
for now. Controller now only ever sees DTOs, never the entity.
**Why:** entities never cross the API boundary — this is what prevents over-posting and
leaking persistence details.
**Commit:** `feat: add DTOs, stop exposing entities from the API`

---

## Phase 6 — Validation & Mapping

### 17. FluentValidation
```
dotnet add ScholarSync.Application package FluentValidation
dotnet add ScholarSync.API package FluentValidation.AspNetCore
```
`CreateStudentDtoValidator : AbstractValidator<CreateStudentDto>`. Register with
`builder.Services.AddValidatorsFromAssemblyContaining<CreateStudentDtoValidator>();`.
**Commit:** `feat: add FluentValidation for CreateStudentDto`

### 18. AutoMapper
```
dotnet add ScholarSync.Application package AutoMapper
```
Add a `MappingProfile : Profile`, register with
`builder.Services.AddAutoMapper(typeof(MappingProfile));`, replace manual mapping in
the service.
**Commit:** `feat: replace manual mapping with AutoMapper`

---

## Phase 7 — Full CRUD + Relationships

### 19. Full CRUD for Student
Add POST/PUT/DELETE through controller → service → repository → DB.
**Commit:** `feat: complete Student CRUD`

### 20. Second entity with a relationship
Add `Guardian` (1 Student → many Guardians). Add EF Fluent API config in
`Configurations/GuardianConfiguration.cs` (`IEntityTypeConfiguration<Guardian>`), apply
via `modelBuilder.ApplyConfigurationsFromAssembly(...)` in `OnModelCreating`. New
migration.
**Commit:** `feat: add Guardian entity with Student relationship`

---

## Phase 8 — Authentication Pipeline

### 21. User/Role entities + migration
Add `User`, `Role` entities (or `Microsoft.AspNetCore.Identity` if you want the built-in
system instead of rolling your own).
**Commit:** `feat: add User/Role entities and migration`

### 22. JWT issuing
```
dotnet add ScholarSync.Infrastructure package Microsoft.AspNetCore.Authentication.JwtBearer
```
`JwtService` generates a token on login; `AuthController` exposes `POST /api/auth/login`.
**Commit:** `feat: add JwtService and login endpoint`

### 23. Authentication middleware
`Program.cs`:
```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt => { /* issuer, audience, signing key */ });
...
app.UseAuthentication();   // must come BEFORE UseAuthorization
app.UseAuthorization();
```
**Why:** authentication (who are you) must run before authorization (are you allowed) —
swap the order and watch requests fail differently.
**Commit:** `feat: wire JWT authentication middleware`

### 24. Role-based authorization
Add `[Authorize(Roles = "Admin")]` on one endpoint; verify with a token that has/doesn't
have the role claim.
**Commit:** `feat: add role-based authorization to one endpoint`

---

## Phase 9 — Cross-Cutting Concerns

### 25. Pagination
`Common/PaginationParams.cs`, `Common/PagedResult<T>.cs`. Apply to `GET /api/students`.
**Commit:** `feat: add pagination to Student list endpoint`

### 26. CurrentUserService
`ICurrentUserService` reading claims via `IHttpContextAccessor`
(`builder.Services.AddHttpContextAccessor();`). Use it to stamp `CreatedBy` on entities.
**Commit:** `feat: add CurrentUserService from JWT claims`

### 27. CORS
```csharp
builder.Services.AddCors(o => o.AddPolicy("Default", p => p.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod()));
...
app.UseCors("Default");   // before UseAuthorization
```
**Commit:** `feat: configure CORS middleware`

### 28. Health checks
```csharp
builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>();
app.MapHealthChecks("/health");
```
**Commit:** `feat: add health check endpoint`

---

## Phase 10 — Optional Depth (once comfortable with the above)

### 29. MediatR (CQRS) for one feature
Convert the Student read/write flow into `Command`/`Query` + `Handler` classes,
dispatched via `IMediator`. Compare against the service-based approach.
**Commit:** `feat: introduce MediatR for Student feature`

### 30. Redis caching
Cache the `GET /api/students` list; invalidate on create/update/delete.
**Commit:** `feat: add Redis caching to Student list endpoint`

### 31. Docker
`Dockerfile` for the API + `docker-compose.yml` (API + Postgres). Verify `docker compose up`
serves the API against a fresh DB.
**Commit:** `chore: dockerize API and database`

---

## Repeating the pattern

Once Phases 5–7 feel natural for `Student`, repeat the same
entity → repository → service → DTO → validator → controller sequence for each new
module (`Teacher`, `SchoolClass`, `Attendance`, ...). Don't reintroduce Phases 1–4 —
those are one-time pipeline setup.
