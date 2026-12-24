using NextGenSoftware.Holochain.HoloNET.Client;
using HoloNETSandbox;
using Xunit;

public class SandboxRulesTests
{
    [Theory]
    [InlineData("greeting", "hi", true, 0, null)]
    [InlineData("a.b-c_1", "", true, 24, null)]
    [InlineData("", "hi", true, 0, "A key is")]
    [InlineData("has space", "hi", true, 0, "A key is")]
    [InlineData("newline\n", "hi", true, 0, "A key is")]
    [InlineData("../other", "hi", true, 0, "A key is")]
    [InlineData("one-more", "hi", true, 25, "at most 25 keys")]
    [InlineData("existing", "hi", false, 25, null)]
    public void ChecksKeys(string key, string value, bool isNew, int held, string problem)
    {
        string actual = SandboxRules.CheckSave(key, value, isNew, held);
        if (problem == null) Assert.Null(actual); else Assert.Contains(problem, actual);
    }

    [Theory]
    [InlineData("SqliteError { code: 517, message: database is locked }", 2, 3)]       // works the third time
    [InlineData("SqliteError { code: 5, message: database is locked }", 99, 6)]      // gives up and returns the error
    [InlineData("no such file", 99, 1)]
    public async Task MakesAChangeAgainOnlyWhenTheDatabaseWasLocked(string error, int failures, int expectedAttempts)
    {
        int attempts = 0;
        string result = await SandboxApps.WhenNotLockedAsync(() => Task.FromResult(++attempts <= failures ? error : null), r => r, waitMs: 1);
        Assert.Equal(expectedAttempts, attempts);
        Assert.Equal(failures >= expectedAttempts ? error : null, result);
    }

    [Fact]
    public async Task MakesAChangeAgainWhenHoloNETThrowsThatTheDatabaseWasLocked()
    {
        int attempts = 0;
        Assert.Equal("done", await SandboxApps.WhenNotLockedAsync(() => ++attempts < 3 ? throw new HoloNETException("SqliteError { code: 517, message: database is locked }") : Task.FromResult("done"), _ => null, waitMs: 1));
        Assert.Equal(3, attempts);
        await Assert.ThrowsAsync<HoloNETException>(() => SandboxApps.WhenNotLockedAsync<string>(() => throw new HoloNETException("no such file"), _ => null, waitMs: 1));
    }

    [Theory]
    [InlineData("Name:\tholochain\nVmRSS:\t 1300000 kB\nRssAnon:\t 1253376 kB\nRssFile:\t   46624 kB\n", 1224)]
    [InlineData("Name:\tholochain\nState:\tZ (zombie)\n", 0)]
    public void ReadsTheMemoryLinuxCannotTakeBack(string status, long megabytes) => Assert.Equal(megabytes, SandboxConductor.AnonymousMemoryMb(status));

    [Fact]
    public void LimitsValueAndKeyLength()
    {
        Assert.Null(SandboxRules.CheckSave(new string('k', 40), new string('v', 500), true, 0));
        Assert.NotNull(SandboxRules.CheckSave(new string('k', 41), "v", true, 0));
        Assert.NotNull(SandboxRules.CheckSave("k", new string('v', 501), true, 0));
    }

    [Fact]
    public void CleansBoardPosts()
    {
        Assert.Equal(("ab", "hi|there"), SandboxRules.CleanPost("a|b\u0007", " hi|the\u0000re ").Value);
        Assert.Equal("anonymous", SandboxRules.CleanPost(null, "x").Value.Name);
        Assert.Equal(24, SandboxRules.CleanPost(new string('n', 60), "x").Value.Name.Length);
        Assert.Null(SandboxRules.CleanPost("a", " \n "));
        Assert.Null(SandboxRules.CleanPost("a", new string('x', 281)));
        Assert.Equal(("ann", "hi|there"), SandboxRules.ReadPost("ann|hi|there"));
        Assert.Equal(("anonymous", "plain"), SandboxRules.ReadPost("plain"));
    }

    [Fact]
    public void SummarisesOnlyMeasuredTimes()
    {
        Assert.Equal(new LatencySummary(0, null, null, null), LatencySummary.Of([]));
        Assert.Equal(new LatencySummary(1, 7, 7, 7), LatencySummary.Of([7]));
        Assert.Equal(new LatencySummary(20, 10, 19, 20), LatencySummary.Of(Enumerable.Range(1, 20).Reverse().Select(i => (double)i)));
    }

