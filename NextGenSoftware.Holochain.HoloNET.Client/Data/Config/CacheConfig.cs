using System;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    /// <summary>Has no effect: HoloNET never read it. Kept so that existing code still compiles and runs.</summary>
    [Obsolete("Has no effect: HoloNET never read it.")]
    public class CacheConfig
    {
        public bool Enabled { get; set; } = true;
        public int MaxEntries { get; set; } = 1000;
        public int DefaultTTLSeconds { get; set; } = 300;
        public CacheEvictionPolicy EvictionPolicy { get; set; } = CacheEvictionPolicy.LRU;
    }

    /// <summary>Has no effect: HoloNET never read it. Kept so that existing code still compiles and runs.</summary>
    [Obsolete("Has no effect: HoloNET never read it.")]
    public enum CacheEvictionPolicy
    {
        LRU,
        LFU,
        FIFO
    }
}
