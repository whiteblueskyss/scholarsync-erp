using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.Exams;

namespace ScholarSync.API.Controllers;

public class ExamController : BaseApiController
{
    private readonly IExamService _examService;

    public ExamController(IExamService examService)
    {
        _examService = examService;
    }

    /// <summary>Returns all exams.</summary>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _examService.GetAllAsync(ct);
        return FromResult(result);
    }

    /// <summary>Returns a single exam by ID.</summary>
    [Authorize]
    [HttpGet("{id:long}", Name = "GetExamById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _examService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Returns all exams for a given academic year.</summary>
    [Authorize]
    [HttpGet("by-year/{yearId:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByYear(long yearId, CancellationToken ct)
    {
        var result = await _examService.GetByAcademicYearAsync(yearId, ct);
        return FromResult(result);
    }

    /// <summary>Creates a new exam.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateExamDto dto, CancellationToken ct)
    {
        var result = await _examService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(result.Data, "GetExamById", new { id = result.Data!.Id }, "Exam created successfully.");
    }

    /// <summary>Updates an existing exam's name and dates.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateExamDto dto, CancellationToken ct)
    {
        var result = await _examService.UpdateAsync(id, dto, ct);
        return FromResult(result);
    }

    /// <summary>Updates the status of an exam.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:long}/status")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateExamStatusDto dto, CancellationToken ct)
    {
        var result = await _examService.UpdateStatusAsync(id, dto.Status, ct);
        return FromResult(result);
    }

    /// <summary>Publishes results for a completed exam.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:long}/publish-results")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> PublishResults(long id, CancellationToken ct)
    {
        var result = await _examService.PublishResultsAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Soft-deletes an exam.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _examService.DeleteAsync(id, ct);
        return FromResult(result);
    }
}
