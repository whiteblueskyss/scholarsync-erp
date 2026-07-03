using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.Students;

namespace ScholarSync.API.Controllers;

public class StudentController : BaseApiController
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    /// <summary>Returns a paginated, filterable list of students.</summary>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll([FromQuery] StudentFilterDto filter, CancellationToken ct)
    {
        var result = await _studentService.GetAllAsync(filter, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single student by their internal long ID.</summary>
    [Authorize]
    [HttpGet("{id:long}", Name = "GetStudentById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _studentService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single student by their human-readable student ID (e.g. SS-2024-00001).</summary>
    [Authorize]
    [HttpGet("by-student-id/{studentId}", Name = "GetStudentByStudentId")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByStudentId(string studentId, CancellationToken ct)
    {
        var result = await _studentService.GetByStudentIdAsync(studentId, ct);
        return FromResult(result);
    }

    /// <summary>Creates a new student with their guardian information.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateStudentDto dto, CancellationToken ct)
    {
        var result = await _studentService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(result.Data, "GetStudentById", new { id = result.Data!.Id }, "Student created successfully.");
    }

    /// <summary>Updates an existing student's personal information.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateStudentDto dto, CancellationToken ct)
    {
        var result = await _studentService.UpdateAsync(id, dto, ct);
        return FromResult(result);
    }

    /// <summary>Soft-deletes a student (sets IsDeleted = true, data is retained).</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _studentService.DeleteAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Toggles a student's active/inactive status.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:long}/toggle-status")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ToggleStatus(long id, CancellationToken ct)
    {
        var result = await _studentService.ToggleStatusAsync(id, ct);
        return FromResult(result);
    }
}
