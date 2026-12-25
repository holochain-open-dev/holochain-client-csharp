using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

/// <summary>
/// The HTTP surface as the page and WEB4 see it, through the real host: sessions, what is refused and how. Nothing here
/// reaches the conductor, and none of it may start one.
/// </summary>
public class ApiTests
{
    private const string Sandbox = "/api/sandbox/holonet/";

    private static async Task<string> SessionAsync(HttpClient http)
    {
        var response = await http.PostAsync("/api/sandbox/session", null);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("result").GetProperty("jwtToken").GetString()!;
    }

    private static async Task RefusedAsync(HttpResponseMessage response, HttpStatusCode status, string says)
    {
        Assert.Equal(status, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("isError").GetBoolean());
        Assert.Contains(says, body.GetProperty("message").GetString());
    }

    private static async Task AssertAsleepAsync(HttpClient http)
    {
        var status = (await http.GetFromJsonAsync<JsonElement>(Sandbox + "status")).GetProperty("result");
        Assert.Equal("asleep", status.GetProperty("state").GetString());
        Assert.False(status.GetProperty("ready").GetBoolean());
    }

    [Theory]
    [InlineData("GET", "data")]
    [InlineData("PUT", "data/greeting")]
    [InlineData("DELETE", "data/greeting")]
    [InlineData("GET", "board")]
    [InlineData("POST", "board")]
    [InlineData("POST", "records")]
    [InlineData("POST", "demos/api")]
    [InlineData("POST", "compare")]
    [InlineData("POST", "hypernet")]
    [InlineData("GET", "hypernet/abc")]
    public async Task EveryRouteButStatusNeedsASession(string method, string path)
    {
        await using var app = new WebApplicationFactory<Program>();
        using var http = app.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), Sandbox + path);
        if (method is "PUT" or "POST") request.Content = JsonContent.Create(new { });
        request.Headers.Authorization = new("Bearer", "not-a-session");

        await RefusedAsync(await http.SendAsync(request), HttpStatusCode.Unauthorized, "session has ended");
        await AssertAsleepAsync(http);
    }

    [Fact]
    public async Task BadRequestsAreRefusedWithoutStartingTheConductor()
    {
        await using var app = new WebApplicationFactory<Program>();
        using var http = app.CreateClient();
        http.DefaultRequestHeaders.Authorization = new("Bearer", await SessionAsync(http));

        await RefusedAsync(await http.PostAsJsonAsync(Sandbox + "board", new { name = "a", text = "" }), HttpStatusCode.BadRequest, "A message is");
        await RefusedAsync(await http.PostAsJsonAsync(Sandbox + "records", new { text = new string('x', 281) }), HttpStatusCode.BadRequest, "A record's text is");
        await RefusedAsync(await http.PostAsync(Sandbox + "demos/nothing", null), HttpStatusCode.NotFound, "Unknown demo");
        await RefusedAsync(await http.PostAsJsonAsync(Sandbox + "compare", new { runs = 100000 }), HttpStatusCode.BadRequest, "runs");
        await RefusedAsync(await http.PostAsJsonAsync(Sandbox + "hypernet", new { players = 100 }), HttpStatusCode.BadRequest, "players");
        await RefusedAsync(await http.GetAsync(Sandbox + "hypernet/abc"), HttpStatusCode.NotFound, "No such run");
        await AssertAsleepAsync(http);
    }

    [Fact]
    public async Task SessionsAreRateLimited()
    {
        await using var app = new WebApplicationFactory<Program>();
        using var http = app.CreateClient();
        for (int i = 0; i < 6; i++) await SessionAsync(http);

        await RefusedAsync(await http.PostAsync("/api/sandbox/session", null), HttpStatusCode.TooManyRequests, "Too many requests");
    }
}
