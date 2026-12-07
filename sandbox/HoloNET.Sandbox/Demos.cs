// The three text demos the sandbox page can run, one each for the HoloNET API, Client and ORM (HyperNET has its own live view: HyperNETRun.cs). They are the same code the dotnet new templates use (templates/shared/HoloNETDemo.cs),
// run on the sandbox's conductor, and return the text the page shows. Nothing a visitor sends is ever executed: a demo is chosen by name only.
using System.Text;
using NextGenSoftware.Holochain.HoloNET.API;
using NextGenSoftware.Holochain.HoloNET.Client;
using NextGenSoftware.Holochain.HoloNET.Client.Interfaces;
using NextGenSoftware.Holochain.HoloNET.ORM.Entries;

namespace HoloNETSandbox
{
    public class Avatar : HoloNETEntryBase
    {
        public Avatar(IHoloNETClientAppBase client) : base("oasis", "get_entry_avatar", "create_entry_avatar", "update_entry_avatar", "delete_entry_avatar", client) { }

        [HolochainRustFieldName("id")] public string Id { get; set; }
        [HolochainRustFieldName("username")] public string Username { get; set; }
        [HolochainRustFieldName("email")] public string Email { get; set; }
        [HolochainRustFieldName("first_name")] public string FirstName { get; set; }
        [HolochainRustFieldName("karma")] public long Karma { get; set; }
    }

    public static class Demos
    {
        public static readonly string[] Names = { "api", "client", "orm" };

        public static string Code(string demo) => demo switch
        {
            "api" => "await HoloNETAPI.SaveDataAsync(\"greeting\", \"Hello, Holochain!\");\nstring greeting = (await HoloNETAPI.LoadDataAsync(\"greeting\")).Result;\nawait HoloNETAPI.SaveSharedDataAsync(\"leaderboard\", \"ada\", \"9001\");",
            "client" => "var admin = new HoloNETClientAdmin(dna);\nawait admin.ConnectAsync(adminUri);\nvar installed = await admin.InstallEnableSignAttachAndConnectToHappAsync(appId, happPath, \"oasis\");\nvar created = await installed.HoloNETClientAppAgent.CallZomeFunctionAsync(\"oasis\", \"create_entry_avatar\", new Dictionary<string, object> { [\"username\"] = \"ada\" });",
            "orm" => "var ada = new Avatar(client) { Username = \"ada\", FirstName = \"Ada\" };\nawait ada.SaveAsync();      // creates it\nada.FirstName = \"Grace\";   // change tracking\nawait ada.SaveAsync();      // updates it\nawait ada.DeleteAsync();",
            "hypernet" => "var session = new HyperNETSession(client, zone, \"Alice\", new HyperNETOptions());\nsession.OnMessage += (s, e) => Console.WriteLine(e.From.PlayerName);\nawait session.JoinAsync();\nawait session.SendAsync(\"chat\", bytes, HyperNETTarget.Zone);",
            _ => null
        };

        public static HoloNETDNA CreateDNA(string adminUri) => new HoloNETDNA
        {
            LogToConsole = false,
            HolochainConductorAdminURI = adminUri,
            AutoStartHolochainConductor = false,
            AutoShutdownHolochainConductor = false
        };

        public static async Task<string> RunAsync(string demo, string adminUri, string happPath)
        {
            switch (demo)
            {
                case "api": return await ApiAsync();
                case "client": return await ClientAsync(adminUri, happPath);
                case "orm": return await OrmAsync(adminUri, happPath);
                default: throw new ArgumentException("Unknown demo.", nameof(demo));
            }
        }

        // The API demo uses its own keys, separate from the visitors' keys (they are prefixed per session).
        private static async Task<string> ApiAsync()
        {
            var log = new StringBuilder();
            string key = "demo-" + Guid.NewGuid().ToString("N")[..6];
            var saved = await HoloNETAPI.SaveDataAsync(key + "-greeting", "Hello, Holochain!");
            if (!saved.IsSuccess) throw new InvalidOperationException("Save failed: " + saved.Message);
            log.AppendLine("greeting = " + (await HoloNETAPI.LoadDataAsync(key + "-greeting")).Result);
            await HoloNETAPI.SaveDataAsync(key + "-visits", 1);
            log.AppendLine("visits = " + (await HoloNETAPI.LoadDataAsync<int>(key + "-visits")).Result);
            await HoloNETAPI.SaveSharedDataAsync("sandbox-demo", key, "9001");
            log.AppendLine("shared score = " + (await HoloNETAPI.LoadSharedDataAsync<int>("sandbox-demo", key)).Result);
            var missing = await HoloNETAPI.LoadDataAsync(key + "-no-such-key");
            log.AppendLine("missing key: IsSuccess = " + missing.IsSuccess);
            await HoloNETAPI.DeleteDataAsync(key + "-greeting");
            await HoloNETAPI.DeleteDataAsync(key + "-visits");
            await HoloNETAPI.DeleteSharedDataAsync("sandbox-demo", key);
            return log.ToString();
        }

