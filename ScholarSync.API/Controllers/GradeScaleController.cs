using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.GradeScales;

namespace ScholarSync.API.Controllers;

public class GradeScaleController : BaseApiController
{
    private readonly IGradeScaleService _gradeScaleService;

    public GradeScaleController(IGradeScaleService gradeScaleService)
    {
        _gradeScaleService = gradeScaleService;
    }

    /// <summary>Returns all grade scales, optionally filtered by academic year.</summary>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll([FromQuery] long? yearId, CancellationToken ct)
    {
        var result = await _gradeScaleService.GetAllAsync(yearId, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single grade scale by ID.</summary>
    [Authorize]
    [HttpGet("{id:long}", Name = "GetGradeScaleById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _gradeScaleService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Creates a new grade scale.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateGradeScaleDto dto, CancellationToken ct)
    {
        var result = await _gradeScaleService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(result.Data, "GetGradeScaleById", new { id = result.Data!.Id }, "Grade scale created successfully.");
    }

    /// <summary>Updates an existing grade scale.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateGradeScaleDto dto, CancellationToken ct)
    {
        var result = await _gradeScaleService.UpdateAsync(id, dto, ct);
        return FromResult(result);
    }

    /// <summary>Soft-deletes a grade scale.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _gradeScaleService.DeleteAsync(id, ct);
        return FromResult(result);
    }
}
