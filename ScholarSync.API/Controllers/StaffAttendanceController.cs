using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.Attendance;

namespace ScholarSync.API.Controllers;

[Route("api/staffattendances")]
public class StaffAttendanceController : BaseApiController
{
    private readonly IStaffAttendanceService _service;

    public StaffAttendanceController(IStaffAttendanceService service)
    {
        _service = service;
    }

    /// <summary>Returns a filtered, paginated list of staff attendance records.</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll([FromQuery] StaffAttendanceFilterDto filter, CancellationToken ct)
    {
        var result = await _service.GetByFilterAsync(filter, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single staff attendance record by ID.</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("{id:long}", Name = "GetStaffAttendanceById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Records a staff attendance entry.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateStaffAttendanceDto dto, CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(result.Data, "GetStaffAttendanceById", new { id = result.Data!.Id }, "Attendance recorded successfully.");
    }

    /// <summary>Updates an existing staff attendance record's status and remarks.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateStaffAttendanceDto dto, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, dto, ct);
        return FromResult(result);
    }

    /// <summary>Soft-deletes a staff attendance record.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return FromResult(result);
    }
}
