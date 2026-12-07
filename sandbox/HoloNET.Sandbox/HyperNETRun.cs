// One live HyperNET run: several players, each a separate Holochain agent, join a zone, move, message each other and leave.
// Every event and every time on the page comes from here as it happened. All the players run on the sandbox's own host, so the
// times are HyperNET and Holochain's own cost; they do not include the internet between real players.
using System.Diagnostics;
using System.Text;
using NextGenSoftware.Holochain.HoloNET.Client;
using NextGenSoftware.Holochain.HoloNET.Client.Interfaces;
using NextGenSoftware.Holochain.HoloNET.HyperNET;

namespace HoloNETSandbox
{
    public record RunEvent(int Seq, double T, string Type, string Player, string To = null, string Text = null, double? X = null, double? Y = null, double? Ms = null);

    public sealed class HyperNETRun
    {
        private static readonly string[] Names = { "Alice", "Bob", "Carol", "Dan", "Erin", "Frank" };
        private const int Steps = 60, StepMs = 100, WorldSize = 100;
        private readonly List<RunEvent> _events = new();
        private readonly List<double> _delivery = new(), _roundTrip = new();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private int _messagesExpected, _messagesReceived;

        public HyperNETRun(string visitor, int players) { Visitor = visitor; PlayerCount = players; }

        public string Id { get; } = Guid.NewGuid().ToString("N");
        public string Visitor { get; }
        public int PlayerCount { get; }
        public DateTime Created { get; } = DateTime.UtcNow;
        public string State { get; private set; } = "starting";   // starting, running, finished, failed
        public string Error { get; private set; }

        public object Snapshot(int after)
        {
            lock (_events) return new
            {
                id = Id, state = State, error = Error, worldSize = WorldSize, players = Names.Take(PlayerCount),
                events = _events.Skip(Math.Clamp(after, 0, _events.Count)).ToArray(),
                messages = new { expected = _messagesExpected, received = _messagesReceived },
                oneWay = LatencySummary.Of(_delivery), roundTrip = LatencySummary.Of(_roundTrip)
            };
        }

        private void Add(string type, string player, string to = null, string text = null, double? x = null, double? y = null, double? ms = null)
        {
            lock (_events) _events.Add(new RunEvent(_events.Count, Math.Round(_clock.Elapsed.TotalMilliseconds, 1), type, player, to, text, x, y, ms));
        }

        public async Task RunAsync(string adminUri, string happPath, CancellationToken token)
        {
            HoloNETClientAdmin admin = null;
            var appIds = new List<string>();
            var clients = new List<IHoloNETClientAppAgent>();
            var sessions = new List<HyperNETSession>();
            try
            {
                admin = new HoloNETClientAdmin(Demos.CreateDNA(adminUri));
                var connected = await admin.ConnectAsync(adminUri).WaitAsync(token);
                if (!connected.IsConnected) throw new InvalidOperationException("Could not connect to the conductor: " + connected.Message);

                string zone = "run-" + Id;
                foreach (string name in Names.Take(PlayerCount))
                {
                    string appId = "sbx-run-" + name.ToLowerInvariant() + "-" + Id[..8];
                    appIds.Add(appId);
                    var installed = await admin.InstallEnableSignAttachAndConnectToHappAsync(appId, happPath, "oasis").WaitAsync(token);
                    if (!installed.IsAppConnected) throw new InvalidOperationException($"Could not create {name}'s Holochain agent: {installed.Message}");
                    clients.Add(installed.HoloNETClientAppAgent);
                    sessions.Add(Listen(new HyperNETSession(installed.HoloNETClientAppAgent, zone, name, new HyperNETOptions { PeerRefreshInterval = TimeSpan.FromSeconds(1) })));
                    Add("agent", name, text: installed.AgentPubKey);
                }

                lock (_events) State = "running";
                foreach (var session in sessions)
                {
                    if (!await session.JoinAsync().WaitAsync(token)) throw new InvalidOperationException(session.PlayerName + " could not join the zone.");
                    Add("join", session.PlayerName);
                }
                var deadline = DateTime.UtcNow.AddSeconds(20);
                while (sessions.Any(s => s.Peers.Count < PlayerCount - 1))
                {
                    if (DateTime.UtcNow > deadline) throw new TimeoutException("The players did not all find each other.");
                    await Task.Delay(50, token);
                }

                for (int step = 0; step < Steps; step++)
                {
                    var due = _clock.ElapsedMilliseconds + StepMs;
                    await Task.WhenAll(sessions.Select((s, i) => s.UpdatePositionAsync(Position(i, step)))).WaitAsync(token);
                    var mine = Position(0, step);
                    Add("move", Names[0], Names[0], x: Math.Round(mine.X, 1), y: Math.Round(mine.Y, 1));
                    if (step % 10 == 5) await SayAsync(sessions[step / 10 % PlayerCount], step / 10, token);
                    if (step % 10 == 0) await PingAsync(sessions[step / 10 % PlayerCount], token);
                    int wait = (int)(due - _clock.ElapsedMilliseconds);
                    if (wait > 0) await Task.Delay(wait, token);
                }
                await Task.Delay(1000, token);   // the last messages and acknowledgements

                foreach (var session in sessions)
                {
                    await session.LeaveAsync().WaitAsync(token);
                    Add("leave", session.PlayerName);
                }
                await Task.Delay(300, token);
                lock (_events) State = "finished";
            }
            catch (Exception ex)
            {
                lock (_events) { State = "failed"; Error = ex is OperationCanceledException ? "The run took too long and was stopped." : ex.Message; }
            }
            finally
            {
                foreach (var session in sessions)
                    await Demos.TryAsync("leave the zone", () => session.IsJoined ? session.LeaveAsync() : Task.CompletedTask, session.Dispose);
                foreach (var client in clients) await Demos.TryAsync("disconnect a player", () => client.DisconnectAsync());
                if (admin != null)
                {
                    foreach (string id in appIds) await Demos.TryAsync("uninstall " + id, () => admin.UninstallAppAsync(id));
                    await Demos.TryAsync("disconnect", () => admin.DisconnectAsync());
                }
            }
        }

