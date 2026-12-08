using Microsoft.AspNetCore.Diagnostics;

namespace TSP_LAB1.ExceptionHandlers;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // Detalji idu samo u log, nikad klijentu.
        logger.LogError(exception, "Unhandled exception on {Method} {Path}",
            httpContext.Request.Method, httpContext.Request.Path);

        // Greške u samom zahtjevu (npr. neispravan JSON) mapiraju se na njihov 4xx status.
        if (exception is BadHttpRequestException bad)
        {
            return await ProblemResponse.WriteAsync(
                httpContext,
                bad.StatusCode,
                "Bad request",
                "The request could not be processed.",
                "https://www.rfc-editor.org/rfc/rfc9110#section-15.5.1",
                cancellationToken);
        }

        return await ProblemResponse.WriteAsync(
            httpContext,
            StatusCodes.Status500InternalServerError,
            "An unexpected error occurred",
            "An unexpected error occurred while processing the request.",
            "https://www.rfc-editor.org/rfc/rfc9110#section-15.6.1",
            cancellationToken);
    }
}