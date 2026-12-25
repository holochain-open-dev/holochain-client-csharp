// What the endpoints do: visitors' private keys, the shared board, the demos and the HyperNET runs, on one conductor.
using System.Collections.Concurrent;
using NextGenSoftware.Holochain.HoloNET.API;

namespace HoloNETSandbox
{
    /// <summary>An answer the visitor should see as an error, with its HTTP status.</summary>
    public sealed class SandboxException : Exception
    {
        public SandboxException(int status, string message) : base(message) => Status = status;
        public int Status { get; }
    }

    public sealed class SandboxService
    {
        private const string Board = "sandbox-board";
        private static readonly TimeSpan CallTimeout = TimeSpan.FromSeconds(30);
        private readonly SemaphoreSlim _api = new(1, 1);     // the HoloNET API is one static client: one call at a time
        private readonly SemaphoreSlim _demos;
        private readonly ConcurrentDictionary<string, SandboxSession> _sessions = new();
        private readonly ConcurrentDictionary<string, HyperNETRun> _runs = new();
        private readonly SandboxApps _apps;
        private readonly Func<HostInfo> _host;
        private readonly Func<Task<IDisposable>> _use;

        /// <param name="use">Starts the conductor if it is stopped, and keeps it running until the answer is disposed.</param>
        /// <param name="demosAtOnce">Each place can need an agent for every player, and every agent takes about 100 MB of the conductor's memory.</param>
        public SandboxService(SandboxApps apps, Func<HostInfo> host, Func<Task<IDisposable>> use, int demosAtOnce = SandboxRules.MaxDemosAtOnce)
        {
            _apps = apps; _host = host; _use = use;
            _demos = new(demosAtOnce, demosAtOnce);
        }

        public int Sessions => _sessions.Count;

        // ---- visitors --------------------------------------------------------------------------------------------------------
        public void Open(string visitor)
        {
            if (!SandboxRules.IsVisitor(visitor)) throw new SandboxException(401, "Start a sandbox session first.");
            if (!_sessions.ContainsKey(visitor) && _sessions.Count >= SandboxRules.MaxSessions)
                throw new SandboxException(503, "The sandbox is busy. Try again in a few minutes.");
            _sessions.GetOrAdd(visitor, _ => new SandboxSession()).LastUsed = DateTime.UtcNow;
        }

        public bool IsOpen(string visitor) => visitor != null && _sessions.ContainsKey(visitor);

        private SandboxSession Session(string visitor) =>
            visitor != null && _sessions.TryGetValue(visitor, out var session) ? session : throw new SandboxException(401, "Your sandbox session has ended. Start a new one.");

        private async Task<IDisposable> UseConductorAsync()
        {
            try { return await _use(); }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                throw new SandboxException(503, "The sandbox's Holochain conductor did not start. Try again in a minute.");
            }
        }

        private async Task<T> UseApiAsync<T>(Func<Task<T>> operation)
        {
            using var conductor = await UseConductorAsync();
            return await CallAsync(operation);
        }

        /// <summary>Runs one HoloNET API operation at a time, and never waits for ever on a conductor that has stopped answering. It does not start one.</summary>
        internal async Task<T> CallAsync<T>(Func<Task<T>> operation)
        {
            if (!await _api.WaitAsync(CallTimeout)) throw new SandboxException(503, "The sandbox's conductor is busy. Try again in a moment.");
            Volatile.Write(ref _callBegan, Environment.TickCount64);
            Task<T> work;
            try { work = operation(); }
            catch { _api.Release(); throw; }
            _ = work.ContinueWith(t => { _ = t.Exception; _api.Release(); }, TaskScheduler.Default);   // only when the call has really ended
            try { return await work.WaitAsync(CallTimeout); }
            catch (TimeoutException) { throw new SandboxException(504, "The sandbox's conductor did not answer in time."); }
        }

        private long _callBegan;

        /// <summary>A real call through the conductor. Throws if it fails. It does not count as use.</summary>
        public Task PingAsync()
        {
            // While another call is on its way (some take many seconds) the conductor is busy, not broken, so the ping does not queue behind it.
            // One that has been on its way for longer than any call may take is a problem, and the ping then reports it.
            if (_api.CurrentCount == 0 && Environment.TickCount64 - Volatile.Read(ref _callBegan) < CallTimeout.TotalMilliseconds) return Task.CompletedTask;
            return CallAsync(async () =>
            {
                var answer = await HoloNETAPI.ExistsAsync("sandbox-ping");
                return answer.IsSuccess ? true : throw new SandboxException(503, "The conductor did not answer: " + answer.Message);
            });
        }

