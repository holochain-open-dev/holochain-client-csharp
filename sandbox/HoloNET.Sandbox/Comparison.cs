// The same operations, payload and number of runs wherever the sandbox runs, so two hosts can be compared. The times are taken next to the
// conductor, so they leave out the visitor's connection and anything in front of the sandbox; the page measures those itself.
using System.Diagnostics;
using NextGenSoftware.Holochain.HoloNET.API;

namespace HoloNETSandbox
{
    /// <summary>Where a result came from. Two results are only comparable with this beside them.</summary>
    public record HostInfo(string Mode, int Processors, long MemoryMb, string Region, string ConductorVersion, string HoloNETVersion)
    {
        public static HostInfo Read(Func<string, string, string> setting, bool ownConductor) => new(
            setting("SANDBOX_MODE", "standalone"), Environment.ProcessorCount, ReadMemoryMb(), setting("RAILWAY_REPLICA_REGION", "not known"),
            ownConductor ? SandboxConductor.Version : setting("SANDBOX_CONDUCTOR_VERSION", "not known"),
            typeof(HoloNETAPI).Assembly.GetName().Version?.ToString(3));

        // The container's own limit where there is one (.NET's figure would be this process's heap limit).
        private static long ReadMemoryMb()
        {
            const string limit = "/sys/fs/cgroup/memory.max";
            if (File.Exists(limit) && long.TryParse(File.ReadAllText(limit), out long bytes)) return bytes / 1048576;
            const string info = "/proc/meminfo";
            string total = File.Exists(info) ? File.ReadLines(info).First() : null;      // "MemTotal:  16384 kB"
            return total != null ? long.Parse(new string(total.Where(char.IsDigit).ToArray())) / 1024 : GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1048576;
        }
    }

    public record ComparedOperation(string Name, LatencySummary Ms, int Errors);

    public static class Comparison
    {
        public const int MinRuns = 5, MaxRuns = 30, PayloadLength = 100;

        /// <summary>One uncounted round first, so a cold conductor is not compared with a warm one.</summary>
        public static async Task<object> RunAsync(int runs, HostInfo host, Func<Func<Task<bool>>, Task<bool>> useApi)
        {
            string key = "compare-" + Guid.NewGuid().ToString("N"), payload = new('x', PayloadLength);
            var operations = new (string Name, Func<Task<bool>> Work)[]
            {
                ("save", async () => (await HoloNETAPI.SaveDataAsync(key, payload)).IsSuccess),
                ("load", async () => await HoloNETAPI.LoadDataAsync(key, useCache: false) is { IsSuccess: true } loaded && loaded.Result == payload),
                ("delete", async () => (await HoloNETAPI.DeleteDataAsync(key)).IsSuccess)
            };
            var times = operations.ToDictionary(o => o.Name, _ => new List<double>());
            var errors = operations.ToDictionary(o => o.Name, _ => 0);
            for (int run = 0; run <= runs; run++)
                foreach (var (name, work) in operations)
                {
                    double ms = 0;
                    bool ok = await useApi(async () =>
                    {
                        long began = Stopwatch.GetTimestamp();       // after any wait for another visitor's call
                        bool done = await work();
                        ms = Stopwatch.GetElapsedTime(began).TotalMilliseconds;
                        return done;
                    });
                    if (run == 0) continue;
                    if (ok) times[name].Add(ms); else errors[name]++;
                }
            return new
            {
                host, runs, payloadLength = PayloadLength, measuredAt = DateTime.UtcNow,
                operations = operations.Select(o => new ComparedOperation(o.Name, LatencySummary.Of(times[o.Name]), errors[o.Name]))
            };
        }
    }
}
