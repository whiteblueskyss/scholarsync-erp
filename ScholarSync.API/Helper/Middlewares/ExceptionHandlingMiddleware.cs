using System.Net;
using System.Text.Json;
using ScholarSync.API.Common;

namespace ScholarSync.API.Helper.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for request {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await WriteErrorResponseAsync(context, ex);
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, details) = ex switch
        {
            ArgumentNullException ane  => (HttpStatusCode.BadRequest,            "A required value was missing.",                              ane.ParamName),
            ArgumentException ae       => (HttpStatusCode.BadRequest,            ae.Message,                                                   (string?)null),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized,         "You are not authorized to perform this action.",             (string?)null),
            KeyNotFoundException kne   => (HttpStatusCode.NotFound,              "The requested resource was not found.",                      kne.Message),
            InvalidOperationException ioe => (HttpStatusCode.BadRequest,         ioe.Message,                                                  (string?)null),
            OperationCanceledException => (HttpStatusCode.RequestTimeout,        "The request was cancelled.",                                 (string?)null),
            NotImplementedException    => (HttpStatusCode.NotImplemented,        "This feature is not yet implemented.",                       (string?)null),
            TimeoutException           => (HttpStatusCode.GatewayTimeout,        "The operation timed out. Please try again.",                 (string?)null),
            _                          => (HttpStatusCode.InternalServerError,   "An unexpected error occurred. Please try again later.",      (string?)null)
        };

        context.Response.StatusCode = (int)statusCode;

        var response = ResponseModel.Fail((int)statusCode, message, details);

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });

        await context.Response.WriteAsync(json);
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();
}
