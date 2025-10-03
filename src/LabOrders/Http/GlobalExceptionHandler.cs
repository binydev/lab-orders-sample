using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LabOrders.Domain;

namespace LabOrders.Http;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        var (title, detail, status) = ex switch
        {
            ValidationError ve => ("Validation failed", ve.Message, 400),
            _ => ("Unexpected error", "An unexpected error occurred.", 500)
        };

        http.Response.StatusCode = status;
        await http.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Title = title,
            Detail = detail,
            Status = status
        }, ct);
        return true;
    }
}
