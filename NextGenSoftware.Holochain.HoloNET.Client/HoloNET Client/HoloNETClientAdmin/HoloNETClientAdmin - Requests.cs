using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Nito.AsyncEx.Synchronous;
using NextGenSoftware.Logging;
using NextGenSoftware.Holochain.HoloNET.Client.Data.Admin.AppManifest;
using NextGenSoftware.Holochain.HoloNET.Client.Data.Admin.Requests;
using NextGenSoftware.Holochain.HoloNET.Client.Data.Admin.Requests.Objects;
using NextGenSoftware.Holochain.HoloNET.Client.Interfaces;
using Chaos.NaCl;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    public partial class HoloNETClientAdmin : HoloNETClientBase, IHoloNETClientAdmin
    {
        /// <summary>
        /// Will init the hApp, which includes installing and enabling the app, signing credentials & attaching the app interface.
        /// </summary>
        //public async Task<InstallEnableSignAndAttachHappEventArgs> InstallEnableSignAndAttachHappAsync(string hAppId, string hAppInstallPath, string roleName, CapGrantAccessType capGrantAccessType = CapGrantAccessType.Unrestricted, GrantedFunctionsType grantedFunctionsType = GrantedFunctionsType.All, List<(string, string)> grantedFunctions = null, bool uninstallhAppIfAlreadyInstalled = true, bool log = true, Action<string, LogType> loggingFunction = null)
        public async Task<InstallEnableSignAndAttachHappEventArgs> InstallEnableSignAndAttachHappAsync(string hAppId, string hAppInstallPath, string roleName, CapGrantAccessType capGrantAccessType = CapGrantAccessType.Assigned, GrantedFunctionsType grantedFunctionsType = GrantedFunctionsType.All, List<(string, string)> grantedFunctions = null, bool uninstallhAppIfAlreadyInstalled = false, bool log = true, Action<string, LogType> loggingFunction = null)
        {
            InstallEnableSignAndAttachHappEventArgs result = new InstallEnableSignAndAttachHappEventArgs();

            try
            {
                if (log)
                    Log($"ADMIN: Checking If App {hAppId} Is Already Installed...", LogType.Info, loggingFunction);

                GetAppInfoCallBackEventArgs appInfoResult = await GetAppInfoAsync(hAppId);

                if (appInfoResult != null && appInfoResult.AppInfo != null && uninstallhAppIfAlreadyInstalled)
                {
                    if (log)
                        Log($"ADMIN: App {hAppId} Is Already Installed So Uninstalling Now...", LogType.Info);

                    AppUninstalledCallBackEventArgs uninstallResult = await UninstallAppAsync(hAppId);

                    if (uninstallResult != null && uninstallResult.IsError)
                    {
                        if (log)
                            Log($"ADMIN: Error Uninstalling App {hAppId}. Reason: {uninstallResult.Message}", LogType.Info, loggingFunction);
                    }
                    else
                    {
                        if (log)
                            Log($"ADMIN: Uninstalled App {hAppId}.", LogType.Info, loggingFunction);
                    }
                }

                // Was: carried on and installed the app again, which the conductor refuses (the app id is taken), so
                // uninstallhAppIfAlreadyInstalled = false could never work. Reuse the installed app instead, keeping its agent and data.
                if (appInfoResult != null && appInfoResult.AppInfo != null && !uninstallhAppIfAlreadyInstalled)
                {
                    if (log)
                        Log($"ADMIN: App {hAppId} Is Already Installed So Using It...", LogType.Info, loggingFunction);

                    IAppInfo installed = appInfoResult.AppInfo;
                    result.IsAppInstalled = true;
                    result.AgentPubKey = installed.AgentPubKey;
                    result.DnaHash = installed.DnaHash;
                    result.CellId = installed.CellId;
                    result.AppStatus = installed.AppStatus;
                    result.AppStatusReason = installed.AppStatusReason;
                    result.AppManifest = installed.manifest;
                    result.CellType = !string.IsNullOrEmpty(roleName) && installed.cell_info != null && installed.cell_info.ContainsKey(roleName) && installed.cell_info[roleName] != null && installed.cell_info[roleName].Count > 0 && installed.cell_info[roleName][0] != null
                        ? installed.cell_info[roleName][0].CellInfoType : CellInfoType.Provisioned;

                    if (result.CellType == CellInfoType.Provisioned && result.CellId != null)
                        await EnableSignAndAttachInstalledHappAsync(result, hAppId, capGrantAccessType, grantedFunctionsType, grantedFunctions, log, loggingFunction);
                    else
                        HandleError(result, $"ADMIN: Error Using Installed App {hAppId}. Reason: CellType ({Enum.GetName(typeof(CellInfoType), result.CellType)}) Is Not Provisioned So Aborting.", log, loggingFunction);

                    OnInstallEnableSignAndAttachHappCallBack?.Invoke(this, result);
                    return result;
                }

                if (log)
                    Log($"ADMIN: Generating New AgentPubKey...", LogType.Info, loggingFunction);

                result.AgentPubKeyGeneratedResult = await GenerateAgentPubKeyAsync();

                if (result.AgentPubKeyGeneratedResult != null && !result.AgentPubKeyGeneratedResult.IsError)
                {
                    if (log)
                    {
                        Log($"ADMIN: AgentPubKey Generated Successfully. AgentPubKey: {result.AgentPubKeyGeneratedResult.AgentPubKey}", LogType.Info, loggingFunction);
                        Log($"ADMIN: Installing App {hAppId}...", LogType.Info, loggingFunction);
                    }

                    result.IsAgentPubKeyGenerated = true;
                    result.AppInstalledResult = await InstallAppAsync(hAppId, hAppInstallPath, null);

                    if (result.AppInstalledResult != null && !result.AppInstalledResult.IsError)
                    {
                        result.IsAppInstalled = true;
                        result.AgentPubKey = result.AppInstalledResult.AgentPubKey;
                        result.DnaHash = result.AppInstalledResult.DnaHash;
                        result.CellId = result.AppInstalledResult.CellId;
                        result.AppStatus = result.AppInstalledResult.AppInfoResponse.data.AppStatus;
                        result.AppStatusReason = result.AppInstalledResult.AppInfoResponse.data.AppStatusReason;
                        result.AppManifest = result.AppInstalledResult.AppInfoResponse.data.manifest;

                        if (!string.IsNullOrEmpty(roleName) && result.AppInstalledResult.AppInfoResponse != null && 
                            result.AppInstalledResult.AppInfoResponse.data != null && 
                            result.AppInstalledResult.AppInfoResponse.data.cell_info != null && 
                            result.AppInstalledResult.AppInfoResponse.data.cell_info.ContainsKey(roleName) && 
                            result.AppInstalledResult.AppInfoResponse.data.cell_info[roleName] != null && 
                            result.AppInstalledResult.AppInfoResponse.data.cell_info[roleName].Count > 0 && 
                            result.AppInstalledResult.AppInfoResponse.data.cell_info[roleName][0] != null)
                                result.CellType = result.AppInstalledResult.AppInfoResponse.data.cell_info[roleName][0].CellInfoType;

                        if (result.CellType == CellInfoType.Provisioned)
                        {
                            if (log)
                            {
                                Log($"ADMIN: {hAppId} App Installed. AgentPubKey: {result.AgentPubKey}, DnaHash: {result.DnaHash}, Manifest: {result.AppManifest.name}, CellType: {Enum.GetName(typeof(CellInfoType), result.CellType)}", LogType.Info, loggingFunction);
                                Log($"ADMIN: Enabling App {hAppId}...", LogType.Info, loggingFunction);
                            }

                            result.AppEnabledResult = await EnableAppAsync(hAppId);

                            if (result.AppEnabledResult != null && !result.AppEnabledResult.IsError)
                            {
                                if (log)
                                {
                                    Log($"ADMIN: {hAppId} App Enabled.", LogType.Info, loggingFunction);
                                    Log($"ADMIN: Signing Credentials (Zome Call Capabilities) For App {hAppId}...", LogType.Info, loggingFunction);
                                }

                                result.IsAppEnabled = true;
                                result.ZomeCallCapabilityGrantedResult = await AuthorizeWhenCellRunningAsync(result.AppInstalledResult.CellId, capGrantAccessType, grantedFunctionsType, grantedFunctions);

                                if (result.ZomeCallCapabilityGrantedResult != null && !result.ZomeCallCapabilityGrantedResult.IsError)
                                {
                                    if (log)
                                    {
                                        Log($"ADMIN: {hAppId} App Signing Credentials Authorized.", LogType.Info, loggingFunction);
                                        Log($"ADMIN: Attaching App Interface For App {hAppId}...", LogType.Info, loggingFunction);
                                    }

                                    result.IsAppSigned = true;
                                    result.AppInterfaceAttachedResult = await GetOrAttachAppInterfaceAsync(hAppId);

                                    if (result.AppInterfaceAttachedResult != null && !result.AppInterfaceAttachedResult.IsError)
                                    {
                                        result.IsAppAttached = true;
                                        result.IsSuccess = true;
                                        result.AttachedOnPort = result.AppInterfaceAttachedResult.Port;

                                        if (log)
                                            Log($"ADMIN: {hAppId} App Interface Attached On Port {result.AppInterfaceAttachedResult.Port}.", LogType.Info, loggingFunction);
                                    }
                                    else
                                        HandleError(result, $"ADMIN: Error Attaching App Interface For App {hAppId}. Reason: {result.AppInterfaceAttachedResult.Message}", log, loggingFunction);
                                }
                                else
                                    HandleError(result, $"ADMIN: Error Signing Credentials For App {hAppId}. Reason: {result.ZomeCallCapabilityGrantedResult.Message}", log, loggingFunction);
                            }
                            else
                                HandleError(result, $"ADMIN: Error Enabling App {hAppId}. Reason: {result.AppEnabledResult.Message}", log, loggingFunction);
                        }
                        else
                            HandleError(result, $"ADMIN: Error Installing App {hAppId}. Reason: CellType ({Enum.GetName(typeof(CellInfoType), result.CellType)}) Is Not Provisioned So Aborting.", log, loggingFunction);
                    }
                    else
                        HandleError(result, $"ADMIN: Error Installing App {hAppId}. Reason: {result.AppInstalledResult.Message}", log, loggingFunction);
                }
                else
                    HandleError(result, $"ADMIN: Error Generating AgentPubKey. Reason: {result.AgentPubKeyGeneratedResult.Message}", log, loggingFunction);
            }
            catch (Exception ex)
            {
                HandleError(result, $"ADMIN: Unknown Error occured in HoloNETClientAdmin.InstallEnableSignAndAttachHappAsync. Reason: {ex}", log, loggingFunction);
            }

            OnInstallEnableSignAndAttachHappCallBack?.Invoke(this, result);
            return result;
        }

        /// <summary>
        /// A conductor that already has the app installed (a restart, or a previous run's data folder) enables it before its cells have started, so the first
        /// signing request can answer CellNotRunning. That is temporary: ask again for a few seconds before reporting an error.
        /// </summary>
        private async Task<ZomeCallCapabilityGrantedCallBackEventArgs> AuthorizeWhenCellRunningAsync(byte[][] cellId, CapGrantAccessType capGrantAccessType, GrantedFunctionsType grantedFunctionsType, List<(string, string)> grantedFunctions)
        {
            var granted = await AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(cellId, capGrantAccessType, grantedFunctionsType, grantedFunctions);

            for (int attempt = 0; attempt < 40 && granted != null && granted.IsError && granted.Message != null && granted.Message.Contains("CellNotRunning"); attempt++)
            {
                await Task.Delay(250);
                granted = await AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(cellId, capGrantAccessType, grantedFunctionsType, grantedFunctions);
            }

            return granted;
        }

        /// <summary>Enables an already installed app, signs credentials for its cell and attaches an app interface (the steps after install).</summary>
        private async Task EnableSignAndAttachInstalledHappAsync(InstallEnableSignAndAttachHappEventArgs result, string hAppId, CapGrantAccessType capGrantAccessType, GrantedFunctionsType grantedFunctionsType, List<(string, string)> grantedFunctions, bool log, Action<string, LogType> loggingFunction)
        {
            result.AppEnabledResult = await EnableAppAsync(hAppId);

            if (result.AppEnabledResult == null || result.AppEnabledResult.IsError)
            {
                HandleError(result, $"ADMIN: Error Enabling App {hAppId}. Reason: {result.AppEnabledResult?.Message}", log, loggingFunction);
                return;
            }

            result.IsAppEnabled = true;
            result.ZomeCallCapabilityGrantedResult = await AuthorizeWhenCellRunningAsync(result.CellId, capGrantAccessType, grantedFunctionsType, grantedFunctions);

            if (result.ZomeCallCapabilityGrantedResult == null || result.ZomeCallCapabilityGrantedResult.IsError)
            {
                HandleError(result, $"ADMIN: Error Signing Credentials For App {hAppId}. Reason: {result.ZomeCallCapabilityGrantedResult?.Message}", log, loggingFunction);
                return;
            }

            result.IsAppSigned = true;
            result.AppInterfaceAttachedResult = await GetOrAttachAppInterfaceAsync(hAppId);

            if (result.AppInterfaceAttachedResult == null || result.AppInterfaceAttachedResult.IsError)
            {
                HandleError(result, $"ADMIN: Error Attaching App Interface For App {hAppId}. Reason: {result.AppInterfaceAttachedResult?.Message}", log, loggingFunction);
                return;
            }

            result.IsAppAttached = true;
            result.IsSuccess = true;
            result.AttachedOnPort = result.AppInterfaceAttachedResult.Port;

            if (log)
                Log($"ADMIN: {hAppId} App Interface Attached On Port {result.AppInterfaceAttachedResult.Port}.", LogType.Info, loggingFunction);
        }

        /// <summary>
        /// Will init the hApp, which includes installing and enabling the app, signing credentials & attaching the app interface. It will then connect to the hApp and return the HoloNETClientAppAgent connection.
        /// </summary>
        //public async Task<InstallEnableSignAttachAndConnectToHappEventArgs> InstallEnableSignAttachAndConnectToHappAsync(string hAppId, string hAppInstallPath, string roleName, CapGrantAccessType capGrantAccessType = CapGrantAccessType.Unrestricted, GrantedFunctionsType grantedFunctionsType = GrantedFunctionsType.All, List<(string, string)> grantedFunctions = null, bool uninstallhAppIfAlreadyInstalled = true, bool log = true, Action<string, LogType> loggingFunction = null)
        public async Task<InstallEnableSignAttachAndConnectToHappEventArgs> InstallEnableSignAttachAndConnectToHappAsync(string hAppId, string hAppInstallPath, string roleName, CapGrantAccessType capGrantAccessType = CapGrantAccessType.Assigned, GrantedFunctionsType grantedFunctionsType = GrantedFunctionsType.All, List<(string, string)> grantedFunctions = null, bool uninstallhAppIfAlreadyInstalled = false, bool log = true, Action<string, LogType> loggingFunction = null)
        {
            InstallEnableSignAttachAndConnectToHappEventArgs result = new InstallEnableSignAttachAndConnectToHappEventArgs();

            try
            {
                InstallEnableSignAndAttachHappEventArgs installedResult = await InstallEnableSignAndAttachHappAsync(hAppId, hAppInstallPath, roleName, capGrantAccessType, grantedFunctionsType, grantedFunctions, uninstallhAppIfAlreadyInstalled, log, loggingFunction);

                if (installedResult != null && !installedResult.IsError && installedResult.IsSuccess)
                {
                    if (log)
                        Log($"APP: Connecting to HoloNETClientAppAgent 'ws://127.0.0.1:{installedResult.AttachedOnPort}' {hAppId}...", LogType.Info, loggingFunction);

                    result.IsSuccess = true;
                    result.IsAppInstalled = installedResult.IsAppInstalled;
                    result.IsAppEnabled = installedResult.IsAppEnabled;
                    result.IsAppSigned = installedResult.IsAppSigned;
                    result.IsAppAttached = installedResult.IsAppAttached;

                    result.AgentPubKey = installedResult.AgentPubKey;
                    result.DnaHash = installedResult.DnaHash;
                    result.CellId = installedResult.CellId;
                    result.CellType = installedResult.CellType;
                    result.AppStatus = installedResult.AppStatus;
                    result.AppStatusReason = installedResult.AppStatusReason;
                    result.AppManifest = installedResult.AppManifest;
                    result.AttachedOnPort = installedResult.AttachedOnPort;

                    result.AgentPubKeyGeneratedResult = installedResult.AgentPubKeyGeneratedResult;
                    result.AppInstalledResult = installedResult.AppInstalledResult;
                    result.AppEnabledResult = installedResult.AppEnabledResult;
                    result.ZomeCallCapabilityGrantedResult = installedResult.ZomeCallCapabilityGrantedResult;
                    result.AppInterfaceAttachedResult = installedResult.AppInterfaceAttachedResult;

                    // Holochain 0.6+/0.7.0 app interfaces require an Authenticate message with an issued
                    // token before any request; without it the conductor closes the socket on the first call.
                    AppAuthenticationTokenIssuedCallBackEventArgs tokenResult = await IssueAppAuthenticationTokenAsync(hAppId);

                    if (tokenResult == null || tokenResult.IsError || tokenResult.TokenIssued?.token == null)
                    {
                        HandleError(result, $"APP: Error occured in HoloNETClientAdmin.InstallEnableSignAttachAndConnectToHappAsync issuing the app authentication token. Reason: {tokenResult?.Message}", log, loggingFunction);
                        OnInstallEnableSignAttachAndConnectToHappCallBack?.Invoke(this, result);
                        return result;
                    }

                    // A dedicated HoloNETDNA so the token and cell details don't leak into the admin client's shared DNA.
                    HoloNETDNA appDNA = new HoloNETDNA
                    {
                        AutoStartHolochainConductor = false,
                        AutoShutdownHolochainConductor = false,
                        AgentPubKey = result.AgentPubKey,
                        DnaHash = result.DnaHash,
                        AppAuthenticationToken = tokenResult.TokenIssued.token,

                        // The app client logs the way the admin client was told to (it used to always log to the console
                        // and file with the defaults, whatever the admin client's settings said).
                        LogToConsole = HoloNETDNA.LogToConsole,
                        LogToFile = HoloNETDNA.LogToFile,
                        LogPath = HoloNETDNA.LogPath,
                        LogFileName = HoloNETDNA.LogFileName,
                        MaxLogFileSize = HoloNETDNA.MaxLogFileSize,
                        FileLoggingMode = HoloNETDNA.FileLoggingMode,
                        ConsoleLoggingMode = HoloNETDNA.ConsoleLoggingMode
                    };

                    result.HoloNETClientAppAgent = new HoloNETClientAppAgent(hAppId, result.AgentPubKey, appDNA);
                    result.HoloNETConnectedResult = await result.HoloNETClientAppAgent.ConnectAsync(hAppId, $"ws://127.0.0.1:{installedResult.AttachedOnPort}");

                    if (result.HoloNETConnectedResult != null && !result.HoloNETConnectedResult.IsError && result.HoloNETConnectedResult.IsConnected)
                    {
                        if (log)
                            Log($"APP: Connected to HoloNETClientAppAgent 'ws://127.0.0.1:{installedResult.AttachedOnPort}' {hAppId}.", LogType.Info, loggingFunction);

                        result.IsAppConnected = true;
                    }
                    else
                        HandleError(result, $"APP: Error occured in HoloNETClientAdmin.InstallEnableSignAttachAndConnectToHappAsync calling HoloNETClientAppAgent.ConnectAsync. Reason: {result.HoloNETConnectedResult.Message}", log, loggingFunction);
                }
                else
                    HandleError(result, $"ADMIN: Error occured in HoloNETClientAdmin.InstallEnableSignAttachAndConnectToHappAsync calling InstallEnableSignAndAttachHappAsync. Reason: {installedResult.Message}", log, loggingFunction);
            }
            catch (Exception ex)
            {
                HandleError(result, $"ADMIN: Unknown Error occured in HoloNETClientAdmin.InstallEnableSignAttachAndConnectToHappAsync. Reason: {ex}", log, loggingFunction);
            }

            OnInstallEnableSignAttachAndConnectToHappCallBack?.Invoke(this, result);
            return result;
        }

        /// <summary>
        /// Will init the hApp, which includes installing and enabling the app, signing credentials & attaching the app interface. It will then connect to the hApp and return the HoloNETClientAppAgent connection.
        /// </summary>
        /// <summary>Synchronous InstallEnableSignAndAttachHappAsync: installs and enables the app, signs credentials and attaches an app interface.</summary>
        public InstallEnableSignAndAttachHappEventArgs InstallEnableSignAndAttachHapp(string hAppId, string hAppInstallPath, string roleName, CapGrantAccessType capGrantAccessType = CapGrantAccessType.Assigned, GrantedFunctionsType grantedFunctionsType = GrantedFunctionsType.All, List<(string, string)> grantedFunctions = null, bool uninstallhAppIfAlreadyInstalled = false, bool log = true, Action<string, LogType> loggingFunction = null)
        {
            return Task.Run(() => InstallEnableSignAndAttachHappAsync(hAppId, hAppInstallPath, roleName, capGrantAccessType, grantedFunctionsType, grantedFunctions, uninstallhAppIfAlreadyInstalled, log, loggingFunction)).GetAwaiter().GetResult();
        }

        // Defaulted to Unrestricted while the async version defaults to Assigned, so the same call granted different access.
        //public InstallEnableSignAttachAndConnectToHappEventArgs InstallEnableSignAttachAndConnectToHapp(string hAppId, string hAppInstallPath, string roleName, CapGrantAccessType capGrantAccessType = CapGrantAccessType.Unrestricted, GrantedFunctionsType grantedFunctionsType = GrantedFunctionsType.All, List<(string, string)> grantedFunctions = null, bool uninstallhAppIfAlreadyInstalled = true, bool log = true, Action<string, LogType> loggingFunction = null)
        public InstallEnableSignAttachAndConnectToHappEventArgs InstallEnableSignAttachAndConnectToHapp(string hAppId, string hAppInstallPath, string roleName, CapGrantAccessType capGrantAccessType = CapGrantAccessType.Assigned, GrantedFunctionsType grantedFunctionsType = GrantedFunctionsType.All, List<(string, string)> grantedFunctions = null, bool uninstallhAppIfAlreadyInstalled = false, bool log = true, Action<string, LogType> loggingFunction = null)
        {
            //return Task.Run(() => InstallEnableSignAttachAndConnectToHappAsync(hAppId, hAppInstallPath, roleName, capGrantAccessType, grantedFunctionsType, grantedFunctions, uninstallhAppIfAlreadyInstalled, log, loggingFunction)).Result; // .Result wraps errors in AggregateException
            return Task.Run(() => InstallEnableSignAttachAndConnectToHappAsync(hAppId, hAppInstallPath, roleName, capGrantAccessType, grantedFunctionsType, grantedFunctions, uninstallhAppIfAlreadyInstalled, log, loggingFunction)).GetAwaiter().GetResult();
        }

        public async Task<AgentPubKeyGeneratedCallBackEventArgs> GenerateAgentPubKeyAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, bool updateAgentPubKeyInHoloNETDNA = true, string id = "")
        {
            _updateDnaHashAndAgentPubKey = updateAgentPubKeyInHoloNETDNA;
            return await CallFunctionAsync(HoloNETRequestType.AdminGenerateAgentPubKey, "generate_agent_pub_key", null, _taskCompletionAgentPubKeyGeneratedCallBack, "OnAgentPubKeyGeneratedCallBack", conductorResponseCallBackMode, id);
        }

        //public void GenerateAgentPubKey(bool updateAgentPubKeyInHoloNETDNA = true, string id = "")
        //{
        //    _updateDnaHashAndAgentPubKey = updateAgentPubKeyInHoloNETDNA;
        //    CallFunction(HoloNETRequestType.GenerateAgentPubKey, "generate_agent_pub_key", null, id);
        //}

        public void GenerateAgentPubKey(bool updateAgentPubKeyInHoloNETDNA = true, string id = "")
        {
            //var result = AsyncContext.Run(() => GenerateAgentPubKeyAsync(ConductorResponseCallBackMode.UseCallBackEvents, updateAgentPubKeyInHoloNETDNA, id));
            //GenerateAgentPubKeyAsync(ConductorResponseCallBackMode.UseCallBackEvents, updateAgentPubKeyInHoloNETDNA, id).Wait();
            //GenerateAgentPubKeyAsync(ConductorResponseCallBackMode.UseCallBackEvents, updateAgentPubKeyInHoloNETDNA, id).WaitAsync(new TimeSpan(0, 0, 3));
            //var task = Task.Run(async () => await GenerateAgentPubKeyAsync(ConductorResponseCallBackMode.UseCallBackEvents, updateAgentPubKeyInHoloNETDNA, id));

            //GenerateAgentPubKeyAsync(ConductorResponseCallBackMode.UseCallBackEvents, updateAgentPubKeyInHoloNETDNA, id).RunSynchronously();
            GenerateAgentPubKeyAsync(ConductorResponseCallBackMode.UseCallBackEvents, updateAgentPubKeyInHoloNETDNA, id).WaitAndUnwrapException();
        }

        public async Task<AppInstalledCallBackEventArgs> InstallAppAsync(string installedAppId, string hAppPath, string agentKey = null, Dictionary<string, byte[]> membraneProofs = null, string network_seed = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await InstallAppInternalAsync(installedAppId, hAppPath, null, agentKey, membraneProofs, network_seed, conductorResponseCallBackMode, id);
        }

        public void InstallApp(string agentKey, string installedAppId, string hAppPath, Dictionary<string, byte[]> membraneProofs = null, string network_seed = null, string id = null)
        {
            InstallAppInternal(agentKey, installedAppId, hAppPath, null, membraneProofs, network_seed, id);
        }

        /// <summary>Install a hApp from the raw bytes of a .happ file (AppBundleSource::Bytes).</summary>
        public async Task<AppInstalledCallBackEventArgs> InstallAppFromBytesAsync(string installedAppId, byte[] happBytes, string agentKey = null, Dictionary<string, byte[]> membraneProofs = null, string network_seed = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await InstallAppInternalAsync(installedAppId, null, null, agentKey, membraneProofs, network_seed, conductorResponseCallBackMode, id, happBytes);
        }

        [System.Obsolete("Holochain 0.7 installs from a packed .happ (path or bytes); an AppBundle with only a manifest can't be packed. Use InstallAppAsync(id, hAppPath) or InstallAppFromBytesAsync.")]
        public async Task<AppInstalledCallBackEventArgs> InstallAppAsync(string installedAppId, AppBundle appBundle, string agentKey = null, Dictionary<string, byte[]> membraneProofs = null, string network_seed = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await InstallAppInternalAsync(installedAppId, null, appBundle, agentKey, membraneProofs, network_seed, conductorResponseCallBackMode, id);
        }

        [System.Obsolete("Holochain 0.7 installs from a packed .happ (path or bytes); an AppBundle with only a manifest can't be packed. Use InstallApp(id, hAppPath) or InstallAppFromBytesAsync.")]
        public AppInstalledCallBackEventArgs InstallApp(string installedAppId, AppBundle appBundle, string agentKey = null, Dictionary<string, byte[]> membraneProofs = null, string network_seed = null, string id = null)
        {
            //return Task.Run(() => InstallAppInternalAsync(installedAppId, null, appBundle, agentKey, membraneProofs, network_seed, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => InstallAppInternalAsync(installedAppId, null, appBundle, agentKey, membraneProofs, network_seed, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => InstallAppInternalAsync(installedAppId, null, appBundle, agentKey, membraneProofs, network_seed, mode, id));
        }

        public async Task<AppUninstalledCallBackEventArgs> UninstallAppAsync(string installedAppId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            if (string.IsNullOrEmpty(id))
                id = GetRequestId();

            _uninstallingAppLookup[id] = installedAppId;

            return await CallFunctionAsync(HoloNETRequestType.AdminUninstallApp, "uninstall_app", new UninstallAppRequest()
            {
                installed_app_id = installedAppId
            }, _taskCompletionAppUninstalledCallBack, "OnAppUninstalledCallBack", conductorResponseCallBackMode, id);
        }

        public AppUninstalledCallBackEventArgs UninstallApp(string installedAppId, string id = null)
        {
            //return Task.Run(() => UninstallAppAsync(installedAppId, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => UninstallAppAsync(installedAppId, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => UninstallAppAsync(installedAppId, mode, id));
        }

        public async Task<AppEnabledCallBackEventArgs> EnableAppAsync(string installedAppId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminEnableApp, "enable_app", new EnableAppRequest()
            {
                installed_app_id = installedAppId
            }, _taskCompletionAppEnabledCallBack, "OnAppEnabledCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>Enable an installed app (sync version of EnableAppAsync; the name keeps its original spelling for compatibility).</summary>
        public AppEnabledCallBackEventArgs EnablelApp(string installedAppId, string id = null)
        {
            //return Task.Run(() => EnableAppAsync(installedAppId, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => EnableAppAsync(installedAppId, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => EnableAppAsync(installedAppId, mode, id));
        }

        public async Task<AppDisabledCallBackEventArgs> DisableAppAsync(string installedAppId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            if (string.IsNullOrEmpty(id))
                id = GetRequestId();

            _disablingAppLookup[id] = installedAppId;

            return await CallFunctionAsync(HoloNETRequestType.AdminDisableApp, "disable_app", new EnableAppRequest()
            {
                installed_app_id = installedAppId
            }, _taskCompletionAppDisabledCallBack, "OnAppDisabledCallBack", conductorResponseCallBackMode, id);
        }

        public AppDisabledCallBackEventArgs DisableApp(string installedAppId, string id = null)
        {
            //return Task.Run(() => DisableAppAsync(installedAppId, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DisableAppAsync(installedAppId, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DisableAppAsync(installedAppId, mode, id));
        }

        public async Task<ZomeCallCapabilityGrantedCallBackEventArgs> AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(string AgentPubKey, string DnaHash, CapGrantAccessType capGrantAccessType, GrantedFunctionsType grantedFunctionsType, List<(string, string)> functions = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = "")
        {
            return await AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(GetCellId(DnaHash, AgentPubKey), capGrantAccessType, grantedFunctionsType, functions, conductorResponseCallBackMode, id);
        }

        public ZomeCallCapabilityGrantedCallBackEventArgs AuthorizeSigningCredentialsAndGrantZomeCallCapability(string AgentPubKey, string DnaHash, CapGrantAccessType capGrantAccessType, GrantedFunctionsType grantedFunctionsType, List<(string, string)> functions = null, string id = "")
        {
            return AuthorizeSigningCredentialsAndGrantZomeCallCapability(GetCellId(DnaHash, AgentPubKey), capGrantAccessType, grantedFunctionsType, functions, id);
        }

        public async Task<ZomeCallCapabilityGrantedCallBackEventArgs> AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(byte[] AgentPubKey, byte[] DnaHash, CapGrantAccessType capGrantAccessType, GrantedFunctionsType grantedFunctionsType, List<(string, string)> functions = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = "")
        {
            return await AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(GetCellId(DnaHash, AgentPubKey), capGrantAccessType, grantedFunctionsType, functions, conductorResponseCallBackMode, id);
        }

        public ZomeCallCapabilityGrantedCallBackEventArgs AuthorizeSigningCredentialsAndGrantZomeCallCapability(byte[] AgentPubKey, byte[] DnaHash, CapGrantAccessType capGrantAccessType, GrantedFunctionsType grantedFunctionsType, List<(string, string)> functions = null, string id = "")
        {
            return AuthorizeSigningCredentialsAndGrantZomeCallCapability(GetCellId(DnaHash, AgentPubKey), capGrantAccessType, grantedFunctionsType, functions, id);
        }

        public async Task<ZomeCallCapabilityGrantedCallBackEventArgs> AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(byte[][] cellId, CapGrantAccessType capGrantAccessType, GrantedFunctionsType grantedFunctionsType, List<(string, string)> functions = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = "")
        {
            (ZomeCallCapabilityGrantedCallBackEventArgs args, Dictionary<GrantedFunctionsType, List<(string, string)>> grantedFunctions, byte[] signingKey) = AuthorizeSigningCredentials(cellId, grantedFunctionsType, functions, id);

            if (!args.IsError)
            {
                //return await CallFunctionAsync(HoloNETRequestType.AdminGrantZomeCallCapability, "grant_zome_call_capability", CreateGrantZomeCallCapabilityRequest(cellId, capGrantAccessType, grantedFunctions, signingKey),
                //_taskCompletionZomeCapabilityGrantedCallBack, "OnZomeCallCapabilityGranted", conductorResponseCallBackMode, id);
                bool useV071 = _conductorUsesV071CapGrants ?? true;
                var granted = await CallFunctionAsync(HoloNETRequestType.AdminGrantZomeCallCapability, "grant_zome_call_capability", CreateGrantZomeCallCapabilityRequest(cellId, capGrantAccessType, grantedFunctions, signingKey, useV071),
                    _taskCompletionZomeCapabilityGrantedCallBack, "OnZomeCallCapabilityGranted", conductorResponseCallBackMode, id);

                // Holochain 0.7.1 changed the grant payload with no compatibility shim, so each conductor version rejects the
                // other's shape as "Failed to deserialize request". Try the other shape once and remember which one works.
                if (conductorResponseCallBackMode == ConductorResponseCallBackMode.WaitForHolochainConductorResponse && _conductorUsesV071CapGrants == null)
                {
                    if (granted != null && granted.IsError && IsDeserializationError(granted.Message))
                    {
                        granted = await CallFunctionAsync(HoloNETRequestType.AdminGrantZomeCallCapability, "grant_zome_call_capability", CreateGrantZomeCallCapabilityRequest(cellId, capGrantAccessType, grantedFunctions, signingKey, !useV071),
                            _taskCompletionZomeCapabilityGrantedCallBack, "OnZomeCallCapabilityGranted", conductorResponseCallBackMode, GetRequestId());
                        if (granted != null && !granted.IsError)
                            _conductorUsesV071CapGrants = !useV071;
                    }
                    else if (granted != null && !granted.IsError)
                        _conductorUsesV071CapGrants = useV071;
                }

                return granted;
            }
            else
                return args;
        }

        public ZomeCallCapabilityGrantedCallBackEventArgs AuthorizeSigningCredentialsAndGrantZomeCallCapability(byte[][] cellId, CapGrantAccessType capGrantAccessType, GrantedFunctionsType grantedFunctionsType, List<(string, string)> functions = null, string id = "")
        {
            //(ZomeCallCapabilityGrantedCallBackEventArgs args, Dictionary<GrantedFunctionsType, List<(string, string)>> grantedFunctions, byte[] signingKey) = AuthorizeSigningCredentials(cellId, grantedFunctionsType, functions, id);

            //if (!args.IsError)
            //{
            //    //CallFunction(HoloNETRequestType.AdminGrantZomeCallCapability, "grant_zome_call_capability", CreateGrantZomeCallCapabilityRequest(cellId, capGrantAccessType, grantedFunctions, signingKey), id);
            //    CallFunction(HoloNETRequestType.AdminGrantZomeCallCapability, "grant_zome_call_capability", CreateGrantZomeCallCapabilityRequest(cellId, capGrantAccessType, grantedFunctions, signingKey, _conductorUsesV071CapGrants ?? true), id);
            //    return new ZomeCallCapabilityGrantedCallBackEventArgs() { EndPoint = EndPoint, Id = id, Message = "The call has been sent to the conductor.  Please wait for the event 'OnZomeCallCapabilityGranted' to view the response." };
            //}
            //else
            //    return args;

            // Waits like the other synchronous methods (it returned a placeholder before the conductor replied, so a rejected
            // grant looked successful), and goes through the async path's 0.7.0 / 0.7.1 payload detection.
            //return Task.Run(() => AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(cellId, capGrantAccessType, grantedFunctionsType, functions, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(cellId, capGrantAccessType, grantedFunctionsType, functions, mode, id));
        }

        /// <summary>The capability secret HoloNET created for this cell's zome-call grant (null if it has none).</summary>
        public byte[] GetCapGrantSecret(byte[][] cellId)
        {
            //return _signingCredentialsForCell[$"{ConvertHoloHashToString(cellId[1])}:{ConvertHoloHashToString(cellId[0])}"].CapSecret; // threw KeyNotFoundException for a cell with no credentials
            return _signingCredentialsForCell.TryGetValue($"{ConvertHoloHashToString(cellId[1])}:{ConvertHoloHashToString(cellId[0])}", out SigningCredentials credentials) ? credentials.CapSecret : null;
        }

        /// <summary>The capability secret HoloNET created for this agent and DNA's zome-call grant (null if it has none).</summary>
        public byte[] GetCapGrantSecret(string agentPubKey, string dnaHash)
        {
            //return _signingCredentialsForCell[$"{agentPubKey}:{dnaHash}"].CapSecret; // threw KeyNotFoundException for a cell with no credentials
            return _signingCredentialsForCell.TryGetValue($"{agentPubKey}:{dnaHash}", out SigningCredentials credentials) ? credentials.CapSecret : null;
        }

        private async Task<AppInterfaceAttachedCallBackEventArgs> GetOrAttachAppInterfaceAsync(string installedAppId)
        {
            var interfaces = await ListInterfacesAsync();
            if (interfaces == null || interfaces.IsError)
                return new AppInterfaceAttachedCallBackEventArgs
                {
                    IsError = true,
                    Message = interfaces?.Message ?? "The conductor did not list app interfaces."
                };

            var existing = interfaces.AppInterfaces.FirstOrDefault(
                appInterface => appInterface.InstalledAppId == installedAppId);
            if (existing != null)
                return new AppInterfaceAttachedCallBackEventArgs { Port = existing.Port };

            return await CallFunctionAsync(HoloNETRequestType.AdminAttachAppInterface, "attach_app_interface",
                new AttachAppInterfaceRequest
                {
                    danger_bind_addr = "127.0.0.1",
                    installed_app_id = installedAppId
                }, _taskCompletionAppInterfaceAttachedCallBack, "OnAppInterfaceAttachedCallBack",
                ConductorResponseCallBackMode.WaitForHolochainConductorResponse, null);
        }

        public async Task<AppInterfaceAttachedCallBackEventArgs> AttachAppInterfaceAsync(UInt16? port = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminAttachAppInterface, "attach_app_interface", new AttachAppInterfaceRequest()
            {
                port = port
            }, _taskCompletionAppInterfaceAttachedCallBack, "OnAppInterfaceAttachedCallBack", conductorResponseCallBackMode, id);
        }

        public AppInterfaceAttachedCallBackEventArgs AttachAppInterface(UInt16? port = null, string id = null)
        {
            //return Task.Run(() => AttachAppInterfaceAsync(port, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => AttachAppInterfaceAsync(port, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => AttachAppInterfaceAsync(port, mode, id));
        }

        [System.Obsolete("Holochain 0.7.0 has no such AdminRequest; the conductor returns an error. Install DNAs via InstallApp with a hApp bundle.")]
        public async Task<DnaRegisteredCallBackEventArgs> RegisterDnaAsync(string path, string network_seed = null, object properties = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await RegisterDnaAsync(path, null, null, network_seed, properties, conductorResponseCallBackMode, id);
        }

        [System.Obsolete("Holochain 0.7.0 has no such AdminRequest; the conductor returns an error. Install DNAs via InstallApp with a hApp bundle.")]
        public DnaRegisteredCallBackEventArgs RegisterDna(string path, string network_seed = null, object properties = null, string id = null)
        {
            //return Task.Run(() => RegisterDnaAsync(path, network_seed, properties, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => RegisterDnaAsync(path, network_seed, properties, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => RegisterDnaAsync(path, network_seed, properties, mode, id));
        }

        [System.Obsolete("Holochain 0.7.0 has no such AdminRequest; the conductor returns an error. Install DNAs via InstallApp with a hApp bundle.")]
        public async Task<DnaRegisteredCallBackEventArgs> RegisterDnaAsync(byte[] hash, string network_seed = null, object properties = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await RegisterDnaAsync(null, null, hash, network_seed, properties, conductorResponseCallBackMode, id);
        }

        [System.Obsolete("Holochain 0.7.0 has no such AdminRequest; the conductor returns an error. Install DNAs via InstallApp with a hApp bundle.")]
        public DnaRegisteredCallBackEventArgs RegisterDna(byte[] hash, string network_seed = null, object properties = null, string id = null)
        {
            //return Task.Run(() => RegisterDnaAsync(hash, network_seed, properties, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => RegisterDnaAsync(hash, network_seed, properties, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => RegisterDnaAsync(hash, network_seed, properties, mode, id));
        }

        [System.Obsolete("Holochain 0.7.0 has no such AdminRequest; the conductor returns an error. Install DNAs via InstallApp with a hApp bundle.")]
        public async Task<DnaRegisteredCallBackEventArgs> RegisterDnaAsync(DnaBundle bundle, string network_seed = null, object properties = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await RegisterDnaAsync(null, bundle, null, network_seed, properties, conductorResponseCallBackMode, id);
        }

        [System.Obsolete("Holochain 0.7.0 has no such AdminRequest; the conductor returns an error. Install DNAs via InstallApp with a hApp bundle.")]
        public DnaRegisteredCallBackEventArgs RegisterDna(DnaBundle bundle, string network_seed = null, object properties = null, string id = null)
        {
            //return Task.Run(() => RegisterDnaAsync(bundle, network_seed, properties, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => RegisterDnaAsync(bundle, network_seed, properties, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => RegisterDnaAsync(bundle, network_seed, properties, mode, id));
        }

        public async Task<GetAppInfoCallBackEventArgs> GetAppInfoAsync(string installedAppId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            GetAppInfoCallBackEventArgs result = new GetAppInfoCallBackEventArgs();
            AppsListedCallBackEventArgs listAppsResult = await ListAppsAsync(AppStatusFilter.All);

            if (listAppsResult != null && !listAppsResult.IsError)
            {
                foreach (AppInfo app in listAppsResult.Apps)
                {
                    if (app.installed_app_id == installedAppId)
                    {
                        result.AppInfo = app;
                        break;
                    }
                }
            }

            if (result.AppInfo == null)
            {
                result.IsError = true;
                //result.Message = "App Not Found";
                // A failed list_apps used to be reported as "App Not Found", hiding the conductor's error.
                result.Message = listAppsResult != null && listAppsResult.IsError ? listAppsResult.Message : "App Not Found";
            }

            return result;
        }

        public GetAppInfoCallBackEventArgs GetAppInfo(string installedAppId, string id = null)
        {
            //return Task.Run(() => GetAppInfoAsync(installedAppId, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetAppInfoAsync(installedAppId, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetAppInfoAsync(installedAppId, mode, id));
        }

        public async Task<AppsListedCallBackEventArgs> ListAppsAsync(AppStatusFilter appStatusFilter, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            _updateDnaHashAndAgentPubKey = false;

            return await CallFunctionAsync(HoloNETRequestType.AdminListApps, "list_apps", new ListAppsRequest()
            {
                status_filter = appStatusFilter.ToWireValue()
            }, _taskCompletionAppsListedCallBack, "OnAppsListedCallBack", conductorResponseCallBackMode, id);
        }

        public AppsListedCallBackEventArgs ListApps(AppStatusFilter appStatusFilter, string id = null)
        {
            //return Task.Run(() => ListAppsAsync(appStatusFilter, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => ListAppsAsync(appStatusFilter, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => ListAppsAsync(appStatusFilter, mode, id));
        }

        public async Task<DnasListedCallBackEventArgs> ListDnasAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminListDnas, "list_dnas", null, _taskCompletionDnasListedCallBack, "OnDnasListedCallBack", conductorResponseCallBackMode, id);
        }

        public DnasListedCallBackEventArgs ListDnas(string id = null)
        {
            //return Task.Run(() => ListDnasAsync(ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => ListDnasAsync(ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => ListDnasAsync(mode, id));
        }

        public async Task<CellIdsListedCallBackEventArgs> ListCellIdsAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminListCellIds, "list_cell_ids", null, _taskCompletionCellIdsListedCallBack, "OnCellIdsListed", conductorResponseCallBackMode, id);
        }

        public CellIdsListedCallBackEventArgs ListCellIds(string id = null)
        {
            //return Task.Run(() => ListCellIdsAsync(ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => ListCellIdsAsync(ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => ListCellIdsAsync(mode, id));
        }

        public async Task<AppInterfacesListedCallBackEventArgs> ListInterfacesAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminListAppInterfaces, "list_app_interfaces", null, _taskCompletionAppInterfacesListedCallBack, "OnAppInterfacesListedCallBack", conductorResponseCallBackMode, id);
        }

        public AppInterfacesListedCallBackEventArgs ListInterfaces(string id = null)
        {
            //return Task.Run(() => ListInterfacesAsync(ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => ListInterfacesAsync(ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => ListInterfacesAsync(mode, id));
        }

        /// <summary>
        /// Dump the full state of the specified cell, including its chain and DHT shard, as JSON.
        /// </summary>
        /// <param name="cellId">The cell id to dump the full state for.</param>
        /// <param name="dHTOpsCursor">The last seen DhtOp RowId, returned in the full dump state. Only DhtOps with RowId greater than the cursor will be returned.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<FullStateDumpedCallBackEventArgs> DumpFullStateAsync(byte[][] cellId, int? dHTOpsCursor = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            //return await CallFunctionAsync(HoloNETRequestType.AdminDumpFullState, "dump_full_state", new DumpFullStateRequest()
            //{
            //    cell_id = cellId,
            //    dht_ops_cursor = dHTOpsCursor
            //}, _taskCompletionFullStateDumpedCallBack, "OnFullStateDumpedCallBack", conductorResponseCallBackMode, id);

            // The cursor is a DhtOpsCursor struct, so a number can't be sent (the conductor rejected the request). Use the
            // DhtOpsCursor overload to page; this one always starts at the first page.
            if (dHTOpsCursor != null)
                Logger.Log("DumpFullStateAsync: an integer dht_ops_cursor isn't valid in Holochain 0.7 and is ignored; pass a DhtOpsCursor instead.", LogType.Warning);

            return await DumpFullStateAsync(cellId, (DhtOpsCursor)null, null, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Dumps the full state of a cell, a page at a time: pass the previous result's
        /// <c>integration_dump.dht_ops_cursor</c> as <paramref name="cursor"/> for the next page, and
        /// <paramref name="limit"/> to cap the DHT ops per page.
        /// </summary>
        public async Task<FullStateDumpedCallBackEventArgs> DumpFullStateAsync(byte[][] cellId, DhtOpsCursor cursor, uint? limit = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDumpFullState, "dump_full_state", new DumpFullStateRequest()
            {
                cell_id = cellId,
                dht_ops_cursor = cursor,
                limit = limit
            }, _taskCompletionFullStateDumpedCallBack, "OnFullStateDumpedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Dump the full state of the specified cell, including its chain and DHT shard, as JSON.
        /// </summary>
        /// <param name="cellId">The cell id to dump the full state for.</param>
        /// <param name="dHTOpsCursor">The last seen DhtOp RowId, returned in the full dump state. Only DhtOps with RowId greater than the cursor will be returned.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public FullStateDumpedCallBackEventArgs DumpFullState(byte[][] cellId, int? dHTOpsCursor = null, string id = null)
        {
            //return Task.Run(() => DumpFullStateAsync(cellId, dHTOpsCursor, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpFullStateAsync(cellId, dHTOpsCursor, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpFullStateAsync(cellId, dHTOpsCursor, mode, id));
        }

        /// <summary>
        /// Dump the full state of the specified cell, including its chain and DHT shard, as JSON.
        /// </summary>
        /// <param name="agentPubKey">The AgentPubKey for the cell to dump the full state for.</param>
        /// <param name="dnaHash">The DnaHash for the cell to dump the full state for.</param>
        /// <param name="dHTOpsCursor">The last seen DhtOp RowId, returned in the full dump state. Only DhtOps with RowId greater than the cursor will be returned.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<FullStateDumpedCallBackEventArgs> DumpFullStateAsync(string agentPubKey, string dnaHash, int? dHTOpsCursor = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await DumpFullStateAsync(GetCellId(dnaHash, agentPubKey), dHTOpsCursor, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Dump the full state of the specified cell, including its chain and DHT shard, as JSON.
        /// </summary>
        /// <param name="agentPubKey">The AgentPubKey for the cell to dump the full state for.</param>
        /// <param name="dnaHash">The DnaHash for the cell to dump the full state for.</param>
        /// <param name="dHTOpsCursor">The last seen DhtOp RowId, returned in the full dump state. Only DhtOps with RowId greater than the cursor will be returned.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public FullStateDumpedCallBackEventArgs DumpFullState(string agentPubKey, string dnaHash, int? dHTOpsCursor = null, string id = null)
        {
            //return Task.Run(() => DumpFullStateAsync(agentPubKey, dnaHash, dHTOpsCursor, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpFullStateAsync(agentPubKey, dnaHash, dHTOpsCursor, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpFullStateAsync(agentPubKey, dnaHash, dHTOpsCursor, mode, id));
        }

        /// <summary>
        /// Dump the full state of the specified cell, including its chain and DHT shard, as JSON. This will dump the state for the current AgentPubKey/DnaHash stored in HoloNETDNA.AgentPubKey & HoloNETDNA.DnaHash. If there it is not stored in the HoloNETDNA it will automatically generate one for you and retrieve from the conductor.
        /// </summary>
        /// <param name="dHTOpsCursor">The last seen DhtOp RowId, returned in the full dump state. Only DhtOps with RowId greater than the cursor will be returned.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<FullStateDumpedCallBackEventArgs> DumpFullStateAsync(int? dHTOpsCursor = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await DumpFullStateAsync(await GetCellIdAsync(), dHTOpsCursor, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Dump the full state of the specified cell, including its chain and DHT shard, as JSON. This will dump the state for the current AgentPubKey/DnaHash stored in HoloNETDNA.AgentPubKey & HoloNETDNA.DnaHash.
        /// </summary>
        /// <param name="dHTOpsCursor">The last seen DhtOp RowId, returned in the full dump state. Only DhtOps with RowId greater than the cursor will be returned.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public FullStateDumpedCallBackEventArgs DumpFullState(int? dHTOpsCursor = null, string id = null)
        {
            //return Task.Run(() => DumpFullStateAsync(dHTOpsCursor, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpFullStateAsync(dHTOpsCursor, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpFullStateAsync(dHTOpsCursor, mode, id));
        }

        /// <summary>
        /// Dump the state of the specified cell, including its source chain, as JSON.
        /// </summary>
        /// <param name="cellId">The cell id to dump the full state for.</param>
        /// <param name="dHTOpsCursor">The last seen DhtOp RowId, returned in the full dump state. Only DhtOps with RowId greater than the cursor will be returned.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        /// <summary>
        /// Dumps a cell's source chain a page at a time: <paramref name="sourceChainCursor"/> is a <see cref="SourceChainCursor"/>
        /// value (start after a sequence number or action) and <paramref name="limit"/> caps the records per page.
        /// </summary>
        public async Task<StateDumpedCallBackEventArgs> DumpStateAsync(byte[][] cellId, object sourceChainCursor, uint? limit = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDumpState, "dump_state", new DumpStateRequest()
            {
                cell_id = cellId,
                source_chain_cursor = sourceChainCursor,
                limit = limit
            }, _taskCompletionStateDumpedCallBack, "OnStateDumpedCallBack", conductorResponseCallBackMode, id);
        }

        public async Task<StateDumpedCallBackEventArgs> DumpStateAsync(byte[][] cellId, int? dHTOpsCursor = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDumpState, "dump_state", new DumpStateRequest()
            {
                cell_id = cellId
            }, _taskCompletionStateDumpedCallBack, "OnStateDumpedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Dump the state of the specified cell, including its source chain, as JSON.
        /// </summary>
        /// <param name="cellId">The cell id to dump the full state for.</param>
        /// <param name="dHTOpsCursor">The last seen DhtOp RowId, returned in the full dump state. Only DhtOps with RowId greater than the cursor will be returned.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public StateDumpedCallBackEventArgs DumpState(byte[][] cellId, int? dHTOpsCursor = null, string id = null)
        {
            //return Task.Run(() => DumpStateAsync(cellId, dHTOpsCursor, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpStateAsync(cellId, dHTOpsCursor, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpStateAsync(cellId, dHTOpsCursor, mode, id));
        }

        /// <summary>
        /// Dump the state of the specified cell, including its source chain, as JSON.
        /// </summary>
        /// <param name="agentPubKey">The AgentPubKey for the cell to dump the full state for.</param>
        /// <param name="dnaHash">The DnaHash for the cell to dump the full state for.</param>
        /// <param name="dHTOpsCursor"></param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<StateDumpedCallBackEventArgs> DumpStateAsync(string agentPubKey, string dnaHash, int? dHTOpsCursor = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await DumpStateAsync(GetCellId(dnaHash, agentPubKey), dHTOpsCursor, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Dump the state of the specified cell, including its source chain, as JSON.
        /// </summary>
        /// <param name="agentPubKey">The AgentPubKey for the cell to dump the full state for.</param>
        /// <param name="dnaHash">The DnaHash for the cell to dump the full state for.</param>
        /// <param name="dHTOpsCursor"></param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public StateDumpedCallBackEventArgs DumpState(string agentPubKey, string dnaHash, int? dHTOpsCursor = null, string id = null)
        {
            //return Task.Run(() => DumpStateAsync(agentPubKey, dnaHash, dHTOpsCursor, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpStateAsync(agentPubKey, dnaHash, dHTOpsCursor, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpStateAsync(agentPubKey, dnaHash, dHTOpsCursor, mode, id));
        }

        /// <summary>
        /// Dump the state of the specified cell, including its source chain, as JSON. This will dump the state for the current AgentPubKey/DnaHash stored in HoloNETDNA.AgentPubKey & HoloNETDNA.DnaHash.
        /// </summary>
        /// <param name="dHTOpsCursor"></param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<StateDumpedCallBackEventArgs> DumpStateAsync(int? dHTOpsCursor = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await DumpStateAsync(await GetCellIdAsync(), dHTOpsCursor, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Dump the state of the specified cell, including its source chain, as JSON. This will dump the state for the current AgentPubKey/DnaHash stored in HoloNETDNA.AgentPubKey & HoloNETDNA.DnaHash.
        /// </summary>
        /// <param name="dHTOpsCursor"></param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public StateDumpedCallBackEventArgs DumpState(int? dHTOpsCursor = null, string id = null)
        {
            //return Task.Run(() => DumpStateAsync(dHTOpsCursor, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpStateAsync(dHTOpsCursor, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpStateAsync(dHTOpsCursor, mode, id));
        }


        /// <summary>
        /// Get the DNA definition for the specified DNA hash.
        /// </summary>
        /// <param name="dnaHash">The hash of the dna.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<DnaDefinitionReturnedCallBackEventArgs> GetDnaDefinitionAsync(byte[] dnaHash, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            // 0.7.0: AdminRequest::GetDnaDefinition(Box<CellId>) takes a cell, not a DNA hash.
            // Use any installed cell running this DNA.
            CellIdsListedCallBackEventArgs cells = await ListCellIdsAsync();
            byte[][] cellId = cells?.CellIds?.Find(c => c != null && c.Length == 2 && System.Linq.Enumerable.SequenceEqual(c[0], dnaHash));

            if (cellId == null)
            {
                DnaDefinitionReturnedCallBackEventArgs notFound = new DnaDefinitionReturnedCallBackEventArgs { IsError = true, Message = "No installed cell runs this DNA; Holochain 0.7.0 needs a CellId for get_dna_definition." };
                return notFound;
            }

            return await GetDnaDefinitionAsync(cellId, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Get the DNA definition for the specified cell (Holochain 0.7.0: AdminRequest::GetDnaDefinition(Box&lt;CellId&gt;)).
        /// </summary>
        public async Task<DnaDefinitionReturnedCallBackEventArgs> GetDnaDefinitionAsync(byte[][] cellId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminGetDnaDefinition, "get_dna_definition", cellId, _taskCompletionDnaDefinitionReturnedCallBack, "OnDnaDefinitionReturnedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Get the DNA definition for the specified DNA hash.
        /// </summary>
        /// <param name="dnaHash">The hash of the dna.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public DnaDefinitionReturnedCallBackEventArgs GetDnaDefinition(byte[] dnaHash, string id = null)
        {
            //return Task.Run(() => GetDnaDefinitionAsync(dnaHash, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetDnaDefinitionAsync(dnaHash, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetDnaDefinitionAsync(dnaHash, mode, id));
        }

        /// <summary>
        /// Get the DNA definition for the specified DNA hash.
        /// </summary>
        /// <param name="dnaHash">The hash of the dna.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<DnaDefinitionReturnedCallBackEventArgs> GetDnaDefinitionAsync(string dnaHash, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await GetDnaDefinitionAsync(ConvertHoloHashToBytes(dnaHash), conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Get the DNA definition for the specified DNA hash.
        /// </summary>
        /// <param name="dnaHash">The hash of the dna.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public DnaDefinitionReturnedCallBackEventArgs GetDnaDefinition(string dnaHash, string id = null)
        {
            //return Task.Run(() => GetDnaDefinitionAsync(dnaHash, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetDnaDefinitionAsync(dnaHash, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetDnaDefinitionAsync(dnaHash, mode, id));
        }

        /// <summary>
        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(byte[] dnaHash, string path, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await UpdateCoordinatorsAsync(dnaHash, path, null, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="dnaHash"></param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CoordinatorsUpdatedCallBackEventArgs UpdateCoordinators(byte[] dnaHash, string path, string id = null)
        {
            //return Task.Run(() => UpdateCoordinatorsAsync(dnaHash, path, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => UpdateCoordinatorsAsync(dnaHash, path, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => UpdateCoordinatorsAsync(dnaHash, path, mode, id));
        }

        /// <summary>
        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(string dnaHash, string path, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await UpdateCoordinatorsAsync(ConvertHoloHashToBytes(dnaHash), path, null, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="dnaHash"></param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CoordinatorsUpdatedCallBackEventArgs UpdateCoordinators(string dnaHash, string path, string id = null)
        {
            //return Task.Run(() => UpdateCoordinatorsAsync(dnaHash, path, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => UpdateCoordinatorsAsync(dnaHash, path, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => UpdateCoordinatorsAsync(dnaHash, path, mode, id));
        }

        /// <summary>
        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(byte[] dnaHash, CoordinatorBundle bundle, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await UpdateCoordinatorsAsync(dnaHash, null, bundle, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="dnaHash"></param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CoordinatorsUpdatedCallBackEventArgs UpdateCoordinators(byte[] dnaHash, CoordinatorBundle bundle, string id = null)
        {
            //return Task.Run(() => UpdateCoordinatorsAsync(dnaHash, bundle, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => UpdateCoordinatorsAsync(dnaHash, bundle, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => UpdateCoordinatorsAsync(dnaHash, bundle, mode, id));
        }

        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(string dnaHash, CoordinatorBundle bundle, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await UpdateCoordinatorsAsync(ConvertHoloHashToBytes(dnaHash), null, bundle, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="dnaHash"></param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CoordinatorsUpdatedCallBackEventArgs UpdateCoordinators(string dnaHash, CoordinatorBundle bundle, string id = null)
        {
            //return Task.Run(() => UpdateCoordinatorsAsync(dnaHash, bundle, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => UpdateCoordinatorsAsync(dnaHash, bundle, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => UpdateCoordinatorsAsync(dnaHash, bundle, mode, id));
        }


        /// <summary>
        /// Request all available info about an agent.
        /// </summary>
        /// <param name="cellId">The cell id to retrive the angent info for.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<AgentInfoReturnedCallBackEventArgs> GetAgentInfoAsync(byte[][] cellId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            // 0.7.0 filters agent info by DNA, so only the cell's DNA hash (cellId[0]) is used.
            return await CallFunctionAsync(HoloNETRequestType.AdminAgentInfo, "agent_info", new GetAgentInfoRequest()
            {
                dna_hashes = cellId != null ? new[] { cellId[0] } : null
            }, _taskCompletionAgentInfoReturnedCallBack, "OnAgentInfoReturnedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Request all available info about an agent.
        /// </summary>
        /// <param name="cellId">The cell id to retrive the angent info for.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public AgentInfoReturnedCallBackEventArgs GetAgentInfo(byte[][] cellId, string id = null)
        {
            //return Task.Run(() => GetAgentInfoAsync(cellId, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetAgentInfoAsync(cellId, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetAgentInfoAsync(cellId, mode, id));
        }

        /// <summary>
        /// Request all available info about an agent.
        /// </summary>
        /// <param name="agentPubKey">The AgentPubKey for the cell to dump the full state for.</param>
        /// <param name="dnaHash">The DnaHash for the cell to dump the full state for.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<AgentInfoReturnedCallBackEventArgs> GetAgentInfoAsync(string agentPubKey, string dnaHash, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await GetAgentInfoAsync(GetCellId(dnaHash, agentPubKey), conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Request all available info about an agent.
        /// </summary>
        /// <param name="agentPubKey">The AgentPubKey for the cell to dump the full state for.</param>
        /// <param name="dnaHash">The DnaHash for the cell to dump the full state for.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public AgentInfoReturnedCallBackEventArgs GetAgentInfo(string agentPubKey, string dnaHash, string id = null)
        {
            //return Task.Run(() => GetAgentInfoAsync(agentPubKey, dnaHash, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetAgentInfoAsync(agentPubKey, dnaHash, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetAgentInfoAsync(agentPubKey, dnaHash, mode, id));
        }

        /// <summary>
        /// Request all available info about an agent. This will retreive info for the current AgentPubKey/DnaHash stored in HoloNETDNA.AgentPubKey & HoloNETDNA.DnaHash.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<AgentInfoReturnedCallBackEventArgs> GetAgentInfoAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            // Filters by HoloNETDNA.DnaHash when set; otherwise asks for every DNA (previously threw).
            byte[][] cellId = string.IsNullOrEmpty(HoloNETDNA.DnaHash) ? null : await GetCellIdAsync();
            return await GetAgentInfoAsync(cellId, conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Request all available info about an agent. This will retreive info for the current AgentPubKey/DnaHash stored in HoloNETDNA.AgentPubKey & HoloNETDNA.DnaHash.
        /// </summary>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public AgentInfoReturnedCallBackEventArgs GetAgentInfo(string id = null)
        {
            //return Task.Run(() => GetAgentInfoAsync(ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetAgentInfoAsync(ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetAgentInfoAsync(mode, id));
        }

        /// <summary>
        ///  Add existing agent(s) to Holochain.
        /// </summary>
        /// <param name="agentInfos">The agentInfo's to add.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        /// <summary>
        /// Adds signed agent infos to the conductor's peer store (Holochain 0.7.0 <c>add_agent_info { agent_infos: Vec&lt;String&gt; }</c>).
        /// Pass the encoded strings from <see cref="AgentInfoReturnedCallBackEventArgs.AgentInfos"/> (e.g. from another conductor).
        /// </summary>
        public async Task<AgentInfoAddedCallBackEventArgs> AddAgentInfoAsync(IEnumerable<string> agentInfos, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminAddAgentInfo, "add_agent_info", new AddAgentInfoRequest()
            {
                agent_infos = agentInfos?.Cast<object>().ToArray() ?? Array.Empty<object>()
            }, _taskCompletionAgentInfoAddedCallBack, "OnAgentInfoAddedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Adds admin websocket interfaces (Holochain 0.7.0 <c>add_admin_interfaces</c>). Each port gets a websocket interface
        /// accepting <paramref name="allowedOrigins"/> ("*" for any origin, or a comma-separated list).
        /// </summary>
        public async Task<AdminInterfacesAddedCallBackEventArgs> AddAdminInterfacesAsync(IEnumerable<ushort> ports, string allowedOrigins = "*", ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            // Vec<AdminInterfaceConfig { driver: InterfaceDriver::Websocket { port, danger_bind_addr, allowed_origins } }>,
            // InterfaceDriver is internally tagged with "type". A tuple variant, so the value is the bare list.
            var configs = ports.Select(port => new Dictionary<string, object>
            {
                ["driver"] = new Dictionary<string, object>
                {
                    ["type"] = "websocket",
                    ["port"] = port,
                    ["danger_bind_addr"] = null,
                    ["allowed_origins"] = allowedOrigins
                }
            }).ToArray();

            return await CallFunctionAsync(HoloNETRequestType.AdminAddAdminInterfaces, "add_admin_interfaces", configs,
                _taskCompletionAdminInterfacesAddedCallBack, "OnAdminInterfacesAddedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Holochain 0.7.1+: lets other agents send direct signals to <paramref name="cellId"/> (grant_direct_signal_capability).
        /// Holochain 0.7.0 doesn't have this request and returns an error.
        /// </summary>
        public async Task<DirectSignalCapabilityGrantedCallBackEventArgs> GrantDirectSignalCapabilityAsync(byte[][] cellId, string tag, CapGrantAccessType access = CapGrantAccessType.Unrestricted, byte[] secret = null, byte[][] assignees = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminGrantDirectSignalCapability, "grant_direct_signal_capability",
                DirectSignalGrants.Request(cellId, tag, access, secret, assignees),
                _taskCompletionDirectSignalCapabilityGrantedCallBack, "OnDirectSignalCapabilityGrantedCallBack", conductorResponseCallBackMode, id);
        }

        public DirectSignalCapabilityGrantedCallBackEventArgs GrantDirectSignalCapability(byte[][] cellId, string tag, CapGrantAccessType access = CapGrantAccessType.Unrestricted, byte[] secret = null, byte[][] assignees = null, string id = null)
        {
            //return Task.Run(() => GrantDirectSignalCapabilityAsync(cellId, tag, access, secret, assignees, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GrantDirectSignalCapabilityAsync(cellId, tag, access, secret, assignees, mode, id));
        }

        [System.Obsolete("Holochain 0.7.0 agent infos are encoded strings; use AddAgentInfoAsync(IEnumerable<string>).")]
        public async Task<AgentInfoAddedCallBackEventArgs> AddAgentInfoAsync(AgentInfo[] agentInfos, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminAddAgentInfo, "add_agent_info", new AddAgentInfoRequest()
            {
                agent_infos = agentInfos
            }, _taskCompletionAgentInfoAddedCallBack, "OnAgentInfoAddedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        ///  Add existing agent(s) to Holochain.
        /// </summary>
        /// <param name="agentInfos">The agentInfo's to add.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public AgentInfoAddedCallBackEventArgs AddAgentInfo(AgentInfo[] agentInfos, string id = null)
        {
            //return Task.Run(() => AddAgentInfoAsync(agentInfos, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => AddAgentInfoAsync(agentInfos, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => AddAgentInfoAsync(agentInfos, mode, id));
        }

        /// <summary>
        /// Delete a clone cell that was previously disabled.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="roleName">The clone id (string/rolename).</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CloneCellDeletedCallBackEventArgs> DeleteCloneCellAsync(string appId, string roleName, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDeleteClonedCell, "delete_clone_cell", new DeleteCloneCellRequest()
            {
                app_id = appId,
                clone_cell_id = CloneCellId.Normalize(roleName)
            }, _taskCompletionCloneCellDeletedCallBack, "OnCloneCellDeletedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        ///  Delete a clone cell that was previously disabled.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="cellId"> The cell id of the cloned cell.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CloneCellDeletedCallBackEventArgs DeleteCloneCell(string appId, string roleName, string id = null)
        {
            //return Task.Run(() => DeleteCloneCellAsync(appId, roleName, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DeleteCloneCellAsync(appId, roleName, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DeleteCloneCellAsync(appId, roleName, mode, id));
        }

        /// <summary>
        /// Delete a clone cell that was previously disabled.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="cellId"> The cell id of the cloned cell.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CloneCellDeletedCallBackEventArgs> DeleteCloneCellAsync(string appId, byte[][] cellId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDeleteClonedCell, "delete_clone_cell", new DeleteCloneCellRequest()
            {
                app_id = appId,
                clone_cell_id = CloneCellId.Normalize(cellId)
            }, _taskCompletionCloneCellDeletedCallBack, "OnCloneCellDeletedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        ///  Delete a clone cell that was previously disabled.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="cellId"> The cell id of the cloned cell.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CloneCellDeletedCallBackEventArgs DeleteCloneCell(string appId, byte[][] cellId, string id = null)
        {
            //return Task.Run(() => DeleteCloneCellAsync(appId, cellId, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DeleteCloneCellAsync(appId, cellId, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DeleteCloneCellAsync(appId, cellId, mode, id));
        }

        /// <summary>
        /// Delete a clone cell that was previously disabled.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="agentPubKey">The AgentPubKey for the cell.</param>
        /// <param name="dnaHash">The DnaHash for the cell.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CloneCellDeletedCallBackEventArgs> DeleteCloneCellAsync(string appId, string agentPubKey, string dnaHash, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await DeleteCloneCellAsync(appId, GetCellId(dnaHash, agentPubKey), conductorResponseCallBackMode, id);
        }

        /// <summary>
        ///  Delete a clone cell that was previously disabled.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="agentPubKey">The AgentPubKey for the cell.</param>
        /// <param name="dnaHash">The DnaHash for the cell.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CloneCellDeletedCallBackEventArgs DeleteCloneCell(string appId, string agentPubKey, string dnaHash, string id = null)
        {
            //return Task.Run(() => DeleteCloneCellAsync(appId, agentPubKey, dnaHash, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DeleteCloneCellAsync(appId, agentPubKey, dnaHash, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DeleteCloneCellAsync(appId, agentPubKey, dnaHash, mode, id));
        }

        /// <summary>
        /// Delete a clone cell that was previously disabled. This will use the current AgentPubKey/DnaHash stored in HoloNETDNA.AgentPubKey & HoloNETDNA.DnaHash.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CloneCellDeletedCallBackEventArgs> DeleteCloneCellAsync(string appId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await DeleteCloneCellAsync(appId, await GetCellIdAsync(), conductorResponseCallBackMode, id);
        }

        /// <summary>
        ///  Delete a clone cell that was previously disabled. This will use the current AgentPubKey/DnaHash stored in HoloNETDNA.AgentPubKey & HoloNETDNA.DnaHash.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CloneCellDeletedCallBackEventArgs DeleteCloneCell(string appId, string id = null)
        {
            //return Task.Run(() => DeleteCloneCellAsync(appId, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DeleteCloneCellAsync(appId, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DeleteCloneCellAsync(appId, mode, id));
        }

        /// <summary>
        /// Get'the storgage info used by hApps.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<StorageInfoReturnedCallBackEventArgs> GetStorageInfoAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminStorageInfo, "storage_info", null, _taskCompletionStorageInfoReturnedCallBack, "OnStorageInfoReturnedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Get'the storgage info used by hApps.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="cloneCellId"> The clone id or cell id of the clone cell. Can be RoleName (string) or CellId (byte[][]).</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public StorageInfoReturnedCallBackEventArgs GetStorageInfo(string id = null)
        {
            //return Task.Run(() => GetStorageInfoAsync(ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetStorageInfoAsync(ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetStorageInfoAsync(mode, id));
        }

        /// <summary>
        /// Dump raw json network statistics from the backend networking lib.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<NetworkStatsDumpedCallBackEventArgs> DumpNetworkStatsAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDumpNetworkStats, "dump_network_stats", null, _taskCompletionNetworkStatsDumpedCallBack, "OnNetworkStatsDumpedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        ///  Dump raw json network statistics from the backend networking lib.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="cloneCellId"> The clone id or cell id of the clone cell. Can be RoleName (string) or CellId (byte[][]).</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public NetworkStatsDumpedCallBackEventArgs DumpNetworkStats(string id = null)
        {
            //return Task.Run(() => DumpNetworkStatsAsync(ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpNetworkStatsAsync(ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpNetworkStatsAsync(mode, id));
        }

        /// <summary>
        /// Dump the network metrics tracked by kitsune.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<NetworkMetricsDumpedCallBackEventArgs> DumpNetworkMetricsAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDumpNetworkMetrics, "dump_network_metrics", new DumpNetworkMetricsRequest(), _taskCompletionNetworkMetricsDumpedCallBack, "OnNetworkMetricsDumpedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>Network metrics for one DNA (or all when <paramref name="dnaHash"/> is null), optionally with the DHT summary.</summary>
        public async Task<NetworkMetricsDumpedCallBackEventArgs> DumpNetworkMetricsAsync(byte[] dnaHash, bool includeDhtSummary = false, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDumpNetworkMetrics, "dump_network_metrics", new DumpNetworkMetricsRequest { dna_hash = dnaHash, include_dht_summary = includeDhtSummary }, _taskCompletionNetworkMetricsDumpedCallBack, "OnNetworkMetricsDumpedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>The conductor's own state as JSON (dump_conductor_state).</summary>
        public async Task<ConductorStateDumpedCallBackEventArgs> DumpConductorStateAsync(ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDumpConductorState, "dump_conductor_state", null, _taskCompletionConductorStateDumpedCallBack, "OnConductorStateDumpedCallBack", conductorResponseCallBackMode, id);
        }

        public ConductorStateDumpedCallBackEventArgs DumpConductorState(string id = null)
        {
            //return Task.Run(() => DumpConductorStateAsync(ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpConductorStateAsync(mode, id));
        }

        /// <summary>
        ///  Dump the network metrics tracked by kitsune.
        /// </summary>
        /// <param name="appId">The app id that the clone cell belongs to.</param>
        /// <param name="cloneCellId"> The clone id or cell id of the clone cell. Can be RoleName (string) or CellId (byte[][]).</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public NetworkMetricsDumpedCallBackEventArgs DumpNetworkMetrics(string id = null)
        {
            //return Task.Run(() => DumpNetworkMetricsAsync(ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpNetworkMetricsAsync(ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpNetworkMetricsAsync(mode, id));
        }

        /// <summary>
        /// Dump DHT op timing information for a DNA (new in Holochain 0.7.0). Results are paginated;
        /// pass the cursor from a previous call to retrieve the next page.
        /// </summary>
        /// <param name="dnaHash">The DNA hash whose DHT arc to dump op timings for.</param>
        /// <param name="cursor">Pagination cursor from a previous DumpOpTimings call, or null to start from the beginning.</param>
        /// <param name="limit">Maximum number of ops to return. Null means no limit.</param>
        /// <param name="conductorResponseCallBackMode">The Conductor Response CallBack Mode.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<AdminOpTimingsDumpedCallBackEventArgs> DumpOpTimingsAsync(byte[] dnaHash, OpTimingsCursor cursor = null, uint? limit = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminDumpOpTimings, "dump_op_timings", new DumpOpTimingsRequest()
            {
                dna_hash = dnaHash,
                cursor = cursor,
                limit = limit
            }, _taskCompletionAdminOpTimingsDumpedCallBack, "OnAdminOpTimingsDumpedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Dump DHT op timing information for a DNA (new in Holochain 0.7.0).
        /// </summary>
        /// <param name="dnaHash">The DNA hash whose DHT arc to dump op timings for.</param>
        /// <param name="cursor">Pagination cursor from a previous DumpOpTimings call, or null to start from the beginning.</param>
        /// <param name="limit">Maximum number of ops to return. Null means no limit.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public AdminOpTimingsDumpedCallBackEventArgs DumpOpTimings(byte[] dnaHash, OpTimingsCursor cursor = null, uint? limit = null, string id = null)
        {
            //return Task.Run(() => DumpOpTimingsAsync(dnaHash, cursor, limit, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => DumpOpTimingsAsync(dnaHash, cursor, limit, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => DumpOpTimingsAsync(dnaHash, cursor, limit, mode, id));
        }

        /// <summary>
        /// "Graft" record's onto the source chain of the specified CellId.
        /// </summary>
        /// <param name="cellId">The cell that the records are being inserted into.</param>
        /// <param name="validate">If this is true, then the records will be validated before insertion. This is much slower but is useful for verifying the chain is valid. If this is false, then records will be inserted as is. This could lead to an invalid chain.</param>
        /// <param name="records">The records to be inserted into the source chain.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        [System.Obsolete("Holochain 0.7.0 has no GraftRecords AdminRequest; the conductor returns an error.")]
        public async Task<RecordsGraftedCallBackEventArgs> GraftRecordsAsync(byte[][] cellId, bool validate, object[] records, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminGraftRecords, "graft_records", new GraftRecordsRequest()
            {
                 cell_id = cellId,
                 validate = validate,
                 records = records
            }, _taskCompletionRecordsGraftedCallBack, "OnRecordsGraftedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        ///  Dump the network metrics tracked by kitsune.
        /// </summary>
        /// <param name="cellId">The cell that the records are being inserted into.</param>
        /// <param name="validate">If this is true, then the records will be validated before insertion. This is much slower but is useful for verifying the chain is valid. If this is false, then records will be inserted as is. This could lead to an invalid chain.</param>
        /// <param name="records">The records to be inserted into the source chain.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        [System.Obsolete("Holochain 0.7.0 has no GraftRecords AdminRequest; the conductor returns an error.")]
        public RecordsGraftedCallBackEventArgs GraftRecords(byte[][] cellId, bool validate, object[] records, string id = null)
        {
            //return Task.Run(() => GraftRecordsAsync(cellId, validate, records, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GraftRecordsAsync(cellId, validate, records, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GraftRecordsAsync(cellId, validate, records, mode, id));
        }

        public override async Task<byte[][]> GetCellIdAsync()
        {
            if (string.IsNullOrEmpty(HoloNETDNA.AgentPubKey))
                await GenerateAgentPubKeyAsync();

            return await base.GetCellIdAsync();
        }

        private async Task<AppInstalledCallBackEventArgs> InstallAppInternalAsync(string installedAppId, string hAppPath = null, AppBundle appBundle = null, string agentKey = null, Dictionary<string, byte[]> membraneProofs = null, string network_seed = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null, byte[] happBytes = null)
        {
            if (string.IsNullOrEmpty(agentKey))
            {
                if (string.IsNullOrEmpty(HoloNETDNA.AgentPubKey))
                    await GenerateAgentPubKeyAsync();

                agentKey = HoloNETDNA.AgentPubKey;
            }

            if (membraneProofs == null)
                membraneProofs = new Dictionary<string, byte[]>();

            Dictionary<string, object> source;
            try
            {
                source = BuildInstallAppSource(hAppPath, appBundle, happBytes);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException)
            {
                // Report like every other request failure instead of throwing out of the call.
                return new AppInstalledCallBackEventArgs { EndPoint = EndPoint, Id = id, IsError = true, Message = ex.Message };
            }

            return await CallFunctionAsync(HoloNETRequestType.AdminInstallApp, "install_app", new InstallAppRequest()
            {
                //source = BuildInstallAppSource(hAppPath, appBundle, happBytes),
                source = source,
                agent_key = ConvertHoloHashToBytes(agentKey),
                installed_app_id = installedAppId,
                roles_settings = InstallAppRequest.RolesSettingsFromMembraneProofs(membraneProofs),
                network_seed = network_seed
            }, _taskCompletionAppInstalledCallBack, "OnAppInstalledCallBack", conductorResponseCallBackMode, id);
        }

        // AppBundleSource is Path or Bytes (raw .happ file). An in-memory AppBundle has no verified
        // 0.7.0 packing, so callers must supply a .happ path; the old shape failed for every install anyway.
        private static Dictionary<string, object> BuildInstallAppSource(string hAppPath, AppBundle appBundle, byte[] happBytes = null)
        {
            if (!string.IsNullOrEmpty(hAppPath))
                return InstallAppRequest.SourceFromPath(hAppPath);

            if (happBytes != null && happBytes.Length > 0)
                return InstallAppRequest.SourceFromBytes(happBytes);

            if (appBundle != null)
                throw new NotSupportedException("Installing from an in-memory AppBundle is not supported with Holochain 0.7.0. Pass a .happ path, or its raw bytes via InstallAppFromBytesAsync.");

            throw new ArgumentException("A .happ path is required to install an app.", nameof(hAppPath));
        }

        Dictionary<string, string> _installingAppId = new Dictionary<string, string>();

        private void InstallAppInternal(string agentKey, string installedAppId, string hAppPath = null, AppBundle appBundle = null, Dictionary<string, byte[]> membraneProofs = null, string network_seed = null, string id = null)
        {
            // With no agent key this silently did nothing (generating one was an unfinished TODO). The async path generates the
            // key and installs; run it in the background, the result is raised on OnAppInstalledCallBack.
            FireAndForget(InstallAppInternalAsync(installedAppId, hAppPath, appBundle, agentKey, membraneProofs, network_seed, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id), "InstallApp");
//            if (string.IsNullOrEmpty(agentKey))
//            {
//                if (string.IsNullOrEmpty(HoloNETDNA.AgentPubKey))
//                {
//                    //TODO: Later we may want to add the same functionality in the async version to automatically retreive the agentPubKey but for non async version would require a little more work to store the values passed in in a dictionary keyed by id (id would need to be generated first).

//                    if (string.IsNullOrEmpty(id))
//                        id = GetRequestId();

//                    _installingAppId[id] = installedAppId;

//                    //    //_installingApp = true;
//                    //    //_installedAppId = installedAppId;
//                    //    //_hAppPath = hAppPath;
//                    //    //_appBundle = appBundle;
//                    //    //_membraneProofs
//                    //    GenerateAgentPubKey();
//                }

//                agentKey = HoloNETDNA.AgentPubKey;
//            }

//            if (!string.IsNullOrEmpty(agentKey))
//            {
//                if (membraneProofs == null)
//                    membraneProofs = new Dictionary<string, byte[]>();

//                CallFunction(HoloNETRequestType.AdminInstallApp, "install_app", new InstallAppRequest()
//            {
//                source = BuildInstallAppSource(hAppPath, appBundle),
//                agent_key = ConvertHoloHashToBytes(agentKey),
//                installed_app_id = installedAppId,
//                roles_settings = InstallAppRequest.RolesSettingsFromMembraneProofs(membraneProofs),
//                network_seed = network_seed
//            }, id);
//            }
        }

        private async Task<DnaRegisteredCallBackEventArgs> RegisterDnaAsync(string path, DnaBundle bundle, byte[] hash, string network_seed = null, object properties = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminRegisterDna, "register_dna", new RegisterDnaRequest()
            {
                path = path,
                bundle = bundle,
                hash = hash,
                modifiers = new DnaModifiers()
                {
                    network_seed = network_seed,
                    properties = properties
                }
            }, _taskCompletionDnaRegisteredCallBack, "OnDnaRegisteredCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Builds the grant_zome_call_capability payload. Holochain 0.7.0 wants
        /// <c>cap_grant: { tag, access, functions }</c>; 0.7.1 wants <c>cap_grant: { tag, constraint, grant: { functions } }</c>.
        /// <c>constraint</c> has the same <c>{ type, value }</c> shape as the old <c>access</c>.
        /// </summary>
        private object CreateGrantZomeCallCapabilityRequest(byte[][] cellId, CapGrantAccessType capGrantAccessType, Dictionary<GrantedFunctionsType, List<(string, string)>> grantedFunctions, byte[] signingKey, bool holochain071)
        {
            GrantZomeCallCapabilityRequest v070 = CreateGrantZomeCallCapabilityRequest(cellId, capGrantAccessType, grantedFunctions, signingKey);
            if (!holochain071)
                return v070;

            return new Dictionary<string, object>
            {
                ["cell_id"] = cellId,
                ["cap_grant"] = new Dictionary<string, object>
                {
                    ["tag"] = v070.cap_grant.tag,
                    ["constraint"] = v070.cap_grant.access,
                    ["grant"] = new Dictionary<string, object> { ["functions"] = v070.cap_grant.functions }
                }
            };
        }

        private static bool IsDeserializationError(string message) =>
            !string.IsNullOrEmpty(message) && message.IndexOf("deserializ", StringComparison.OrdinalIgnoreCase) >= 0;

        /// <summary>Holochain 0.7.0 shape (see the overload above).</summary>
        private GrantZomeCallCapabilityRequest CreateGrantZomeCallCapabilityRequest(byte[][] cellId, CapGrantAccessType capGrantAccessType, Dictionary<GrantedFunctionsType, List<(string, string)>> grantedFunctions, byte[] signingKey)
        {
            byte[] secret = _signingCredentialsForCell[$"{ConvertHoloHashToString(cellId[1])}:{ConvertHoloHashToString(cellId[0])}"].CapSecret;

            Dictionary<string, object> wireFunctions;
            if (grantedFunctions != null && grantedFunctions.ContainsKey(GrantedFunctionsType.Listed))
                wireFunctions = GrantedFunctions.Listed(grantedFunctions[GrantedFunctionsType.Listed]).Functions;
            else
                wireFunctions = GrantedFunctions.All().Functions;

            GrantZomeCallCapabilityRequest request = new GrantZomeCallCapabilityRequest()
            {
                cell_id = cellId,
                cap_grant = new ZomeCallCapGrant()
                {
                    tag = "zome-call-signing-key",
                    functions = wireFunctions,
                }
            };

            // Previously used CapGrantAccessAssigned/Unrestricted/Transferable, which serialised as
            // externally-tagged {"Assigned": {...}}; the conductor expects {"type": ..., "value": ...}.
            switch (capGrantAccessType)
            {
                case CapGrantAccessType.Assigned:
                    request.cap_grant.access = CapAccess.Assigned(secret, new byte[1][] { signingKey });
                    break;

                case CapGrantAccessType.Unrestricted:
                    request.cap_grant.access = CapAccess.Unrestricted();
                    break;

                case CapGrantAccessType.Transferable:
                    request.cap_grant.access = CapAccess.Transferable(secret);
                    break;
            }

            return request;
        }

        private (ZomeCallCapabilityGrantedCallBackEventArgs, Dictionary<GrantedFunctionsType, List<(string, string)>>, byte[]) AuthorizeSigningCredentials(byte[][] cellId, GrantedFunctionsType grantedFunctionsType, List<(string, string)> functions = null, string id = "")
        {
            if (cellId == null)
            {
                string msg = "Error occured in AuthorizeSigningCredentialsAsync function. cellId is null.";
                HandleError(msg, null);
                return (new ZomeCallCapabilityGrantedCallBackEventArgs() { IsError = true, EndPoint = EndPoint, Id = id, Message = msg }, null, null);
            }

            // The cell id carries the agent key, so HoloNETDNA.AgentPubKey isn't needed here (this check rejected valid cell ids).
            if (cellId.Length < 2 || cellId[1] == null)
            {
                string msg = "Error occured in AuthorizeSigningCredentialsAsync function. cellId has no agent key.";
                HandleError(msg, null);
                return (new ZomeCallCapabilityGrantedCallBackEventArgs() { IsError = true, EndPoint = EndPoint, Id = id, Message = msg }, null, null);
            }

            if (grantedFunctionsType == GrantedFunctionsType.Listed && functions == null)
            {
                string msg = "Error occured in AuthorizeSigningCredentialsAsync function. GrantedFunctionsType was set to Listed but no functions were passed in.";
                HandleError(msg, null);
                return (new ZomeCallCapabilityGrantedCallBackEventArgs() { IsError = true, EndPoint = EndPoint, Id = id, Message = msg }, null, null);
            }

            var signingSeed = new byte[32];
            using (var random = RandomNumberGenerator.Create())
                random.GetBytes(signingSeed);
            Ed25519.KeyPairFromSeed(out var signingPublicKey, out var signingPrivateKey, signingSeed);
            //byte[] DHTLocation = ConvertHoloHashToBytes(HoloNETDNA.AgentPubKey).TakeLast(4).ToArray();
            //byte[] signingKey = new byte[] { 132, 32, 36 }.Concat(pair.PublicKey).Concat(DHTLocation).ToArray();

            var signingKey = new byte[39];
            Buffer.BlockCopy(new byte[3] { 132, 32, 36 }, 0, signingKey, 0, 3);
            Buffer.BlockCopy(signingPublicKey, 0, signingKey, 3, 32);
            Buffer.BlockCopy(new byte[4] { 0, 0, 0, 0 }, 0, signingKey, 35, 4);

            Dictionary<GrantedFunctionsType, List<(string, string)>> grantedFunctions = new Dictionary<GrantedFunctionsType, List<(string, string)>>();

            if (grantedFunctionsType == GrantedFunctionsType.All)
                grantedFunctions[GrantedFunctionsType.All] = null;
            else
                grantedFunctions[GrantedFunctionsType.Listed] = functions;

            //_signingCredentialsForCell[cellId] = new SigningCredentials()
            //_signingCredentialsForCell[$"{HoloNETDNA.AgentPubKey}:{HoloNETDNA.DnaHash}"] = new SigningCredentials()
            _signingCredentialsForCell[$"{ConvertHoloHashToString(cellId[1])}:{ConvertHoloHashToString(cellId[0])}"] = new SigningCredentials()
            {
                CapSecret = GetCryptographicRandomBytes(64),
                KeyPair = new Data.Admin.Requests.Objects.KeyPair() { PrivateKey = signingPrivateKey, PublicKey = signingPublicKey },
                SigningKey = signingKey
            };

            return (new ZomeCallCapabilityGrantedCallBackEventArgs(), grantedFunctions, signingKey);
        }

        /// <summary>
        /// Update the coordinataor zomes.
        /// </summary>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnDumpFullStateCallBack' event when the conductor responds.   </param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(CellId cellId, string path,
            ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
            => SendCoordinatorUpdateAsync(cellId, new CoordinatorUpdateSource { Type = "path", Value = path }, conductorResponseCallBackMode, id);

        public Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(CellId cellId, CoordinatorBundle bundle,
            ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
            => SendCoordinatorUpdateAsync(cellId, new CoordinatorUpdateSource { Type = "bundle", Value = bundle }, conductorResponseCallBackMode, id);

        private async Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(byte[] dnaHash, string path, CoordinatorBundle bundle,
            ConductorResponseCallBackMode conductorResponseCallBackMode, string id)
        {
            var cells = await ListCellIdsAsync();
            if (cells.IsError)
                return new CoordinatorsUpdatedCallBackEventArgs { IsError = true, Message = cells.Message };

            var matches = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(cells.CellIds,
                candidate => candidate?.Length == 2 && System.Linq.Enumerable.SequenceEqual(candidate[0], dnaHash)));
            if (matches.Length != 1)
                return new CoordinatorsUpdatedCallBackEventArgs
                {
                    IsError = true,
                    Message = "A DNA hash must identify exactly one running cell. Specify a CellId when updating an individual cell."
                };

            var cellId = new CellId(matches[0][0], matches[0][1]);
            return bundle == null
                ? await UpdateCoordinatorsAsync(cellId, path, conductorResponseCallBackMode, id)
                : await UpdateCoordinatorsAsync(cellId, bundle, conductorResponseCallBackMode, id);
        }

        private Task<CoordinatorsUpdatedCallBackEventArgs> SendCoordinatorUpdateAsync(CellId cellId, CoordinatorUpdateSource source,
            ConductorResponseCallBackMode conductorResponseCallBackMode, string id)
        {
            return CallFunctionAsync(HoloNETRequestType.AdminUpdateCoordinators, "update_coordinators",
                new UpdateCoordinatorsRequest { CellId = cellId, Source = source },
                _taskCompletionCoordinatorsUpdatedCallBack, "OnCoordinatorsUpdatedCallBack", conductorResponseCallBackMode, id);
        }

        // New in Holochain 0.7.0 - Admin API.

        /// <summary>
        /// Revoke a previously granted zome call capability.
        /// </summary>
        /// <param name="actionHash">The ActionHash of the capability grant to revoke.</param>
        /// <param name="cellId">The CellId that the capability grant belongs to.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnZomeCallCapabilityRevokedCallBack' event when the conductor responds.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<ZomeCallCapabilityRevokedCallBackEventArgs> RevokeZomeCallCapabilityAsync(byte[] actionHash, CellId cellId, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminRevokeZomeCallCapability, "revoke_zome_call_capability", new RevokeZomeCallCapabilityRequest()
            {
                action_hash = actionHash,
                cell_id = cellId
            }, _taskCompletionZomeCallCapabilityRevokedCallBack, "OnZomeCallCapabilityRevokedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Revoke a previously granted zome call capability.
        /// </summary>
        /// <param name="actionHash">The ActionHash of the capability grant to revoke.</param>
        /// <param name="cellId">The CellId that the capability grant belongs to.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public ZomeCallCapabilityRevokedCallBackEventArgs RevokeZomeCallCapability(byte[] actionHash, CellId cellId, string id = null)
        {
            //return Task.Run(() => RevokeZomeCallCapabilityAsync(actionHash, cellId, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => RevokeZomeCallCapabilityAsync(actionHash, cellId, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => RevokeZomeCallCapabilityAsync(actionHash, cellId, mode, id));
        }

        /// <summary>
        /// List the capability grants for a given installed app.
        /// </summary>
        /// <param name="installedAppId">The InstalledAppId to list the capability grants for.</param>
        /// <param name="includeRevoked">Set this to true to also include revoked capability grants.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnCapabilityGrantsListedCallBack' event when the conductor responds.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<CapabilityGrantsListedCallBackEventArgs> ListCapabilityGrantsAsync(string installedAppId, bool includeRevoked = false, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            // Holochain 0.7.0 bug (conductor.rs capability_grant_info): with include_revoked = false it skips EVERY grant
            // (`if !include_revoked { continue; }`), not just revoked ones, so the list is always empty. Ask for all
            // grants and drop the revoked ones here instead. Previous request:
            //include_revoked = includeRevoked
            var result = await CallFunctionAsync(HoloNETRequestType.AdminListCapabilityGrants, "list_capability_grants", new ListCapabilityGrantsRequest()
            {
                installed_app_id = installedAppId,
                include_revoked = true
            }, _taskCompletionCapabilityGrantsListedCallBack, "OnCapabilityGrantsListedCallBack", conductorResponseCallBackMode, id);

            if (!includeRevoked && result?.CapGrants != null)
            {
                foreach (CellCapGrantInfo cell in result.CapGrants)
                    cell.cap_grants = cell.cap_grants?.Where(grant => grant.revoked_at == null).ToArray();
            }

            return result;
        }

        /// <summary>
        /// List the capability grants for a given installed app.
        /// </summary>
        /// <param name="installedAppId">The InstalledAppId to list the capability grants for.</param>
        /// <param name="includeRevoked">Set this to true to also include revoked capability grants.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CapabilityGrantsListedCallBackEventArgs ListCapabilityGrants(string installedAppId, bool includeRevoked = false, string id = null)
        {
            //return Task.Run(() => ListCapabilityGrantsAsync(installedAppId, includeRevoked, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => ListCapabilityGrantsAsync(installedAppId, includeRevoked, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => ListCapabilityGrantsAsync(installedAppId, includeRevoked, mode, id));
        }

        /// <summary>
        /// Get meta info about a peer that is known via the networking layer (kitsune2), via the admin interface.
        /// </summary>
        /// <param name="url">The peer's Url.</param>
        /// <param name="dnaHashes">Optionally restrict the returned info to these DnaHashes.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnPeerMetaInfoReturnedCallBack' event when the conductor responds.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<PeerMetaInfoReturnedCallBackEventArgs> GetPeerMetaInfoAsync(string url, List<byte[]> dnaHashes = null, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminPeerMetaInfo, "peer_meta_info", new PeerMetaInfoRequest()
            {
                url = url,
                dna_hashes = dnaHashes
            }, _taskCompletionPeerMetaInfoReturnedCallBack, "OnPeerMetaInfoReturnedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Get meta info about a peer that is known via the networking layer (kitsune2), via the admin interface.
        /// </summary>
        /// <param name="url">The peer's Url.</param>
        /// <param name="dnaHashes">Optionally restrict the returned info to these DnaHashes.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public PeerMetaInfoReturnedCallBackEventArgs GetPeerMetaInfo(string url, List<byte[]> dnaHashes = null, string id = null)
        {
            //return Task.Run(() => GetPeerMetaInfoAsync(url, dnaHashes, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetPeerMetaInfoAsync(url, dnaHashes, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetPeerMetaInfoAsync(url, dnaHashes, mode, id));
        }

        /// <summary>
        /// Issue a new app authentication token for the given installed app, used to authenticate connections on the app interface.
        /// </summary>
        /// <param name="installedAppId">The InstalledAppId to issue the token for.</param>
        /// <param name="expirySeconds">How many seconds before the token expires (0 = use the conductor default).</param>
        /// <param name="singleUse">Set this to true to make the token single use only.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnAppAuthenticationTokenIssuedCallBack' event when the conductor responds.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<AppAuthenticationTokenIssuedCallBackEventArgs> IssueAppAuthenticationTokenAsync(string installedAppId, ulong expirySeconds = 0, bool singleUse = false, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminIssueAppAuthenticationToken, "issue_app_authentication_token", new IssueAppAuthenticationTokenRequest()
            {
                installed_app_id = installedAppId,
                expiry_seconds = expirySeconds,
                single_use = singleUse
            }, _taskCompletionAppAuthenticationTokenIssuedCallBack, "OnAppAuthenticationTokenIssuedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Issue a new app authentication token for the given installed app, used to authenticate connections on the app interface.
        /// </summary>
        /// <param name="installedAppId">The InstalledAppId to issue the token for.</param>
        /// <param name="expirySeconds">How many seconds before the token expires (0 = use the conductor default).</param>
        /// <param name="singleUse">Set this to true to make the token single use only.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public AppAuthenticationTokenIssuedCallBackEventArgs IssueAppAuthenticationToken(string installedAppId, ulong expirySeconds = 0, bool singleUse = false, string id = null)
        {
            //return Task.Run(() => IssueAppAuthenticationTokenAsync(installedAppId, expirySeconds, singleUse, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => IssueAppAuthenticationTokenAsync(installedAppId, expirySeconds, singleUse, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => IssueAppAuthenticationTokenAsync(installedAppId, expirySeconds, singleUse, mode, id));
        }

        /// <summary>
        /// Revoke a previously issued app authentication token.
        /// </summary>
        /// <param name="token">The raw app authentication token to revoke.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnAppAuthenticationTokenRevokedCallBack' event when the conductor responds.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public async Task<AppAuthenticationTokenRevokedCallBackEventArgs> RevokeAppAuthenticationTokenAsync(byte[] token, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminRevokeAppAuthenticationToken, "revoke_app_authentication_token", System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(token, b => (int)b)) /* tuple variant; Vec<u8> token is an int array on the wire */, _taskCompletionAppAuthenticationTokenRevokedCallBack, "OnAppAuthenticationTokenRevokedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Revoke a previously issued app authentication token.
        /// </summary>
        /// <param name="token">The raw app authentication token to revoke.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public AppAuthenticationTokenRevokedCallBackEventArgs RevokeAppAuthenticationToken(byte[] token, string id = null)
        {
            //return Task.Run(() => RevokeAppAuthenticationTokenAsync(token, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => RevokeAppAuthenticationTokenAsync(token, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => RevokeAppAuthenticationTokenAsync(token, mode, id));
        }

        /// <summary>
        /// Get the cells that are compatible with (i.e. share a lineage with) the given DnaHash. Gated behind the `unstable-migration` feature flag in Holochain 0.7.0 - may not be available on all conductor builds.
        /// </summary>
        /// <param name="dnaHash">The DnaHash to find compatible cells for.</param>
        /// <param name="conductorResponseCallBackMode">The Concuctor Response CallBack Mode, set this to 'WaitForHolochainConductorResponse' if you want the function to wait for the Holochain Conductor response before returning that response or set it to 'UseCallBackEvents' to return from the function immediately and then raise the 'OnCompatibleCellsReturnedCallBack' event when the conductor responds.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        // Only available when the conductor is built with the unstable-migration feature (not the
        // standard 0.7.0 release); otherwise the conductor answers "Failed to deserialize request".
        public async Task<CompatibleCellsReturnedCallBackEventArgs> GetCompatibleCellsAsync(byte[] dnaHash, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null)
        {
            return await CallFunctionAsync(HoloNETRequestType.AdminGetCompatibleCells, "get_compatible_cells", dnaHash /* tuple variant (DnaHash) */, _taskCompletionCompatibleCellsReturnedCallBack, "OnCompatibleCellsReturnedCallBack", conductorResponseCallBackMode, id);
        }

        /// <summary>
        /// Get the cells that are compatible with (i.e. share a lineage with) the given DnaHash. Gated behind the `unstable-migration` feature flag in Holochain 0.7.0 - may not be available on all conductor builds.
        /// </summary>
        /// <param name="dnaHash">The DnaHash to find compatible cells for.</param>
        /// <param name="id">The request id, leave null if you want HoloNET to manage this for you.</param>
        /// <returns></returns>
        public CompatibleCellsReturnedCallBackEventArgs GetCompatibleCells(byte[] dnaHash, string id = null)
        {
            //return Task.Run(() => GetCompatibleCellsAsync(dnaHash, ConductorResponseCallBackMode.UseCallBackEvents, id)).Result; // returned before the conductor replied
            //return Task.Run(() => GetCompatibleCellsAsync(dnaHash, ConductorResponseCallBackMode.WaitForHolochainConductorResponse, id)).GetAwaiter().GetResult(); // deadlocked when called from inside a HoloNET event (see RunSync)
            return RunSync(mode => GetCompatibleCellsAsync(dnaHash, mode, id));
        }

        private async Task<T> CallFunctionAsync<T>(HoloNETRequestType requestType, string holochainConductorFunctionName, dynamic holoNETDataDetailed, RequestLookup<TaskCompletionSource<T>> _taskCompletionCallBack, string eventCallBackName, ConductorResponseCallBackMode conductorResponseCallBackMode = ConductorResponseCallBackMode.WaitForHolochainConductorResponse, string id = null) where T : HoloNETDataReceivedBaseEventArgs, new()
        {
            HoloNETData holoNETData = new HoloNETData()
            {
                type = holochainConductorFunctionName,
                data = holoNETDataDetailed
            };

            if (string.IsNullOrEmpty(id))
                id = GetRequestId();

            _taskCompletionCallBack[id] = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
            Task<T> returnValue = _taskCompletionCallBack[id].Task;
            TrackRequest(id, _taskCompletionCallBack);
            //await SendHoloNETRequestAsync(holoNETData, requestType, id);
            await SendTrackedRequestAsync(holoNETData, requestType, id);

            if (conductorResponseCallBackMode == ConductorResponseCallBackMode.WaitForHolochainConductorResponse)
            {
                //Task<T> returnValue = _taskCompletionCallBack[id].Task;
                TimeSpan limit = ReplyTimeLimit(holochainConductorFunctionName);

                if (!await CompletesWithinAsync(returnValue, limit))
                    FailPendingCall(id, $"The conductor did not answer {holochainConductorFunctionName} within {limit.TotalSeconds} seconds.");

                T result = await returnValue;
                UntrackPendingCall(id);
                return result;
            }
            else if (returnValue.IsCompleted)
            {
                // Failed before it was sent (not connected / invalid id): report it rather than "please wait".
                UntrackPendingCall(id);
                return await returnValue;
            }
            else
                return new T() { EndPoint = EndPoint, Id = id, Message = $"conductorResponseCallBackMode is set to UseCallBackEvents so please wait for {eventCallBackName} event for the result." };
        }

        private static byte[] GetCryptographicRandomBytes(int length)
        {
            var bytes = new byte[length];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            return bytes;
        }

        // No callers left (the fire-and-forget paths now go through CallFunctionAsync); kept for reference.
//        private void CallFunction(HoloNETRequestType requestType, string holochainConductorFunctionName, dynamic holoNETDataDetailed, string id = null)
//        {
//            HoloNETData holoNETData = new HoloNETData()
//            {
//                type = holochainConductorFunctionName,
//                data = holoNETDataDetailed
//            };

//            if (string.IsNullOrEmpty(id))
//                id = GetRequestId();

//            //SendHoloNETRequest(holoNETData, HoloNETRequestType.ZomeCall, id);
//            SendHoloNETRequest(holoNETData, requestType, id);
//            //return new T() { EndPoint = EndPoint, Id = id, Message = $"conductorResponseCallBackMode is set to UseCallBackEvents so please wait for {eventCallBackName} event for the result." };
//        }
    }
}
