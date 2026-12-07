// Every Holochain app the sandbox puts on its conductor. The conductor may be the sandbox's own or one it shares (the WEB4 API's), so each app
// has a name starting with "sbx-", its own agent, and a network seed made up at start: no one without the seed is on the same Holochain network.
// They are all removed when the sandbox starts and stops. Nothing else on the conductor is touched.
// Demos and players borrow agents and give them back. The conductor does not give back all the memory of an app that has been removed, so a new agent
// for every player would use more and more of it.
using System.Collections.Concurrent;
using NextGenSoftware.Holochain.HoloNET.API;
using NextGenSoftware.Holochain.HoloNET.Client;
using NextGenSoftware.Holochain.HoloNET.Client.Data.Admin.Requests.Objects;

namespace HoloNETSandbox
{
    public sealed record SandboxAgent(string AppId, InstallEnableSignAttachAndConnectToHappEventArgs App);

    public sealed class SandboxApps
    {
        public const string Prefix = "sbx-", ApiAppId = Prefix + "api";
        private readonly Func<string> _adminUri;
        private readonly string _happPath;
        private readonly string _seed = "holonet-sandbox-" + Guid.NewGuid().ToString("N");

        /// <summary>Different each time the apps are installed, so another program can tell when its connection to them is out of date.</summary>
        public string Instance => $"{_seed}-{_conductor}";

        private readonly SemaphoreSlim _installing = new(1, 1);       // two installs at once can fail with "database is locked"
        private readonly ConcurrentBag<SandboxAgent> _free = new();
        private int _made, _conductor;

        /// <summary>The app the HoloNET API uses, for calls of our own on it.</summary>
        public InstallEnableSignAttachAndConnectToHappEventArgs Api { get; private set; }

        public SandboxApps(Func<string> adminUri, string happPath) { _adminUri = adminUri; _happPath = happPath; }

        public async Task<HoloNETClientAdmin> ConnectAsync()
        {
            var admin = new HoloNETClientAdmin(new HoloNETDNA
            {
                LogToConsole = false, LogToFile = false, HolochainConductorAdminURI = _adminUri(),
                AutoStartHolochainConductor = false, AutoShutdownHolochainConductor = false
            });
            var connected = await admin.ConnectAsync(_adminUri());
            return connected.IsConnected ? admin : throw new InvalidOperationException("Could not connect to the conductor: " + connected.Message);
        }

        /// <summary>Installs the hApp for a new agent and connects to it.</summary>
        public async Task<InstallEnableSignAttachAndConnectToHappEventArgs> InstallAsync(HoloNETClientAdmin admin, string appId)
        {
            if (!appId.StartsWith(Prefix, StringComparison.Ordinal)) throw new ArgumentException("Sandbox apps start with " + Prefix, nameof(appId));
            await _installing.WaitAsync();
            try { return await InstallNowAsync(admin, appId); }
            finally { _installing.Release(); }
        }

        /// <summary>An agent nobody else is using, with its app connected. Give it back with <see cref="Return"/>, still connected: connecting again
        /// would leave the conductor listening on one more port each time.</summary>
        public async Task<SandboxAgent> BorrowAsync(HoloNETClientAdmin admin, CancellationToken token = default)
        {
            var borrowing = BorrowNowAsync(admin);
            try { return await borrowing.WaitAsync(token); }
            catch (OperationCanceledException)
            {
                _ = borrowing.ContinueWith(b => { if (b.IsCompletedSuccessfully) Return(b.Result); else _ = b.Exception; }, TaskScheduler.Default);
                throw;
            }
        }

        public void Return(SandboxAgent agent)
        {
            if (agent.AppId.StartsWith(AgentPrefix, StringComparison.Ordinal)) _free.Add(agent);      // not one from a conductor that has been replaced
        }

        private string AgentPrefix => $"{Prefix}agent-{_conductor}-";

