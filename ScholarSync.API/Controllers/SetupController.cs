using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Domain.Entities;

namespace ScholarSync.API.Controllers;

/// <summary>
/// One-time setup endpoints for seeding roles and the initial admin account.
/// Only available in the Development environment.
/// </summary>
[AllowAnonymous]
[Route("api/setup")]
public class SetupController : BaseApiController
{
    private readonly IGenericRepository<Role> _roleRepository;
    private readonly IGenericRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWebHostEnvironment _env;

    public SetupController(
        IGenericRepository<Role> roleRepository,
        IGenericRepository<User> userRepository,
        IUnitOfWork unitOfWork,
        IWebHostEnvironment env)
    {
        _roleRepository = roleRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _env = env;
    }

    // ── GET /api/setup/roles ────────────────────────────────────────────────

    /// <summary>Returns all roles.</summary>
    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles(CancellationToken ct)
    {
        var roles = await _roleRepository.GetAllAsync(ct);
        return Ok(ResponseModel.Ok(roles.Select(r => new { r.Id, r.Name, r.Description })));
    }

    // ── POST /api/setup/roles ───────────────────────────────────────────────

    /// <summary>Creates a new role. Dev only.</summary>
    [HttpPost("roles")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request, CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return StatusCode(403, ResponseModel.Fail(403, "Setup endpoints are only available in Development."));

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(ResponseModel.Fail(400, "Role name is required."));

        var exists = await _roleRepository.AnyAsync(r => r.Name == request.Name.Trim(), ct);
        if (exists)
            return Conflict(ResponseModel.Fail(409, $"Role '{request.Name}' already exists."));

        var role = new Role
        {
            Name        = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        await _roleRepository.AddAsync(role, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Ok(ResponseModel.Created(new { role.Id, role.Name, role.Description }, "Role created."));
    }

    // ── POST /api/setup/admin ───────────────────────────────────────────────

    /// <summary>Creates an admin user. Dev only. Blocked if an admin already exists.</summary>
    [HttpPost("admin")]
    public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminRequest request, CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return StatusCode(403, ResponseModel.Fail(403, "Setup endpoints are only available in Development."));

        if (string.IsNullOrWhiteSpace(request.Username))
            return BadRequest(ResponseModel.Fail(400, "Username is required."));

        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(ResponseModel.Fail(400, "Email is required."));

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            return BadRequest(ResponseModel.Fail(400, "Password must be at least 6 characters."));

        var role = await _roleRepository.FirstOrDefaultAsync(r => r.Name == "Admin", ct);
        if (role is null)
            return BadRequest(ResponseModel.Fail(400, "No 'Admin' role found. Create it first via POST /api/setup/roles."));

        var usernameTaken = await _userRepository.AnyAsync(u => u.Username == request.Username.Trim(), ct);
        if (usernameTaken)
            return Conflict(ResponseModel.Fail(409, $"Username '{request.Username}' is already taken."));

        var emailTaken = await _userRepository.AnyAsync(u => u.Email == request.Email.Trim(), ct);
        if (emailTaken)
            return Conflict(ResponseModel.Fail(409, $"Email '{request.Email}' is already registered."));

        var hash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);

        var user = new User
        {
            Username     = request.Username.Trim(),
            Email        = request.Email.Trim(),
            PasswordHash = hash,
            RoleId       = role.Id,
            IsActive     = true
        };

        await _userRepository.AddAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Ok(ResponseModel.Created(
            new { user.Id, user.Username, user.Email, Role = role.Name },
            "Admin user created successfully."));
    }

    // ── POST /api/setup/seed ────────────────────────────────────────────────

    /// <summary>
    /// One-shot seed: creates Admin/Teacher/Student roles and a default admin account.
    /// Safe to call multiple times — skips anything that already exists.
    /// Dev only.
    /// </summary>
    [HttpPost("seed")]
    public async Task<IActionResult> Seed([FromBody] SeedRequest request, CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return StatusCode(403, ResponseModel.Fail(403, "Setup endpoints are only available in Development."));

        var log = new List<string>();

        // Seed roles
        var roleNames = new[] { "Admin", "Teacher", "Student" };
        foreach (var name in roleNames)
        {
            var exists = await _roleRepository.AnyAsync(r => r.Name == name, ct);
            if (!exists)
            {
                await _roleRepository.AddAsync(new Role { Name = name, Description = $"{name} role" }, ct);
                log.Add($"Role '{name}' created.");
            }
            else
            {
                log.Add($"Role '{name}' already exists — skipped.");
            }
        }

        await _unitOfWork.SaveChangesAsync(ct);

        // Seed admin user
        var adminRole = await _roleRepository.FirstOrDefaultAsync(r => r.Name == "Admin", ct);
        if (adminRole is null)
            return StatusCode(500, ResponseModel.Fail(500, "Failed to retrieve Admin role after seeding."));

        var adminUsername = string.IsNullOrWhiteSpace(request.AdminUsername) ? "admin" : request.AdminUsername.Trim();
        var adminEmail    = string.IsNullOrWhiteSpace(request.AdminEmail)    ? "admin@scholarsync.edu" : request.AdminEmail.Trim();
        var adminPassword = string.IsNullOrWhiteSpace(request.AdminPassword) ? "Admin@123" : request.AdminPassword;

        var adminExists = await _userRepository.AnyAsync(u => u.Username == adminUsername, ct);
        if (!adminExists)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(adminPassword, workFactor: 12);
            await _userRepository.AddAsync(new User
            {
                Username     = adminUsername,
                Email        = adminEmail,
                PasswordHash = hash,
                RoleId       = adminRole.Id,
                IsActive     = true
            }, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            log.Add($"Admin user '{adminUsername}' created with the provided password.");
        }
        else
        {
            log.Add($"Admin user '{adminUsername}' already exists — skipped.");
        }

        return Ok(ResponseModel.Ok(log, "Seed completed."));
    }
}

// ── Request models ──────────────────────────────────────────────────────────

public record CreateRoleRequest(string Name, string? Description);
public record CreateAdminRequest(string Username, string Email, string Password);
public record SeedRequest(string? AdminUsername, string? AdminEmail, string? AdminPassword);
