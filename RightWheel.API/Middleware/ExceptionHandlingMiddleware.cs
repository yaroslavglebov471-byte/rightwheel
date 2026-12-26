using RightWheel.Application.Сommon.Exceptions;

namespace RightWheel.API;

public class ExceptionHandlingMiddleware
{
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
        catch (OperationCanceledException ex) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation("Запрос отменён клиентом. TraceId: {TraceId}", context.TraceIdentifier);
        }
        catch (Exception ex)
        {
            var (statusCode, code, publicMessage) = ex switch
            {
                NotFoundException e => (404, e.ErrorCode, e.Message),
                ConflictException e => (409, e.ErrorCode, e.Message),
                ValidationException e => (400, e.ErrorCode, e.Message),
                _ => (500, "INTERNAL_ERROR", "Внутренняя ошибка сервера")
            };

            if (statusCode == 500)
            {
                _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", context.TraceIdentifier);
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var body = new
            {
                error = publicMessage,
                code = code,
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsJsonAsync(body);
        }
    }
}
