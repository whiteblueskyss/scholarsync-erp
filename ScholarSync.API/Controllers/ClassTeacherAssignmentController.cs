using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.ClassTeacherAssignments;

namespace ScholarSync.API.Controllers;

[Authorize]
public class ClassTeacherAssignmentController : BaseApiController
{
    private readonly IClassTeacherAssignmentService _assignmentService;

    public ClassTeacherAssignmentController(IClassTeacherAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    /// <summary>Returns all class teacher assignments.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _assignmentService.GetAllAsync(ct);
        return FromResult(result);
    }

    /// <summary>Returns a single class teacher assignment by its ID.</summary>
    [HttpGet("{id:long}", Name = "GetClassTeacherAssignmentById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _assignmentService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Returns the class teacher assignment for a specific section and academic year.</summary>
    [HttpGet("by-section")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetBySection([FromQuery] long sectionId, [FromQuery] long yearId, CancellationToken ct)
    {
        var result = await _assignmentService.GetBySectionAsync(sectionId, yearId, ct);
        return FromResult(result);
    }

    /// <summary>Returns all class teacher assignments for a specific teacher.</summary>
    [HttpGet("by-teacher/{teacherId:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByTeacher(long teacherId, CancellationToken ct)
    {
        var result = await _assignmentService.GetByTeacherAsync(teacherId, ct);
        return FromResult(result);
    }

    /// <summary>Assigns a teacher as the class teacher of a section for an academic year.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateClassTeacherAssignmentDto dto, CancellationToken ct)
    {
        var result = await _assignmentService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(
            result.Data,
            "GetClassTeacherAssignmentById",
            new { id = result.Data!.Id },
            "Class teacher assignment created successfully.");
    }

    /// <summary>Soft-deletes a class teacher assignment.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _assignmentService.DeleteAsync(id, ct);
        return FromResult(result);
    }
}
