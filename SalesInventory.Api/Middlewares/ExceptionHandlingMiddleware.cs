using SalesInventory.Api.Common;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private static readonly IReadOnlyList<string> NoErrors = Array.Empty<string>();

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            if (context.Response.HasStarted)
                throw;

            await WriteErrorAsync(context, ex);
        }
    }

    private async Task WriteErrorAsync(HttpContext context, Exception ex)
    {
        var (status, message, errors) = ex switch
        {
            ValidationException v => (StatusCodes.Status400BadRequest, v.Message, v.Errors),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, ex.Message, NoErrors),
            ForbiddenException => (StatusCodes.Status403Forbidden, ex.Message, NoErrors),
            NotFoundException => (StatusCodes.Status404NotFound, ex.Message, NoErrors),
            DuplicateResourceException => (StatusCodes.Status409Conflict, ex.Message, NoErrors),
            BusinessException => (StatusCodes.Status409Conflict, ex.Message, NoErrors),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", NoErrors)
        };

        if (status == StatusCodes.Status500InternalServerError)
            _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                context.Request.Method, context.Request.Path);
        else if (status == StatusCodes.Status409Conflict)
            _logger.LogWarning("Conflict on {Method} {Path}: {Message}",
                context.Request.Method, context.Request.Path, ex.Message);

        context.Response.Clear();
        context.Response.StatusCode = status;

        await context.Response.WriteAsJsonAsync(new ErrorResponse
        {
            Message = message,
            Errors = errors
        });
    }
}