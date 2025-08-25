using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using TS.Result;

namespace NTierArchitecture.WebApi.Middleware;

public class ExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        Result<string> errorResult;

        httpContext.Response.ContentType = "application/json";
        httpContext.Response.StatusCode = 500;

        if (exception.GetType() == typeof(ValidationException))
        {
            httpContext.Response.StatusCode = 403;

            errorResult = Result<string>.Failure(403, ((ValidationException)exception).Errors.Select(s => s.PropertyName).ToList());
            await httpContext.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(errorResult), cancellationToken);

            return true;
        }

        errorResult = Result<string>.Failure(exception.Message);
        await httpContext.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(errorResult), cancellationToken);
        return true;
    }
}
