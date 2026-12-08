using Microsoft.AspNetCore.Diagnostics;
using TSP_LAB1.Exceptions;

namespace TSP_LAB1.ExceptionHandlers;

public sealed class DuplicateCategorySlugExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DuplicateCategorySlugException)
            return false;

        return await ProblemResponse.WriteAsync(
            httpContext,
            StatusCodes.Status409Conflict,
            "Category slug already exists",
            exception.Message,
            "https://www.rfc-editor.org/rfc/rfc9110#section-15.5.10",
            cancellationToken);
    }
}