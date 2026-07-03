using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.API.Controllers.Base;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.DTOs.Gallery;

namespace ScholarSync.API.Controllers;

[Route("api/gallery-images")]
public class GalleryImageController : BaseApiController
{
    private readonly IGalleryImageService _imageService;

    public GalleryImageController(IGalleryImageService imageService)
    {
        _imageService = imageService;
    }

    /// <summary>Returns all images for a category. Admins see all; others see published only.</summary>
    [Authorize]
    [HttpGet("by-category/{categoryId:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByCategory(long categoryId, CancellationToken ct)
    {
        var isAdmin = User.IsInRole("Admin");
        var result = await _imageService.GetByCategoryAsync(categoryId, publishedOnly: !isAdmin, ct);
        return FromResult(result);
    }

    /// <summary>Returns a single gallery image by ID.</summary>
    [Authorize]
    [HttpGet("{id:long}", Name = "GetGalleryImageById")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _imageService.GetByIdAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Adds a new image to a gallery category.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateGalleryImageDto dto, CancellationToken ct)
    {
        var result = await _imageService.CreateAsync(dto, ct);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedResponse(result.Data, "GetGalleryImageById", new { id = result.Data!.Id }, "Gallery image added successfully.");
    }

    /// <summary>Updates an existing gallery image.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateGalleryImageDto dto, CancellationToken ct)
    {
        var result = await _imageService.UpdateAsync(id, dto, ct);
        return FromResult(result);
    }

    /// <summary>Soft-deletes a gallery image.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _imageService.DeleteAsync(id, ct);
        return FromResult(result);
    }

    /// <summary>Toggles the published status of a gallery image.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:long}/toggle-publish")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TogglePublish(long id, CancellationToken ct)
    {
        var result = await _imageService.TogglePublishAsync(id, ct);
        return FromResult(result);
    }
}
