using System;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using NextGenSoftware.Logging;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    // Connecting again after the conductor (or the network) drops an established connection. The number of attempts and the
    // wait before each one come from WebSocket.Config.ReconnectionAttempts and ReconnectionIntervalSeconds.
    public abstract partial class HoloNETClientBase
    {
        private readonly object _reconnectLock = new object();
        private readonly Stopwatch _connectedTime = new Stopwatch();
        private CancellationTokenSource _reconnectCancellation; // Not null while reconnecting. Used only while holding _reconnectLock.
        private bool _connectionEstablished;                    // Used only while holding _reconnectLock.
        private int _reconnectAttemptsUsed;                     // Used only while holding _reconnectLock.

        /// <summary>Set when the conductor refuses the sign-in token: trying again with the same token cannot work.</summary>
        private protected volatile bool _authenticationRefused;

        /// <summary>
        /// True while HoloNET is connecting again after the connection dropped. It is already true when OnDisconnected is raised for
        /// the drop. OnConnected is raised when the connection is back; call Disconnect to stop trying.
        /// </summary>
        public bool IsReconnecting
        {
            get
            {
                lock (_reconnectLock)
                    return _reconnectCancellation != null;
            }
        }

        private void MarkConnectionEstablished()
        {
            lock (_reconnectLock)
            {
                _connectionEstablished = true;
                _connectedTime.Restart();
            }
        }

        /// <summary>Forgets the connection after it was closed on purpose.</summary>
        private void MarkConnectionClosed()
        {
            lock (_reconnectLock)
            {
                _connectionEstablished = false;
                _reconnectAttemptsUsed = 0;
            }
        }

        /// <summary>Starts connecting again if an established connection dropped. Returns true if HoloNET is now reconnecting.</summary>
        private bool TryStartReconnecting()
        {
            CancellationToken cancellation;

            lock (_reconnectLock)
            {
                if (_reconnectCancellation != null)
                    return true;

                // A first connection that never worked is reported to the caller, who decides whether to try again.
                if (!_connectionEstablished)
                    return false;

                _connectionEstablished = false;

                // A connection that keeps dropping straight away uses up the attempts instead of starting again from the first one.
                if (_connectedTime.Elapsed > ReconnectionInterval)
                    _reconnectAttemptsUsed = 0;

                if (_reconnectAttemptsUsed >= WebSocket.Config.ReconnectionAttempts)
                {
                    _reconnectAttemptsUsed = 0;
                    return false;
                }

                _reconnectCancellation = new CancellationTokenSource();
                cancellation = _reconnectCancellation.Token;
            }

            FireAndForget(Task.Run(() => ReconnectAsync(cancellation)), "ReconnectAsync");
            return true;
        }

        private TimeSpan ReconnectionInterval => TimeSpan.FromSeconds(Math.Max(0, WebSocket.Config.ReconnectionIntervalSeconds));

        /// <summary>Stops reconnecting. Returns true if HoloNET was reconnecting.</summary>
        private bool CancelReconnecting()
        {
            lock (_reconnectLock)
            {
                if (_reconnectCancellation == null)
                    return false;

                _reconnectCancellation.Cancel();
                _reconnectCancellation = null;
                _reconnectAttemptsUsed = 0;
                return true;
            }
        }

        private async Task ReconnectAsync(CancellationToken cancellation)
        {
            string reason = "";

            while (true)
            {
                int attempt;
                int attempts = WebSocket.Config.ReconnectionAttempts;

                lock (_reconnectLock)
                {
                    if (cancellation.IsCancellationRequested)
                        return;

                    if (_reconnectAttemptsUsed >= attempts || _authenticationRefused)
                    {
                        _reconnectCancellation = null;
                        _reconnectAttemptsUsed = 0;
                        break;
                    }

                    attempt = ++_reconnectAttemptsUsed;
                }

                Logger.Log($"The connection to the Holochain conductor closed. Connecting again in {ReconnectionInterval.TotalSeconds} seconds (attempt {attempt} of {attempts}).", LogType.Warning);

                try
                {
                    await Task.Delay(ReconnectionInterval, cancellation).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    return;
                }

                bool openedHere = false;

                if (State != WebSocketState.Open && !IsConnecting)
                {
                    try
                    {
                        HoloNETConnectedEventArgs connected = await ConnectAsync().ConfigureAwait(false);
                        openedHere = connected.IsConnected && !connected.IsWarning;
                        reason = connected.Message;
                    }
                    catch (Exception ex) // ErrorHandlingBehaviour can make a failed connection throw.
                    {
                        reason = ex.Message;
                    }
                }

                if (cancellation.IsCancellationRequested)
                {
                    // Disconnect was called while this attempt was connecting.
                    if (openedHere && State == WebSocketState.Open)
                        await DisconnectAsync(DisconnectedCallBackMode.UseCallBackEvents, _shutdownHolochainConductorsMode).ConfigureAwait(false);

                    return;
                }

                lock (_reconnectLock)
                {
                    if (!cancellation.IsCancellationRequested && State == WebSocketState.Open)
                    {
                        _reconnectCancellation = null;
                        Logger.Log("Connected to the Holochain conductor again.", LogType.Info);
                        return;
                    }
                }
            }

            ReportError(_authenticationRefused
                ? "The connection to the Holochain conductor closed and it refused the sign-in token, so HoloNET stopped connecting again."
                : $"The connection to the Holochain conductor closed and HoloNET could not connect again. {reason}".Trim());

            // This was left until now so a conductor HoloNET started was not stopped while it was connecting to it again.
            _conductorShutdownTask = ShutDownHolochainConductorsAsync(_shutdownHolochainConductorsMode);
            await _conductorShutdownTask.ConfigureAwait(false);
        }
    }
}
