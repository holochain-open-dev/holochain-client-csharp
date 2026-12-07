// Holochain's own bootstrap and relay server, on this computer only. Without a relay, agents can read what each other saved but their signals never
// arrive, so HyperNET's players would never hear each other. It is Holochain's published program, checked against the SHA-256 below.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace HoloNETSandbox
{
    public sealed class LocalRelay
    {
        public const string Program = "kitsune2-bootstrap-srv";
        private static readonly Dictionary<string, (string Asset, string Sha256)> Downloads = new()
        {
            ["linux-x64"] = ("kitsune2-bootstrap-srv-iroh-relay-x86_64-unknown-linux-gnu", "c819a88262eef0cdc74f78203cfdcd19a778adb1d0fab8ff6abba8ea02519486"),
            ["linux-arm64"] = ("kitsune2-bootstrap-srv-iroh-relay-aarch64-unknown-linux-gnu", "06dbcc65c30e9492b5646e3ec4a278ffa51231a956946db1516e70879118f186"),
            ["win-x64"] = ("kitsune2-bootstrap-srv-iroh-relay-x86_64-pc-windows-msvc.exe", "4711a736dd47531e2fbba077cb461f6cdb25868dcd8a5c93648e6af0a0430c46"),
            ["osx-x64"] = ("kitsune2-bootstrap-srv-iroh-relay-x86_64-apple-darwin", "ec75407c5907b78f17a34d935c2c1154b300b61b6b92e524c519da88bf502af4"),
            ["osx-arm64"] = ("kitsune2-bootstrap-srv-iroh-relay-aarch64-apple-darwin", "6016e7b194e504bd5dd73efac33d13916a11023c5b8c8cec4ae5f2736e2ae53b"),
        };
        private readonly Process _process;
        private readonly StringBuilder _output = new();

        private LocalRelay(Process process, string url) { _process = process; Url = url; }

        public string Url { get; }
        public bool IsRunning => !_process.HasExited;

        public static async Task<LocalRelay> StartAsync(string state)
        {
            string program = Path.Combine(state, OperatingSystem.IsWindows() ? Program + ".exe" : Program);
            File.Copy(await DownloadAsync(), program);      // run from the state folder, so one left running can be recognised
            string url = $"http://127.0.0.1:{SandboxConductor.FreePort()}";
            var start = new ProcessStartInfo(program) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            foreach (string argument in new[] { "--listen", url["http://".Length..], "--quic-bind-addr", $"127.0.0.1:{SandboxConductor.FreePort()}", "--max-entries-per-space", "1024" })
                start.ArgumentList.Add(argument);
            var relay = new LocalRelay(Process.Start(start), url);
            relay._process.OutputDataReceived += relay.Keep;
            relay._process.ErrorDataReceived += relay.Keep;
            relay._process.BeginOutputReadLine();
            relay._process.BeginErrorReadLine();
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            for (int attempt = 1; ; attempt++)
            {
                string problem;
                try
                {
                    using var health = await http.GetAsync(url + "/health");
                    if (health.IsSuccessStatusCode) return relay;
                    problem = "HTTP " + (int)health.StatusCode;
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { problem = ex.Message; }
                if (attempt == 100 || !relay.IsRunning)
                {
                    relay.Stop();
                    throw new InvalidOperationException($"The sandbox's local relay did not start: {problem}{Environment.NewLine}What it said: {relay.Output}");
                }
                await Task.Delay(100);
            }
        }

        public void Stop()
        {
            if (IsRunning) _process.Kill();
            _process.WaitForExit(5000);
        }

        private string Output { get { lock (_output) return _output.ToString(); } }

        private void Keep(object sender, DataReceivedEventArgs e)
        {
            lock (_output) if (e.Data != null && _output.Length < 4000) _output.AppendLine(e.Data);
        }

        private static async Task<string> DownloadAsync()
        {
            if (!Downloads.TryGetValue((OperatingSystem.IsWindows() ? "win" : OperatingSystem.IsMacOS() ? "osx" : "linux") + "-" + RuntimeInformation.OSArchitecture.ToString().ToLowerInvariant(), out var download))
                throw new PlatformNotSupportedException("Holochain publishes no relay for this computer. Set HOLONET_ADMIN_URI to use a conductor you run yourself.");
            string root = Environment.GetEnvironmentVariable("HOLONET_CONDUCTOR_FOLDER") is { Length: > 0 } folder ? folder : Path.Combine(Path.GetTempPath(), "holonet-relay");
            string path = Path.Combine(root, "relay-" + SandboxConductor.Version, download.Asset);
            if (File.Exists(path) && Sha256(await File.ReadAllBytesAsync(path)) == download.Sha256) return path;

            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
            byte[] program = await http.GetByteArrayAsync($"https://github.com/holochain/holochain/releases/download/holochain-{SandboxConductor.Version}/{download.Asset}");
            if (Sha256(program) != download.Sha256) throw new InvalidOperationException("The downloaded relay is not the one Holochain published: its SHA-256 is different.");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string part = path + "." + Guid.NewGuid().ToString("N");
            await File.WriteAllBytesAsync(part, program);
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(part, (UnixFileMode)Convert.ToInt32("755", 8));
            File.Move(part, path, true);
            return path;
        }

        private static string Sha256(byte[] data) => Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
    }
}
