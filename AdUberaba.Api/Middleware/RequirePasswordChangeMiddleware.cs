using System.Security.Claims;
using AdUberaba.Api.Models;
using System.Text.Json;

namespace AdUberaba.Api.Middleware;

public sealed class RequirePasswordChangeMiddleware
{
    private readonly RequestDelegate _next;

    public RequirePasswordChangeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requiresPasswordChange = context.User.Identity?.IsAuthenticated == true &&
            bool.TryParse(
                context.User.FindFirstValue("must_change_password"),
                out var mustChangePassword) &&
            mustChangePassword;

        var path = context.Request.Path.Value;
        var allowedWhileChangingPassword =
            (HttpMethods.IsPost(context.Request.Method) &&
             (string.Equals(path, "/api/auth/change-password", StringComparison.OrdinalIgnoreCase) ||
              string.Equals(path, "/api/auth/login", StringComparison.OrdinalIgnoreCase) ||
              string.Equals(path, "/api/auth/first-access", StringComparison.OrdinalIgnoreCase))) ||
            (HttpMethods.IsGet(context.Request.Method) &&
             string.Equals(path, "/api/setup/admin", StringComparison.OrdinalIgnoreCase));

        if (requiresPasswordChange && !allowedWhileChangingPassword)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await JsonSerializer.SerializeAsync(
                context.Response.Body,
                ResponseModel.Warning("Altere sua senha provisória para continuar."),
                new JsonSerializerOptions(JsonSerializerDefaults.Web),
                cancellationToken: context.RequestAborted);
            return;
        }

        await _next(context);
    }
}
