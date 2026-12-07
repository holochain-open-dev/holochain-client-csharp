// The limits and checks every request goes through, and the arithmetic on measured latencies. No conductor needed, so they are unit tested directly.
using System.Text.RegularExpressions;

namespace HoloNETSandbox
{
    public static class SandboxRules
    {
        public const int MaxKeysPerSession = 25, MaxValueLength = 500, MaxBoardMessages = 100, MaxBoardText = 280, MaxBoardName = 24;
        public const int SessionIdleMinutes = 30, MaxSessions = 500, MaxDemosAtOnce = 2, DemoSeconds = 90, StartSeconds = 90, IdleMinutes = 10;
        public const int MinPlayers = 2, MaxPlayers = 6;

        private static readonly Regex KeyPattern = new("^[A-Za-z0-9._-]{1,40}\\z", RegexOptions.Compiled);
        private static readonly Regex VisitorPattern = new("^[a-f0-9]{32}\\z", RegexOptions.Compiled);

        public static bool IsVisitor(string id) => VisitorPattern.IsMatch(id ?? "");

        public static string CheckSave(string key, string value, bool isNew, int keysHeld) =>
            !KeyPattern.IsMatch(key ?? "") ? "A key is 1 to 40 letters, digits, dots, dashes or underscores."
            : (value ?? "").Length > MaxValueLength ? $"A value can be at most {MaxValueLength} characters."
            : isNew && keysHeld >= MaxKeysPerSession ? $"The sandbox keeps at most {MaxKeysPerSession} keys each."
            : null;

        /// <summary>Cleans a board post. Returns null when there is no usable message in it.</summary>
        public static (string Name, string Text)? CleanPost(string name, string text)
        {
            text = new string((text ?? "").Where(ch => !char.IsControl(ch)).ToArray()).Trim();
            if (text.Length == 0 || text.Length > MaxBoardText) return null;
            name = new string((name ?? "").Where(ch => ch != '|' && !char.IsControl(ch)).Take(MaxBoardName).ToArray()).Trim();
            return (name.Length == 0 ? "anonymous" : name, text);
        }

        public static (string Name, string Text) ReadPost(string stored)
        {
            stored ??= "";
            int bar = stored.IndexOf('|');
            return (bar > 0 ? stored[..bar] : "anonymous", bar >= 0 ? stored[(bar + 1)..] : stored);
        }
    }

    /// <summary>Summary of measured times in milliseconds (nearest-rank percentiles, so every figure is a time that was really measured).</summary>
    public record LatencySummary(int Samples, double? MedianMs, double? P95Ms, double? MaxMs)
    {
        public static LatencySummary Of(IEnumerable<double> values)
        {
            double[] sorted = values.OrderBy(v => v).ToArray();
            double? At(double p) => sorted.Length == 0 ? null : Math.Round(sorted[Math.Max(0, (int)Math.Ceiling(p * sorted.Length) - 1)], 2);
            return new LatencySummary(sorted.Length, At(0.5), At(0.95), At(1));
        }
    }

    public class SandboxSession
    {
        public DateTime LastUsed = DateTime.UtcNow;
        public readonly HashSet<string> Keys = new();
    }
}
