namespace ClinicManagement.Api.Exceptions;

// Base class: our business-rule failures carry their own status code.
// The global handler can tell these apart from real bugs (which become 500).
public abstract class AppException : Exception
{
    public int StatusCode { get; }

    protected AppException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}

// 409 — the request clashes with current data (duplicate name, duplicate phone, ...).
public class ConflictException : AppException
{
    public ConflictException(string message) : base(message, StatusCodes.Status409Conflict) { }
}

// 400 — the body is readable but breaks a rule (e.g. clinicId 99 doesn't exist).
public class BadRequestException : AppException
{
    public BadRequestException(string message) : base(message, StatusCodes.Status400BadRequest) { }
}
