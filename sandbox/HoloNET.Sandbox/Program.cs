// The HoloNET sandbox service: what sandbox.holonet.oasisomniverse.one runs on, and what you run yourself to try it locally (see ../README.md).
//
// It never runs code a visitor sends: every operation is fixed here, with limits on names, sizes, counts and request rates (SandboxRules.cs).
// On the live site it runs beside the WEB4 API on the same host, reachable only from there: WEB4 signs the visitor in and passes on who they are
// (SANDBOX_GATEWAY_TOKEN). Run on its own it hands out the sessions itself. The paths are the same either way, so the page is the same too.
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using HoloNETSandbox;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.HttpOverrides;

string Setting(string name, string otherwise = null) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value ? value : otherwise;
string gatewayToken = Setting("SANDBOX_GATEWAY_TOKEN");
string happPath = Setting("HOLONET_HAPP_PATH", Path.Combine(AppContext.BaseDirectory, "oasis.happ"));

string[] origins = Setting("SANDBOX_ORIGINS", "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);   // other sites whose pages may call it

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(k => k.Limits.MaxRequestBodySize = 8 * 1024);
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .SetIsOriginAllowed(origin => origins.Contains(origin) || Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.IsLoopback).AllowAnyHeader().AllowAnyMethod()));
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
var conductor = new SandboxConductor(Setting("HOLONET_ADMIN_URI"), Setting("SANDBOX_STATE_DIR", Path.Combine(Path.GetTempPath(), "holonet-sandbox")),
    int.Parse(Setting("SANDBOX_CONDUCTOR_MEMORY_MB", "2000")));
var apps = new SandboxApps(() => conductor.AdminUri, happPath);
OnDemand power = null;
var sandbox = new SandboxService(apps, () => HostInfo.Read(Setting, conductor.IsOwned), () => power.UseAsync(),
    int.Parse(Setting("SANDBOX_DEMOS_AT_ONCE", SandboxRules.MaxDemosAtOnce.ToString())));
// Its own conductor runs only while someone uses it. With a conductor someone else runs, whoever started this service decides when it stops.
TimeSpan? idle = conductor.IsOwned ? TimeSpan.FromMinutes(double.Parse(Setting("SANDBOX_IDLE_MINUTES", SandboxRules.IdleMinutes.ToString()), CultureInfo.InvariantCulture)) : null;
power = new OnDemand(StartConductorAsync, StopConductorAsync, () => conductor.IsAlive, idle);

async Task StartConductorAsync()
{
    var timer = Stopwatch.StartNew();
    await conductor.StartAsync();
    Console.WriteLine($"Relay and conductor: {timer.ElapsedMilliseconds} ms");
    await apps.StartAsync();
    await sandbox.PingAsync();      // not ready until a real call has gone through the conductor
    Console.WriteLine($"With the hApp installed and a call answered: {timer.ElapsedMilliseconds} ms");
}

async Task StopConductorAsync()
{
    if (conductor.IsOwned) await Demos.TryAsync("disconnect", SandboxApps.DisconnectAsync);     // its own conductor is deleted whole
    else await Demos.TryAsync("remove the sandbox's apps", apps.StopAsync);
    await conductor.StopAsync();
    sandbox.Emptied();
    GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true);      // give the memory back now, not whenever .NET next needs some
}
builder.Services.AddSingleton(sandbox);

