// The whole service over HTTP, against a real Holochain conductor it downloads and starts itself. Nothing is skipped: no conductor, no pass.
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HoloNETSandbox;
using Microsoft.AspNetCore.Mvc.Testing;
using NextGenSoftware.Holochain.HoloNET.Client;
using NextGenSoftware.Holochain.HoloNET.Client.Data.Admin.Requests.Objects;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]     // the HoloNET API is one static client per process

public class SandboxHost : IDisposable
{
    public const string Token = "integration-test-token";
    private readonly WebApplicationFactory<Program> _factory;
    private readonly string _state = Path.Combine(Path.GetTempPath(), "holonet-sandbox-it-" + Guid.NewGuid().ToString("N")[..8]);

    public SandboxHost() : this("10") { }
    protected SandboxHost(string idleMinutes)
    {
        Environment.SetEnvironmentVariable("SANDBOX_IDLE_MINUTES", idleMinutes);
        Environment.SetEnvironmentVariable("SANDBOX_GATEWAY_TOKEN", Token);      // as it runs behind WEB4
        Environment.SetEnvironmentVariable("SANDBOX_STATE_DIR", _state);
        _factory = new WebApplicationFactory<Program>();
    }

    public HttpClient Client(string visitor, string address = null, string token = Token)
    {
        var client = _factory.CreateClient();
        client.Timeout = TimeSpan.FromMinutes(3);
        client.DefaultRequestHeaders.Add("X-Sandbox-Visitor", visitor);
        client.DefaultRequestHeaders.Add("X-Sandbox-Address", address ?? visitor);
        if (token != null) client.DefaultRequestHeaders.Add("X-Sandbox-Token", token);
        return client;
    }

    public void Dispose()
    {
        _factory.Dispose();
        var end = DateTime.UtcNow.AddSeconds(30);       // the service stops its conductor after it has stopped answering, and the next test needs the same static client
        while (OnDemandConductorTests.Running().Length > 0) { if (DateTime.UtcNow > end) throw new TimeoutException("The service left its conductor running."); Thread.Sleep(200); }
    }
}

public class LiveSandboxTests : IClassFixture<SandboxHost>
{
    private const string Base = "/api/sandbox/holonet/";
    private readonly SandboxHost _host;
    private readonly string _a = Guid.NewGuid().ToString("N"), _b = Guid.NewGuid().ToString("N");
    public LiveSandboxTests(SandboxHost host) => _host = host;

