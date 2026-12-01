using Microsoft.AspNetCore.Diagnostics;

namespace Identity.API.Exceptions;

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
            DuplicateEmailException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        httpContext.Response.StatusCode = statusCode;

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "An unexpected error occurred while processing the request.");
        }

        var message = exception switch
        {
            DuplicateEmailException => exception.Message,
            _ => "An unexpected error occurred."
        };

        await httpContext.Response.WriteAsJsonAsync(
            new
            {
                message = message
            },
            cancellationToken
        );

        return true;
    }
}