    [Fact]
    public void ConductorListensAndLooksOnlyOnThisComputer()
    {
        string config = SandboxConductor.Configuration("/state", 1234, "http://127.0.0.1:5678");
        Assert.Contains("danger_bind_addr: 127.0.0.1", config);
        Assert.DoesNotContain("holochain.org", config);
        Assert.All(config.Split('\n').Where(l => l.Contains("_url:")), l => Assert.EndsWith("http://127.0.0.1:5678", l.TrimEnd()));
    }
}

public class HostInfoTests
{
    [Fact]
    public void SaysWhereItRunsAndDoesNotGuess()
    {
        var alone = HostInfo.Read((_, otherwise) => otherwise, true);
        Assert.Equal(("standalone", SandboxConductor.Version, "not known"), (alone.Mode, alone.ConductorVersion, alone.Region));
        Assert.True(alone.MemoryMb > 0 && alone.Processors > 0);
        Assert.Equal("not known", HostInfo.Read((_, otherwise) => otherwise, false).ConductorVersion);       // a shared conductor: only what we are told
    }
}

public class SandboxServiceTests
{
    private static string Visitor(int i) => i.ToString("x32");
    private static SandboxService Service() => new(new SandboxApps(() => "ws://127.0.0.1:1", "missing.happ"), () => HostInfo.Read((_, otherwise) => otherwise, true), () => throw new InvalidOperationException("this test must not start a conductor"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ABCDEF")]
    [InlineData("0000000000000000000000000000000g")]
    public void RefusesBadVisitors(string id) => Assert.Equal(401, Assert.Throws<SandboxException>(() => Service().Open(id)).Status);

    [Fact]
    public void LimitsSessionsButLetsExistingVisitorsContinue()
    {
        var service = Service();
        for (int i = 0; i < SandboxRules.MaxSessions; i++) service.Open(Visitor(i));
        Assert.Equal(503, Assert.Throws<SandboxException>(() => service.Open(Visitor(9999))).Status);
        service.Open(Visitor(3));
    }

    [Fact]
    public async Task IdleVisitorsAreRemovedAndCannotContinue()
    {
        var service = Service();
        service.Open(Visitor(1));
        await service.SweepAsync(DateTime.UtcNow.AddMinutes(29));
        Assert.True(service.IsOpen(Visitor(1)));
        await service.SweepAsync(DateTime.UtcNow.AddMinutes(31));
        Assert.False(service.IsOpen(Visitor(1)));
        Assert.Equal(401, (await Assert.ThrowsAsync<SandboxException>(() => service.ListAsync(Visitor(1)))).Status);
    }

    [Fact]
    public async Task OnlyKnownDemosAndPlayerCountsRun()
    {
        var service = Service();
        service.Open(Visitor(1));
        Assert.Equal(404, (await Assert.ThrowsAsync<SandboxException>(() => service.RunDemoAsync(Visitor(1), "rm"))).Status);
        foreach (int runs in new[] { 4, 31 }) Assert.Equal(400, (await Assert.ThrowsAsync<SandboxException>(() => service.CompareAsync(Visitor(1), runs))).Status);
        foreach (int players in new[] { 1, 7 }) Assert.Equal(400, (await Assert.ThrowsAsync<SandboxException>(() => service.StartRunAsync(Visitor(1), players))).Status);
        Assert.Equal(404, Assert.Throws<SandboxException>(() => service.FindRun(Visitor(1), "nope")).Status);
    }

    [Fact]
    public async Task AConductorThatDoesNotStartIsAPlainErrorAndFreesThePlace()
    {
        var service = Service();
        service.Open(Visitor(1));
        for (int i = 0; i <= SandboxRules.MaxDemosAtOnce; i++)       // more often than there are places
        {
            Assert.Equal(503, (await Assert.ThrowsAsync<SandboxException>(() => service.StartRunAsync(Visitor(1), 2))).Status);
            Assert.Equal(503, (await Assert.ThrowsAsync<SandboxException>(() => service.RunDemoAsync(Visitor(1), "orm"))).Status);
        }
    }
}

public class OnDemandTests
{
    private sealed class Clock : TimeProvider
    {
        private long _now;
        public override long TimestampFrequency => 1000;
        public override long GetTimestamp() => Volatile.Read(ref _now);
        public void Pass(TimeSpan time) => Interlocked.Add(ref _now, (long)time.TotalMilliseconds);
    }

    private readonly Clock _clock = new();
    private int _starts, _stops;
    private bool _alive = true;
    private TaskCompletionSource _starting, _stopping;
    private OnDemand Create(TimeSpan? idle) => new(
        async () => { _starts++; if (_starting != null) await _starting.Task; },
        async () => { _stops++; if (_stopping != null) await _stopping.Task; }, () => _alive, idle, _clock);

    [Fact]
    public async Task NothingRunsBeforeTheFirstUse()
    {
        var power = Create(TimeSpan.FromMinutes(10));
        _clock.Pass(TimeSpan.FromHours(1));
        await power.SweepAsync();
        await power.StopAsync();
        Assert.Equal(("stopped", 0, 0, null), (power.State, _starts, _stops, power.LastStartSeconds));
    }

    [Fact]
    public async Task VisitorsWhoArriveTogetherShareOneStart()
    {
        var power = Create(TimeSpan.FromMinutes(10));
        _starting = new();
        var visitors = Enumerable.Range(0, 5).Select(_ => power.UseAsync()).ToArray();
        Assert.Equal("starting", power.State);
        _clock.Pass(TimeSpan.FromSeconds(12));
        _starting.SetResult();
        await Task.WhenAll(visitors);
        Assert.Equal(("running", 1, 12.0), (power.State, _starts, power.LastStartSeconds));
    }

    [Fact]
    public async Task StopsTenMinutesAfterTheLastUseButNeverDuringOne()
    {
        var power = Create(TimeSpan.FromMinutes(10));
        var longDemo = await power.UseAsync();
        _clock.Pass(TimeSpan.FromMinutes(30));
        await power.SweepAsync();
        Assert.Equal("running", power.State);
        longDemo.Dispose();
        longDemo.Dispose();      // twice does no harm
        _clock.Pass(TimeSpan.FromMinutes(9));
        await power.SweepAsync();
        Assert.Equal("running", power.State);
        _clock.Pass(TimeSpan.FromMinutes(1));
        await power.SweepAsync();
        Assert.Equal(("stopped", 1), (power.State, _stops));
    }

    [Fact]
    public async Task AVisitorWhoArrivesDuringTheStopGetsACleanStart()
    {
        var power = Create(TimeSpan.Zero);
        (await power.UseAsync()).Dispose();
        _stopping = new();
        var sweep = power.SweepAsync();
        var visitor = power.UseAsync();
        Assert.Equal(("stopping", 1), (power.State, _starts));
        _stopping.SetResult();
        await sweep;
        using var lease = await visitor;
        Assert.Equal(("running", 2, 1), (power.State, _starts, _stops));
    }

    [Fact]
    public async Task ACrashedConductorIsReplacedOnTheNextUseAndClearedAwayWithoutOne()
    {
        var power = Create(null);
        (await power.UseAsync()).Dispose();
        _clock.Pass(TimeSpan.FromDays(1));
        await power.SweepAsync();
        Assert.Equal("running", power.State);      // no idle time: it never stops for that
        _alive = false;
        (await power.UseAsync()).Dispose();
        Assert.Equal((2, 1), (_starts, _stops));
        await power.SweepAsync();
        Assert.Equal(("stopped", 2), (power.State, _stops));
    }

    private static async Task<(string State, string Message)> UntilAsync(OnDemand power, string state)
    {
        for (int i = 0; i < 500 && power.Status().State != state; i++) await Task.Delay(10);
        return power.Status();
    }

    [Fact]
    public void ReportsAsleepBeforeAnythingHasRun()
    {
        var power = Create(TimeSpan.FromMinutes(10));
        Assert.Equal(("asleep", null), power.Status());
    }

    [Fact]
    public async Task ReportsStartingAtOnceWhileTheConductorStartsAndNeverWaitsForIt()
    {
        var power = Create(TimeSpan.FromMinutes(10));
        _starting = new();
        var visitor = power.UseAsync();
        var asked = Task.Run(power.Status);
        Assert.Same(asked, await Task.WhenAny(asked, Task.Delay(TimeSpan.FromSeconds(5))));      // it did not wait for the start
        Assert.Equal(("starting", null), await asked);
        Assert.False(visitor.IsCompleted);
        _starting.SetResult();
        using var lease = await visitor;
        Assert.Equal(("ready", null), power.Status());
    }

    [Fact]
    public async Task WakeReturnsAtOnceAndTheStatusFollowsTheStartToReady()
    {
        var power = Create(TimeSpan.FromMinutes(10));
        _starting = new();
        var woken = Task.Run(power.Wake);
        Assert.Same(woken, await Task.WhenAny(woken, Task.Delay(TimeSpan.FromSeconds(5))));      // it did not wait for the start
        power.Wake();      // asking again does not start a second one
        Assert.Equal("starting", (await UntilAsync(power, "starting")).State);
        _starting.SetResult();
        Assert.Equal(("ready", null), await UntilAsync(power, "ready"));
        Assert.Equal(1, _starts);
    }

    [Fact]
    public async Task ReportsWakingWhileAWakeWaitsBehindAStop()
    {
        var power = Create(TimeSpan.Zero);
        (await power.UseAsync()).Dispose();
        _stopping = new();
        var sweep = power.SweepAsync();
        Assert.Equal(("asleep", null), power.Status());      // it is shutting down: nothing is serving
        power.Wake();
        Assert.Equal(("waking", null), power.Status());
        _stopping.SetResult();
        await sweep;
        Assert.Equal(("ready", null), await UntilAsync(power, "ready"));
        Assert.Equal(2, _starts);
    }

    [Fact]
    public async Task ReportsAnErrorWithItsMessageWhenTheStartFailsAndClearsItOnTheNextGoodStart()
    {
        bool fail = true;
        var power = new OnDemand(() => fail ? throw new InvalidOperationException("secret detail") : Task.CompletedTask, () => Task.CompletedTask, () => true, TimeSpan.Zero, _clock);
        power.Wake();
        var error = await UntilAsync(power, "error");
        Assert.Equal("error", error.State);
        Assert.Equal("The sandbox's conductor did not start. Try again.", error.Message);      // not the exception's own text
        Assert.Equal(error, power.Status());      // it stays until the next start
        fail = false;
        power.Wake();
        Assert.Equal(("ready", null), await UntilAsync(power, "ready"));
    }

    [Fact]
    public async Task AFailedStartIsClearedAwayAndTriedAgain()
    {
        bool fail = true;
        var power = new OnDemand(() => fail ? throw new InvalidOperationException("no conductor") : Task.CompletedTask, () => { _stops++; return Task.CompletedTask; }, () => true, TimeSpan.Zero, _clock);
        await Assert.ThrowsAsync<InvalidOperationException>(power.UseAsync);
        Assert.Equal(("stopped", 1), (power.State, _stops));
        fail = false;
        (await power.UseAsync()).Dispose();
        await power.SweepAsync();
        Assert.Equal(("stopped", 2), (power.State, _stops));      // the failed visitor does not count as still using it
    }
}

public class BusySandboxTests
{
    [Fact]
    public async Task Ping_WhileASlowCallIsOnItsWay_DoesNotQueueBehindItOrReportAProblem()
    {
        var service = new SandboxService(null, null, null);
        var slow = new TaskCompletionSource<bool>();
        Task<bool> call = service.CallAsync(() => slow.Task);

        await service.PingAsync().WaitAsync(TimeSpan.FromSeconds(1));

        slow.SetResult(true);
        Assert.True(await call);
    }

    [Fact]
    public async Task AListRead_LetsAnotherCallInBetweenItsItems()
    {
        var service = new SandboxService(null, null, null);
        var first = new TaskCompletionSource();
        var order = new List<string>();
        Task list = service.EachAsync(new[] { "a", "b" }, async item => { if (item == "a") await first.Task; order.Add(item); });
        Task<bool> delete = service.CallAsync(() => { order.Add("delete"); return Task.FromResult(true); });

        first.SetResult();
        await Task.WhenAll(list, delete);

        Assert.Equal(new[] { "a", "delete", "b" }, order);
    }
}
