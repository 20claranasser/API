using ClinicManagement.Api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace ClinicManagement.Api.Handlers;

// Every unhandled exception ends here and becomes one ProblemDetails response.
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetails,
                                  ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
                                                Exception exception,
                                                CancellationToken cancellationToken)
    {
        int status;
        string detail;

        switch (exception)
        {
            case AppException app:                 // our own rule failures: 400, 409, ...
                status = app.StatusCode;
                detail = app.Message;
                _logger.LogWarning("Rule failed: {Message}", app.Message);
                break;

            case OperationCanceledException:       // the client left — nobody is listening
                status = 499;
                detail = "The request was cancelled.";
                break;

            default:                               // a real bug: log it, hide the details
                status = StatusCodes.Status500InternalServerError;
                detail = "Something went wrong on our side.";
                _logger.LogError(exception, "Unhandled exception");
                break;
        }

        httpContext.Response.StatusCode = status;

        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = ReasonPhrases.GetReasonPhrase(status) is { Length: > 0 } t ? t : "Error",
                Detail = detail,
                Instance = httpContext.Request.Path
            }
        });
    }
}
