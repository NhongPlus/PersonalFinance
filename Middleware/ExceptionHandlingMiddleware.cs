using Microsoft.AspNetCore.Mvc;

namespace PersonalFinanceAPI.Middleware;

// Middleware bắt mọi exception ném ra từ controller/service và trả về ProblemDetails
// với mã HTTP phù hợp. Nhờ đó service chỉ cần ném exception, không phải biết về HTTP.
//
// Quy ước:
//   UnauthorizedAccessException -> 401
//   InvalidOperationException   -> 400 (lỗi nghiệp vụ, message hiển thị cho client)
//   Exception khác              -> 500 (message ẩn, chi tiết ghi vào log)
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (status, title, detail) = ex switch
        {
            UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized, "Unauthorized", ex.Message),

            InvalidOperationException => (
                StatusCodes.Status400BadRequest, "Bad request", ex.Message),

            _ => (
                StatusCodes.Status500InternalServerError, "Server error", "Đã xảy ra lỗi hệ thống.")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(ex, "Unhandled exception");
        }

        // Nếu response đã bắt đầu gửi thì không thể đổi status code nữa
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.StatusCode = status;

        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail
        });
    }
}
