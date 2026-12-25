using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace Franchises.Api;

public class ExceptionHandler(ILogger<ExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var status = exception is BadHttpRequestException bad ? bad.StatusCode : 500;
        if (status == 500) logger.LogError(exception, "Unhandled exception");
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = status == 500 ? "An unexpected error occurred." : "Invalid request."
        }, options: null, contentType: "application/problem+json", cancellationToken: ct);
        return true;
    }
}
