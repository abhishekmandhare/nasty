using Nasty.Server.Auth;
using Nasty.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient(nameof(PiholeClient), c => c.Timeout = TimeSpan.FromSeconds(15));
// Singletons: PiholeClient caches its session id so we don't exhaust Pi-hole's session slots.
builder.Services.AddSingleton<PiholeClient>();
builder.Services.AddSingleton<TrueNasClient>();

var app = builder.Build();

app.UseMiddleware<ApiKeyMiddleware>();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();
app.Run();

// Exposed for WebApplicationFactory in tests.
public partial class Program;