        // ---- a visitor's own keys (the visitor's id is part of every stored key) -------------------------------------------------
        public Task<List<object>> ListAsync(string visitor)
        {
            var session = Session(visitor);
            return ReadAsync(async () =>
            {
                var items = new List<object>();
                await EachAsync(session.Keys.OrderBy(k => k, StringComparer.Ordinal).ToArray(), async key =>
                {
                    if (!session.Keys.Contains(key)) return;       // deleted while the list was being read
                    var loaded = await HoloNETAPI.LoadDataAsync(visitor + "-" + key, useCache: false);     // from Holochain, not HoloNET's memory
                    if (!loaded.IsSuccess) throw new SandboxException(502, $"Could not load '{key}': {loaded.Message}");
                    items.Add(new { key, value = loaded.Result });
                });
                return items;
            });
        }

        private async Task<T> ReadAsync<T>(Func<Task<T>> read)
        {
            using var conductor = await UseConductorAsync();
            return await read();
        }

        /// <summary>
        /// Reads items one call each, so a save or delete can get in between them: a long list read as a single call made
        /// everything else wait for all of it.
        /// </summary>
        internal async Task EachAsync<T>(IEnumerable<T> items, Func<T, Task> read)
        {
            foreach (T item in items) await CallAsync(async () => { await read(item); return true; });
        }

        public Task<string> SaveAsync(string visitor, string key, string value)
        {
            var session = Session(visitor);
            return UseApiAsync(async () =>
            {
                string problem = SandboxRules.CheckSave(key, value, !session.Keys.Contains(key ?? ""), session.Keys.Count);
                if (problem != null) throw new SandboxException(400, problem);
                session.Keys.Add(key);       // before the save, so a save with an unknown outcome is still cleaned up
                var saved = await HoloNETAPI.SaveDataAsync(visitor + "-" + key, value ?? "");
                return saved.IsSuccess ? key : throw new SandboxException(502, "Holochain did not save it: " + saved.Message);
            });
        }

        public Task<string> DeleteAsync(string visitor, string key)
        {
            var session = Session(visitor);
            return UseApiAsync(() => DeleteAsync(visitor, session, key));
        }

        private static async Task<string> DeleteAsync(string visitor, SandboxSession session, string key)
        {
            if (!session.Keys.Contains(key ?? "")) throw new SandboxException(404, "No such key.");
            var deleted = await HoloNETAPI.DeleteDataAsync(visitor + "-" + key);
            if (!deleted.IsSuccess) throw new SandboxException(502, "Holochain did not delete it: " + deleted.Message);
            session.Keys.Remove(key);
            return key;
        }

        // ---- the shared board --------------------------------------------------------------------------------------------------
        // A message's key is never written twice, so what was read once is kept: without this every read of a full board made
        // 21 conductor calls, one after another, and took over 30 seconds on the dev service (25 December 2026).
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, (string Name, string Text)> _posts = new();

        public Task<List<object>> ReadBoardAsync() => ReadAsync(async () =>
        {
            var messages = new List<object>();
            var keys = await CallAsync(BoardKeysAsync);
            var shown = keys.OrderByDescending(k => k, StringComparer.Ordinal).Take(20).ToList();
            await EachAsync(shown.Where(key => !_posts.ContainsKey(key)), async key =>
            {
                var loaded = await HoloNETAPI.LoadSharedDataAsync(Board, key);
                if (loaded.Result == null) return;       // trimmed from the board while it was being read
                _posts[key] = SandboxRules.ReadPost(loaded.Result);
            });
            foreach (var key in _posts.Keys.Except(keys)) _posts.TryRemove(key, out _);       // no longer on the board
            foreach (var key in shown)
                if (_posts.TryGetValue(key, out var post)) messages.Add(new { id = key, name = post.Name, text = post.Text });
            return messages;
        });

