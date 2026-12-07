// Uses a running sandbox exactly as the page does, with a few visitors at once, and prints what happened and how long it took.
//   dotnet run --project sandbox/HoloNET.Sandbox.TestHarness -- [base URL] [visitors 1-4] [HyperNET runs each] [players 2-6]
// With a third argument each visitor only repeats HyperNET runs (of 6 players unless you say otherwise), to see whether joining and leaving over and over uses more and more memory.
// The base URL is the local service by default, or https://dev.api.web4.oasisomniverse.one for the one the live page uses. Exit code 1 if anything failed.
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;

string baseUrl = (args.Length > 0 ? args[0] : "http://localhost:5000").TrimEnd('/');
int visitors = Math.Clamp(args.Length > 1 ? int.Parse(args[1]) : 1, 1, 4);
int cycles = args.Length > 2 ? int.Parse(args[2]) : 0, players = args.Length > 3 ? int.Parse(args[3]) : 6;
bool[] passed = await Task.WhenAll(Enumerable.Range(1, visitors).Select(VisitAsync));
Console.WriteLine($"{passed.Count(p => p)}/{visitors} visitors completed everything");
return passed.All(p => p) ? 0 : 1;

async Task<bool> VisitAsync(int number)
{
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
    async Task<JsonElement> Call(string what, HttpMethod method, string path, object body = null)
    {
        // Demos share two places, so a visitor who finds them taken waits, as the page tells them to.
        for (int attempt = 1; ; attempt++)
        {
            var timer = Stopwatch.StartNew();
            using var request = new HttpRequestMessage(method, baseUrl + "/api/sandbox/" + path);
            if (body != null) request.Content = JsonContent.Create(body);
            using var response = await http.SendAsync(request);
            string text = await response.Content.ReadAsStringAsync();
            if ((int)response.StatusCode == 429 && attempt < 12) { await Task.Delay(10000); continue; }
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"{what}: HTTP {(int)response.StatusCode} {text[..Math.Min(300, text.Length)]}");
            if (what != null) Console.WriteLine($"[{number}] {what}: {timer.ElapsedMilliseconds} ms");
            var result = JsonDocument.Parse(text).RootElement.GetProperty("result");
            if (result.ValueKind == JsonValueKind.Object && result.TryGetProperty("isError", out _)) result = result.GetProperty("result");
            return result.Clone();
        }
    }
    try
    {
        var session = await Call("session", HttpMethod.Post, "session");
        http.DefaultRequestHeaders.Authorization = new("Bearer", session.GetProperty("jwtToken").GetString());
        if (cycles > 0)
        {
            for (int cycle = 1; cycle <= cycles; cycle++)
            {
                string each = (await Call(null, HttpMethod.Post, "holonet/hypernet", new { players })).GetProperty("id").GetString();
                JsonElement done;
                do { await Task.Delay(1000); done = await Call(null, HttpMethod.Get, "holonet/hypernet/" + each + "?after=100000"); } while (done.GetProperty("state").GetString() is "starting" or "running");
                var counted = done.GetProperty("messages");
                Console.WriteLine($"[{number}] run {cycle}: {done.GetProperty("state")} {done.GetProperty("error")} messages {counted} join {done.GetProperty("join")} one-way {done.GetProperty("oneWay")}");
                if (done.GetProperty("state").GetString() != "finished" || counted.GetProperty("expected").GetInt32() != counted.GetProperty("received").GetInt32()) return false;
            }
            return true;
        }
        string mark = Guid.NewGuid().ToString("N")[..8];
        await Call("save", HttpMethod.Put, "holonet/data/greeting", new { value = mark });
        var items = await Call("load", HttpMethod.Get, "holonet/data");
        if (items.GetArrayLength() != 1 || items[0].GetProperty("value").GetString() != mark) throw new InvalidOperationException("The saved value did not come back.");
        await Call("delete", HttpMethod.Delete, "holonet/data/greeting");
        await Call("post to the board", HttpMethod.Post, "holonet/board", new { name = "harness", text = "test " + mark });
        if (!(await Call("read the board", HttpMethod.Get, "holonet/board")).EnumerateArray().Any(m => m.GetProperty("text").GetString() == "test " + mark))
            throw new InvalidOperationException("The board message did not appear.");
        var record = await Call("save a record", HttpMethod.Post, "holonet/records", new { text = "record " + mark });
        if (record.TryGetProperty("same", out var same))       // only WEB4 reads it back
        {
            Console.WriteLine($"[{number}] saved with HoloNET, read with WEB4: {record}");
            if (!same.GetBoolean()) throw new InvalidOperationException("WEB4 read something else.");
        }
        foreach (string demo in new[] { "api", "client", "orm" }) await Call(demo + " demo", HttpMethod.Post, "holonet/demos/" + demo);
        Console.WriteLine($"[{number}] comparison " + await Call("compare", HttpMethod.Post, "holonet/compare", new { runs = 20 }));
        string id = (await Call("start HyperNET", HttpMethod.Post, "holonet/hypernet", new { players = 4 })).GetProperty("id").GetString();
        JsonElement run;
        do { await Task.Delay(1000); run = await Call(null, HttpMethod.Get, "holonet/hypernet/" + id); } while (run.GetProperty("state").GetString() is "starting" or "running");
        Console.WriteLine($"[{number}] HyperNET {run.GetProperty("state")} {run.GetProperty("error")} messages {run.GetProperty("messages")} join {run.GetProperty("join")} one-way {run.GetProperty("oneWay")} round trip {run.GetProperty("roundTrip")}");
        var events = run.GetProperty("events").EnumerateArray().ToList();
        Console.WriteLine($"[{number}] HyperNET events " + string.Join(", ", events.GroupBy(e => e.GetProperty("type").GetString()).Select(g => g.Key + " " + g.Count())));
        if (events.Where(e => e.GetProperty("type").GetString() == "move").Select(e => e.GetProperty("player").GetString()).Distinct().Count() != 4) throw new InvalidOperationException("Not every player was seen moving.");
        return run.GetProperty("state").GetString() == "finished" && run.GetProperty("messages").GetProperty("expected").GetInt32() == run.GetProperty("messages").GetProperty("received").GetInt32();
    }
    catch (Exception ex) { Console.Error.WriteLine($"[{number}] FAILED {ex.Message}"); return false; }
    finally
    {
        // WEB4 makes a demo avatar for each visitor, so delete this one. The standalone service has none, and answers 404 or 405.
        if (http.DefaultRequestHeaders.Authorization != null)
            try
            {
                using var deleted = await http.DeleteAsync(baseUrl + "/api/sandbox/session");
                if (!deleted.IsSuccessStatusCode && (int)deleted.StatusCode is not (404 or 405)) Console.Error.WriteLine($"[{number}] the demo avatar was not deleted: HTTP {(int)deleted.StatusCode}");
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { Console.Error.WriteLine($"[{number}] the demo avatar was not deleted: {ex.Message}"); }
    }
}