        private async Task<SandboxAgent> BorrowNowAsync(HoloNETClientAdmin admin)
        {
            if (!_free.TryTake(out var agent))
            {
                string appId = AgentPrefix + Interlocked.Increment(ref _made);
                return new SandboxAgent(appId, await InstallAsync(admin, appId));
            }
            if (agent.App.HoloNETClientAppAgent.State == System.Net.WebSockets.WebSocketState.Open) return agent;
            await _installing.WaitAsync();
            try { return agent with { App = await ConnectAsync(admin, agent.AppId) }; }
            catch { Return(agent); throw; }
            finally { _installing.Release(); }
        }

        private async Task<InstallEnableSignAttachAndConnectToHappEventArgs> InstallNowAsync(HoloNETClientAdmin admin, string appId)
        {
            var key = await admin.GenerateAgentPubKeyAsync();
            if (key.IsError) throw new InvalidOperationException("Could not create a Holochain agent: " + key.Message);
            var app = await WhenNotLockedAsync(() => admin.InstallAppAsync(appId, _happPath, key.AgentPubKey, network_seed: _seed), a => a.IsError ? a.Message : null);
            if (app.IsError) throw new InvalidOperationException("Could not install the hApp: " + app.Message);
            return await ConnectAsync(admin, appId);
        }

        private async Task<InstallEnableSignAttachAndConnectToHappEventArgs> ConnectAsync(HoloNETClientAdmin admin, string appId)
        {
            var ready = await WhenNotLockedAsync(() => admin.InstallEnableSignAttachAndConnectToHappAsync(appId, _happPath, "oasis", uninstallhAppIfAlreadyInstalled: false, log: false),
                r => r.IsAppConnected ? null : r.Message);
            return ready.IsAppConnected ? ready : throw new InvalidOperationException("Could not connect to the hApp: " + ready.Message);
        }

        private static bool IsLocked(string problem) => problem?.Contains("database is locked", StringComparison.Ordinal) == true;

        /// <summary>SQLite's codes 5 and 517: the conductor was writing something else when this change was made, so the change was undone and has to be made
        /// again. Holochain 0.7.1 reports that instead of doing it. Any other error is returned at once.</summary>
        internal static async Task<T> WhenNotLockedAsync<T>(Func<Task<T>> change, Func<T, string> problem, int waitMs = 100)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    var result = await change();
                    if (attempt == 6 || !IsLocked(problem(result))) return result;
                }
                catch (HoloNETException ex) when (attempt < 6 && IsLocked(ex.ToString())) { }      // HoloNET returns some errors and throws others
                Console.WriteLine($"The conductor's database was locked (attempt {attempt}).");
                await Task.Delay(waitMs * attempt);
            }
        }

        /// <summary>Removes what an earlier run left behind and gives the HoloNET API its app.</summary>
        public async Task StartAsync()
        {
            var admin = await ConnectAsync();
            try
            {
                await RemoveAllAsync(admin);
                _conductor++;
                _free.Clear();
                Api = await InstallAsync(admin, ApiAppId);
                await HoloNETAPI.UseAppClientAsync(Api.HoloNETClientAppAgent);
            }
            finally { await admin.DisconnectAsync(); }
        }

        /// <summary>Lets go of the conductor and forgets what was on it, because the next one is empty.</summary>
        public static async Task DisconnectAsync()
        {
            await HoloNETAPI.ShutdownAsync();
            HoloNETAPI.Data.Clear();
            HoloNETAPI.Objects.Clear();
            HoloNETAPIDNAManager.HoloNETAPIDNA = new HoloNETAPIDNA();
        }

        public async Task StopAsync()
        {
            await DisconnectAsync();
            var admin = await ConnectAsync();
            try { await RemoveAllAsync(admin); }
            finally { await admin.DisconnectAsync(); }
        }

        private static async Task RemoveAllAsync(HoloNETClientAdmin admin)
        {
            var listed = await admin.ListAppsAsync(AppStatusFilter.All);
            if (listed.IsError) throw new InvalidOperationException("Could not list the conductor's apps: " + listed.Message);
            foreach (string appId in listed.Apps.Select(a => a.installed_app_id).Where(id => id.StartsWith(Prefix, StringComparison.Ordinal)).ToArray())
            {
                var removed = await admin.UninstallAppAsync(appId);
                if (removed.IsError) throw new InvalidOperationException($"Could not remove {appId}: {removed.Message}");
            }
        }
    }
}
