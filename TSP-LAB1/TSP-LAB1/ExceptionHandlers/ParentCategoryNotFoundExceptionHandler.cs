using Microsoft.AspNetCore.Diagnostics;
using TSP_LAB1.Exceptions;

namespace TSP_LAB1.ExceptionHandlers;

public sealed class ParentCategoryNotFoundExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ParentCategoryNotFoundException)
            return false;

        return await ProblemResponse.WriteAsync(
            httpContext,
            StatusCodes.Status404NotFound,
            "Parent category not found",
            exception.Message,
            "https://www.rfc-editor.org/rfc/rfc9110#section-15.5.5",
            cancellationToken);
    }
}