        private HyperNETSession Listen(HyperNETSession session)
        {
            string me = session.PlayerName;
            session.OnPeerJoined += (s, e) => Add("saw-join", me, e.Peer.PlayerName);
            session.OnPeerLeft += (s, e) => Add("saw-leave", me, e.Peer.PlayerName);
            // Alice's view is what the page draws: each position is where she was told the player is, when she was told.
            session.OnPeerMoved += (s, e) => { if (me == Names[0] && e.Peer.Position is { } p) Add("move", e.Peer.PlayerName, me, x: Math.Round(p.X, 1), y: Math.Round(p.Y, 1)); };
            session.OnMessage += (s, e) =>
            {
                // "ticks|text": sender and receiver share this process's clock, so this is a true one-way time.
                string[] parts = Encoding.UTF8.GetString(e.Payload).Split('|', 2);
                double ms = Stopwatch.GetElapsedTime(long.Parse(parts[0])).TotalMilliseconds;
                lock (_events) { _messagesReceived++; _delivery.Add(ms); }
                Add("message", e.From.PlayerName, me, parts[1], ms: Math.Round(ms, 2));
            };
            session.OnError += (s, e) => Add("error", me, text: e.Message);
            return session;
        }

        private async Task SayAsync(HyperNETSession from, int turn, CancellationToken token)
        {
            string[] lines = { "hello everyone", "this way", "wait for me", "found the gate", "nearly there", "good game" };
            byte[] payload = Encoding.UTF8.GetBytes(Stopwatch.GetTimestamp() + "|" + lines[turn % lines.Length]);
            int sent = await from.SendAsync("chat", payload, HyperNETTarget.Zone, reliable: true).WaitAsync(token);
            lock (_events) _messagesExpected += sent;
        }

        private async Task PingAsync(HyperNETSession from, CancellationToken token)
        {
            var peer = from.Peers.OrderBy(p => p.PlayerName).FirstOrDefault();
            double? ms = peer == null ? null : await from.PingAsync(peer.AgentPubKey, TimeSpan.FromSeconds(3)).WaitAsync(token);
            if (ms is { } value) lock (_events) _roundTrip.Add(value);
            Add("ping", from.PlayerName, peer?.PlayerName, ms == null ? "no answer" : null, ms: ms is { } v ? Math.Round(v, 2) : null);
        }

        // Each player circles the middle of the world at a different distance and speed.
        private static HyperNETVector3 Position(int player, int step)
        {
            double angle = player * Math.Tau / 6 + step * (0.05 + player * 0.01), radius = 18 + player * 5;
            return new HyperNETVector3((float)(WorldSize / 2 + radius * Math.Cos(angle)), (float)(WorldSize / 2 + radius * Math.Sin(angle)), 0);
        }
    }
}
