// The whole service over HTTP, against a real Holochain conductor it downloads and starts itself. Nothing is skipped: no conductor, no pass.
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public sealed class SandboxHost : IDisposable
{
    public const string Token = "integration-test-token";
    private readonly WebApplicationFactory<Program> _factory;
    private readonly string _state = Path.Combine(Path.GetTempPath(), "holonet-sandbox-it-" + Guid.NewGuid().ToString("N")[..8]);

    public SandboxHost()
    {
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

    public void Dispose() => _factory.Dispose();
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
        Assert.True((await Result(a.GetAsync(Base + "status"))).GetProperty("ready").GetBoolean());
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
        Assert.Equal(4, Count("join"));
        Assert.Equal(4, Count("leave"));
        Assert.Equal(4, events.Where(e => e.GetProperty("type").GetString() == "agent").Select(e => e.GetProperty("text").GetString()).Distinct().Count());
        Assert.Equal(4, events.Where(e => e.GetProperty("type").GetString() == "move").Select(e => e.GetProperty("player").GetString()).Distinct().Count());
        var messages = run.GetProperty("messages");
        Assert.Equal(18, messages.GetProperty("expected").GetInt32());
        Assert.Equal(18, messages.GetProperty("received").GetInt32());
        Assert.True(run.GetProperty("oneWay").GetProperty("medianMs").GetDouble() > 0);
        Assert.True(run.GetProperty("roundTrip").GetProperty("samples").GetInt32() > 0);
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
