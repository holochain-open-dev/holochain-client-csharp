// Every Holochain app the sandbox puts on its conductor. The conductor may be the sandbox's own or one it shares (the WEB4 API's), so each app
// has a name starting with "sbx-", its own agent, and a network seed made up at start: no one without the seed is on the same Holochain network.
// They are all removed when the sandbox starts and stops. Nothing else on the conductor is touched.
using NextGenSoftware.Holochain.HoloNET.API;
using NextGenSoftware.Holochain.HoloNET.Client;
using NextGenSoftware.Holochain.HoloNET.Client.Data.Admin.Requests.Objects;

namespace HoloNETSandbox
{
    public sealed class SandboxApps
    {
        public const string Prefix = "sbx-";
        private readonly Func<string> _adminUri;
        private readonly string _happPath;
        private readonly string _seed = "holonet-sandbox-" + Guid.NewGuid().ToString("N");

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
            var key = await admin.GenerateAgentPubKeyAsync();
            if (key.IsError) throw new InvalidOperationException("Could not create a Holochain agent: " + key.Message);
            var app = await admin.InstallAppAsync(appId, _happPath, key.AgentPubKey, network_seed: _seed);
            if (app.IsError) throw new InvalidOperationException("Could not install the hApp: " + app.Message);
            var ready = await admin.InstallEnableSignAttachAndConnectToHappAsync(appId, _happPath, "oasis", uninstallhAppIfAlreadyInstalled: false, log: false);
            return ready.IsAppConnected ? ready : throw new InvalidOperationException("Could not connect to the hApp: " + ready.Message);
        }

        /// <summary>Removes what an earlier run left behind and gives the HoloNET API its app.</summary>
        public async Task StartAsync()
        {
            var admin = await ConnectAsync();
            try
            {
                await RemoveAllAsync(admin);
                await HoloNETAPI.UseAppClientAsync((await InstallAsync(admin, Prefix + "api")).HoloNETClientAppAgent);
            }
            finally { await admin.DisconnectAsync(); }
        }

        public async Task StopAsync()
        {
            await HoloNETAPI.ShutdownAsync();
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
