using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.TeacherClassSubjects;

namespace ScholarSync.API.Controllers;

[Authorize]
public class TeacherClassSubjectController : BaseApiController
{
    private readonly ITeacherClassSubjectService _tcsService;

    public TeacherClassSubjectController(ITeacherClassSubjectService tcsService)
    {
        _tcsService = tcsService;
    }

    /// <summary>Returns all teacher class subject assignments.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _tcsService.GetAllAsync(ct);
        return FromResult(result);
    }

    /// <summary>Returns a single teacher class subject assignment by its ID.</summary>
    [HttpGet("{id:long}", Name = "GetTeacherClassSubjectById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _tcsService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Returns all subject assignments for a specific teacher.</summary>
    [HttpGet("by-teacher/{teacherId:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByTeacher(long teacherId, CancellationToken ct)
    {
        var result = await _tcsService.GetByTeacherAsync(teacherId, ct);
        return FromResult(result);
    }

    /// <summary>Returns all subject assignments for a specific section and academic year.</summary>
    [HttpGet("by-section")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetBySection([FromQuery] long sectionId, [FromQuery] long yearId, CancellationToken ct)
    {
        var result = await _tcsService.GetBySectionAsync(sectionId, yearId, ct);
        return FromResult(result);
    }

    /// <summary>Assigns a teacher to teach a subject in a class section for an academic year.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateTeacherClassSubjectDto dto, CancellationToken ct)
    {
        var result = await _tcsService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(
            result.Data,
            "GetTeacherClassSubjectById",
            new { id = result.Data!.Id },
            "Teacher class subject assignment created successfully.");
    }

    /// <summary>Soft-deletes a teacher class subject assignment.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _tcsService.DeleteAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Toggles the active/inactive status of a teacher class subject assignment.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:long}/toggle-status")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ToggleStatus(long id, CancellationToken ct)
    {
        var result = await _tcsService.ToggleStatusAsync(id, ct);
        return FromResult(result);
    }
}
