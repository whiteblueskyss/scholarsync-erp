using System.Text.Json.Serialization;

namespace ScholarSync.API.Common;

public class ResponseModel
{
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public object? Data { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Details { get; set; }

    public static ResponseModel Ok(object? data = null, string message = "Success")
        => new() { StatusCode = 200, Message = message, Data = data };

    public static ResponseModel Created(object? data = null, string message = "Created successfully")
        => new() { StatusCode = 201, Message = message, Data = data };

    public static ResponseModel Fail(int statusCode, string message, string? details = null)
        => new() { StatusCode = statusCode, Message = message, Details = details };
}
