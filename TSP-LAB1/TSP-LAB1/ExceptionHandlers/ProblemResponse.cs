using Microsoft.AspNetCore.Mvc;

namespace TSP_LAB1.ExceptionHandlers;

internal static class ProblemResponse
{
    public static async ValueTask<bool> WriteAsync(
        HttpContext context, int status, string title, string detail, string type, CancellationToken ct)
    {
        context.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = status,
            Detail = detail,
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(
            problem, options: null, contentType: "application/problem+json", cancellationToken: ct);

        return true;
    }
}