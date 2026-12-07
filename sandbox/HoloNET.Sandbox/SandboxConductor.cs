// The sandbox's own Holochain conductor: a fresh one each start, reachable only from this computer and joined to no public network.
// Set HOLONET_ADMIN_URI to use a conductor you run yourself instead.
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using NextGenSoftware.Holochain.HoloNET.Client;

namespace HoloNETSandbox
{
    public sealed class SandboxConductor
    {
        public const string Version = "0.7.1";
        private Admin _admin;
        private string _state;

        public string AdminUri { get; private set; }
        public bool IsOwned => _state != null;

        public async Task StartAsync(string externalAdminUri, string stateRoot)
        {
            if (!string.IsNullOrEmpty(externalAdminUri)) { AdminUri = externalAdminUri; return; }

            RemoveLeftovers(stateRoot);
            _state = Path.Combine(stateRoot, Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_state);
            int port = FreePort();
            AdminUri = $"ws://127.0.0.1:{port}";
            string config = Path.Combine(_state, "conductor-config.yaml");
            await File.WriteAllTextAsync(config, Configuration(_state, port));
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
        }

        public async Task StopAsync()
        {
            if (_admin != null) await _admin.DisconnectAsync();
            _admin = null;
            if (_state != null && Directory.Exists(_state))
                try { Directory.Delete(_state, true); }
                catch (IOException ex) { Console.Error.WriteLine("The conductor's files are left for the next start to delete: " + ex.Message); }
        }

        private sealed class Admin(HoloNETDNA dna) : HoloNETClientAdmin(dna) { public string Output => GetConductorOutput(); }

        // Both network addresses are closed local ports (https, because Holochain refuses a plain-text relay): agents on this conductor find each other inside it, and nothing a visitor saves can leave the host.
        internal static string Configuration(string state, int port) => $"""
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
              bootstrap_url: https://127.0.0.1:9/
              relay_url: https://127.0.0.1:9/
            """;

        // If the service was killed, its conductor can outlive it. Every conductor started here has its state folder on its command line.
        private static void RemoveLeftovers(string stateRoot)
        {
            if (OperatingSystem.IsLinux())
                foreach (string folder in Directory.GetDirectories("/proc").Where(d => int.TryParse(Path.GetFileName(d), out _)))
                    try
                    {
                        string[] command = File.ReadAllText(Path.Combine(folder, "cmdline")).Split('\0');
                        if (Path.GetFileName(command[0]) == "holochain" && command.Any(a => a.StartsWith(stateRoot + "/", StringComparison.Ordinal)))
                            using (var process = Process.GetProcessById(int.Parse(Path.GetFileName(folder)))) { process.Kill(); process.WaitForExit(5000); }
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException) { /* It has already exited, or belongs to someone else. */ }
            if (Directory.Exists(stateRoot)) Directory.Delete(stateRoot, true);
        }

        private static int FreePort()
        {
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }
    }
}
