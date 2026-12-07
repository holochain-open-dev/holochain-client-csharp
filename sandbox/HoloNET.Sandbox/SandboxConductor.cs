// The sandbox's own Holochain conductor: a fresh one each time it is needed (OnDemand.cs), reachable only from this computer and joined to no public network.
// Set HOLONET_ADMIN_URI to use a conductor you run yourself instead.
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using NextGenSoftware.Holochain.HoloNET.Client;

namespace HoloNETSandbox
{
    public sealed class SandboxConductor(string externalAdminUri, string stateRoot, int memoryLimitMb = 2000)
    {
        public const string Version = "0.7.1";
        private Admin _admin;
        private LocalRelay _relay;
        private string _state;

        public string AdminUri { get; private set; } = externalAdminUri;
        public bool IsOwned { get; } = string.IsNullOrEmpty(externalAdminUri);

        /// <summary>Whether its processes are there. Not whether the conductor answers: that takes a real call.</summary>
        public bool IsAlive => !IsOwned || _relay is { IsRunning: true } && IsListening(new Uri(AdminUri).Port);

        public async Task StartAsync()
        {
            if (!IsOwned) return;
            RemoveProcesses();
            if (Directory.Exists(stateRoot)) Directory.Delete(stateRoot, true);
            _state = Path.Combine(stateRoot, Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_state);
            _relay = await LocalRelay.StartAsync(_state);
            int port = FreePort();
            AdminUri = $"ws://127.0.0.1:{port}";
            string config = Path.Combine(_state, "conductor-config.yaml");
            await File.WriteAllTextAsync(config, Configuration(_state, port, _relay.Url));
            _admin = new Admin(new HoloNETDNA
            {
                HolochainConductorMode = HolochainConductorModeEnum.UseSystemGlobal,
                HolochainConductorAdminURI = AdminUri,
                HolochainConductorConfigPath = config,
                HolochainConductorVersion = Version,
                AutoStartHolochainConductor = true,
                AutoShutdownHolochainConductor = true,
                AutoDownloadConductor = true,
                SecondsToWaitForHolochainConductorToStart = 60,
                LogToConsole = false,
                LogToFile = false
            });
            string problem;
            try
            {
                var connected = await _admin.ConnectAsync(AdminUri);
                problem = connected is { IsError: false, IsConnected: true } ? null : connected?.Message ?? "no answer";
            }
            catch (HoloNETException ex) { problem = ex.Message; }
            if (problem != null) throw new InvalidOperationException($"The sandbox's Holochain conductor did not start: {problem}{Environment.NewLine}What it said: {_admin.Output}");
            _ = LimitMemoryAsync(_admin);
        }

        // Over the limit the conductor is stopped, rather than the whole service by the host. The next use starts a fresh one (OnDemand.cs).
        private async Task LimitMemoryAsync(Admin admin)
        {
            while (ReferenceEquals(_admin, admin) && OperatingSystem.IsLinux())
            {
                ForEachProcess((process, folder) =>
                {
                    long used = AnonymousMemoryMb(File.ReadAllText(Path.Combine(folder, "status")));
                    if (process.ProcessName != "holochain" || used <= memoryLimitMb) return;
                    Console.Error.WriteLine($"The sandbox's conductor uses {used} MB, over its limit of {memoryLimitMb} MB, so it is stopped.");
                    process.Kill();
                });
                await Task.Delay(2000);
            }
        }

        /// <summary>The memory Linux cannot take back, from /proc/[pid]/status. Not the file cache.</summary>
        internal static long AnonymousMemoryMb(string status)
        {
            string line = status.Split('\n').FirstOrDefault(l => l.StartsWith("RssAnon:", StringComparison.Ordinal));
            return line == null ? 0 : long.Parse(new string(line.Where(char.IsAsciiDigit).ToArray())) / 1024;
        }

        public async Task StopAsync()
        {
            if (!IsOwned) return;
            if (_admin != null) await Demos.TryAsync("stop the conductor", () => _admin.DisconnectAsync());
            _admin = null;
            _relay?.Stop();
            _relay = null;
            RemoveProcesses();
            if (_state != null && Directory.Exists(_state))
                try { Directory.Delete(_state, true); }
                catch (IOException ex) { Console.Error.WriteLine("The conductor's files are left for the next start to delete: " + ex.Message); }
        }

        private sealed class Admin(HoloNETDNA dna) : HoloNETClientAdmin(dna) { public string Output => GetConductorOutput(); }

        // Agents send each other signals through a relay, even on one conductor. This one is on the same host, so nothing a visitor saves can leave it;
        // plain text is only allowed because of that.
        internal static string Configuration(string state, int port, string relayUrl) => $"""
            tracing_override: "warn"
            data_root_path: '{state}'
            keystore:
              type: lair_server_in_proc
            admin_interfaces:
              - driver:
                  type: websocket
                  port: {port}
                  danger_bind_addr: 127.0.0.1
                  allowed_origins: "*"
            network:
              bootstrap_url: {relayUrl}
              relay_url: {relayUrl}
              advanced:
                irohTransport:
                  relayAllowPlainText: true
            """;

        // If the service was killed, its conductor can outlive it. Every conductor and relay started here has its state folder on its command line.
        // Called when stopping too, so it never counts as stopped while one is still running.
        private void RemoveProcesses() => ForEachProcess((process, _) => { process.Kill(); process.WaitForExit(5000); });

        private void ForEachProcess(Action<Process, string> action)
        {
            if (OperatingSystem.IsLinux())
                foreach (string folder in Directory.GetDirectories("/proc").Where(d => int.TryParse(Path.GetFileName(d), out _)))
                    try
                    {
                        string[] command = File.ReadAllText(Path.Combine(folder, "cmdline")).Split('\0');
                        if (Path.GetFileName(command[0]) is "holochain" or LocalRelay.Program && command.Any(a => a.StartsWith(stateRoot + "/", StringComparison.Ordinal)))
                            using (var process = Process.GetProcessById(int.Parse(Path.GetFileName(folder)))) action(process, folder);
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException) { /* It has already exited, or belongs to someone else. */ }
        }

        private static bool IsListening(int port)
        {
            using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try { socket.Connect(IPAddress.Loopback, port); return true; }
            catch (SocketException) { return false; }
        }

        internal static int FreePort()
        {
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }
    }
}