var app = builder.Build();
app.UseExceptionHandler(errors => errors.Run(async context =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    context.Response.StatusCode = error is SandboxException known ? known.Status : error is BadHttpRequestException bad ? bad.StatusCode : 502;
    await context.Response.WriteAsJsonAsync(new { isError = true, message = error is SandboxException ? error.Message : "The sandbox could not do that." });
}));
if (Setting("SANDBOX_BEHIND_PROXY") == "true")      // the host's proxy adds the caller's address; without a proxy anyone could make one up
{
    var forwarded = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor, ForwardLimit = 1 };
    forwarded.KnownIPNetworks.Clear();
    forwarded.KnownProxies.Clear();
    app.UseForwardedHeaders(forwarded);
}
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
// Asking never waits for the conductor and does not keep it running. Only ?wake=true starts it, in the background, so the page can show the stages meanwhile.
api.MapGet("/status", async (bool? wake) =>
{
    if (wake == true) power.Wake();
    var (state, message) = power.Status();
    if (state == "ready")
        try { await sandbox.PingAsync().WaitAsync(TimeSpan.FromSeconds(3)); }
        catch (Exception ex) when (ex is SandboxException or TimeoutException && power.State == "running")
        { (state, message) = ("error", ex is SandboxException ? ex.Message : "The conductor did not answer in time."); }
        catch (Exception) { (state, message) = power.Status(); }       // it stopped while we asked
    return Ok(new { ready = state == "ready", state, message, expectedSeconds = power.LastStartSeconds });
});
// A block body: as a single expression this lambda would also fit RequestDelegate, which throws the answer away.
api.MapGet("/data", async (HttpContext c) => { return Ok(await sandbox.ListAsync(Visitor(c))); });
api.MapPut("/data/{key}", async (HttpContext c, string key, SaveRequest body) => Ok(await sandbox.SaveAsync(Visitor(c), key, body?.Value)));
api.MapDelete("/data/{key}", async (HttpContext c, string key) => Ok(await sandbox.DeleteAsync(Visitor(c), key)));
api.MapGet("/board", async (HttpContext c) => { Visitor(c); return Ok(await sandbox.ReadBoardAsync()); });
api.MapPost("/board", async (HttpContext c, BoardPost post) => Ok(await sandbox.PostAsync(Visitor(c), post?.Name, post?.Text)));
api.MapPost("/records", async (HttpContext c, RecordRequest body) => Ok(await sandbox.SaveRecordAsync(Visitor(c), body?.Text, body?.HoldForReader == true))).RequireRateLimiting("demo");
api.MapDelete("/records/hold/{hold}", (HttpContext c, string hold) => Ok(sandbox.EndHold(Visitor(c), hold)));
api.MapPost("/demos/{name}", async (HttpContext c, string name) => Ok(new { demo = name, output = await sandbox.RunDemoAsync(Visitor(c), name) })).RequireRateLimiting("demo");
api.MapPost("/compare", async (HttpContext c, CompareRequest body) => Ok(await sandbox.CompareAsync(Visitor(c), body?.Runs ?? 20))).RequireRateLimiting("demo");
api.MapPost("/hypernet", async (HttpContext c, RunRequest body) => Ok(new { id = (await sandbox.StartRunAsync(Visitor(c), body?.Players ?? 4)).Id })).RequireRateLimiting("demo");
api.MapGet("/hypernet/{id}", (HttpContext c, string id, int after = 0) => Ok(sandbox.FindRun(Visitor(c), id).Snapshot(after)));

try
{
    if (args.Contains("--check") || !conductor.IsOwned) (await power.UseAsync()).Dispose();
    if (args.Contains("--check")) { Console.WriteLine("The sandbox's conductor started and answered."); return; }   // used when building an image
    _ = Task.Run(async () =>
    {
        TimeSpan often = TimeSpan.FromSeconds(Math.Clamp((idle ?? TimeSpan.FromMinutes(1)).TotalSeconds / 4, 1, 15));
        int failures = 0;
        while (true)
        {
            await Task.Delay(often);
            await Demos.TryAsync("stop the conductor", power.SweepAsync);
            if (power.State != "running") { failures = 0; continue; }
            await sandbox.SweepAsync(DateTime.UtcNow);
            try { await sandbox.PingAsync(); failures = 0; }
            catch (Exception ex) when (power.State == "running")
            {
                Console.Error.WriteLine("Sandbox conductor check failed: " + ex.Message);
                // A shared conductor that has stopped takes the sandbox's connections with it, so there is little to wait for.
                if (++failures >= (conductor.IsOwned ? 8 : 2)) { Environment.ExitCode = 1; app.Lifetime.StopApplication(); return; }   // whoever runs this service starts a fresh one
            }
            catch (Exception) { failures = 0; }      // it stopped while we asked
        }
    });
    await app.RunAsync();
}
finally { await power.StopAsync(); }

record SaveRequest(string Value);
record BoardPost(string Name, string Text);
record RunRequest(int? Players);
record CompareRequest(int? Runs);
record RecordRequest(string Text, bool? HoldForReader = null);

public partial class Program { }
