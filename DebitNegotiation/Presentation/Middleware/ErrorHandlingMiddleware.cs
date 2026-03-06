using System.Net;
using System.Text.Json;
using DebitNegotiation.Presentation.Responses;
using DebitNegotiation.Common.Exceptions;

namespace DebitNegotiation.Presentation.Middleware;

/// <summary>
/// Middleware centralizado para tratamento de exceções
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Uma exceção não tratada ocorreu: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var traceId = context.TraceIdentifier;
        var meta = new ApiMetadata(traceId);

        (ApiErrorResponse errorResponse, HttpStatusCode statusCode) = exception switch
        {
            EntityNotFoundException ex => (
                new ApiErrorResponse(ex.ErrorCode, ex.Message, ex.Details),
                HttpStatusCode.NotFound
            ),
            ValidationException ex => (
                ex.Errors.Any()
                    ? new ApiErrorResponse(ex.ErrorCode, ex.Message, ex.Errors)
                    : new ApiErrorResponse(ex.ErrorCode, ex.Message),
                HttpStatusCode.BadRequest
            ),
            ApiException ex => (
                new ApiErrorResponse(ex.ErrorCode, ex.Message, ex.Details),
                HttpStatusCode.BadRequest
            ),
            _ => (
                new ApiErrorResponse(
                    "INTERNAL_SERVER_ERROR",
                    "Ocorreu um erro interno no servidor",
                    exception.Message),
                HttpStatusCode.InternalServerError
            )
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            data = (object?)null,
            error = errorResponse,
            meta
        };

        return context.Response.WriteAsJsonAsync(response);
    }
}