        public Task<string> PostAsync(string visitor, string name, string text)
        {
            Session(visitor);
            if (SandboxRules.CleanPost(name, text) is not { } post) throw new SandboxException(400, $"A message is 1 to {SandboxRules.MaxBoardText} characters.");
            return UseApiAsync(async () =>
            {
                string key = DateTime.UtcNow.Ticks.ToString("D19") + "-" + Guid.NewGuid().ToString("N")[..4];
                var saved = await HoloNETAPI.SaveSharedDataAsync(Board, key, post.Name + "|" + post.Text);
                if (!saved.IsSuccess) throw new SandboxException(502, "Holochain did not save it: " + saved.Message);
                _posts[key] = SandboxRules.ReadPost(post.Name + "|" + post.Text);
                var keys = await BoardKeysAsync();
                foreach (string old in keys.OrderBy(k => k, StringComparer.Ordinal).Take(Math.Max(0, keys.Count - SandboxRules.MaxBoardMessages)))
                    await HoloNETAPI.DeleteSharedDataAsync(Board, old);
                return key;
            });
        }

        private static async Task<List<string>> BoardKeysAsync()
        {
            var keys = await HoloNETAPI.ListSharedKeysAsync(Board);
            return keys.IsSuccess ? keys.Result?.ToList() ?? new List<string>() : throw new SandboxException(502, "Could not read the board: " + keys.Message);
        }

        // ---- one record for another program to read ---------------------------------------------------------------------------------
        /// <summary>
        /// Saves a holon with HoloNET and says where it is, so that another program on the same conductor (WEB4) can read it back itself.
        /// The first time WEB4 reads from an app, it grants itself a capability, and that grant is written to the sandbox agent's own source
        /// chain. Anything else written to that chain meanwhile makes the conductor refuse one of the two ("the source chain head has moved").
        /// So with <paramref name="holdForReader"/> the sandbox keeps its one place for calls until the reader ends the hold, or
        /// <see cref="ReaderHold"/> has passed.
        /// </summary>
        public async Task<object> SaveRecordAsync(string visitor, string text, bool holdForReader = false)
        {
            Session(visitor);
            if (SandboxRules.CleanPost("record", text) is not { } record) throw new SandboxException(400, $"A record's text is 1 to {SandboxRules.MaxBoardText} characters.");
            if (!holdForReader) return await UseApiAsync<object>(() => CreateRecordAsync(record.Text, null));

            var conductor = await UseConductorAsync();
            if (!await _api.WaitAsync(CallTimeout)) { conductor.Dispose(); throw new SandboxException(503, "The sandbox's conductor is busy. Try again in a moment."); }
            string hold = Guid.NewGuid().ToString("N");
            int ended = 0;
            void End()
            {
                if (Interlocked.Exchange(ref ended, 1) != 0) return;
                _holds.TryRemove(hold, out _);
                _api.Release();
                conductor.Dispose();
            }
            Task<object> work;
            try { work = CreateRecordAsync(record.Text, hold); }
            catch { End(); throw; }
            try
            {
                object answer = await work.WaitAsync(CallTimeout);
                _holds[hold] = (visitor, End);
                _ = Task.Delay(ReaderHold).ContinueWith(_ => End(), TaskScheduler.Default);       // a reader that never answers
                return answer;
            }
            catch (TimeoutException)
            {
                _ = work.ContinueWith(_ => End(), TaskScheduler.Default);       // only when the call has really ended
                throw new SandboxException(504, "The sandbox's conductor did not answer in time.");
            }
            catch { End(); throw; }
        }

        /// <summary>Ends a hold that <see cref="SaveRecordAsync"/> started for this visitor. False if there is none (it may have run out).</summary>
        public bool EndHold(string visitor, string hold)
        {
            if (hold == null || !_holds.TryGetValue(hold, out var held) || held.Visitor != visitor) return false;
            held.End();
            return true;
        }

        /// <summary>How long a record's reader may keep the sandbox's place for calls. WEB4's first read, grant included, takes well under a second.</summary>
        public static readonly TimeSpan ReaderHold = TimeSpan.FromSeconds(10);
        private readonly ConcurrentDictionary<string, (string Visitor, Action End)> _holds = new();

        private async Task<object> CreateRecordAsync(string text, string hold)
        {
            string id = Guid.NewGuid().ToString();
            var saved = await _apps.Api.HoloNETClientAppAgent.CallZomeFunctionAsync("oasis", "create_entry_holon",
                new Dictionary<string, object> { ["id"] = id, ["name"] = "HoloNET sandbox record", ["description"] = text });
            if (saved.IsError || saved.Records.Count == 0) throw new SandboxException(502, "Holochain did not save it: " + saved.Message);
            return new { id, appId = SandboxApps.ApiAppId, instance = _apps.Instance, actionHash = saved.Records[0].ActionHash, text, hold };
        }

