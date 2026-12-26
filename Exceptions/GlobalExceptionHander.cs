using Microsoft.AspNetCore.Diagnostics;
using System.Diagnostics;

namespace ClinicManagementSystem.Exceptions;

public class GlobalExceptionHander(ILogger<GlobalExceptionHander> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // Same id the client receives in ProblemDetails
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        // AppException is an expected result (400, 404, 409), anything else is a real bug
        if (exception is not AppException)
            logger.LogError(exception, "Unhandled exception for {Method} {Path} (traceId {TraceId})",
                httpContext.Request.Method, httpContext.Request.Path, traceId);

        var result = exception is AppException appException ?
                    Results.Problem(statusCode: appException.StatusCode, detail: appException.Message, instance: httpContext.Request.Path)
                    : Results.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "an unexpected error", instance: httpContext.Request.Path);
        await result.ExecuteAsync(httpContext);
        return true;
    }
}
