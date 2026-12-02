using Microsoft.AspNetCore.Diagnostics;

namespace Event.API.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        httpContext.Response.StatusCode = statusCode;

        var message = statusCode == StatusCodes.Status400BadRequest
            ? exception.Message
            : "An unexpected error occurred.";

        await httpContext.Response.WriteAsJsonAsync(
            new { Message = message },
            cancellationToken
        );

        return true;
    }
}