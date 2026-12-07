// Runs the sandbox's conductor only while someone is using it, so an idle sandbox costs almost nothing. The first visitor's action starts it, and it
// stops when nothing has used it for a while. Opening the page, asking for the status and the sandbox's own checks are not use.
namespace HoloNETSandbox
{
    public sealed class OnDemand
    {
        private readonly Func<Task> _start, _stop;
        private readonly Func<bool> _isAlive;
        private readonly TimeSpan? _idle;
        private readonly TimeProvider _time;
        private readonly SemaphoreSlim _gate = new(1, 1);       // one start or stop at a time
        private int _users;
        private long _lastUsed;
        private volatile string _state = "stopped";

        /// <param name="idle">How long without use before it stops. Null: it never stops for that reason.</param>
        public OnDemand(Func<Task> start, Func<Task> stop, Func<bool> isAlive, TimeSpan? idle, TimeProvider time = null)
        {
            _start = start; _stop = stop; _isAlive = isAlive; _idle = idle; _time = time ?? TimeProvider.System;
        }

        /// <summary>"stopped", "starting", "running" or "stopping".</summary>
        public string State => _state;

        /// <summary>How long the latest start took, or null before the first one.</summary>
        public double? LastStartSeconds { get; private set; }

        /// <summary>Starts it if it is not running, and keeps it running until the answer is disposed. Visitors who arrive together share one start.</summary>
        public async Task<IDisposable> UseAsync()
        {
            Interlocked.Increment(ref _users);
            try
            {
                await _gate.WaitAsync();
                try
                {
                    if (_state == "running" && !_isAlive())
                    {
                        Console.Error.WriteLine("The sandbox's conductor has gone. Starting a new one.");
                        await StopNowAsync();
                    }
                    if (_state != "running") await StartNowAsync();
                }
                finally { _gate.Release(); }
                return new Lease(this);
            }
            catch { Leave(); throw; }
        }

        /// <summary>Stops it if it has crashed, or if nobody is using it and nobody has for the idle time.</summary>
        public async Task SweepAsync()
        {
            await _gate.WaitAsync();
            try
            {
                if (_state != "running") return;
                bool unused = _idle != null && Volatile.Read(ref _users) == 0 && _time.GetElapsedTime(Volatile.Read(ref _lastUsed)) >= _idle;
                if (unused || !_isAlive()) await StopNowAsync();
            }
            finally { _gate.Release(); }
        }

        public async Task StopAsync()
        {
            await _gate.WaitAsync();
            try { if (_state != "stopped") await StopNowAsync(); }
            finally { _gate.Release(); }
        }

        private async Task StartNowAsync()
        {
            long began = _time.GetTimestamp();
            _state = "starting";
            try { await _start(); }
            catch { await StopNowAsync(); throw; }
            LastStartSeconds = Math.Round(_time.GetElapsedTime(began).TotalSeconds, 1);
            _state = "running";
            Console.WriteLine($"The sandbox's conductor started in {LastStartSeconds} s.");
        }

        private async Task StopNowAsync()
        {
            _state = "stopping";
            try { await _stop(); }
            finally { _state = "stopped"; }
            Console.WriteLine("The sandbox's conductor stopped.");
        }

        private void Leave()
        {
            Volatile.Write(ref _lastUsed, _time.GetTimestamp());      // before the count goes down, so it never looks unused for longer than it is
            Interlocked.Decrement(ref _users);
        }

        private sealed class Lease(OnDemand owner) : IDisposable
        {
            private OnDemand _owner = owner;
            public void Dispose() => Interlocked.Exchange(ref _owner, null)?.Leave();
        }
    }
}
