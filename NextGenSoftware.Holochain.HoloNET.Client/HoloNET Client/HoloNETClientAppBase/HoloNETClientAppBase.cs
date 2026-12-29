using System;
using System.Net.WebSockets;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reflection;
using NextGenSoftware.WebSocket;
using NextGenSoftware.Logging;
using NextGenSoftware.Holochain.HoloNET.Client.Interfaces;
using NextGenSoftware.Holochain.HoloNET.Client.Data.App.Requests;
using MessagePack;
using NextGenSoftware.Logging.Interfaces;

namespace NextGenSoftware.Holochain.HoloNET.Client
{
    public abstract partial class HoloNETClientAppBase : HoloNETClientBase, IHoloNETClientAppBase
    {
        /// <summary>The request sent after the token to learn whether Holochain accepted it.</summary>
        private sealed class AuthenticationProbe
        {
            public AuthenticationProbe(ulong id) => Id = id;
            public ulong Id { get; }
            public TaskCompletionSource<bool> Accepted { get; } = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        private volatile AuthenticationProbe _authenticationProbe;
        private bool _isAppInterfaceAuthenticated;
        protected override bool DeferConnectedNotification =>
            HoloNETDNA.AppAuthenticationToken?.Length > 0 && !_isAppInterfaceAuthenticated;

        protected override async Task AuthenticateConnectionAsync()
        {
            byte[] token = HoloNETDNA.AppAuthenticationToken;
            if (token == null || token.Length == 0)
                return;

            // Holochain has no positive answer to the token: it closes the socket when it refuses it. Waiting a fixed 25 ms for
            // that close reported a slower refusal as connected. Holochain answers requests only once the token is accepted, so
            // ask for the app info straight after the token: any answer means accepted, a closed socket means refused.
            string probeId = GetRequestId();
            var probe = new AuthenticationProbe(Convert.ToUInt64(probeId));
            _authenticationProbe = probe;

            try
            {
                await WebSocket.SendRawDataAsync(CreateAuthenticationEnvelope(token));

                bool sent = await WebSocket.TrySendRawDataAsync(MessagePackSerializer.Serialize(new HoloNETRequest
                {
                    id = probe.Id,
                    type = "request",
                    data = MessagePackSerializer.Serialize(new HoloNETData { type = "app_info", data = null })
                })).ConfigureAwait(false);

                if (sent && !await CompletesWithinAsync(probe.Accepted.Task, ReplyTimeLimit()).ConfigureAwait(false))
                    throw new HoloNETException("Holochain did not answer after the app-interface authentication token was sent.");

                if (!sent || !await probe.Accepted.Task.ConfigureAwait(false))
                {
                    _authenticationRefused = true;
                    throw new HoloNETException("Holochain rejected the app-interface authentication token.");
                }
            }
            finally
            {
                System.Threading.Interlocked.CompareExchange(ref _authenticationProbe, null, probe);
            }

            _isAppInterfaceAuthenticated = true;
            NotifyConnected(EndPoint);
            BeginPostConnectInitialization();
        }

        public static byte[] CreateAuthenticationEnvelope(byte[] token)
        {
            if (token == null || token.Length == 0)
                throw new ArgumentException("An app-interface authentication token is required.", nameof(token));

            var request = new AppAuthenticationRequest { Token = token };
            return MessagePackSerializer.Serialize(new AppAuthenticationEnvelope
            {
                Data = MessagePackSerializer.Serialize(request)
            });
        }
        private bool _getAgentPubKeyAndDnaHashFromConductor;
        private bool _automaticallyAttemptToGetFromSandboxIfConductorFails;
        private bool _updateDnaHashAndAgentPubKey = true;
        private RequestLookup<string> _roleLookup = new RequestLookup<string>();
        private Dictionary<string, string> _zomeLookup = new Dictionary<string, string>(); // Used only while holding _requestsLock.
        private Dictionary<string, string> _funcLookup = new Dictionary<string, string>(); // Used only while holding _requestsLock.
        private RequestLookup<Type> _entryDataObjectTypeLookup = new RequestLookup<Type>();
        private RequestLookup<dynamic> _entryDataObjectLookup = new RequestLookup<dynamic>();
        private RequestLookup<ZomeFunctionCallBack> _callbackLookup = new RequestLookup<ZomeFunctionCallBack>();
        private RequestLookup<ZomeFunctionCallBackEventArgs> _zomeReturnDataLookup = new RequestLookup<ZomeFunctionCallBackEventArgs>();
        private RequestLookup<string> _cacheZomeReturnDataLookup = new RequestLookup<string>(); // call id to the cache key its result is stored under
        private RequestLookup<TaskCompletionSource<AgentPubKeyDnaHash>> _taskCompletionAgentPubKeyAndDnaHashRetrieved = new RequestLookup<TaskCompletionSource<AgentPubKeyDnaHash>>();
        private RequestLookup<TaskCompletionSource<AppInfoCallBackEventArgs>> _taskCompletionAppInfoRetrieved = new RequestLookup<TaskCompletionSource<AppInfoCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<ZomeFunctionCallBackEventArgs>> _taskCompletionZomeCallBack = new RequestLookup<TaskCompletionSource<ZomeFunctionCallBackEventArgs>>();
        private RequestLookup<(PropertyInfo Property, string Field)[]> _dictPropertyInfos = new RequestLookup<(PropertyInfo Property, string Field)[]>();
        private TaskCompletionSource<ReadyForZomeCallsEventArgs> _taskCompletionReadyForZomeCalls = new TaskCompletionSource<ReadyForZomeCallsEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);

