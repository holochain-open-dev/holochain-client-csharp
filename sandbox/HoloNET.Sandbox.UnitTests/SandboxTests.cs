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
    private static SandboxService Service() => new(new SandboxApps(() => "ws://127.0.0.1:1", "missing.happ"), () => HostInfo.Read((_, otherwise) => otherwise, true));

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
        Assert.Equal(400, Assert.Throws<SandboxException>(() => service.StartRun(Visitor(1), 1)).Status);
        Assert.Equal(400, Assert.Throws<SandboxException>(() => service.StartRun(Visitor(1), 7)).Status);
        Assert.Equal(404, Assert.Throws<SandboxException>(() => service.FindRun(Visitor(1), "nope")).Status);
    }
}
