using System;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    /// <summary>Has no effect: HoloNET never read it. Kept so that existing code still compiles and runs.</summary>
    [Obsolete("Has no effect: HoloNET never read it.")]
    public class QUICConfig
    {
        public bool Enabled { get; set; } = false;
    }
}