    private static async Task<JsonElement> Result(Task<HttpResponseMessage> call)
    {
        using var response = await call;
        string body = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, (int)response.StatusCode + " " + body);
        return JsonDocument.Parse(body).RootElement.GetProperty("result").Clone();
    }

    [Fact]
    public async Task VisitorsKeepTheirOwnDataAndNeverSeeEachOthers()
    {
        using var a = _host.Client(_a); using var b = _host.Client(_b);
        await Result(a.PutAsJsonAsync(Base + "data/greeting", new { value = "Hello, Holochain!" }));
        await Result(b.PutAsJsonAsync(Base + "data/greeting", new { value = "from b" }));
        Assert.Equal("Hello, Holochain!", Assert.Single((await Result(a.GetAsync(Base + "data"))).EnumerateArray()).GetProperty("value").GetString());
        await Result(a.PutAsJsonAsync(Base + "data/greeting", new { value = "changed" }));
        Assert.Equal("changed", Assert.Single((await Result(a.GetAsync(Base + "data"))).EnumerateArray()).GetProperty("value").GetString());
        await Result(a.DeleteAsync(Base + "data/greeting"));
        Assert.Empty((await Result(a.GetAsync(Base + "data"))).EnumerateArray());
        Assert.Equal("from b", Assert.Single((await Result(b.GetAsync(Base + "data"))).EnumerateArray()).GetProperty("value").GetString());
    }

    [Fact]
    public async Task TheBoardIsShared()
    {
        using var a = _host.Client(_a); using var b = _host.Client(_b);
        string text = "hi " + _a[..8];
        await Result(a.PostAsJsonAsync(Base + "board", new { name = "Ann", text }));
        Assert.Contains((await Result(b.GetAsync(Base + "board"))).EnumerateArray(), m => m.GetProperty("text").GetString() == text && m.GetProperty("name").GetString() == "Ann");
    }

    [Fact]
    public async Task ARecordIsSavedForAnotherProgramToRead()
    {
        using var a = _host.Client(_a, "records");
        var saved = await Result(a.PostAsJsonAsync(Base + "records", new { text = "read me" }));
        Assert.True(Guid.TryParse(saved.GetProperty("id").GetString(), out _));
        Assert.Equal("sbx-api", saved.GetProperty("appId").GetString());
        Assert.False(string.IsNullOrEmpty(saved.GetProperty("actionHash").GetString()));
        Assert.Equal(HttpStatusCode.BadRequest, (await a.PostAsJsonAsync(Base + "records", new { text = "" })).StatusCode);
    }

    /// <summary>
    /// While WEB4 reads a record it may write a capability grant to the sandbox agent's chain, so the sandbox writes nothing else to it
    /// until WEB4 ends the hold (run 47919642656 failed with "the source chain head has moved" without this).
    /// </summary>
    [Fact]
    public async Task ARecordHeldForItsReaderKeepsOtherWritesWaitingUntilTheHoldEnds()
    {
        using var a = _host.Client(_a, "records"); using var b = _host.Client(_b);
        await Result(b.PutAsJsonAsync(Base + "data/warm", new { value = "up" }));
        var saved = await Result(a.PostAsJsonAsync(Base + "records", new { text = "held", holdForReader = true }));
        string hold = saved.GetProperty("hold").GetString();
        Assert.False(string.IsNullOrEmpty(hold));

        var waiting = Result(b.PutAsJsonAsync(Base + "data/other", new { value = "waits" }));
        await Task.Delay(1500);
        Assert.False(waiting.IsCompleted, "another visitor's write went ahead during the hold");
        Assert.False((await Result(b.DeleteAsync(Base + "records/hold/" + hold))).GetBoolean(), "only the visitor who saved the record can end its hold");
        Assert.True((await Result(a.DeleteAsync(Base + "records/hold/" + hold))).GetBoolean());
        await waiting.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.False((await Result(a.DeleteAsync(Base + "records/hold/" + hold))).GetBoolean(), "a hold ends once");
    }

    [Fact]
    public async Task AHoldThatIsNeverEndedRunsOut()
    {
        using var a = _host.Client(_a, "records"); using var b = _host.Client(_b);
        await Result(a.PostAsJsonAsync(Base + "records", new { text = "forgotten", holdForReader = true }));
        var timer = System.Diagnostics.Stopwatch.StartNew();
        await Result(b.PutAsJsonAsync(Base + "data/after", new { value = "later" }));
        Assert.InRange(timer.Elapsed, SandboxService.ReaderHold - TimeSpan.FromSeconds(2), SandboxService.ReaderHold + TimeSpan.FromSeconds(20));
    }

    [Theory]
    [InlineData("api", "greeting = Hello, Holochain!")]
    [InlineData("client", "Created an avatar, ActionHash ")]
    [InlineData("orm", "Updated and deleted.")]
    public async Task EachDemoDoesTheRealThing(string demo, string expected)
    {
        using var a = _host.Client(_a);
        Assert.Contains(expected, (await Result(a.PostAsync(Base + "demos/" + demo, null))).GetProperty("output").GetString());
    }

    [Fact]
    public async Task TheApiDemoAndVisitorsCallsCanOverlap()
    {
        using var a = _host.Client(_a); using var b = _host.Client(_b);
        await Task.WhenAll(Result(a.PostAsync(Base + "demos/api", null)), Result(b.PostAsync(Base + "demos/api", null)), Result(b.PutAsJsonAsync(Base + "data/overlap", new { value = "x" })));
        await Result(b.DeleteAsync(Base + "data/overlap"));
    }

    [Fact]
    public async Task TheComparisonMeasuresRealCallsAndSaysWhere()
    {
        using var a = _host.Client(_a);
        var result = await Result(a.PostAsJsonAsync(Base + "compare", new { runs = 5 }));
        Assert.Equal(new[] { "save", "load", "delete" }, result.GetProperty("operations").EnumerateArray().Select(o => o.GetProperty("name").GetString()));
        Assert.All(result.GetProperty("operations").EnumerateArray(), o =>
        {
            Assert.Equal(0, o.GetProperty("errors").GetInt32());
            Assert.Equal(5, o.GetProperty("ms").GetProperty("samples").GetInt32());
            Assert.True(o.GetProperty("ms").GetProperty("medianMs").GetDouble() > 0);
        });
        var host = result.GetProperty("host");
        Assert.Equal("standalone", host.GetProperty("mode").GetString());
        Assert.Equal("0.7.1", host.GetProperty("conductorVersion").GetString());
        Assert.True(host.GetProperty("processors").GetInt32() > 0 && host.GetProperty("memoryMb").GetInt64() > 0);
        Assert.Equal(HttpStatusCode.BadRequest, (await a.PostAsJsonAsync(Base + "compare", new { runs = 1000 })).StatusCode);
    }

    [Fact]
    public async Task HyperNETPlayersJoinMoveMessageAndLeave()
    {
        using var a = _host.Client(_a); using var b = _host.Client(_b);
        string id = (await Result(a.PostAsJsonAsync(Base + "hypernet", new { players = 4 }))).GetProperty("id").GetString();
        using (var other = await b.GetAsync(Base + "hypernet/" + id)) Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        JsonElement run;
        var end = DateTime.UtcNow.AddSeconds(100);
        do { await Task.Delay(500); run = await Result(a.GetAsync(Base + "hypernet/" + id)); }
        while (run.GetProperty("state").GetString() is "starting" or "running" && DateTime.UtcNow < end);
        Assert.True(run.GetProperty("state").GetString() == "finished", run.GetProperty("state") + " " + run.GetProperty("error"));
        var events = run.GetProperty("events").EnumerateArray().ToList();
        int Count(string type) => events.Count(e => e.GetProperty("type").GetString() == type);
        string seen = string.Join(", ", events.GroupBy(e => e.GetProperty("type").GetString()).Select(g => g.Key + " " + g.Count()))
            + "; errors: " + string.Join(" | ", events.Where(e => e.GetProperty("type").GetString() == "error").Select(e => e.GetProperty("text").GetString()).Distinct().Take(5))
            + "; messages " + run.GetProperty("messages") + " one-way " + run.GetProperty("oneWay") + " round trip " + run.GetProperty("roundTrip");
        Assert.Equal(4, Count("join"));
        Assert.Equal(4, Count("leave"));
        Assert.Equal(4, events.Where(e => e.GetProperty("type").GetString() == "agent").Select(e => e.GetProperty("text").GetString()).Distinct().Count());
        Assert.True(events.Where(e => e.GetProperty("type").GetString() == "move").Select(e => e.GetProperty("player").GetString()).Distinct().Count() == 4, "Alice did not see every player move: " + seen);
        var messages = run.GetProperty("messages");
        Assert.Equal(18, messages.GetProperty("expected").GetInt32());
        Assert.Equal(18, messages.GetProperty("received").GetInt32());
        Assert.True(run.GetProperty("oneWay").GetProperty("medianMs").GetDouble() > 0);
        Assert.True(run.GetProperty("roundTrip").GetProperty("samples").GetInt32() > 0);
        Assert.Equal(4, run.GetProperty("join").GetProperty("samples").GetInt32());
    }

    [Fact]
    public async Task RefusesWhatItShould()
    {
        using var noToken = _host.Client(_a, token: null);
        Assert.Equal(HttpStatusCode.NotFound, (await noToken.GetAsync(Base + "data")).StatusCode);
        using var badVisitor = _host.Client("not-a-visitor");
        Assert.Equal(HttpStatusCode.Unauthorized, (await badVisitor.GetAsync(Base + "data")).StatusCode);
        using var a = _host.Client(_a);
        Assert.Equal(HttpStatusCode.BadRequest, (await a.PutAsJsonAsync(Base + "data/bad%20key", new { value = "x" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await a.PostAsync("/api/sandbox/session", null)).StatusCode);
        using var flood = _host.Client(_b, "flood");
        HttpStatusCode last = 0;
        for (int i = 0; i < 7; i++) last = (await flood.PostAsync(Base + "demos/unknown", null)).StatusCode;
        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }
}

public sealed class SleepySandboxHost : SandboxHost { public SleepySandboxHost() : base("0.15") { } }

/// <summary>The conductor and its relay run only while someone uses the sandbox, and nothing is left running when they stop.</summary>
public class OnDemandConductorTests : IClassFixture<SleepySandboxHost>
{
    private const string Base = "/api/sandbox/holonet/";
    private readonly SleepySandboxHost _host;
    public OnDemandConductorTests(SleepySandboxHost host) => _host = host;

    internal static Process[] Running() => Process.GetProcesses().Where(p => p.ProcessName is "holochain" || p.ProcessName.StartsWith("kitsune2-boot", StringComparison.Ordinal)).ToArray();

    private static async Task<string> State(HttpClient client) =>
        JsonDocument.Parse(await client.GetStringAsync(Base + "status")).RootElement.GetProperty("result").GetProperty("state").GetString();

    private static async Task Save(HttpClient client, string value)
    {
        using var saved = await client.PutAsJsonAsync(Base + "data/greeting", new { value });
        Assert.True(saved.IsSuccessStatusCode, await saved.Content.ReadAsStringAsync());
        Assert.Contains(value, await client.GetStringAsync(Base + "data"));
    }

    [Fact]
    public async Task StartsOnFirstUseStopsWhenIdleAndStartsAgain()
    {
        using var a = _host.Client(Guid.NewGuid().ToString("N")); using var b = _host.Client(Guid.NewGuid().ToString("N"));
        Assert.Equal("asleep", await State(a));
        Assert.Empty(Running());                                     // asking for the status started nothing

        for (int cycle = 1; cycle <= 3; cycle++)
        {
            await Task.WhenAll(Save(a, "a" + cycle), Save(b, "b" + cycle));
            Assert.Equal("ready", await State(a));
            Assert.Equal(2, Running().Length);                       // one conductor and one relay, though two visitors arrived together

            var end = DateTime.UtcNow.AddSeconds(60);
            while (await State(a) != "asleep") { Assert.True(DateTime.UtcNow < end, "It did not stop."); await Task.Delay(500); }     // asking does not keep it running
            // "asleep" is said while the processes are still being stopped, so give them until the same deadline to exit.
            while (Running().Length > 0) { Assert.True(DateTime.UtcNow < end, "Its processes did not exit."); await Task.Delay(100); }
        }

        await Save(a, "before the crash");
        foreach (var process in Running()) { process.Kill(); await process.WaitForExitAsync(); }
        await Save(a, "after the crash");
    }
}

public class SharedConductorTests
{
    /// <summary>On a conductor it shares, the sandbox works beside another app, clears what an earlier run left, and removes only its own apps.</summary>
    [Fact]
    public async Task LeavesOtherAppsOnASharedConductorAlone()
    {
        string happ = Path.Combine(AppContext.BaseDirectory, "oasis.happ"), state = Path.Combine(Path.GetTempPath(), "holonet-shared-" + Guid.NewGuid().ToString("N")[..8]);
        await SandboxApps.DisconnectAsync();       // the HoloNET API is one static client, and the other tests may have left it connected
        var conductor = new SandboxConductor(null, state);
        await conductor.StartAsync();
        try
        {
            var earlier = new SandboxApps(() => conductor.AdminUri, happ);
            var admin = await earlier.ConnectAsync();
            var other = await admin.InstallEnableSignAttachAndConnectToHappAsync("someone-elses-app", happ, "oasis", log: false);
            Assert.True(other.IsAppConnected, other.Message);
            var left = await earlier.InstallAsync(admin, "sbx-left-behind");

            var apps = new SandboxApps(() => conductor.AdminUri, happ);
            var mine = await apps.InstallAsync(admin, "sbx-other-seed");
            Assert.NotEqual(other.DnaHash, left.DnaHash);       // a different network seed is a different Holochain network
            Assert.NotEqual(left.DnaHash, mine.DnaHash);
            await Assert.ThrowsAsync<ArgumentException>(() => apps.InstallAsync(admin, "not-ours"));

            await apps.StartAsync();
            Assert.Equal(new[] { "sbx-api", "someone-elses-app" }, await AppIds(admin));
            await apps.StopAsync();
            Assert.Equal(new[] { "someone-elses-app" }, await AppIds(admin));
            await admin.DisconnectAsync();
        }
        finally { await conductor.StopAsync(); }
    }

    private static async Task<string[]> AppIds(HoloNETClientAdmin admin) =>
        (await admin.ListAppsAsync(AppStatusFilter.All)).Apps.Select(a => a.installed_app_id).OrderBy(id => id, StringComparer.Ordinal).ToArray();
}
