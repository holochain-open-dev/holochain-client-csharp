// The HoloNET sandbox service: what sandbox.holonet.oasisomniverse.one runs on, and what you run yourself to try it locally (see ../README.md).
//
// It never runs code a visitor sends: every operation is fixed here, with limits on names, sizes, counts and request rates (SandboxRules.cs).
// On the live site it runs beside the WEB4 API on the same host, reachable only from there: WEB4 signs the visitor in and passes on who they are
// (SANDBOX_GATEWAY_TOKEN). Run on its own it hands out the sessions itself. The paths are the same either way, so the page is the same too.
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using HoloNETSandbox;
using Microsoft.AspNetCore.Diagnostics;
using NextGenSoftware.Holochain.HoloNET.API;

string Setting(string name, string otherwise = null) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value ? value : otherwise;
string gatewayToken = Setting("SANDBOX_GATEWAY_TOKEN");
string happPath = Setting("HOLONET_HAPP_PATH", Path.Combine(AppContext.BaseDirectory, "oasis.happ"));

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(k => k.Limits.MaxRequestBodySize = 8 * 1024);
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .SetIsOriginAllowed(origin => Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.IsLoopback).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddRateLimiter(o =>
{
    o.OnRejected = async (c, token) =>
    {
        c.HttpContext.Response.StatusCode = 429;
        await c.HttpContext.Response.WriteAsJsonAsync(new { isError = true, message = "Too many requests. Wait a minute and try again." }, token);
    };
    // Behind WEB4 every request comes from this host, so WEB4 passes on the visitor's address (only trusted once the token has been checked).
    string Address(HttpContext c) => (gatewayToken != null ? c.Request.Headers["X-Sandbox-Address"].ToString() : c.Connection.RemoteIpAddress?.ToString()) is { Length: > 0 } a ? a : "unknown";
    RateLimitPartition<string> PerMinute(HttpContext c, int limit) => RateLimitPartition.GetFixedWindowLimiter(Address(c), _ => new FixedWindowRateLimiterOptions { PermitLimit = limit, Window = TimeSpan.FromMinutes(1) });
    o.AddPolicy("api", c => PerMinute(c, 240));
    o.AddPolicy("demo", c => PerMinute(c, 6));
});
var conductor = new SandboxConductor();
var sandbox = new SandboxService(() => conductor.AdminUri, happPath);
builder.Services.AddSingleton(sandbox);

var app = builder.Build();
app.UseExceptionHandler(errors => errors.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    context.Response.StatusCode = error is SandboxException known ? known.Status : error is BadHttpRequestException bad ? bad.StatusCode : 502;
    await context.Response.WriteAsJsonAsync(new { isError = true, message = error is SandboxException ? error.Message : "The sandbox could not do that." });
}));
app.UseCors();
if (gatewayToken != null)
    app.Use(async (context, next) =>
    {
        byte[] given = Encoding.UTF8.GetBytes(context.Request.Headers["X-Sandbox-Token"].ToString());
        if (!CryptographicOperations.FixedTimeEquals(given, Encoding.UTF8.GetBytes(gatewayToken))) { context.Response.StatusCode = 404; return; }
        await next();
    });
app.UseRouting();
app.UseRateLimiter();
if (gatewayToken == null) { app.UseDefaultFiles(); app.UseStaticFiles(); }

string Visitor(HttpContext context)
{
    string visitor = gatewayToken != null
        ? context.Request.Headers["X-Sandbox-Visitor"].ToString()
        : context.Request.Headers.Authorization.ToString() is var h && h.StartsWith("Bearer ", StringComparison.Ordinal) ? h[7..] : null;
    if (gatewayToken == null && !sandbox.IsOpen(visitor)) throw new SandboxException(401, "Your sandbox session has ended. Start a new one.");
    sandbox.Open(visitor);
    return visitor;
}
static IResult Ok(object result) => Results.Json(new { isError = false, result });

if (gatewayToken == null)
    app.MapPost("/api/sandbox/session", () =>
    {
        string visitor = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        sandbox.Open(visitor);
        return Ok(new { jwtToken = visitor });
    }).RequireRateLimiting("demo");

var api = app.MapGroup("/api/sandbox/holonet").RequireRateLimiting("api");
api.MapGet("/status", async () =>
{
    string message = null;
    try { await sandbox.PingAsync(); } catch (SandboxException ex) { message = ex.Message; }
    return Ok(new { ready = message == null, state = message == null ? "running" : "failing", message });
});
api.MapGet("/data", async (HttpContext c) => Ok(await sandbox.ListAsync(Visitor(c))));
api.MapPut("/data/{key}", async (HttpContext c, string key, SaveRequest body) => Ok(await sandbox.SaveAsync(Visitor(c), key, body?.Value)));
api.MapDelete("/data/{key}", async (HttpContext c, string key) => Ok(await sandbox.DeleteAsync(Visitor(c), key)));
api.MapGet("/board", async (HttpContext c) => { Visitor(c); return Ok(await sandbox.ReadBoardAsync()); });
api.MapPost("/board", async (HttpContext c, BoardPost post) => Ok(await sandbox.PostAsync(Visitor(c), post?.Name, post?.Text)));
api.MapPost("/demos/{name}", async (HttpContext c, string name) => Ok(new { demo = name, output = await sandbox.RunDemoAsync(Visitor(c), name) })).RequireRateLimiting("demo");
api.MapPost("/hypernet", (HttpContext c, RunRequest body) => Ok(new { id = sandbox.StartRun(Visitor(c), body?.Players ?? 4).Id })).RequireRateLimiting("demo");
api.MapGet("/hypernet/{id}", (HttpContext c, string id, int after = 0) => Ok(sandbox.FindRun(Visitor(c), id).Snapshot(after)));

await conductor.StartAsync(Setting("HOLONET_ADMIN_URI"), Setting("SANDBOX_STATE_DIR", Path.Combine(Path.GetTempPath(), "holonet-sandbox")));
try
{
    HoloNETAPI.UseConductor(conductor.AdminUri, logToConsole: false);
    if (conductor.IsOwned) await sandbox.PingAsync();      // not ready until a real call has gone through the conductor
    if (args.Contains("--check")) { Console.WriteLine("The sandbox's conductor started and answered."); return; }   // used when building an image
    _ = Task.Run(async () =>
    {
        int failures = 0;
        while (true)
        {
            await Task.Delay(TimeSpan.FromMinutes(1));
            await sandbox.SweepAsync(DateTime.UtcNow);
            if (!conductor.IsOwned) continue;
            try { await sandbox.PingAsync(); failures = 0; }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Sandbox conductor check failed: " + ex.Message);
                if (++failures >= 3) { Environment.ExitCode = 1; app.Lifetime.StopApplication(); return; }   // whoever runs this service starts a fresh one
            }
        }
    });
    await app.RunAsync();
}
finally { await conductor.StopAsync(); }

record SaveRequest(string Value);
record BoardPost(string Name, string Text);
record RunRequest(int? Players);

public partial class Program { }
