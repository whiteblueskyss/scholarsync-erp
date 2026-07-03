using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.Admissions;

namespace ScholarSync.API.Controllers;

[Route("api/admissions")]
public class AdmissionApplicationController : BaseApiController
{
    private readonly IAdmissionApplicationService _service;

    public AdmissionApplicationController(IAdmissionApplicationService service)
    {
        _service = service;
    }

    /// <summary>Returns a paginated, filtered list of all admission applications.</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll([FromQuery] AdmissionApplicationFilterDto filter, CancellationToken ct)
    {
        var result = await _service.GetAllAsync(filter, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single admission application by ID.</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("{id:long}", Name = "GetAdmissionApplicationById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single admission application by its application number.</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("by-number/{applicationNumber}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetByNumber(string applicationNumber, CancellationToken ct)
    {
        var result = await _service.GetByApplicationNumberAsync(applicationNumber, ct);
        return FromResult(result);
    }

    /// <summary>Submits a new admission application. Open to anonymous users.</summary>
    [AllowAnonymous]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateAdmissionApplicationDto dto, CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(
            result.Data,
            "GetAdmissionApplicationById",
            new { id = result.Data!.Id },
            "Admission application submitted successfully.");
    }

    /// <summary>Updates the status of an admission application (Admin only).</summary>
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:long}/status")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateAdmissionStatusDto dto, CancellationToken ct)
    {
        var result = await _service.UpdateStatusAsync(id, dto, ct);
        return FromResult(result);
    }

    /// <summary>Soft-deletes an admission application (Admin only).</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return FromResult(result);
    }
}