        // New in Holochain 0.7.0 - App API.
        private RequestLookup<TaskCompletionSource<CloneCellCreatedCallBackEventArgs>> _taskCompletionCloneCellCreatedCallBack = new RequestLookup<TaskCompletionSource<CloneCellCreatedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<CloneCellEnabledCallBackEventArgs>> _taskCompletionCloneCellEnabledCallBack = new RequestLookup<TaskCompletionSource<CloneCellEnabledCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<CloneCellDisabledCallBackEventArgs>> _taskCompletionCloneCellDisabledCallBack = new RequestLookup<TaskCompletionSource<CloneCellDisabledCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<CountersigningSessionStateReturnedCallBackEventArgs>> _taskCompletionCountersigningSessionStateReturnedCallBack = new RequestLookup<TaskCompletionSource<CountersigningSessionStateReturnedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<CountersigningSessionAbandonedCallBackEventArgs>> _taskCompletionCountersigningSessionAbandonedCallBack = new RequestLookup<TaskCompletionSource<CountersigningSessionAbandonedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<PublishCountersigningSessionTriggeredCallBackEventArgs>> _taskCompletionPublishCountersigningSessionTriggeredCallBack = new RequestLookup<TaskCompletionSource<PublishCountersigningSessionTriggeredCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<WasmHostFunctionsListedCallBackEventArgs>> _taskCompletionWasmHostFunctionsListedCallBack = new RequestLookup<TaskCompletionSource<WasmHostFunctionsListedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<MemproofsProvidedCallBackEventArgs>> _taskCompletionMemproofsProvidedCallBack = new RequestLookup<TaskCompletionSource<MemproofsProvidedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<AppPeerMetaInfoReturnedCallBackEventArgs>> _taskCompletionAppPeerMetaInfoReturnedCallBack = new RequestLookup<TaskCompletionSource<AppPeerMetaInfoReturnedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<AppOpTimingsDumpedCallBackEventArgs>> _taskCompletionAppOpTimingsDumpedCallBack = new RequestLookup<TaskCompletionSource<AppOpTimingsDumpedCallBackEventArgs>>();

        public AppInfo CachedAppInfo { get; set; }

        //Events

        public delegate void ZomeFunctionCallBack(object sender, ZomeFunctionCallBackEventArgs e);

        /// <summary>
        /// Fired when the Holochain conductor returns the response from a zome function call. This returns the raw data as well as the parsed data returned from the zome function. It also returns the id, zome and zome function that made the call.
        /// </summary>
        public event ZomeFunctionCallBack OnZomeFunctionCallBack;

        public delegate void SignalCallBack(object sender, SignalCallBackEventArgs e);

        /// <summary>
        /// Fired when the Holochain conductor sends signals data. 
        /// </summary>
        public event SignalCallBack OnSignalCallBack;

        /// <summary>
        /// System signals from the conductor (successful_countersigning, abandoned_countersigning, restore_complete, ...).
        /// OnSignalCallBack only carries app signals; these were previously dropped entirely.
        /// </summary>
        public event SignalCallBack OnSystemSignalCallBack;

        //public delegate void ConductorDebugCallBack(object sender, ConductorDebugCallBackEventArgs e);
        //public event ConductorDebugCallBack OnConductorDebugCallBack;

        public delegate void AppInfoCallBack(object sender, AppInfoCallBackEventArgs e);

        /// <summary>
        /// Fired when the client receives AppInfo from the conductor containing the cell id for the running hApp (which in itself contains the AgentPubKey & DnaHash). It also contains the AppId and other info.
        /// </summary>
        public event AppInfoCallBack OnAppInfoCallBack;


        public delegate void ReadyForZomeCalls(object sender, ReadyForZomeCallsEventArgs e);

        /// <summary>
        /// Fired when the client has successfully connected and reteived the AgentPubKey & DnaHash, meaning it is ready to make zome calls to the Holochain conductor.
        /// </summary>
        public event ReadyForZomeCalls OnReadyForZomeCalls;


        // New in Holochain 0.7.0 - App API.

