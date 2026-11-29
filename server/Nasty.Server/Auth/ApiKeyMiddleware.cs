namespace Nasty.Server.Auth;

using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Guards every /api/* endpoint with a single shared key from NASTY_API_KEY (/health stays open).
/// Accepts "Authorization: Bearer &lt;key&gt;" or "X-Api-Key: &lt;key&gt;".
/// Fails closed: if NASTY_API_KEY is unset, these endpoints return 503 instead of being open.
/// </summary>
public sealed class ApiKeyMiddleware(RequestDelegate next, IConfiguration config)
{
    private static readonly PathString[] Protected = ["/api"];
    private readonly byte[]? _key = string.IsNullOrWhiteSpace(config["NASTY_API_KEY"])
        ? null
        : Encoding.UTF8.GetBytes(config["NASTY_API_KEY"]!);

    public async Task InvokeAsync(HttpContext ctx)
    {
        if (!Protected.Any(p => ctx.Request.Path.StartsWithSegments(p)))
        {
            await next(ctx);
            return;
        }

        if (_key is null)
        {
            ctx.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await ctx.Response.WriteAsJsonAsync(new { error = "NASTY_API_KEY is not configured on the server." });
            return;
        }

        var presented = ExtractKey(ctx.Request);
        if (presented is null || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(presented), _key))
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await ctx.Response.WriteAsJsonAsync(new { error = "Missing or invalid API key." });
            return;
        }

        await next(ctx);
    }

    private static string? ExtractKey(HttpRequest req)
    {
        var auth = req.Headers.Authorization.ToString();
        if (auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return auth["Bearer ".Length..].Trim();
        var header = req.Headers["X-Api-Key"].ToString();
        return string.IsNullOrEmpty(header) ? null : header;
    }
}