        // ---- demos and HyperNET runs: both install apps on the conductor, so they share the same few places -----------------------
        public Task<string> RunDemoAsync(string visitor, string name)
        {
            Session(visitor);
            if (!Demos.Names.Contains(name)) throw new SandboxException(404, "Unknown demo.");
            // The API demo uses the one API client too, so it takes its turn with the visitors' own calls.
            return InAPlaceAsync(() => name == "api" ? UseApiAsync(() => Demos.RunAsync(name, _apps)) : Demos.RunAsync(name, _apps));
        }

        public Task<object> CompareAsync(string visitor, int runs)
        {
            Session(visitor);
            if (runs is < Comparison.MinRuns or > Comparison.MaxRuns) throw new SandboxException(400, $"Choose {Comparison.MinRuns} to {Comparison.MaxRuns} runs.");
            return InAPlaceAsync(() => Comparison.RunAsync(runs, _host(), UseApiAsync));
        }

        private async Task<T> InAPlaceAsync<T>(Func<Task<T>> operation)
        {
            if (!await _demos.WaitAsync(PlaceWait)) throw new SandboxException(429, Busy);
            Task<T> work = Task.Run(async () => { using (await UseConductorAsync()) return await operation(); });
            _ = work.ContinueWith(t => { _ = t.Exception; _demos.Release(); }, TaskScheduler.Default);       // a slow demo keeps its place until it ends
            try { return await work.WaitAsync(TimeSpan.FromSeconds(SandboxRules.DemoSeconds + SandboxRules.StartSeconds)); }
            catch (TimeoutException) { throw new SandboxException(504, "The demo took too long."); }
            catch (Exception ex) when (ex is not SandboxException) { throw new SandboxException(502, ex.Message); }
        }

        private static readonly TimeSpan PlaceWait = TimeSpan.FromSeconds(20);       // a HyperNET run takes about 8 seconds, so most visitors get the next place
        private const string Busy = "Every place for a demo is taken. Try again in a moment.";

        public async Task<HyperNETRun> StartRunAsync(string visitor, int players)
        {
            Session(visitor);
            if (players is < SandboxRules.MinPlayers or > SandboxRules.MaxPlayers)
                throw new SandboxException(400, $"Choose {SandboxRules.MinPlayers} to {SandboxRules.MaxPlayers} players.");
            if (!await _demos.WaitAsync(PlaceWait)) throw new SandboxException(429, Busy);
            IDisposable conductor;
            try { conductor = await UseConductorAsync(); }
            catch { _demos.Release(); throw; }
            var run = new HyperNETRun(visitor, players, _host());
            _runs[run.Id] = run;
            _ = Task.Run(async () =>
            {
                try
                {
                    using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(SandboxRules.DemoSeconds));
                    await run.RunAsync(_apps, limit.Token);
                }
                finally { conductor.Dispose(); _demos.Release(); }
            });
            return run;
        }

        /// <summary>Only the visitor who started a run can watch it.</summary>
        public HyperNETRun FindRun(string visitor, string id) =>
            id != null && _runs.TryGetValue(id, out var run) && run.Visitor == visitor ? run : throw new SandboxException(404, "No such run.");

        /// <summary>The conductor has stopped and everything on it has been deleted. Visitors keep their session, which is empty now.</summary>
        public void Emptied()
        {
            foreach (var session in _sessions.Values) session.Keys.Clear();
        }

        // ---- clean-up ------------------------------------------------------------------------------------------------------------
        public async Task SweepAsync(DateTime now)
        {
            foreach (var (id, run) in _runs)
                if (run.State is "finished" or "failed" && now - run.Created > TimeSpan.FromMinutes(10)) _runs.TryRemove(id, out _);

            foreach (var (visitor, session) in _sessions)
            {
                if (now - session.LastUsed < TimeSpan.FromMinutes(SandboxRules.SessionIdleMinutes)) continue;
                try
                {
                    foreach (string key in session.Keys.ToArray()) await CallAsync(() => DeleteAsync(visitor, session, key));
                    _sessions.TryRemove(visitor, out _);
                }
                catch (SandboxException ex) { Console.Error.WriteLine("Sandbox clean-up will be retried: " + ex.Message); }   // the session is kept, so its keys are not forgotten
            }
        }
    }
}
