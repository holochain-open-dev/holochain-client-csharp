using System.Collections.Concurrent;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    /// <summary>
    /// What the client remembers about each request, by request id. Calls come from any thread and answers arrive on the WebSocket's, so it is thread-safe:
    /// as plain dictionaries, calls made at the same time on one client could fail with "Operations that change non-concurrent collections must have exclusive access".
    /// </summary>
    internal class RequestLookup<T> : ConcurrentDictionary<string, T>
    {
        public bool Remove(string id) => TryRemove(id, out _);
    }
}
