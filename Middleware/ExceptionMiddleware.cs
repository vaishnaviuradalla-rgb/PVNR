 using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Middleware;
using Microsoft.Data.SqlClient;
using System.Net;
using System.Text.Json;
using static PVNR_VETERINARY.Middleware.CustomExceptions;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var traceId = context.TraceIdentifier;

        // Default values
        HttpStatusCode status;
        string message;
        string details = _env.IsDevelopment() ? ex.Message : null!;


        if (ex is AppException appEx)
        {
            status = (HttpStatusCode)appEx.StatusCode;
            message = appEx.Message;
        }
        else
        {

            //  Handle specific exception types
            switch (ex)
            {
                case ArgumentNullException:
                case ArgumentException:
                    status = HttpStatusCode.BadRequest;
                    message = "Invalid request parameters.";
                    break;

                case UnauthorizedAccessException:
                    status = HttpStatusCode.Unauthorized;
                    message = "Unauthorized access.";
                    break;

                case KeyNotFoundException:
                    status = HttpStatusCode.NotFound;
                    message = "Resource not found.";
                    break;

                case NotImplementedException:
                    status = HttpStatusCode.NotImplemented;
                    message = "Feature not implemented.";
                    break;

                case TimeoutException:
                    status = HttpStatusCode.RequestTimeout;
                    message = "Request timeout.";
                    break;

                case InvalidOperationException:
                    status = HttpStatusCode.Conflict;
                    message = "Invalid operation.";
                    break;

                case FormatException:
                    status = HttpStatusCode.BadRequest;
                    message = "Invalid data format.";
                    break;

                case DivideByZeroException:
                    status = HttpStatusCode.BadRequest;
                    message = "Math error (division by zero).";
                    break;

                case SqlException:
                    status = HttpStatusCode.InternalServerError;
                    message = "Database error occurred.";
                    break;

                case NotFoundException:
                    status = HttpStatusCode.NotFound;
                    message = ex.Message;
                    break;

                case ValidationException:
                    status = HttpStatusCode.BadRequest;
                    message = ex.Message;
                    break;

                case UnauthorizedException:
                    status = HttpStatusCode.BadRequest;
                    message = ex.Message;
                    break;

                case ForbiddenException:
                    status = HttpStatusCode.BadRequest;
                    message = ex.Message;
                    break;

                case ConflictException:
                    status = HttpStatusCode.BadRequest;
                    message = ex.Message;
                    break;

                default:
                    status = HttpStatusCode.InternalServerError;
                    message = "Internal server error.";
                    break;
            }
        }
        // Logging (Structured)
        _logger.LogError(ex,
            "Exception Occurred | TraceId: {TraceId} | Path: {Path} | Method: {Method}",
            traceId,
            context.Request.Path,
            context.Request.Method);

        var response = new ErrorResponse
        {
            StatusCode = (int)status,
            Message = message,
            Details = details, // hide in production
            TraceId = traceId
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));

    }
}