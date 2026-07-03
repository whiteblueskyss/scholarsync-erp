using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.ClassSubjects;

namespace ScholarSync.API.Controllers;

public class ClassSubjectController : BaseApiController
{
    private readonly IClassSubjectService _classSubjectService;

    public ClassSubjectController(IClassSubjectService classSubjectService)
    {
        _classSubjectService = classSubjectService;
    }

    /// <summary>Returns all class-subject assignments.</summary>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _classSubjectService.GetAllAsync(ct);
        return FromResult(result);
    }

    /// <summary>Returns a single class-subject assignment by ID.</summary>
    [Authorize]
    [HttpGet("{id:long}", Name = "GetClassSubjectById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _classSubjectService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Returns all subjects assigned to a specific class.</summary>
    [Authorize]
    [HttpGet("by-class/{classId:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByClassId(long classId, CancellationToken ct)
    {
        var result = await _classSubjectService.GetByClassIdAsync(classId, ct);
        return FromResult(result);
    }

    /// <summary>Assigns a subject to a class with a weekly period count.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateClassSubjectDto dto, CancellationToken ct)
    {
        var result = await _classSubjectService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(result.Data, "GetClassSubjectById", new { id = result.Data!.Id }, "Class subject assignment created successfully.");
    }

    /// <summary>Removes a subject assignment from a class (soft-delete).</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _classSubjectService.DeleteAsync(id, ct);
        return FromResult(result);
    }
}
