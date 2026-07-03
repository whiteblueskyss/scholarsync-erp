using Microsoft.AspNetCore.Mvc;
using ScholarSync.API.Common;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;

namespace ScholarSync.API.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult FromResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(ResponseModel.Ok(result.Data));

        return result.ErrorCode switch
        {
            ErrorCodes.NotFound        => NotFound(ResponseModel.Fail(404, result.ErrorMessage!)),
            ErrorCodes.ValidationFailed => BadRequest(ResponseModel.Fail(400, result.ErrorMessage!)),
            ErrorCodes.Conflict        => Conflict(ResponseModel.Fail(409, result.ErrorMessage!)),
            ErrorCodes.Unauthorized    => Unauthorized(ResponseModel.Fail(401, result.ErrorMessage!)),
            ErrorCodes.Forbidden       => StatusCode(403, ResponseModel.Fail(403, result.ErrorMessage!)),
            ErrorCodes.DatabaseError   => StatusCode(500, ResponseModel.Fail(500, result.ErrorMessage!)),
            _                          => StatusCode(500, ResponseModel.Fail(500, result.ErrorMessage ?? "An unexpected error occurred."))
        };
    }

    protected IActionResult FromResult(Result result)
    {
        if (result.IsSuccess)
            return NoContent();

        return result.ErrorCode switch
        {
            ErrorCodes.NotFound        => NotFound(ResponseModel.Fail(404, result.ErrorMessage!)),
            ErrorCodes.ValidationFailed => BadRequest(ResponseModel.Fail(400, result.ErrorMessage!)),
            ErrorCodes.Conflict        => Conflict(ResponseModel.Fail(409, result.ErrorMessage!)),
            ErrorCodes.Unauthorized    => Unauthorized(ResponseModel.Fail(401, result.ErrorMessage!)),
            ErrorCodes.Forbidden       => StatusCode(403, ResponseModel.Fail(403, result.ErrorMessage!)),
            ErrorCodes.DatabaseError   => StatusCode(500, ResponseModel.Fail(500, result.ErrorMessage!)),
            _                          => StatusCode(500, ResponseModel.Fail(500, result.ErrorMessage ?? "An unexpected error occurred."))
        };
    }

    protected IActionResult CreatedResponse(object? data, string routeName, object? routeValues, string message = "Created successfully")
        => CreatedAtRoute(routeName, routeValues, ResponseModel.Created(data, message));
}
