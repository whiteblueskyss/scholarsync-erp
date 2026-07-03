using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.StudentResults;

namespace ScholarSync.API.Controllers;

public class StudentResultController : BaseApiController
{
    private readonly IStudentResultService _resultService;

    public StudentResultController(IStudentResultService resultService)
    {
        _resultService = resultService;
    }

    /// <summary>Returns all results for a given student enrollment.</summary>
    [Authorize]
    [HttpGet("by-enrollment/{enrollmentId:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByEnrollment(long enrollmentId, CancellationToken ct)
    {
        var result = await _resultService.GetByEnrollmentAsync(enrollmentId, ct);
        return FromResult(result);
    }

    /// <summary>Returns all results for a given exam schedule.</summary>
    [Authorize]
    [HttpGet("by-schedule/{scheduleId:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetBySchedule(long scheduleId, CancellationToken ct)
    {
        var result = await _resultService.GetByScheduleAsync(scheduleId, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single student result by ID.</summary>
    [Authorize]
    [HttpGet("{id:long}", Name = "GetStudentResultById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _resultService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Creates a new student result entry.</summary>
    [Authorize(Roles = "Admin,Teacher")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateStudentResultDto dto, CancellationToken ct)
    {
        var result = await _resultService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(result.Data, "GetStudentResultById", new { id = result.Data!.Id }, "Student result created successfully.");
    }

    /// <summary>Updates an existing student result.</summary>
    [Authorize(Roles = "Admin,Teacher")]
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateStudentResultDto dto, CancellationToken ct)
    {
        var result = await _resultService.UpdateAsync(id, dto, ct);
        return FromResult(result);
    }

    /// <summary>Soft-deletes a student result.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _resultService.DeleteAsync(id, ct);
        return FromResult(result);
    }
}