        public delegate void CloneCellCreatedCallBack(object sender, CloneCellCreatedCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the CreateCloneCellAsync/CreateCloneCell method is called.
        /// </summary>
        public event CloneCellCreatedCallBack OnCloneCellCreatedCallBack;


        public delegate void CloneCellEnabledCallBack(object sender, CloneCellEnabledCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the EnableCloneCellAsync/EnableCloneCell method is called.
        /// </summary>
        public event CloneCellEnabledCallBack OnCloneCellEnabledCallBack;


        public delegate void CloneCellDisabledCallBack(object sender, CloneCellDisabledCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the DisableCloneCellAsync/DisableCloneCell method is called.
        /// </summary>
        public event CloneCellDisabledCallBack OnCloneCellDisabledCallBack;


        public delegate void CountersigningSessionStateReturnedCallBack(object sender, CountersigningSessionStateReturnedCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the GetCountersigningSessionStateAsync/GetCountersigningSessionState method is called.
        /// </summary>
        public event CountersigningSessionStateReturnedCallBack OnCountersigningSessionStateReturnedCallBack;


        public delegate void CountersigningSessionAbandonedCallBack(object sender, CountersigningSessionAbandonedCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the AbandonCountersigningSessionAsync/AbandonCountersigningSession method is called.
        /// </summary>
        public event CountersigningSessionAbandonedCallBack OnCountersigningSessionAbandonedCallBack;


        public delegate void PublishCountersigningSessionTriggeredCallBack(object sender, PublishCountersigningSessionTriggeredCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the PublishCountersigningSessionAsync/PublishCountersigningSession method is called.
        /// </summary>
        public event PublishCountersigningSessionTriggeredCallBack OnPublishCountersigningSessionTriggeredCallBack;


        public delegate void AppAgentInfoReturnedCallBack(object sender, AgentInfoReturnedCallBackEventArgs e);
        public event AppAgentInfoReturnedCallBack OnAgentInfoReturnedCallBack;
        public delegate void AppNetworkMetricsDumpedCallBack(object sender, NetworkMetricsDumpedCallBackEventArgs e);
        public event AppNetworkMetricsDumpedCallBack OnNetworkMetricsDumpedCallBack;
        public delegate void AppNetworkStatsDumpedCallBack(object sender, NetworkStatsDumpedCallBackEventArgs e);
        public event AppNetworkStatsDumpedCallBack OnNetworkStatsDumpedCallBack;
        public delegate void AppEnabledViaAppInterfaceCallBack(object sender, AppEnabledViaAppInterfaceCallBackEventArgs e);
        public event AppEnabledViaAppInterfaceCallBack OnAppEnabledCallBack;
        private RequestLookup<TaskCompletionSource<AgentInfoReturnedCallBackEventArgs>> _taskCompletionAgentInfoReturnedCallBack = new RequestLookup<TaskCompletionSource<AgentInfoReturnedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<NetworkMetricsDumpedCallBackEventArgs>> _taskCompletionNetworkMetricsDumpedCallBack = new RequestLookup<TaskCompletionSource<NetworkMetricsDumpedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<NetworkStatsDumpedCallBackEventArgs>> _taskCompletionNetworkStatsDumpedCallBack = new RequestLookup<TaskCompletionSource<NetworkStatsDumpedCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<AppEnabledViaAppInterfaceCallBackEventArgs>> _taskCompletionAppEnabledCallBack = new RequestLookup<TaskCompletionSource<AppEnabledViaAppInterfaceCallBackEventArgs>>();

        public delegate void DirectSignalSentCallBack(object sender, DirectSignalSentCallBackEventArgs e);
        public event DirectSignalSentCallBack OnDirectSignalSentCallBack;
        public delegate void DirectSignalCapabilityGrantedCallBack(object sender, DirectSignalCapabilityGrantedCallBackEventArgs e);
        public event DirectSignalCapabilityGrantedCallBack OnDirectSignalCapabilityGrantedCallBack;
        private RequestLookup<TaskCompletionSource<DirectSignalSentCallBackEventArgs>> _taskCompletionDirectSignalSentCallBack = new RequestLookup<TaskCompletionSource<DirectSignalSentCallBackEventArgs>>();
        private RequestLookup<TaskCompletionSource<DirectSignalCapabilityGrantedCallBackEventArgs>> _taskCompletionDirectSignalCapabilityGrantedCallBack = new RequestLookup<TaskCompletionSource<DirectSignalCapabilityGrantedCallBackEventArgs>>();

        public delegate void WasmHostFunctionsListedCallBack(object sender, WasmHostFunctionsListedCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the ListWasmHostFunctionsAsync/ListWasmHostFunctions method is called.
        /// </summary>
        public event WasmHostFunctionsListedCallBack OnWasmHostFunctionsListedCallBack;


        public delegate void MemproofsProvidedCallBack(object sender, MemproofsProvidedCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the ProvideMemproofsAsync/ProvideMemproofs method is called.
        /// </summary>
        public event MemproofsProvidedCallBack OnMemproofsProvidedCallBack;


        public delegate void AppPeerMetaInfoReturnedCallBack(object sender, AppPeerMetaInfoReturnedCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the GetAppPeerMetaInfoAsync/GetAppPeerMetaInfo method is called.
        /// </summary>
        public event AppPeerMetaInfoReturnedCallBack OnAppPeerMetaInfoReturnedCallBack;


        // New in Holochain 0.7.0

        public delegate void AppOpTimingsDumpedCallBack(object sender, AppOpTimingsDumpedCallBackEventArgs e);

        /// <summary>
        /// Fired when a response is received from the conductor after the DumpOpTimingsAsync/DumpOpTimings method is called on the app interface.
        /// </summary>
        public event AppOpTimingsDumpedCallBack OnAppOpTimingsDumpedCallBack;


        // Properties

        /// <summary>
        /// This property is a boolean and will return true when HoloNET is ready for zome calls after the OnReadyForZomeCalls event is raised.
        /// </summary>
        public bool IsReadyForZomesCalls { get; private set; }

        /// <summary>
        /// This property is a boolean and will return true when HoloNET is retrieving the AgentPubKey & DnaHash using one of the RetrieveAgentPubKeyAndDnaHash, RetrieveAgentPubKeyAndDnaHashFromSandbox or RetrieveAgentPubKeyAndDnaHashFromConductor methods (by default this will occur automatically after it has connected to the Holochain Conductor).
        /// </summary>
        public bool RetrievingAgentPubKeyAndDnaHash { get; private set; }

        /// <summary>
        /// This constructor uses the built-in DefaultLogger and the settings contained in the HoloNETDNA.
        /// </summary>
        /// <param name="holoNETDNA">The HoloNETDNA you wish to use for this connection (optional). If this is not passed in then it will use the default HoloNETDNA defined in the HoloNETDNA property.</param>
        public HoloNETClientAppBase(IHoloNETDNA holoNETDNA = null) : base(holoNETDNA)
        {
            //if (holoNETDNA == null)
            //    HoloNETDNA = new HoloNETDNA() { AutoStartHolochainConductor = false, AutoShutdownHolochainConductor = false };

            if (holoNETDNA == null)
            {
                //Will load the HoloNETDNA from disk if there is a HoloNET_DNA.json file and then default to not starting or shutting down the conductor (because the admin takes care of this).
                HoloNETDNA.AutoStartHolochainConductor = false;
                HoloNETDNA.AutoShutdownHolochainConductor = false;
            }
            else
                HoloNETDNA = holoNETDNA;
        }

        /// <summary>
        /// This constructor allows you to inject in (DI) your own implementation (logProvider) of the ILogProvider interface, which will be added to the Logger.LogProviders collection. This Logger instance is also passed to the WebSocket library. HoloNET will then log to each of these logProviders contained within the Logger. It will also use the settings contained in the HoloNETDNA.
        /// </summary>
        /// <param name="logProvider">The implementation of the ILogProvider interface (custom logProvider).</param>
        /// <param name="alsoUseDefaultLogger">Set this to true if you wish HoloNET to also log to the DefaultLogger as well as any custom logger injected in.</param>
        /// <param name="holoNETDNA">The HoloNETDNA you wish to use for this connection (optional). If this is not passed in then it will use the default HoloNETDNA defined in the HoloNETDNA property.</param>
        public HoloNETClientAppBase(ILogProvider logProvider, bool alsoUseDefaultLogger = false, IHoloNETDNA holoNETDNA = null) : base(logProvider, alsoUseDefaultLogger, holoNETDNA)
        {
            //if (holoNETDNA == null)
            //    HoloNETDNA = new HoloNETDNA() { AutoStartHolochainConductor = false, AutoShutdownHolochainConductor = false };

            if (holoNETDNA == null)
            {
                //Will load the HoloNETDNA from disk if there is a HoloNET_DNA.json file and then default to not starting or shutting down the conductor (because the admin takes care of this).
                HoloNETDNA.AutoStartHolochainConductor = false;
                HoloNETDNA.AutoShutdownHolochainConductor = false;
            }
            else
                HoloNETDNA = holoNETDNA;
        }

        /// <summary>
        /// This constructor allows you to inject in (DI) multiple implementations (logProviders) of the ILogProvider interface, which will be added to the Logger.LogProviders collection. This Logger instance is also passed to the WebSocket library. HoloNET will then log to each of these logProviders contained within the Logger. It will also use the settings contained in the HoloNETDNA.
        /// </summary>
        /// <param name="logProviders">The implementations of the ILogProvider interface (custom logProviders).</param>
        /// <param name="alsoUseDefaultLogger">Set this to true if you wish HoloNET to also log to the DefaultLogger as well as any custom loggers injected in.</param>
        /// <param name="holoNETDNA">The HoloNETDNA you wish to use for this connection (optional). If this is not passed in then it will use the default HoloNETDNA defined in the HoloNETDNA property.</param>
        public HoloNETClientAppBase(IEnumerable<ILogProvider> logProviders, bool alsoUseDefaultLogger = false, IHoloNETDNA holoNETDNA = null) : base(logProviders, alsoUseDefaultLogger, holoNETDNA)
        {
            //if (holoNETDNA == null)
            //    HoloNETDNA = new HoloNETDNA() { AutoStartHolochainConductor = false, AutoShutdownHolochainConductor = false };
            //else
            //    HoloNETDNA = holoNETDNA;

            if (holoNETDNA == null)
            {
                //Will load the HoloNETDNA from disk if there is a HoloNET_DNA.json file and then default to not starting or shutting down the conductor (because the admin takes care of this).
                HoloNETDNA.AutoStartHolochainConductor = false;
                HoloNETDNA.AutoShutdownHolochainConductor= false;
            }
            else
                HoloNETDNA = holoNETDNA;
        }

        /// <summary>
        /// This constructor allows you to inject in (DI) a Logger instance (which could contain multiple logProviders). This will then override the default Logger found on the Logger property. This Logger instance is also passed to the WebSocket library. HoloNET will then log to each of these logProviders contained within the Logger. It will also use the settings contained in the HoloNETDNA.
        /// </summary>
        /// <param name="logger">The logger instance to use.</param>
        /// <param name="holoNETDNA">The HoloNETDNA you wish to use for this connection (optional). If this is not passed in then it will use the default HoloNETDNA defined in the HoloNETDNA property.</param>
        public HoloNETClientAppBase(ILogger logger, IHoloNETDNA holoNETDNA = null) : base(logger, holoNETDNA)
        {
            //if (holoNETDNA == null)
            //   HoloNETDNA = new HoloNETDNA() { AutoStartHolochainConductor = false, AutoShutdownHolochainConductor = false };

            if (holoNETDNA == null)
            {
                //Will load the HoloNETDNA from disk if there is a HoloNET_DNA.json file and then default to not starting or shutting down the conductor (because the admin takes care of this).
                HoloNETDNA.AutoStartHolochainConductor = false;
                HoloNETDNA.AutoShutdownHolochainConductor = false;
            }
            else
                HoloNETDNA = holoNETDNA;
        }

        /// <summary>
        /// This method simply connects to the Holochain conductor. It raises the OnConnected event once it is has successfully established a connection. It then calls the RetrieveAgentPubKeyAndDnaHash method to retrieve the AgentPubKey & DnaHash. If the `connectedCallBackMode` flag is set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the OnConnected event once it has finished connecting.
        /// </summary>
        /// <param name="holochainConductorURI">The URI that the Holochain Conductor is running.</param>
        /// <param name="connectedCallBackMode">If set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the OnConnected event once it has finished connecting.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashMode">If set to `Wait` (default) it will await until it has finished retrieving the AgentPubKey & DnaHash before returning, otherwise it will return immediately and then call the OnReadyForZomeCalls event once it has finished retrieving the DnaHash & AgentPubKey.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashFromConductor">Set this to true for HoloNET to automatically retrieve the AgentPubKey & DnaHash from the Holochain Conductor after it has connected. This defaults to true.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashFromSandbox">Set this to true if you wish HoloNET to automatically retrieve the AgentPubKey & DnaHash from the hc sandbox after it has connected. This defaults to true.</param>
        /// <param name="automaticallyAttemptToRetrieveFromConductorIfSandBoxFails">If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.</param>
        /// <param name="automaticallyAttemptToRetrieveFromSandBoxIfConductorFails">If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.</param>
        /// <param name="updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved">Set this to true (default) to automatically update the [HoloNETHoloNETDNA](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.</param>
        /// <returns></returns>
        public async Task<HoloNETConnectedEventArgs> ConnectAsync(string installedAppId, Uri holochainConductorURI, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved = true)
        {
            return await ConnectAsync(holochainConductorURI.AbsoluteUri, connectedCallBackMode, retrieveAgentPubKeyAndDnaHashMode, retrieveAgentPubKeyAndDnaHashFromConductor, retrieveAgentPubKeyAndDnaHashFromSandbox, automaticallyAttemptToRetrieveFromConductorIfSandBoxFails, automaticallyAttemptToRetrieveFromSandBoxIfConductorFails, updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved);
        }

        /// <summary>
        /// This method simply connects to the Holochain conductor. It raises the OnConnected event once it is has successfully established a connection. It then calls the RetrieveAgentPubKeyAndDnaHash method to retrieve the AgentPubKey & DnaHash. If the `connectedCallBackMode` flag is set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the OnConnected event once it has finished connecting.
        /// </summary>
        /// <param name="holochainConductorURI">The URI that the Holochain Conductor is running.</param>
        ///// <param name="connectedCallBackMode">If set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the OnConnected event once it has finished connecting.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashMode">If set to `Wait` (default) it will await until it has finished retrieving the AgentPubKey & DnaHash before returning, otherwise it will return immediately and then call the OnReadyForZomeCalls event once it has finished retrieving the DnaHash & AgentPubKey.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashFromConductor">Set this to true for HoloNET to automatically retrieve the AgentPubKey & DnaHash from the Holochain Conductor after it has connected. This defaults to true.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashFromSandbox">Set this to true if you wish HoloNET to automatically retrieve the AgentPubKey & DnaHash from the hc sandbox after it has connected. This defaults to true.</param>
        /// <param name="automaticallyAttemptToRetrieveFromConductorIfSandBoxFails">If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.</param>
        /// <param name="automaticallyAttemptToRetrieveFromSandBoxIfConductorFails">If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.</param>
        /// <param name="updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved">Set this to true (default) to automatically update the [HoloNETHoloNETDNA](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.</param>
        /// <returns></returns>
        public HoloNETConnectedEventArgs Connect(Uri holochainConductorURI, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved = true)
        {
            //return Task.Run(() => ConnectAsync(holochainConductorURI, ConnectedCallBackMode.UseCallBackEvents, retrieveAgentPubKeyAndDnaHashMode, retrieveAgentPubKeyAndDnaHashFromConductor, retrieveAgentPubKeyAndDnaHashFromSandbox, automaticallyAttemptToRetrieveFromConductorIfSandBoxFails, automaticallyAttemptToRetrieveFromSandBoxIfConductorFails, updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved)).Result; // returned before the conductor replied
            return Task.Run(() => ConnectAsync(holochainConductorURI, ConnectedCallBackMode.WaitForHolochainConductorToConnect, retrieveAgentPubKeyAndDnaHashMode, retrieveAgentPubKeyAndDnaHashFromConductor, retrieveAgentPubKeyAndDnaHashFromSandbox, automaticallyAttemptToRetrieveFromConductorIfSandBoxFails, automaticallyAttemptToRetrieveFromSandBoxIfConductorFails, updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This method simply connects to the Holochain conductor. It raises the OnConnected event once it is has successfully established a connection. It then calls the RetrieveAgentPubKeyAndDnaHash method to retrieve the AgentPubKey & DnaHash. If the `connectedCallBackMode` flag is set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the OnConnected event once it has finished connecting.
        /// </summary>
        /// <param name="holochainConductorURI">The URI that the Holochain Conductor is running.</param>
        /// <param name="connectedCallBackMode">If set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the OnConnected event once it has finished connecting.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashMode">If set to `Wait` (default) it will await until it has finished retrieving the AgentPubKey & DnaHash before returning, otherwise it will return immediately and then call the OnReadyForZomeCalls event once it has finished retrieving the DnaHash & AgentPubKey.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashFromConductor">Set this to true for HoloNET to automatically retrieve the AgentPubKey & DnaHash from the Holochain Conductor after it has connected. This defaults to true.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashFromSandbox">Set this to true if you wish HoloNET to automatically retrieve the AgentPubKey & DnaHash from the hc sandbox after it has connected. This defaults to true.</param>
        /// <param name="automaticallyAttemptToRetrieveFromConductorIfSandBoxFails">If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.</param>
        /// <param name="automaticallyAttemptToRetrieveFromSandBoxIfConductorFails">If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.</param>
        /// <param name="updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved">Set this to true (default) to automatically update the [HoloNETHoloNETDNA](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.</param>
        /// <returns></returns>
        public async Task<HoloNETConnectedEventArgs> ConnectAsync(string holochainConductorURI = "", ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved = true)
        {
            _isAppInterfaceAuthenticated = false;
            _getAgentPubKeyAndDnaHashFromConductor = retrieveAgentPubKeyAndDnaHashFromConductor;
            _taskCompletionReadyForZomeCalls = new TaskCompletionSource<ReadyForZomeCallsEventArgs>(TaskCreationOptions.RunContinuationsAsynchronously);
           // _taskCompletionAgentPubKeyAndDnaHashRetrieved = new Dictionary<string, TaskCompletionSource<AgentPubKeyDnaHash>>(); //TODO: Need to init all of these in the code base for each call! ;-)

            if (string.IsNullOrEmpty(holochainConductorURI))
                holochainConductorURI = AddressWhenNoneGiven(HoloNETDNA.HolochainConductorAppAgentURI);

            Log($"APP: Connecting To App(Agent) WebSocket...", LogType.Info);
            return await base.ConnectAsync(holochainConductorURI, connectedCallBackMode, retrieveAgentPubKeyAndDnaHashMode, retrieveAgentPubKeyAndDnaHashFromConductor, retrieveAgentPubKeyAndDnaHashFromSandbox, automaticallyAttemptToRetrieveFromConductorIfSandBoxFails, automaticallyAttemptToRetrieveFromSandBoxIfConductorFails, updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved);
        }

        /// <summary>
        /// This method simply connects to the Holochain conductor. It raises the OnConnected event once it is has successfully established a connection. It then calls the RetrieveAgentPubKeyAndDnaHash method to retrieve the AgentPubKey & DnaHash.
        /// </summary>
        /// <param name="holochainConductorURI">The URI that the Holochain Conductor is running.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashFromConductor">Set this to true for HoloNET to automatically retrieve the AgentPubKey & DnaHash from the Holochain Conductor after it has connected. This defaults to true.</param>
        /// <param name="retrieveAgentPubKeyAndDnaHashFromSandbox">Set this to true if you wish HoloNET to automatically retrieve the AgentPubKey & DnaHash from the hc sandbox after it has connected. This defaults to true.</param>
        /// <param name="automaticallyAttemptToRetrieveFromConductorIfSandBoxFails">If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.</param>
        /// <param name="automaticallyAttemptToRetrieveFromSandBoxIfConductorFails">If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.</param>
        /// <param name="updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved">Set this to true (default) to automatically update the [HoloNETHoloNETDNA](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.</param>
        public HoloNETConnectedEventArgs Connect(string holochainConductorURI = "", bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = false, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved = true)
        {
            //return Task.Run(() => ConnectAsync(holochainConductorURI, ConnectedCallBackMode.UseCallBackEvents, RetrieveAgentPubKeyAndDnaHashMode.UseCallBackEvents, retrieveAgentPubKeyAndDnaHashFromConductor, retrieveAgentPubKeyAndDnaHashFromSandbox, automaticallyAttemptToRetrieveFromConductorIfSandBoxFails, automaticallyAttemptToRetrieveFromSandBoxIfConductorFails, updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved)).Result; // returned before the conductor replied
            return Task.Run(() => ConnectAsync(holochainConductorURI, ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode.Wait, retrieveAgentPubKeyAndDnaHashFromConductor, retrieveAgentPubKeyAndDnaHashFromSandbox, automaticallyAttemptToRetrieveFromConductorIfSandBoxFails, automaticallyAttemptToRetrieveFromSandBoxIfConductorFails, updateHoloNETDNAWithAgentPubKeyAndDnaHashOnceRetrieved)).GetAwaiter().GetResult();
        }


        /// <summary>
        /// This method will wait (non blocking) until HoloNET is ready to make zome calls after it has connected to the Holochain Conductor and retrived the AgentPubKey & DnaHash. It will then return to the caller with the AgentPubKey & DnaHash. This method will return the same time the OnReadyForZomeCalls event is raised. Unlike all the other methods, this one only contains an async version because the non async version would block all other threads including any UI ones etc.
        /// </summary>
        /// <returns></returns>
        public async Task<ReadyForZomeCallsEventArgs> WaitTillReadyForZomeCallsAsync()
        {
            Task<ReadyForZomeCallsEventArgs> ready = _taskCompletionReadyForZomeCalls.Task;
            TimeSpan limit = ReplyTimeLimit();

            if (!await CompletesWithinAsync(ready, limit))
                return new ReadyForZomeCallsEventArgs(EndPoint, HoloNETDNA.DnaHash, HoloNETDNA.AgentPubKey) { IsError = true, Message = $"HoloNET was not ready for zome calls within {limit.TotalSeconds} seconds." };

            return await ready;
        }

        /// <summary>
        /// Call this method to clear all of HoloNETClient's internal cache. This includes the responses that have been cached using the CallZomeFunction methods if the `cacheData` param was set to true for any of the calls.
        /// </summary>
        public override void ClearCache(bool clearPendingRequsts = false)
        {
            _zomeReturnDataLookup.Clear();
            _cacheZomeReturnDataLookup.Clear();
            _dictPropertyInfos.Clear();

            if (clearPendingRequsts)
            {
                lock (_requestsLock)
                {
                    _zomeLookup.Clear();
                    _funcLookup.Clear();
                }
            }

            base.ClearCache(clearPendingRequsts);
        }

        public override async Task<byte[][]> GetCellIdAsync()
        {
            if (string.IsNullOrEmpty(HoloNETDNA.AgentPubKey))
                await RetrieveAgentPubKeyAndDnaHashAsync();

            return await base.GetCellIdAsync();
        }

        protected override void WebSocket_OnConnected(object sender, ConnectedEventArgs e)
        {
            try
            {
                base.WebSocket_OnConnected(sender, e);

                if (DeferConnectedNotification)
                {
                    // ConnectAsync only authenticates when it waits for the connection; in UseCallBackEvents mode nothing
                    // sent the token, so the client never became ready. Authenticate here (it raises OnConnected and
                    // continues the start-up once the token is accepted).
                    if (!_connectingAsync)
                        FireAndForget(AuthenticateConnectionAsync(), "AuthenticateConnectionAsync");

                    return;
                }

                BeginPostConnectInitialization();
            }
            catch (Exception ex)
            {
                HandleError("Error in HoloNETClient.WebSocket_OnConnected method.", ex);
            }
        }

        private void BeginPostConnectInitialization()
        {
            try
            {

                //If the AgentPubKey & DnaHash have already been retrieved from the hc sandbox command (or was passed in) then raise the OnReadyForZomeCalls event.
                if (WebSocket.State == WebSocketState.Open && !string.IsNullOrEmpty(HoloNETDNA.AgentPubKey) && !string.IsNullOrEmpty(HoloNETDNA.DnaHash))
                    SetReadyForZomeCalls("-1");

                //Otherwise, if the retrieveAgentPubKeyAndDnaHashFromConductor param was set to true when calling the Connect method, retrieve them now...
                else if (_getAgentPubKeyAndDnaHashFromConductor)
                {
                    if (_connectingAsync)
                        FireAndForget(RetrieveAgentPubKeyAndDnaHashFromConductorAsync(), "RetrieveAgentPubKeyAndDnaHashFromConductorAsync");
                    else
                        FireAndForget(RetrieveAgentPubKeyAndDnaHashFromConductorAsync(null, null, RetrieveAgentPubKeyAndDnaHashMode.UseCallBackEvents), "RetrieveAgentPubKeyAndDnaHashFromConductorAsync");
                }

                // No AgentPubKey/DnaHash and nothing retrieving them: the client can never become ready, so anything awaiting
                // WaitTillReadyForZomeCallsAsync (e.g. the ORM's WaitTillHoloNETInitializedAsync) used to wait forever.
                else if (!RetrievingAgentPubKeyAndDnaHash)
                {
                    string msg = "Connected, but HoloNET can't make zome calls: the AgentPubKey and DnaHash are not set and retrieving them was turned off. Set HoloNETDNA.AgentPubKey and HoloNETDNA.DnaHash, or connect with retrieval enabled.";
                    Logger.Log(msg, LogType.Warning);
                    _taskCompletionReadyForZomeCalls.TrySetResult(new ReadyForZomeCallsEventArgs(EndPoint, HoloNETDNA.DnaHash, HoloNETDNA.AgentPubKey) { IsError = true, Message = msg });
                }
            }
            catch (Exception ex)
            {
                HandleError("Error initializing the authenticated HoloNET app connection.", ex);
            }
        }

        protected override void WebSocket_OnDataReceived(object sender, NextGenSoftware.WebSocket.DataReceivedEventArgs e)
        {
            // The answer to the authentication probe belongs to the connection, not to a call the app made, so it raises no events.
            AuthenticationProbe probe = _authenticationProbe;
            if (probe != null && IsReplyTo(probe.Id, e.RawBinaryData))
            {
                probe.Accepted.TrySetResult(true);
                return;
            }

            base.WebSocket_OnDataReceived(sender, e);
        }

        private bool IsReplyTo(ulong requestId, byte[] message)
        {
            if (message == null || message.Length == 0)
                return false;

            try
            {
                HoloNETResponse response = MessagePackSerializer.Deserialize<HoloNETResponse>(message, messagePackSerializerOptions);
                return response != null && response.id == requestId && !string.Equals(response.type, "signal", StringComparison.OrdinalIgnoreCase);
            }
            catch (MessagePackSerializationException)
            {
                return false; // the normal handling reports a message that cannot be read
            }
        }

        protected override void WebSocket_OnDisconnected(object sender, DisconnectedEventArgs e)
        {
            _authenticationProbe?.Accepted.TrySetResult(false);

            try
            {
                _isAppInterfaceAuthenticated = false;
                string requests = "";

                lock (_requestsLock)
                {
                    // _zomeLookup[id] threw for pending non-zome requests, which skipped base.WebSocket_OnDisconnected (so
                    // waiting calls and a waiting DisconnectAsync never completed).
                    foreach (string id in _pendingRequests)
                        //requests = string.Concat(requests, ", id: ", id, "| zome: ", _zomeLookup[id], "| function: ", _funcLookup[id]);
                        requests = string.Concat(requests, ", id: ", id, "| zome: ", GetItemFromCache(id, _zomeLookup), "| function: ", GetItemFromCache(id, _funcLookup));
                }

                if (requests != "")
                {
                    e.Reason = $"Error Occured. The WebSocket closed with the following requests still in progress: {requests}. Reason: {e.Reason}";

                    //_pendingRequests.Clear();
                    //HandleError(e.Reason, null);
                    ReportError(e.Reason, null);
                }
            }
            catch (Exception ex)
            {
                //HandleError("Error in HoloNETClient.WebSocket_OnDisconnected method.", ex);
                ReportError("Error in HoloNETClient.WebSocket_OnDisconnected method.", ex);
            }
            finally
            {
                base.WebSocket_OnDisconnected(sender, e);
            }
        }
    }
}