        private static async Task<string> ClientAsync(string adminUri, string happPath)
        {
            var log = new StringBuilder();
            HoloNETClientAdmin admin = null;
            string appId = null;
            try
            {
                admin = new HoloNETClientAdmin(CreateDNA(adminUri));
                var connected = await admin.ConnectAsync(adminUri);
                if (!connected.IsConnected) throw new InvalidOperationException("Could not connect to the conductor: " + connected.Message);
                log.AppendLine("Connected to the conductor.");
                appId = "sbx-client-" + Guid.NewGuid().ToString("N")[..6];
                var installed = await admin.InstallEnableSignAttachAndConnectToHappAsync(appId, happPath, "oasis");
                if (!installed.IsAppConnected) throw new InvalidOperationException("Could not install the hApp: " + installed.Message);
                log.AppendLine("Agent " + installed.AgentPubKey);
                var created = await installed.HoloNETClientAppAgent.CallZomeFunctionAsync("oasis", "create_entry_avatar", new Dictionary<string, object>
                {
                    ["id"] = Guid.NewGuid().ToString(), ["username"] = "ada", ["email"] = "ada@example.com", ["first_name"] = "Ada"
                });
                if (created.IsError) throw new InvalidOperationException("Zome call failed: " + created.Message);
                log.AppendLine("Created an avatar, ActionHash " + created.Records[0].ActionHash);
                await installed.HoloNETClientAppAgent.DisconnectAsync();
            }
            finally
            {
                if (admin != null)
                {
                    if (appId != null) await TryAsync("uninstall " + appId, () => admin.UninstallAppAsync(appId));
                    await TryAsync("disconnect", () => admin.DisconnectAsync());
                }
            }
            return log.ToString();
        }

        private static async Task<string> OrmAsync(string adminUri, string happPath)
        {
            var log = new StringBuilder();
            HoloNETClientAdmin admin = null;
            IHoloNETClientAppAgent client = null;
            string appId = null;
            try
            {
                admin = new HoloNETClientAdmin(CreateDNA(adminUri));
                var connected = await admin.ConnectAsync(adminUri);
                if (!connected.IsConnected) throw new InvalidOperationException("Could not connect to the conductor: " + connected.Message);
                appId = "sbx-orm-" + Guid.NewGuid().ToString("N")[..6];
                var installed = await admin.InstallEnableSignAttachAndConnectToHappAsync(appId, happPath, "oasis");
                if (!installed.IsAppConnected) throw new InvalidOperationException("Could not install the hApp: " + installed.Message);
                client = installed.HoloNETClientAppAgent;

                var ada = new Avatar(client) { Id = Guid.NewGuid().ToString(), Username = "ada", Email = "ada@example.com", FirstName = "Ada", Karma = 7 };
                var saved = await ada.SaveAsync();
                if (saved.IsError) throw new InvalidOperationException("Save failed: " + saved.Message);
                log.AppendLine("Saved " + ada.FirstName + ", ActionHash " + ada.ActionHash);
                var loaded = new Avatar(client);
                await loaded.LoadAsync(ada.ActionHash);
                loaded.FirstName = "Grace";
                log.AppendLine("Loaded " + loaded.Username + "; edited, changed? " + loaded.HasEntryChanged());
                var updated = await loaded.SaveAsync();
                if (updated.IsError) throw new InvalidOperationException("Update failed: " + updated.Message);
                var deleted = await loaded.DeleteAsync();
                if (deleted.IsError) throw new InvalidOperationException("Delete failed: " + deleted.Message);
                log.AppendLine("Updated and deleted.");
            }
            finally
            {
                if (client != null) await TryAsync("disconnect the app", () => client.DisconnectAsync());
                if (admin != null)
                {
                    if (appId != null) await TryAsync("uninstall " + appId, () => admin.UninstallAppAsync(appId));
                    await TryAsync("disconnect", () => admin.DisconnectAsync());
                }
            }
            return log.ToString();
        }

        /// <summary>Clean-up steps must all be tried, and a failed one must be seen in the log.</summary>
        internal static async Task TryAsync(string what, Func<Task> action, System.Action then = null)
        {
            try { await action().WaitAsync(TimeSpan.FromSeconds(15)); }
            catch (Exception ex) { Console.Error.WriteLine($"Sandbox clean-up: could not {what}: {ex.Message}"); }
            then?.Invoke();
        }
    }
}
