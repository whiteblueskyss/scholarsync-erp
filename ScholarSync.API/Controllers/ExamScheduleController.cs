using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.ExamSchedules;

namespace ScholarSync.API.Controllers;

public class ExamScheduleController : BaseApiController
{
    private readonly IExamScheduleService _scheduleService;

    public ExamScheduleController(IExamScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    /// <summary>Returns all exam schedules for a given exam.</summary>
    [Authorize]
    [HttpGet("by-exam/{examId:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByExam(long examId, CancellationToken ct)
    {
        var result = await _scheduleService.GetByExamAsync(examId, ct);
        return FromResult(result);
    }

    /// <summary>Returns exam schedules filtered by section and exam.</summary>
    [Authorize]
    [HttpGet("by-section")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetBySection([FromQuery] long sectionId, [FromQuery] long examId, CancellationToken ct)
    {
        var result = await _scheduleService.GetBySectionAsync(sectionId, examId, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single exam schedule by ID.</summary>
    [Authorize]
    [HttpGet("{id:long}", Name = "GetExamScheduleById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _scheduleService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Creates a new exam schedule.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateExamScheduleDto dto, CancellationToken ct)
    {
        var result = await _scheduleService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(result.Data, "GetExamScheduleById", new { id = result.Data!.Id }, "Exam schedule created successfully.");
    }

    /// <summary>Updates an existing exam schedule.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateExamScheduleDto dto, CancellationToken ct)
    {
        var result = await _scheduleService.UpdateAsync(id, dto, ct);
        return FromResult(result);
    }

    /// <summary>Soft-deletes an exam schedule.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _scheduleService.DeleteAsync(id, ct);
        return FromResult(result);
    }
}
