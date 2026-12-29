using System;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    /// <summary>Has no effect: HoloNET never read it. Kept so that existing code still compiles and runs.</summary>
    [Obsolete("Has no effect: HoloNET never read it.")]
    public class Kitsune2Config
    {
        public string BootstrapUrl { get; set; } = "https://dev-test-bootstrap2.holochain.org";
        public string RelayUrl { get; set; } = "https://use1-1.relay.n0.iroh-canary.iroh.link./";
        public uint TargetArcFactor { get; set; } = 1;
        public string AdvancedJson { get; set; } = null;
    }
}
