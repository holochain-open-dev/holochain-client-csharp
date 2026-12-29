using System;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    /// <summary>Has no effect: HoloNET never read it. Kept so that existing code still compiles and runs.</summary>
    [Obsolete("Has no effect: HoloNET never read it.")]
    public class KeystoreConfig
    {
        public KeystoreConfigType Type { get; set; } = KeystoreConfigType.LairServerInProc;
        public string ConnectionUrl { get; set; } = "";
        public string LairRoot { get; set; } = null;
    }

    /// <summary>Has no effect: HoloNET never read it. Kept so that existing code still compiles and runs.</summary>
    [Obsolete("Has no effect: HoloNET never read it.")]
    public enum KeystoreConfigType
    {
        DangerTestKeystore,
        LairServer,
        LairServerInProc
    }
}
