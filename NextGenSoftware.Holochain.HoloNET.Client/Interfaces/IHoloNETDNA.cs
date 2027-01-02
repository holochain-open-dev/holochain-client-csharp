using System;
using NextGenSoftware.Logging;

namespace NextGenSoftware.Holochain.HoloNET.Client.Interfaces
{
    public interface IHoloNETDNA
    {
        bool InsertExtraNewLineAfterLogMessage { get; set; }
        int IndentLogMessagesBy { get; set; } 
        string AgentPubKey { get; set; }
        bool AutoShutdownHolochainConductor { get; set; }
        bool AutoStartHolochainConductor { get; set; }
        byte[][] CellId { get; set; }
        ConsoleColor DebugColour { get; set; }
        string DnaHash { get; set; }
        EnforceRequestToResponseIdMatchingBehaviour EnforceRequestToResponseIdMatchingBehaviour { get; set; }
        ConsoleColor ErrorColour { get; set; }
        ErrorHandlingBehaviour ErrorHandlingBehaviour { get; set; }
        string FullPathToCompiledHappFolder { get; set; }
        string FullPathToExternalHCToolBinary { get; set; }
        string FullPathToExternalHolochainConductorBinary { get; set; }
        string FullPathToRootHappFolder { get; set; }
        string HolochainConductorAdminURI { get; set; }
        string HolochainConductorAppAgentURI { get; set; }
        byte[] AppAuthenticationToken { get; set; }
        string HolochainConductorConfigPath { get; set; }
        HolochainConductorModeEnum HolochainConductorMode { get; set; }
        HolochainConductorEnum HolochainConductorToUse { get; set; }
        EmbeddedHolochainVersion EmbeddedHolochainVersion { get; set; }
        bool AutoDownloadConductor { get; set; }
        string HolochainConductorVersion { get; set; }
        bool AllowUnverifiedConductorDownload { get; set; }
        ConsoleColor InfoColour { get; set; }
        string InstalledAppId { get; set; }
        string LogFileName { get; set; }
        LoggingMode FileLoggingMode { get; set; }
        LoggingMode ConsoleLoggingMode { get; set; }
        string LogPath { get; set; }
        bool LogToConsole { get; set; }
        bool LogToFile { get; set; }
        int MaxLogFileSize { get; set; }
        int NumberOfRetriesToLogToFile { get; set; }
        bool OnlyAllowOneHolochainConductorToRunAtATime { get; set; }
        int RetryLoggingToFileEverySeconds { get; set; }
        int SecondsToWaitForHolochainConductorToStart { get; set; }
        bool ShowColouredLogs { get; set; }
        bool ShowHolochainConductorWindow { get; set; }
        bool ShutDownALLHolochainConductors { get; set; }
        ConsoleColor WarningColour { get; set; }

        /// <summary>
        /// Network configuration (Holochain 0.7.0 ConductorConfig.network). Currently used by
        /// HoloNET to set the default RequestTimeoutS used for zome calls / websocket requests.
        /// </summary>
        NetworkConfig NetworkConfig { get; set; }

        /// <summary>Has no effect: HoloNET never read it.</summary>
        [Obsolete("Has no effect: HoloNET never read it.")]
        Kitsune2Config Kitsune2Config { get; set; }

        /// <summary>Has no effect: HoloNET never read it.</summary>
        [Obsolete("Has no effect: HoloNET never read it.")]
        QUICConfig QUICConfig { get; set; }

        /// <summary>Has no effect: HoloNET never read it.</summary>
        [Obsolete("Has no effect: HoloNET never read it.")]
        KeystoreConfig KeystoreConfig { get; set; }

        /// <summary>Has no effect: HoloNET never read it.</summary>
        [Obsolete("Has no effect: HoloNET never read it.")]
        WASMConfig WASMConfig { get; set; }

        /// <summary>Has no effect: HoloNET never read it.</summary>
        [Obsolete("Has no effect: HoloNET never read it.")]
        CacheConfig CacheConfig { get; set; }
    }
}
