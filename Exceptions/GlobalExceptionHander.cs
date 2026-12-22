using Microsoft.AspNetCore.Diagnostics;

namespace ClinicManagementSystem.Exceptions;

public class GlobalExceptionHander : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var result = exception is AppException appException ?
                    Results.Problem(statusCode: appException.StatusCode, detail: appException.Message, instance: httpContext.Request.Path)
                    : Results.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "an unexpected error", instance: httpContext.Request.Path);
        await result.ExecuteAsync(httpContext);
        return true;
    }
}
