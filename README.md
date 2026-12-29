[![Project](https://img.shields.io/badge/Project-Holochain-blue.svg?style=flat-square)](http://holochain.org/)
[![Discord](https://img.shields.io/badge/Discord-DEV.HC-blue.svg?style=flat-square)](https://discord.gg/k55DS5dmPH)
[![License: CAL 1.0](https://img.shields.io/badge/License-CAL%201.0-blue.svg)](https://github.com/holochain/cryptographic-autonomy-license)
[![Twitter Follow](https://img.shields.io/twitter/follow/holochain.svg?style=social&label=Follow)](https://twitter.com/holochain)

[![Project](https://img.shields.io/badge/Project-HoloNET-blue.svg?style=flat-square)](https://holonet.oasisomniverse.one/)
[![Discord](https://img.shields.io/badge/Discord-Our_World-blue.svg?style=flat-square)](https://discord.gg/q9gMKU6)
[![License: CAL 1.0](https://img.shields.io/badge/License-CAL%201.0-blue.svg)](https://github.com/holochain/cryptographic-autonomy-license)
[![Twitter Follow](https://img.shields.io/twitter/follow/holochain.svg?style=social&label=Follow)](https://twitter.com/h0l0net)

# HoloNET Holochain .NET/Unity Client

  # Table of contents

  - [Overview](#overview)
  - [HoloNET Code Has Migrated](#holonet-code-has-migrated)
  - [Background](#background)
  - [Initial RSM Version](#initial-rsm-version)
  - [Donations Welcome! Thank you!](#donations-welcome-thank-you)
  - [Feedback Welcome! Thank you!](#feedback-welcome-thank-you)
  - [How To Use HoloNET](#how-to-use-holonet)
    - [The HoloNET Stack](#the-holonet-stack)
    - [3 Ways To Use HoloNET](#3-ways-to-use-holonet)
    - [Quick Start](#quick-start)
    - [The Power of .NET Async Methods](#the-power-of-net-async-methods)
      - [New Hybrid Async/Event Model](#new-hybrid-asyncevent-model)
    - [HoloNETClient](#holonetclient)
      - [Constructors](#HoloNETClientConstructors)
        - [Events](#HoloNETClientEvents)
        - [OnConnected](#onconnected)
        - [OnAppInfoCallBack](#onappinfocallback)
        - [OnReadyForZomeCalls](#onreadyforzomecalls)
        - [OnDataReceived](#ondatareceived)
        - [OnZomeFunctionCallBack](#onzomefunctioncallback)
        - [OnSignalCallBack](#OnSignalCallBack)
        - [OnConductorDebugCallBack](#onconductordebugcallback)
        - [OnDisconnected](#ondisconnected)
        - [OnError](#onerror)
        - [OnHolochainConductorsShutdownComplete](#onholochainconductorsshutdowncomplete)
        - [OnHoloNETShutdownComplete](#onholonetshutdowncomplete)
      - [Methods](#HoloNETClientMethods)
        - [Connect](#connect)
        - [StartHolochainConductor](#StartHolochainConductor)
        - [RetrieveAgentPubKeyAndDnaHash](#retrieveagentpubkeyanddnahash)
        - [RetrieveAgentPubKeyAndDnaHashFromSandbox](#retrieveagentpubkeyanddnahashfromsandbox)
        - [RetrieveAgentPubKeyAndDnaHashFromConductor](#retrieveagentpubkeyanddnahashfromconductor)
        - [SendHoloNETRequest](#sendholonetrequest)
        - [CallZomeFunction](#callzomefunction)
        - [Disconnect](#disconnect)
        - [ShutDownHolochainConductors](#shutdownholochainconductors)
        - [ShutdownHoloNET](#shutdownholonet)
        - [ClearCache](#clearcache)
        - [ConvertHoloHashToBytes](#convertholohashtobytes)
        - [ConvertHoloHashToString](#convertholohashtostring)
        - [WaitTillReadyForZomeCallsAsync](#waittillreadyforzomecallsasync)
        - [MapEntryDataObject](#mapentrydataobject)
      - [Properties](#HoloNETClientProperties)
        - [Config](#config)
        - [WebSocket](#websocket)
          - [WebSocket.Config](#websocketconfig)
          - [WebSocket.State](#websocketstate)
        - [State](#state)
        - [EndPoint](#endpoint)
      - [Logging](#logging)
        - [DefaultLogger](#defaultlogger)
    - [HoloNETClientAdmin](#holonetclientadmin)
      - [Methods](#HoloNETClientAdminMethods)
        - [InstallEnableSignAndAttachHappAsync](#installenablesignandattachhappasync)
        - [InstallEnableSignAttachAndConnectToHappAsync](#installenablesignattachandconnecttohappasync)
        - [GenerateAgentPubKeyAsync](#generateagentpubkeyasync)
        - [InstallAppAsync](#installappassync)
        - [UninstallAppAsync](#uninstallappassync)
        - [EnableAppAsync](#enableappassync)
        - [DisableAppAsync](#disableappassync)
        - [AttachAppInterfaceAsync](#attachappinterfaceasync)
        - [AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync](#authorizesigningcredentialsandgrantzomecallcapabilityasync)
        - [RevokeZomeCallCapabilityAsync](#revokecallcapabilityasync)
        - [ListAppsAsync](#listappsasync)
        - [ListDnasAsync](#listdnasasync)
        - [ListCellIdsAsync](#listcellidssasync)
        - [ListInterfacesAsync](#listinterfacesasync)
        - [ListCapabilityGrantsAsync](#listcapabilitygrantsasync)
        - [GetAppInfoAsync](#getappinfoasync)
        - [RegisterDnaAsync](#registerdnaasync)
        - [GetDnaDefinitionAsync](#getdnadefinitionasync)
        - [UpdateCoordinatorsAsync](#updatecoordinatorsasync)
        - [DumpStateAsync](#dumpstateasync)
        - [DumpFullStateAsync](#dumpfullstateasync)
        - [DumpNetworkStatsAsync](#dumpnetworkstatsasync)
        - [DumpNetworkMetricsAsync](#dumpnetworkmetricsasync)
        - [GetStorageInfoAsync](#getstorageinfoasync)
        - [GetAgentInfoAsync](#getagentinfoasync)
        - [AddAgentInfoAsync](#addagentinfoasync)
        - [DeleteCloneCellAsync](#deleteclonecellasync)
        - [GraftRecordsAsync](#graftrecordsasync)
        - [GetCompatibleCellsAsync](#getcompatiblecellsasync)
        - [GetPeerMetaInfoAsync](#getpeermetainfoasync)
        - [IssueAppAuthenticationTokenAsync](#issueappauthenticationtokenasync)
        - [RevokeAppAuthenticationTokenAsync](#revokeappauthenticationtokenasync)
    - [HoloNETEntryBaseClass](#holonetentrybaseclass)
      - [Constructors](#HoloNETEntryBaseClassConstructors)
      - [Events](#HoloNETEntryBaseClassEvents)
        - [OnError](#onerror)
        - [OnInitialized](#oninitialized)
        - [OnLoaded](#onloaded)
        - [OnSaved](#onsaved)
        - [OnDeleted](#ondeleted)
        - [OnClosed](#onclosed)
      - [Methods](#HoloNETEntryBaseClassMethods)
        - [Initialize](#initialize)
        - [Load](#load)
        - [Save](#save)
        - [Delete](#delete)
        - [Close](#close)
        - [WaitTillHoloNETInitializedAsync](#waittillholonetinitializedasync)
      - [Properties](#HoloNETEntryBaseClassProperties)
        - [HoloNETClient](#holonetclient)
        - [IsInitializing](#isinitializing)
        - [IsInitialized](#isinitialized)
        - [EntryData](#entrydata)
        - [EntryHash](#entryhash)
        - [PreviousVersionEntryHash](#previousversionentryhash)
        - [Version](#version)
        - [ZomeName](#zomename)
        - [ZomeCreateEntryFunction](#zomecreateentryfunction)
        - [ZomeLoadEntryFunction](#zomeloadentryfunction)
        - [ZomeUpdateEntryFunction](#zomeupdateentryfunction)
        - [ZomeDeleteEntryFunction](#zomedeleteentryfunction)
        - [AuditEntries](#auditentries)
    - [HoloNETAuditEntryBaseClass](#holonetauditentrybaseclass)
      - [Constructors](#HoloNETAuditEntryBaseClassConstructors)
      - [Events](#HoloNETAuditEntryBaseClassEvents)
      - [Methods](#HoloNETAuditEntryBaseClassMethods)
        - [Load](#HoloNETAuditEntryBaseClassLoad)
        - [Save](#HoloNETAuditEntryBaseClassSave)
      - [Properties](#HoloNETAuditEntryBaseClassProperties)
        - [Id](#Id)
        - [CreatedDate](#CreatedDate) 
        - [CreatedBy](#CreatedBy) 
        - [ModifiedDate](#ModifiedDate)  
        - [ModifiedBy](#ModifiedBy) 
        - [DeletedDate](#DeletedDate)  
        - [DeletedBy](#DeletedBy) 
        - [IsActive](#IsActive)
        - [AuditEntries](#AuditEntries)
        - [IsVersionTrackingEnabled](#IsVersionTrackingEnabled) 
        - [IsAuditTrackingEnabled](#IsAuditTrackingEnabled)
        - [IsAuditAgentCreateModifyDeleteFieldsEnabled](#IsAuditAgentCreateModifyDeleteFieldsEnabled)
    - [HoloNETCollection](#holonetcollection)
      - [Constructors](#HoloNETCollectionConstructors)
      - [Events](#HoloNETCollectionEvents)
      - [Methods](#HoloNETCollectionMethods)
      - [Properties](#HoloNETCollectionProperties)
    - [HoloNETObservableCollection](#holonetobservablecollection)
    - [Test Harness](#test-harness)
  - [HoloOASIS](#holooasis)
  - [HoloUnity](#holounity)
    - [Using HoloUnity](#using-holounity)
    - [Events](#events)
    - [Methods](#methods)
    - [Properties](#properties)
  - [Why this is important & vital to the holochain community](#why-this-is-important--vital-to-the-holochain-community)
  - [What's Next?](#whats-next)
    - [Unity Asset](#unity-asset)
    - [.NET HDK Low Code Generator](#net-hdk-low-code-generator)
    - [Restore Holochain Support For The OASIS API](#restore-holochain-support-for-the-oasis-api)
    - [WEB5 STAR Omniverse Interoperable Metaverse Low Code Generator](#web5-star-omniverse-interoperable-metaverse-low-code-generator)
  - [Donations Welcome! Thank you!](#donations-welcome-thank-you)
  - [Do You Want To Get Involved?](#do-you-want-to-get-involved)

## Overview

The world's first .NET & Unity client for [Holochain](http://holochain.org).

This library will allow you to connect any .NET or Unity client to Holochain and enjoy the power of a fully de-centralised distributed P2P multi-network agent-centric architecture.

This will help massively turbo charge the holochain ecosystem by opening it up to the massive .NET and Unity communities and open up many more possibilities of the things that can be built on top of Holochain. You can build almost anything you can imagine with .NET and/or Unity from websites, desktop apps, smartphone apps, services, AAA Games and lots more! They can target every device and platform out there from XBox, PS4, Wii, PC, Linux, Mac, iOS, Android, Windows Phone, iPad, Tablets, SmartTV, VR/AR/XR, MagicLeap, etc

**We are a BIG fan of Holochain and are very passionate about it and see a BIG future for it! We feel this is the gateway to taking Holochain mainstream! ;-)**

**Holochain Compatibility:** HoloNET 4.2+ works with **Holochain 0.7.0 and 0.7.1** (both are tested end to end, against real conductors and the real [OASIS hApp](https://github.com/NextGenSoftwareUK/OASIS-Holochain-hApp), on every release). The wire protocol (zome call signing, admin/app interface messages, capability grants, app authentication tokens) is verified against the Holochain Rust source for both tags. See [CHANGELOG.md](CHANGELOG.md) for what changed, and [INTEGRATION_TESTING.md](INTEGRATION_TESTING.md) for how the live tests run.

### Packages

**Quickest start:** `dotnet new install NextGenSoftware.Holochain.HoloNET.Templates`, then `dotnet new holonet-<app type> -n MyApp` for a ready-to-run console, worker, Web API, MVC, Razor, Blazor, WPF, WinForms, WinUI, Avalonia, MAUI, Uno, Android, iOS or Unity app with HoloNET already wired in (`--HoloNET api|client|orm|hypernet` chooses the library). See [Templates](docs/templates.md). On Android the MAUI, MAUI Blazor, Uno and Android templates use the Holochain runtime on the phone (the shared [Holochain Service Runtime](https://github.com/NextGenSoftwareUK/android-service-runtime) when installed, else a built-in conductor; ready to test, not yet proven on a physical phone); the iOS conductor ([releases](https://github.com/NextGenSoftwareUK/android-service-runtime/releases/tag/oasis-ios-conductor-v0.7.1)) runs on the simulator only so far. Our World runs on phones through the OASIS Edge runtime ([Edge Runtime only](https://github.com/NextGenSoftwareUK/OASIS/releases/tag/OASIS-Edge-Runtime-v1.2.0), [OGEngineClient + Edge](https://github.com/NextGenSoftwareUK/OASIS/releases/tag/OGEngineClient-Edge-v2.1.0), [OGEngineClient + Edge + Unity](https://github.com/NextGenSoftwareUK/OASIS/releases/tag/OASIS-Edge-Unity-v1.1.0), [OGEngineClient RemoteOnly](https://github.com/NextGenSoftwareUK/OASIS/releases/tag/OGEngineClient-RemoteOnly-v2.1.0)). Android and iOS runtime libraries for apps: [Holochain 0.7 for OASIS: Android + iOS (oasis-holochain-0.7-v1.1.0)](https://github.com/NextGenSoftwareUK/android-service-runtime/releases/tag/oasis-holochain-0.7-v1.1.0) (the templates download the Android ones on the first build).

Every HoloNET library (Client, ORM, HyperNET, HDK, Manager, API and the Test Harness) comes in four variants: 28 packages, all released together at the same version, plus the template pack. The full list is in [Packages](docs/packages.md). Pick one variant per app; they share the same API and namespaces.

| Package | Bundled Holochain conductor |
|---|---|
| [NextGenSoftware.Holochain.HoloNET.Client](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client) | None: lightweight, you run (or point it at) your own conductor. |
| [NextGenSoftware.Holochain.HoloNET.Client.Embedded](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded) | Both 0.7.1 and 0.7.0 (choose with `HoloNETDNA.EmbeddedHolochainVersion`; 0.7.1 by default). |
| [NextGenSoftware.Holochain.HoloNET.Client.Embedded.Holochain071](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.Holochain071) | 0.7.1 only (smaller download). |
| [NextGenSoftware.Holochain.HoloNET.Client.Embedded.Holochain070](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.Holochain070) | 0.7.0 only (smaller download). |

The same four exist for every other library: [NextGenSoftware.Holochain.HoloNET.ORM](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM), `.ORM.Embedded`, `.ORM.Embedded.Holochain071` and `.ORM.Embedded.Holochain070`, and the same for `.HyperNET`, `.HDK`, `.Manager`, `.API` and `.Client.TestHarness`. Each depends on the Client variant that matches it, so the conductors are never duplicated. Those bundle the Windows conductors. For Linux and macOS there are matching offline packages for the Client, ORM, HyperNET and API, one per system and processor: `.Embedded.LinuxX64`, `.Embedded.LinuxArm64`, `.Embedded.MacX64` and `.Embedded.MacArm64`, each with `.Holochain071`, `.Holochain070` or both versions (for example `NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacArm64.Holochain071`). With the plain package HoloNET downloads the right conductor the first time instead. See [Packages](docs/packages.md).

The rest of the HoloNET family:

[NextGenSoftware.Holochain.HoloNET.ORM](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM) - HoloNET ORM (Object Relational Mapping) for very easy &amp; rapid development of hApps: HoloNETEntryBase, HoloNETAuditEntryBase, HoloNETCollection and HoloNETObservableCollection. Extend the first two to create entry models that map directly onto the structs in your Rust zome code; the other two are collections of them. Call simple CRUD methods (Load, Save, Delete, ...) and get change tracking, version control &amp; rollback for free. [WEB5 STAR](https://www.nuget.org/packages/NextGenSoftware.OASIS.STAR) can generate both the Rust and the C# side.

[NextGenSoftware.Holochain.HoloNET.API](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API) | [GitHub](https://github.com/NextGenSoftwareUK/HoloNET-API) - The simplest way in: one line to save, load or delete data and objects, share data with everyone in your app and get told when it changes, or message other agents, on Holochain (`HoloNETAPI.SaveDataAsync`, `LoadDataAsync<T>`, `DeleteDataAsync`, `SaveSharedDataAsync`, `OnDataChanged`, `SendSignalToAllAsync`, ..., with sync versions too), with the hApp chosen through `HoloNETAPIHapp` (the bundled OASIS hApp by default).

[NextGenSoftware.Holochain.HoloNET.HyperNET](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET) - P2P multiplayer networking for games (Unity, Unreal through .NET, or any .NET app) with no game server in the middle. See [HyperNET](#hypernet) below.

[NextGenSoftware.Holochain.HoloNET.Manager](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Manager) | [GitHub](https://github.com/NextGenSoftwareUK/HoloNET-Manager) - The WPF UI to HoloNET Client &amp; ORM (think launcher/dev store for .NET hApps), showcasing their advanced features with reusable backend and UI components. Ports to Uno, MAUI &amp; OpenSilver are planned. Also shipped as a download on the [GitHub releases](https://github.com/holochain-open-dev/holochain-client-csharp/releases).

[NextGenSoftware.Holochain.HoloNET.HDK](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HDK) - The HoloNET HDK metapackage: one reference that brings in HoloNET Client, HoloNET ORM and HoloNET HyperNET. (HoloNET Manager is a desktop app, so it ships on its own rather than inside the HDK.) From 4.6.0 it no longer includes WEB5 STAR and HoloOASIS by default: the published STAR 2.0.6 packages depend on a `Chaos.NaCl` package that is not on nuget.org, so a HDK that included them could not be installed. Add `NextGenSoftware.OASIS.STAR` yourself once that is fixed, or build the HDK with `-p:HdkIncludeStar=true`.

[NextGenSoftware.OASIS.STAR](https://www.nuget.org/packages/NextGenSoftware.OASIS.STAR) - The WEB5 STAR No/Low Code Generator: generates code for any supported OASIS provider (web2 and web3, including Holochain, IPFS, Solana, EOS, Ethereum, Telos, SEEDS, MongoDB, SQLite, Neo4j &amp; Azure), running on top of the OASIS/STAR COSMIC ORM.

**Documentation:** [docs.holonet.oasisomniverse.one](https://docs.holonet.oasisomniverse.one) has every guide and the full API reference (also in [`docs/`](docs/README.md)). **Tutorials:** [learn.holonet.oasisomniverse.one](https://learn.holonet.oasisomniverse.one). **Examples:** [`examples/`](examples/README.md) has runnable, commented examples of the Client, ORM, API, HyperNET, hApp generation (including a WEB5 STAR OAPP) and a web site on Holochain.

The Test Harness: [NextGenSoftware.Holochain.HoloNET.Client.TestHarness](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.TestHarness) ([how to use it](https://github.com/holochain-open-dev/holochain-client-csharp/tree/main/NextGenSoftware.Holochain.HoloNET.Client.TestHarness)).

**Project templates:** [NextGenSoftware.Holochain.HoloNET.Templates](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Templates) adds `dotnet new holonet-console`, `holonet-blazor`, `holonet-wpf`, `holonet-maui` and a dozen more, each with HoloNET wired in. See [Templates](docs/templates.md).

**Legacy packages:** `HoloNET.Manager.Embedded`, `HoloNET.HDK.Embedded` and `HoloNET.HyperNET.Embedded` were v3 packages and are no longer updated. Their replacements are `NextGenSoftware.Holochain.HoloNET.Manager.Embedded`, `.HDK.Embedded` and `.HyperNET.Embedded` (and the `.Holochain071` / `.Holochain070` variants), from 4.6.0.

The release notes for v3.0.0 (the big rewrite) are below; for everything since, see [CHANGELOG.md](CHANGELOG.md) and the [GitHub releases](https://github.com/holochain-open-dev/holochain-client-csharp/releases).

This release is a MAJOR release and milestone, HoloNET has been re-written from the ground up with many improvements, bug fixes etc. Part of this includes making it compatible with the latest beta version of Holochain. It has also been upgraded to work with the latest version of .NET (v8.0) so has even further performance improvements, bug fixes, etc.

This release also features the new HoloNET ORM (Object Relational Maping) package. This consists of the HoloNETEntryBase, HoloNETAuditEntryBase, HoloNETCollection and HoloNETObservsableCollection classes. The first two can be extended to create your HoloNET Entry models that map directly onto your data structs in your rust hApp zome code. The second two are collections of these entries. You can then simply call basic CRUD methods on your classes such as Load, Save, Delete, etc making it very quick and easy to build hApps without having to worry about the lower complexities of Holochain or configure and use the Holochain Conductor or API's. You also get change tracking, version control &amp; rollback functionality for free. More documentation will be coming soon for this...

HoloNET ORM allows any existing .net app/website/game/service to be rapidly and quickly converted to a Holochain hApp with very little code changes (you can simply add a new attribute to the properties in your models) and it will now map to your rust hApp structs (which WEB5 STAR ODK/HDK) can also dynamically generate (it generates rust and c# code). Your hAPP will also be metaverse ready because STAR is also a interoperable metaverse generator (hence the name! ;-) ) and can also connect &amp; bridge to any web2 or web3 provider thanks to it being built on the WEB4 OASIS API.

This release also features a new HoloNET Manager UI (think Launcher/Dev Store for .net and then some!) which show cases all of the advanced features of HoloNET Client and HoloNET ORM.  This has many generic backend and UI components that can be used to allow other .net devs to rapidly construct their own .net hApps using HoloNET HDK. Yes, that is right, this client has grown so much now that it is now in a number of packages forming the official Holochain .NET HDK. This includes the WEB5 STAR ODK/HDK No/Low Code Generator allowing you to generate hApps built on top of the HoloNET Client and HoloNET ORM from simple metadata (this part is in alpha and will be shortly released). The HoloNET Manager is currently implemented in WPF but we have plans to port this to Uno, MAUI &amp; OpenSilver meaning it can run natively on Windows, Mac, Linux, TV's, IPads, tablets, android, IOS &amp; web. The work for this has already begun so expect future releases soon...

This release now fully implements the full Holochain Conductor Admin API so is now on par with the javascript and rust clients.

Finally this release also features HoloNET HyperNET allowing Unity and Unreal games to implement lag free P2P networking with near unlimited number of players to play online smashing previous limitations on classic cloud/server hosting.

This is the BIGGEST update to HoloNET to date and is pretty much a whole new product now! ;-)

**NOTE:** The HoloNETClientAdmin, HoloNETCollection, HoloNETObservableCollection and HyperNET sections below are up to date for v4.2+.

Read more here:
https://github.com/holochain-open-dev/holochain-client-csharp/releases/tag/v3.0.0

**This also now includes a msi installer for the HoloNET Manager so is the first real world deployment of HolonNET! Yay! :) This is a MAJOR milestone and shows and proves HoloNET working in a real world use case so you can give it a go yourself and give us vital feedback, thank you! :)**

[HoloNET Manager v3.1.0](https://oasisomniverse.one/downloads/HoloNET_Manager_v3.1.0.msi)

**This is the UI to HoloNET and is also used to demo and test all functionality of HoloNET Client and HoloNET ORM. Read more about this above.**

**Please leave feedback in our [Telegram group](https://t.me/holonetchat).  We are aware of a few bugs we are still working on, we originally wanted to wait till we got these fixed but if we are being honest we couldn't wait any longer to get this out there to get early feedback and see where the demands were for further features, enhancements and what part of the HoloNET Family we should focus more on etc...**

**We also wanted help squishing these last few bugs because they have been quite tricky little buggers to track down! Please find them in our [GitHub Issues](https://github.com/holochain-open-dev/holochain-client-csharp/issues)... :)**

**Any other help would also be greatly appreciated, we are always looking for devs (and non devs) to join us on this exciting journey to the stars... We would love to hear from you! Thank you! :)**

**We also REALLY need funding to keep this vital project alive, we are now out of runway so we would really appreciate your support, thank you!**

https://www.gofundme.com/f/help-david-get-over-the-line-with-holonet-oasis-and-star

**UPDATE: We have now opened our HoloNET Alpha Testers Programme, please get in touch on our [Telegram group](https://t.me/holonetchat) if you want to join and become one of our esteem amazing testers! You can also get early access to many exciting upcoming releases for HoloNET, STAR, OASIS & AR World/Our World before anyone else! Other perks and bonuses also available! So sign up now! Thanks!**

## HoloNET Code Has Migrated

This code was migrated from the main OASIS API/STAR Metaverse/HoloNET/.NET HDK code found here:
https://github.com/NextGenSoftwareUK/OASIS

## Background

Original HoloNET code was written back in 2019 and was fully operational with the previous version of Holochain (Redux), but unfortuntley had issues getting it working with RSM (Refactored State Model/latest version)

https://oasisomniverse.one/single-post/2019/08/14/world-exclusive-holochain-talking-to-unity

The previous version also came bundled with the holochain conductor so it could auto-start/shutdown the conductor and be fully integrated with any .NET or Unity application. This code/fuctionaility is still in there and will now work again that we have a Windows binary again (NixOS broke this feature previously).

It was featured on Dev Pulse 44 here: \
https://medium.com/holochain/updated-quick-start-guide-the-gift-of-holonet-and-conversations-that-matter-on-the-holochain-8e08efde1f58 \
https://oasisomniverse.one/single-post/2019/09/10/holonet-was-featured-in-the-latest-holochain-dev-pulse

## Initial RSM Version

We are pleased that after nearly 2 years we have now finally got this upgraded to work with RSM thanks to Connors help, who we are eternally grateful to! :)

https://oasisomniverse.one/single-post/holonet-rsm-breakthrough-at-long-last

Please check out the above link, there you will find more details on what has changed from the previous Redux HoloNET version as well as some documentation on how to use it... :)

We will also add it here soon...

## Donations Welcome! Thank you!

**HoloNET is totally free and Open Sourced to be used anyway you wish as long as we are credited. If you find it helpful, we would REALLY appreciate a donation to our crowd funding page, because this is our full-time job and so have no other income and will help keep us alive so we can continue to improve it for you all (as well as the WEB4 OASIS API, .NET HDK Low Code Generator & WEB5 STAR ODK Ominverse Interoperable Metaverse Low Code Generator), thank you! :)**

**https://www.gofundme.com/ourworldthegame**

You can alternatively buy some virtual land NFT's (OLAND's) for Our World from our NFT store here:
https://opensea.io/collection/theoasisandourworld

## Feedback Welcome! Thank you!

We would LOVE to hear your feedback on how you find using HoloNET including the documentation so we can continue to improve for you all... :)

Also please get in touch and let us know of any bugs that need squsihing or improvements/features you would like and we will do our best to provide them for you! (Obviosuly we will squish any bugs you report!) ;-)

We woukd also love to hear how you are using HoloNET? What apps, games, services or websites are you using it in?

Please get in touch either on our [Twitter account](https://twitter.com/H0L0NET), [Telegram Channel](https://t.me/ourworldthegamechat) or [Discord Server](https://discord.gg/q9gMKU6). We look forward to hearing from you! :)

## How To Use HoloNET 

**NOTE: This documentation is best viewed on our github repo (https://github.com/holochain-open-dev/holochain-client-csharp) rather than on NuGet because NuGet has trouble displaying markdown correctly. :)**

### The HoloNET Stack

The HoloNET Stack can be found below:

<img src="https://github.com/holochain-open-dev/holochain-client-csharp/blob/main/HoloNET%20Stack.svg"/>

### 3 Ways To Use HoloNET

As the diagram above shows, there are 3 ways you can use HoloNET:

1. Can make calls directly to the Holochain Conductor via the HoloNETClient class.

2. Can extend the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) to wrap around the `HoloNETClient` making it quicker and easier to build your app. [TheHoloNETEntryBaseClass](#HoloNETEntryBaseClass) represents a Holochain Entry within your hApp. This automatically handles mapping the data returned from the Holochain Conductor onto your custom data object properties(Holochain Entry Class) and provides very simple to use [Load](#Load), [Save](#Save) and [Delete](#Delete) methods.

3. Can extend the [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass), which in itself extends the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) providing additional auditing and version control capabilities.

**NOTE:** The [HoloNETClient](#HoloNETClient) also provides automatic mapping via some of the [CallZomeFunction](#callzomefunction) overloads.

### Quick Start

You start by instantiating a new HoloNETClient class passing in the holochain websocket URI to the constructor as seen below:

````c#
HoloNETClient holoNETClient = new HoloNETClient("ws://localhost:8888");
````

Next, you can subscribe to a number of different events:

````c#
holoNETClient.OnConnected += HoloNETClient_OnConnected;
holoNETClient.OnAppInfoCallBack += HoloNETClient_OnAppInfoCallBack;
holoNETClient.OnReadyForZomeCalls += HoloNETClient_OnReadyForZomeCalls;
holoNETClient.OnDataReceived += HoloNETClient_OnDataReceived;
holoNETClient.OnZomeFunctionCallBack += HoloNETClient_OnZomeFunctionCallBack;
holoNETClient.OnSignalCallBack += HoloNETClient_OnSignalsCallBack;
holoNETClient.OnDisconnected += HoloNETClient_OnDisconnected;
holoNETClient.OnError += HoloNETClient_OnError;
holoNETClient.OnConductorDebugCallBack += HoloNETClient_OnConductorDebugCallBack;
holoNETClient.OnHolochainConductorsShutdownComplete += _holoNETClient_OnHolochainConductorsShutdownComplete;
holoNETClient.OnHoloNETShutdownComplete += _holoNETClient_OnHoloNETShutdownComplete;
````

Now you can call the [Connect](#connect) method to connect to Holochain.

````c#
await holoNETClient.Connect();
````

The Connection method has two optional parameters, the first is retrieveAgentPubKeyAndDnaHashFromConductor and the second is retrieveAgentPubKeyAndDnaHashFromSandbox, both default to true.

By default HoloNET will automatically query the AgentPubKey & DnaHash from the Conductor, if that fails, it will try from the hc dev sandbox command. If that fails you will need to manually set them.

To manually set the AgentPubKey & DnaHash use the following:

````c#
//Use this if you to manually pass in the AgentPubKey &DnaHash(otherwise it will be automatically queried from the conductor or sandbox).
_holoNETClient.Config.AgentPubKey = "YOUR KEY";
_holoNETClient.Config.DnaHash = "YOUR HASH";

await _holoNETClient.Connect(false, false);
````

Once it connects successfully it will raise the [OnConnected](#onconnected) event and then start automatically querying the conductor for the cell id's containing the AgentPubKey & DnaHash (unless you changed the default params above to false).

It will then raise the [OnReadyForZomeCalls](#onreadyforzomecalls) event signalling you can now make zome calls to the conductor.

Now you can call one of the [CallZomeFunctionAsync()](#callzomefunctionasync) overloads:

````c#
await _holoNETClient.CallZomeFunctionAsync("1", "numbers", "add_ten", ZomeCallback, new { number = 10 });
````

Please see below for more details on the various overloads available for this call as well as the data you get back from this call and the other methods and events you can use...

It is also worth checking out the new [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) and [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass), which wrap around the HoloNET Client making it very easy to map your hApp Holochain Entries to your custom C# data classes.
They allow very simple CRUD operations ([Load](#loadHoloNETEntryBaseClass), [Save](#saveHoloNETEntryBaseClass) & [Delete](#deleteHoloNETEntryBaseClass)) to be performed on your custom data object that extends these classes. Your custom data object represents the data (Holochain Entry) returned from a zome call and HoloNET will handle the mapping onto your data object automatically.

### The Power of .NET Async Methods

You will notice that the above calls have the `await` keyword prefixing them. This is how you call an `async` method in C#. All of HoloNET, HoloOASIS & OASIS API methods are async methods. This simply means that they do not block the calling thread so if this is running on a UI thread it will not freeze the UI. Using the `await` keyword allows you to call an `async` method as if it was a synchronous one. This means it will not call the next line until the async method has returned. The power of this is that you no longer need to use lots of messy callback functions cluttering up your code as has been the pass with non-async programming. The code path is also a lot easier to follow and maintain.

Read more here:
https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/

#### New Hybrid Async/Event Model

Saying this, there may be scenarios where you need to use the older non async style methods and use callbacks instead so starting from HoloNET 2.0.0, it also provides non async versions of each method. On top of this each method now has optional params where you can choose to ask HoloNET to wait for the Holochain Conductor to return a response or to return to the calling method immediately and use a callback event instead.

### HoloNETClient

This is the main HoloNETClient that can be used to make calls directly to the Holochain Conductor. Use this if you need full control over what zome functions you are calling and data being sent and returned. It is recommended you use the [HoloNetEntryBaseClass](#HoloNetEntryBaseClass) or [HoloNetAuditEntryBaseClass](#HoloNetAuditEntryBaseClass) since these wrap around the [HoloNETClient](#HoloNETClient) making it quicker and easier to make calls to your hApp and will automatically handle mapping the data returned from the Holochain Conductor onto your custom data object (Holochain Entry) properties. The [HoloNETClient](#HoloNETClient) also provides automatic mapping via some of the [CallZomeFunction](#callzomefunction) overloads.

<a name="HoloNETClientConstructors"></a>
#### Constructors

The HoloNETClient has the following constructors:

````c#
public HoloNETClient(string holochainConductorURI = "ws://localhost:8888", bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
public HoloNETClient(ILogger logger,  bool alsoUseDefaultLogger = false, string holochainConductorURI = "ws://localhost:8888")
public HoloNETClient(ILogger logger, bool alsoUseDefaultLogger = false, string holochainConductorURI = "ws://localhost:8888", bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
public HoloNETClient(IEnumerable<ILogger> loggers,  bool alsoUseDefaultLogger = false, string holochainConductorURI = "ws://localhost:8888")
public HoloNETClient(IEnumerable<ILogger> loggers, bool alsoUseDefaultLogger = false, string holochainConductorURI = "ws://localhost:8888", bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
````

| Parameter                           | Description                                                                                                                                                                                                                                                                |
|-------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| logger                              | An implementation of the ILogger interface. [DefaultLogger](#DefaultLogger) is an example of this and is used by the constructor (top one) that does not have ILogger as a param. You can injet in (DI) your own implementations of the ILogger interface using this param. |
| loggers                             | Allows you to inject in (DI) more than one implementation of the ILogger interface. HoloNET will then log to each logger injected in.                                                                                                                                       |
| alsoUseDefaultLogger                | Set this to true if you wish HoloNET to also log to the DefaultLogger as well as any custom logger injected in.                                                                                                                                                            |
| holochainConductorURI               | The URI of the Holochain Conductor to connect to. Will default to 'ws://localhost:8888'.                                                                                                                                                                                   |
| logToConsole                        | Set this to true (default) if you wish HoloNET to log to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                             |
| logToFile                           | Set this to true (default) if you wish HoloNET to log a log file. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                 |
| releativePathToLogFolder            | The relative path to the log folder to log to. Will default to a sub-directory called `Logs` within the current working directory. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                |
| logFileName                         | The name of the file to log to. Will default to `HoloNET.log`. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                    |
| addAdditionalSpaceAfterEachLogEntry | Set this to true to add additional space after each log entry. The default is false. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                              |
| showColouredLogs                    | Set this to true to enable coloured logs in the console. This default to true. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                    |
| debugColour                         | The colour to use for `Debug` log entries to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                          |
| infoColour                          | The colour to use for `Info` log entries to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                           |
| warningColour                       | The colour to use for `Warning` log entries to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                        |
| errorColour                         | The colour to use for `Error` log entries to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                          |

<a name="HoloNETClientEvents"></a>
#### Events

You can subscribe to a number of different events:

| Event                                                                           | Description                                                                                                                                                                                                                                 |
| --------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [OnConnected](#onconnected)                                                     | Fired when the client has successfully connected to the Holochain conductor.                                                                                                                                                                |
| [OnAppInfoCallBack](#onappinfocallback)                                         | Fired when the client receives AppInfo from the conductor containing the cell id for the running hApp (which in itself contains the AgentPubKey & DnaHash). It also contains the AppId and other info.                                      |
| [OnReadyForZomeCalls](#onreadyforzomecalls)                                     | Fired when the client has successfully connected and retrieved the AgentPubKey & DnaHash, meaning it is ready to make zome calls to the Holochain conductor.                                                                                 |
| [OnDataReceived](#ondatareceived)                                               | Fired when any data is received from the Holochain conductor. This returns the raw data.                                                                                                                                                    |
| [OnZomeFunctionCallBack](#onzomefunctioncallback)                               | Fired when the Holochain conductor returns the response from a zome function call. This returns the raw data as well as the parsed data returned from the zome function. It also returns the id, zome and zome function that made the call. |
| [OnSignalCallBack](#OnSignalCallBack)                                           | Fired when the Holochain conductor sends signals data.                                                                                                                                                                                      | 
| [OnConductorDebugCallBack](#onconductordebugcallback)                           | Fired when the Holochain conductor sends debug info.                                                                                                                                                                                        |
| [OnDisconnected](#ondisconnected)                                               | Fired when the client disconnected from the Holochain conductor.                                                                                                                                                                            |
| [OnError](#onerror)                                                             | Fired when an error occurs, check the params for the cause of the error.                                                                                                                                                                    |
| [OnHolochainConductorsShutdownComplete](#OnHolochainConductorsShutdownComplete) | Fired when all Holochain Conductors have been shutdown.                                                                                                                                                                                     |
| [OnHoloNETShutdownComplete](#OnHoloNETShutdownComplete)                         | Fired when HoloNET has completed shutting down (this includes closing all connections and shutting down all Holochain Conductor).                                                                                                           |
| [OnDataSent](#ondatasent)                                                       | Fired when data is sent to the Holochain conductor over the WebSocket.                                |
| [OnHolochainConductorStarting](#onholochainconductorstarting)                   | Fired just before HoloNET starts the Holochain Conductor process (Embedded mode).                    |
| [OnHolochainConductorStarted](#onholochainconductorstarted)                     | Fired when the Holochain Conductor process has successfully started (Embedded mode).                  |
| [OnCloneCellCreatedCallBack](#onclonecellcreatedcallback)                       | Fired when a clone cell has been created via CreateCloneCellAsync.                                  |
| [OnCloneCellEnabledCallBack](#onclonecellenabledcallback)                       | Fired when a clone cell has been re-enabled via EnableCloneCellAsync.                               |
| [OnCloneCellDisabledCallBack](#onclonecelldisabledcallback)                     | Fired when a clone cell has been disabled via DisableCloneCellAsync.                                |
| [OnMemproofsProvidedCallBack](#onmemproofsprovided)                             | Fired when membrane proofs have been submitted via ProvideMemproofsAsync.                           |
| [OnWasmHostFunctionsListedCallBack](#onwasmhostfunctionslistedcallback)         | Fired when the WASM host functions list has been returned via ListWasmHostFunctionsAsync.           |
| [OnAppOpTimingsDumpedCallBack](#onappoptimingsdumpedcallback)                   | Fired when DHT op timing data is returned via DumpOpTimingsAsync (app interface, new in 0.7.0).    |
| [OnCountersigningSessionStateReturnedCallBack](#oncountersigningsessionstate)   | Fired when countersigning session state is returned via GetCountersigningSessionStateAsync.         |
| [OnCountersigningSessionAbandonedCallBack](#oncountersigningsessionabandoned)   | Fired when a countersigning session is abandoned via AbandonCountersigningSessionAsync.             |
| [OnPublishCountersigningSessionTriggeredCallBack](#onpublishcountersigning)     | Fired when countersigning publication is triggered via PublishCountersigningSessionAsync.           |

##### OnConnected
Fired when the client has successfully connected to the Holochain conductor. 

````c#
holoNETClient.OnConnected += HoloNETClient_OnConnected;

private static void HoloNETClient_OnConnected(object sender, ConnectedEventArgs e)
        {
            Console.WriteLine(string.Concat("TEST HARNESS: CONNECTED CALLBACK: Connected to ", e.EndPoint));
            Console.WriteLine("");
        }
````

| Parameter          | Description                                         |
|--------------------|-----------------------------------------------------|
| EndPoint           | The URI EndPoint of the Holochain conductor.        |


##### OnAppInfoCallBack
Fired when the client receives AppInfo from the Holochain conductor containing the cell id for the running hApp (which in itself contains the AgentPubKey & DnaHash). It also contains the AppId and other info.

````c#
holoNETClient.OnAppInfoCallBack += HoloNETClient_OnAppInfoCallBack;

private static void HoloNETClient_OnAppInfoCallBack(object sender, AppInfoCallBackEventArgs e)
        {
            Console.WriteLine(string.Concat("TEST HARNESS: APPINFO CALLBACK EVENT HANDLER: EndPoint: ", e.EndPoint, ", Id: ", e.Id, ", AgentPubKey: ", e.AgentPubKey, ", DnaHash: ", e.DnaHash, ", Installed App Id: ", e.InstalledAppId, ", Raw Binary Data: ",  e.RawBinaryData, ", Raw JSON Data: ", e.RawJSONData), LogType.Info);
            Console.WriteLine("");
        }
````

| Parameter                                     | Description                                                                                                                                                                                                                                                                                                                                             |
|-----------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| EndPoint                                      | The URI EndPoint of the Holochain conductor.                                                                                                                                                                                                                                                                                                            |
| Id                                            | The id that made the request.                                                                                                                                                                                                                                                                                                                           |
| AgentPubKey                                   | The AgentPubKey for the hApp.                                                                                                                                                                                                                                                                                                                           |
| DnaHash                                       | The DnaHash for the hApp.                                                                                                                                                                                                                                                                                                                               |
| InstalledAppId                                | The InstalledAppId for the hApp.                                                                                                                                                                                                                                                                                                                        |
| RawBinaryData                                 | The raw binary data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                              |
| RawBinaryDataAsString                         | The raw binary data returned from the Holochain conductor formatted as a string (useful for debugging/logging etc).                                                                                                                                                                                                                                     |
| RawBinaryDataDecoded                          | The raw binary data returned from the Holochain conductor decoded into a string using UTF8 encoding.                                                                                                                                                                                                                                                    |
| RawBinaryDataAfterMessagePackDecode           | The raw binary data after it has been decoded by MessagePack.                                                                                                                                                                                                                                                                                           |
| RawBinaryDataAfterMessagePackDecodeAsString   | The raw binary data after it has been decoded by MessagePack formatted as a string (useful for debugging/logging etc).                                                                                                                                                                                                                                  |
| RawBinaryDataAfterMessagePackDecodeDecoded    | The raw binary data after it has been decoded by MessagePack decoded into a string using UTF8 encoding.                                                                                                                                                                                                                                                 |
| RawJSONData                                   | The raw JSON data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                                |
| WebSocketResult                               | Contains more detailed technical information of the underlying websocket. This includes the number of bytes received, whether the message was fully received & whether the message is UTF-8 or binary. Please [see here](https://docs.microsoft.com/en-us/dotnet/api/system.net.websockets.websocketreceiveresult?view=netframework-4.8) for more info. |
| IsError                                       | True if there was an error during the initialization, false if not.                                                                                                                                                                                                                                                                                     |
| Message                                       | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank.                                                                                                                            |


#### OnReadyForZomeCalls

Fired when the client has successfully connected and retrieved the AgentPubKey & DnaHash, meaning it is ready to make zome calls to the holochain conductor.  

````c#
private async static void _holoNETClient_OnReadyForZomeCalls(object sender, ReadyForZomeCallsEventArgs e)
        {
            Console.WriteLine(string.Concat("TEST HARNESS: READY FOR ZOME CALLS EVENT HANDLER: EndPoint: ", e.EndPoint, ", AgentPubKey: ", e.AgentPubKey, ", DnaHash: ", e.DnaHash));
            Console.WriteLine("");
            Console.WriteLine("Calling Test Zome...\n");

            //await _holoNETClient.CallZomeFunctionAsync("1", "our_world_core", "test", ZomeCallback, null);
            //await _holoNETClient.CallZomeFunctionAsync("1", "whoami", "whoami", ZomeCallback, null);
            //await _holoNETClient.CallZomeFunctionAsync("1", "whoami", "whoami", ZomeCallback, null);
            await _holoNETClient.CallZomeFunctionAsync("1", "numbers", "add_ten", ZomeCallback, new { number = 10 });

            // Load testing
            //   for (int i = 0; i < 100; i++)
            //     await _holoNETClient.CallZomeFunctionAsync("1", "numbers", "add_ten", ZomeCallback, new { number = 10 });

            //  await _holoNETClient.Disconnect();
        }
````

| Parameter          | Description                                        |
|--------------------|----------------------------------------------------|
| EndPoint           | The URI EndPoint of the Holochain conductor.       |
| AgentPubKey        | The AgentPubKey for the hApp.                      |
| DnaHash            | The DnaHash for the hApp.                          |


##### OnDataReceived
Fired when any data is received from the Holochain conductor. This returns the raw data.  

````c#
holoNETClient.OnDataReceived += HoloNETClient_OnDataReceived;

private static void HoloNETClient_OnDataReceived(object sender, HoloNETDataReceivedEventArgs e)
        {
            if (!e.IsConductorDebugInfo)
            {
                Console.WriteLine(string.Concat("\nTEST HARNESS: DATA RECEIVED EVENT HANDLER: EndPoint: ", e.EndPoint, ", Raw JSON Data: ", e.RawJSONData, ", Raw Binary Data: ", e.RawBinaryData));
                Console.WriteLine("");
            }
        }
````

| Parameter                                     | Description                                                                                                                                                                                                                                                                                                                                             |
|-----------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| EndPoint                                      | The URI EndPoint of the Holochain conductor.                                                                                                                                                                                                                                                                                                            |
| Id                                            | The id that made the request.                                                                                                                                                                                                                                                                                                                           |                                                                                                                                                                                                                                                                                                                              |
| InstalledAppId                                | The InstalledAppId for the hApp.                                                                                                                                                                                                                                                                                                                        |
| RawBinaryData                                 | The raw binary data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                              |
| RawBinaryDataAsString                         | The raw binary data returned from the Holochain conductor formatted as a string (useful for debugging/logging etc).                                                                                                                                                                                                                                     |
| RawBinaryDataDecoded                          | The raw binary data returned from the Holochain conductor decoded into a string using UTF8 encoding.                                                                                                                                                                                                                                                    |
| RawBinaryDataAfterMessagePackDecode           | The raw binary data after it has been decoded by MessagePack.                                                                                                                                                                                                                                                                                           |
| RawBinaryDataAfterMessagePackDecodeAsString   | The raw binary data after it has been decoded by MessagePack formatted as a string (useful for debugging/logging etc).                                                                                                                                                                                                                                  |
| RawBinaryDataAfterMessagePackDecodeDecoded    | The raw binary data after it has been decoded by MessagePack decoded into a string using UTF8 encoding.                                                                                                                                                                                                                                                 |
| RawJSONData                                   | The raw JSON data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                                |
| WebSocketResult                               | Contains more detailed technical information of the underlying websocket. This includes the number of bytes received, whether the message was fully received & whether the message is UTF-8 or binary. Please [see here](https://docs.microsoft.com/en-us/dotnet/api/system.net.websockets.websocketreceiveresult?view=netframework-4.8) for more info. |
| IsError                                       | True if there was an error during the initialization, false if not.                                                                                                                                                                                                                                                                                     |
| Message                                       | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank.                                                                                                                            |


##### OnZomeFunctionCallBack

Fired when the Holochain conductor returns the response from a zome function call. This returns the raw binary & raw JSON data as well as the actual parsed data returned from the zome function. It also returns the id, zome and zome function that made the call.                      

````c#
holoNETClient.OnZomeFunctionCallBack += HoloNETClient_OnZomeFunctionCallBack;

 private static void HoloNETClient_OnZomeFunctionCallBack(object sender, ZomeFunctionCallBackEventArgs e)
        {
            Console.WriteLine(string.Concat("TEST HARNESS: ZOME FUNCTION CALLBACK EVENT HANDLER: ", ProcessZomeFunctionCallBackEventArgs(e)));
            Console.WriteLine("");
        }

private static string ProcessZomeFunctionCallBackEventArgs(ZomeFunctionCallBackEventArgs args)
        {
            string result = "";
            
            result = string.Concat("\nEndPoint: ", args.EndPoint, "\nId: ", args.Id, "\nZome: ", args.Zome, "\nZomeFunction: ", args.ZomeFunction, "\n\nZomeReturnData: ", args.ZomeReturnData, "\nZomeReturnHash: ", args.ZomeReturnHash, "\nRaw Zome Return Data: ", args.RawZomeReturnData, "\nRaw Binary Data: ", args.RawBinaryData, "\nRaw Binary Data As String: ", args.RawBinaryDataAsString, "\nRaw Binary Data Decoded: ", args.RawBinaryDataDecoded, "\nRaw Binary Data After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecode, "\nRaw Binary Data After MessagePack Decode As String: ", args.RawBinaryDataAfterMessagePackDecodeAsString, "\nRaw Binary Data Decoded After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecodeDecoded, "\nRaw JSON Data: ", args.RawJSONData, "\nIsCallSuccessful: ", args.IsCallSuccessful ? "true" : "false", "\nIsError: ", args.IsError ? "true" : "false", "\nMessage: ", args.Message);

            if (!string.IsNullOrEmpty(args.KeyValuePairAsString))
                result = string.Concat(result, "\n\nProcessed Zome Return Data:\n", args.KeyValuePairAsString);

            if (args.Entry != null && args.Entry.EntryDataObject != null)
            {
                AvatarEntryDataObject avatar = args.Entry.EntryDataObject as AvatarEntryDataObject;

                if (avatar != null)
                    result = BuildEntryDataObjectMessage(avatar, "Entry.EntryDataObject", result);
            }
            
            if (_avatarEntryDataObject != null)
                result = BuildEntryDataObjectMessage(_avatarEntryDataObject, "Global.EntryDataObject", result);

            return result;
        }
````             

| Parameter                                     | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
|-----------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| EndPoint                                      | The URI EndPoint of the Holochain conductor.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| Id                                            | The id that made the request.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                                                                                                                                                                                                                                                                                                              |
| Zome                                          | The zome that made the request.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| ZomeFunction                                  | The zome function that made the request.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  | 
| ZomeReturnData                                | The parsed data that the zome function returned. HoloNET will parse & convert the best it can from the Rust Holochain Conductor format to a C# friendly one such as converting from base64 encoding, etc.                                                                                                                                                                                                                                                                                                                                                                                                                 |
| RawZomeReturnData                             | The raw binary data that the zome function returned.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| ZomeReturnHash                                | The ActionHash returned from a zome call (if it returned one, is null if not).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| KeyValuePair                                  | Contains all of the data returned from the zome call in a simple Dictionary keyvalue pair. The conductor for some reason returns a complex nested structure so is difficult and tedious to get to all the data needed or to quickly view all of it at once.                                                                                                                                                                                                                                                                                                                                                               |
| KeyValuePairAsString                          | Contains the same data from KeyValuePair but formatted as a simple string, which can be used for logging, displaying, etc.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| [EntryData](#EntryData)                       | The entry dictionary containing the actual user data (after it has been processed/decoded) retrieved from the zome call. This is the property that will be most valuable to the caller. This also now includes a EntryDataObject property containing a dynamic data object that is mapped to the dictionary using the optional type (or actual data object) passed into the [CallZomeFunctionAsync](#callzomefunctionasync) method. This effectively maps the rust data struct properties contained in the hApp to your C# data object/class. It also contains additional metadata returned from the Holochain Conductor. |
| RawBinaryData                                 | The raw binary data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| RawBinaryDataAsString                         | The raw binary data returned from the Holochain conductor formatted as a string (useful for debugging/logging etc).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| RawBinaryDataDecoded                          | The raw binary data returned from the Holochain conductor decoded into a string using UTF8 encoding.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| RawBinaryDataAfterMessagePackDecode           | The raw binary data after it has been decoded by MessagePack.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| RawBinaryDataAfterMessagePackDecodeAsString   | The raw binary data after it has been decoded by MessagePack formatted as a string (useful for debugging/logging etc).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| RawBinaryDataAfterMessagePackDecodeDecoded    | The raw binary data after it has been decoded by MessagePack decoded into a string using UTF8 encoding.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| RawJSONData                                   | The raw JSON data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| WebSocketResult                               | Contains more detailed technical information of the underlying websocket. This includes the number of bytes received, whether the message was fully received & whether the message is UTF-8 or binary. Please [see here](https://docs.microsoft.com/en-us/dotnet/api/system.net.websockets.websocketreceiveresult?view=netframework-4.8) for more info.                                                                                                                                                                                                                                                                   |
| IsError                                       | True if there was an error during the initialization, false if not.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| Message                                       | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank.                                                                                                                                                                                                                                                                                                                                                                                              |


**NOTE**: The same [EntryData](#EntryData) property is also used on the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) where you can find the full list of paremeters/sub-properties and their corresponding descriptions contained in the EntryData property.

 As an example of how to access the entry data and see it mapped to your custom type/object check out the [HoloNET Test Harness](https://github.com/holochain-open-dev/holochain-client-csharp/tree/main/NextGenSoftware.Holochain.HoloNET.Client.TestHarness), especially this function below:

 ````c#

private static void HoloNETClient_OnZomeFunctionCallBack(object sender, ZomeFunctionCallBackEventArgs e)
        {
            bool disconect = false;
            Console.WriteLine(string.Concat("TEST HARNESS: ZOME FUNCTION CALLBACK EVENT HANDLER: ", ProcessZomeFunctionCallBackEventArgs(e)));
            Console.WriteLine("");
        }


private static string ProcessZomeFunctionCallBackEventArgs(ZomeFunctionCallBackEventArgs args)
        {
            string result = "";
            
            result = string.Concat("\nEndPoint: ", args.EndPoint, "\nId: ", args.Id, "\nZome: ", args.Zome, "\nZomeFunction: ", args.ZomeFunction, "\n\nZomeReturnData: ", args.ZomeReturnData, "\nZomeReturnHash: ", args.ZomeReturnHash, "\nRaw Zome Return Data: ", args.RawZomeReturnData, "\nRaw Binary Data: ", args.RawBinaryData, "\nRaw Binary Data As String: ", args.RawBinaryDataAsString, "\nRaw Binary Data Decoded: ", args.RawBinaryDataDecoded, "\nRaw Binary Data After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecode, "\nRaw Binary Data After MessagePack Decode As String: ", args.RawBinaryDataAfterMessagePackDecodeAsString, "\nRaw Binary Data Decoded After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecodeDecoded, "\nRaw JSON Data: ", args.RawJSONData, "\nIsCallSuccessful: ", args.IsCallSuccessful ? "true" : "false", "\nIsError: ", args.IsError ? "true" : "false", "\nMessage: ", args.Message);

            if (!string.IsNullOrEmpty(args.KeyValuePairAsString))
                result = string.Concat(result, "\n\nProcessed Zome Return Data:\n", args.KeyValuePairAsString);

            if (args.Entry != null && args.Entry.EntryDataObject != null)
            {
                AvatarEntryDataObject avatar = args.Entry.EntryDataObject as AvatarEntryDataObject;

                if (avatar != null)
                    result = BuildEntryDataObjectMessage(avatar, "Entry.EntryDataObject", result);
            }
            
            if (_avatarEntryDataObject != null)
                result = BuildEntryDataObjectMessage(_avatarEntryDataObject, "Global.EntryDataObject", result);

            return result;
        }

        private static string BuildEntryDataObjectMessage(AvatarEntryDataObject avatar, string header, string message)
        {
            message = string.Concat(message, "\n\n", header, ".FirstName: ", avatar.FirstName);
            message = string.Concat(message, "\n", header, ".LastName: ", avatar.LastName);
            message = string.Concat(message, "\n", header, ".Email: ", avatar.Email);
            message = string.Concat(message, "\n", header, ".DOB: ", avatar.DOB);

            return message;
        }
 ````
 
 This is how you can map your rust data to a C# object, the call to the Holochain Conductor is in another earlier place in the Test Harness:

  ````c#
 _holoNETClient.CallZomeFunctionAsync("oasis", "get_entry_avatar", ZomeCallback, e.ZomeReturnHash, typeof(AvatarEntryDataObject));
  ````

  And the AvatarEntryDataObject class/type looks like this:

   ````c#
/// <summary>
    /// This example is to be used with the CallZomeFunction overloads on HoloNETClient that take either a type of the EntryDataObject (Type entryDataObjectTypeReturnedFromZome) to map the zome function returned data onto or the actual instance of a dynamic object (dynamic entryDataObjectReturnedFromZome) to map onto.
    /// </summary>
    public class AvatarEntryDataObject
    {
        /// <summary>
        /// GUID Id that is consistent across multiple versions of the entry (each version has a different hash).
        /// </summary>
        [HolochainFieldName("id")]
        public Guid Id { get; set; }

        [HolochainFieldName("first_name")]
        public string FirstName { get; set; }

        [HolochainFieldName("last_name")]
        public string LastName { get; set; }

        [HolochainFieldName("email")]
        public string Email { get; set; }

        [HolochainFieldName("dob")]
        public DateTime DOB { get; set; }

        /// <summary>
        /// The date the entry was created.
        /// </summary>
        [HolochainFieldName("created_date")]
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// The AgentId who created the entry.
        /// </summary>
        [HolochainFieldName("created_by")]
        public string CreatedBy { get; set; }

        /// <summary>
        /// The date the entry was last modified.
        /// </summary>
        [HolochainFieldName("modified_date")]
        public DateTime ModifiedDate { get; set; }

        /// <summary>
        /// The AgentId who modified the entry.
        /// </summary>
        [HolochainFieldName("modified_by")]
        public string ModifiedBy { get; set; }

        /// <summary>
        /// The date the entry was soft deleted.
        /// </summary>
        [HolochainFieldName("deleted_date")]
        public DateTime DeletedDate { get; set; }

        /// <summary>
        /// The AgentId who deleted the entry.
        /// </summary>
        [HolochainFieldName("deleted_by")]
        public string DeletedBy { get; set; }

        /// <summary>
        /// Flag showing the whether this entry is active or not.
        /// </summary>
        [HolochainFieldName("is_active")]
        public bool IsActive { get; set; }

        /// <summary>
        /// The current version of the entry.
        /// </summary>
        [HolochainFieldName("version")]
        public int Version { get; set; } = 1;
    }
  ````

  The e.ZomeReturnHash is the hash returned from a previous call to the conductor:

````c#
  await _holoNETClient.CallZomeFunctionAsync("oasis", "create_entry_avatar", ZomeCallback, new { id = 1, first_name = "David", last_name = "Ellams", email = "davidellams@hotmail.com", dob = "11/07/1980" });
````

##### OnSignalCallBack

Fired when the Holochain conductor sends signals data.

````c#
holoNETClient.OnSignalCallBack += HoloNETClient_OnSignalCallBack;

private static void HoloNETClient_OnSignalCallBack(object sender, SignalCallBackEventArgs e)
        {
            Console.WriteLine(string.Concat("TEST HARNESS: SIGINALS CALLBACK EVENT HANDLER: EndPoint: ", e.EndPoint, ", Id: ", e.Id, ", Data: ", e.RawJSONData, ", AgentPubKey =  ", e.AgentPubKey, ", DnaHash = ", e.DnaHash, ", Signal Type: ", Enum.GetName(typeof(SignalType), e.SignalType), ", Signal Data: ", e.SignalDataAsString));
            Console.WriteLine("");
        }
````   

 | Parameter                                     | Description                                                                                                                                                                                                                                                                                                                                             |
 |-----------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
 | EndPoint                                      | The URI EndPoint of the Holochain conductor.                                                                                                                                                                                                                                                                                                            |
 | Id                                            | The id that made the request.                                                                                                                                                                                                                                                                                                                           |                                                                                                                                                                                                                                                                                                                              |
 | AgentPubKey                                   | The Agent Public Key of the hApp that is running in the Holochain Conductor.                                                                                                                                                                                                                                                                            |
 | DnaHash                                       | The DNA Hash of the hApp that is running in the Holochain Conductor.                                                                                                                                                                                                                                                                                    |
 | SignalType                                    | An enum containing the SignalType, can be either App or System.                                                                                                                                                                                                                                                                                         |
 | SignalData                                    | The Signal Data decoded into a dictionary with keyvalue pairs.                                                                                                                                                                                                                                                                                          |
 | SignalDataAsString                            | The Signal Data decoded into a string with keyvalue pairs.                                                                                                                                                                                                                                                                                              |
 | RawSignalData                                 | The Raw Signal Data returned from the conductor decoded into a HoloNETSignalData object containing a CellData (contains a 2 dimensional array containing the AgentPubKey & DnaHash) & SignalData binary array.                                                                                                                                          |
 | RawBinaryData                                 | The raw binary data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                              |
 | RawBinaryDataAsString                         | The raw binary data returned from the Holochain conductor formatted as a string (useful for debugging/logging etc).                                                                                                                                                                                                                                     |
 | RawBinaryDataDecoded                          | The raw binary data returned from the Holochain conductor decoded into a string using UTF8 encoding.                                                                                                                                                                                                                                                    |
 | RawBinaryDataAfterMessagePackDecode           | The raw binary data after it has been decoded by MessagePack.                                                                                                                                                                                                                                                                                           |
 | RawBinaryDataAfterMessagePackDecodeAsString   | The raw binary data after it has been decoded by MessagePack formatted as a string (useful for debugging/logging etc).                                                                                                                                                                                                                                  |
 | RawBinaryDataAfterMessagePackDecodeDecoded    | The raw binary data after it has been decoded by MessagePack decoded into a string using UTF8 encoding.                                                                                                                                                                                                                                                 |
 | RawJSONData                                   | The raw JSON data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                                |
 | WebSocketResult                               | Contains more detailed technical information of the underlying websocket. This includes the number of bytes received, whether the message was fully received & whether the message is UTF-8 or binary. Please [see here](https://docs.microsoft.com/en-us/dotnet/api/system.net.websockets.websocketreceiveresult?view=netframework-4.8) for more info. |
 | IsError                                       | True if there was an error during the initialization, false if not.                                                                                                                                                                                                                                                                                     |
 | Message                                       | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank.                                                                                                                            |


 <!--
 #### OnConductorDebugCallBack

Fired when the Holochain conductor sends debug info.

````c#
private static void HoloNETClient_OnConductorDebugCallBack(object sender, ConductorDebugCallBackEventArgs e)
        {
            Console.WriteLine(string.Concat("OnConductorDebugCallBack: EndPoint: ", e.EndPoint, ", Data: ", e.RawJSONData, ", NumberDelayedValidations: ", e.NumberDelayedValidations, ", NumberHeldAspects: ", e.NumberHeldAspects, ", NumberHeldEntries: ", e.NumberHeldEntries, ", NumberPendingValidations: ", e.NumberPendingValidations, ", NumberRunningZomeCalls: ", e.NumberRunningZomeCalls, ", Offline: ", e.Offline, ", Type: ", e.Type));
            Console.WriteLine("");
        }
````   

 | Parameter                | Description                                                                                                                                                                                                 |
 |--------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
 | EndPoint                 | The URI EndPoint of the Holochain conductor.                                                                                                                                                                | 
 | NumberDelayedValidations | The number of delayed validations.                                                                                                                                                                          |
 | NumberHeldAspects        | The number of held aspects.                                                                                                                                                                                 |
 | NumberHeldEntries        | The number of held entries.                                                                                                                                                                                 |
 | NumberPendingValidations | The number of pending validations.                                                                                                                                                                          |
 | NumberRunningZomeCalls   | The number of running zome calls.                                                                                                                                                                                                                                                                                                                     |
 | Offline                  | Whether offline or not.                                                                                                                                                                                                                                                                                                                                 |
 | Type                     | Type of conductor running.                                                                                                                                                                                                                                                                                                                              |
 | RawBinaryData            | The raw binary data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                              |
 | RawJSONData              | The raw JSON data returned from the Holochain conductor.                                                                                                                                                                                                                                                                                                |
 | WebSocketResult          | Contains more detailed technical information of the underlying websocket. This includes the number of bytes received, whether the message was fully received & whether the message is UTF-8 or binary. Please [see here](https://docs.microsoft.com/en-us/dotnet/api/system.net.websockets.websocketreceiveresult?view=netframework-4.8) for more info. |
 | IsError                  | True if there was an error during the initialization, false if not.                                                                                                                                                                                                                                                                                     |
 | Message                  | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank.                                                                                                                            |


 **NOTE: This is from the previous version of HoloNET running against the previous version of Holochain (Redux) & needs to be updated for the new RSM version, coming soon...**
 -->

##### OnDisconnected
Fired when the client has successfully disconnected from the Holochain conductor. 

````c#
holoNETClient.OnDisconnected += HoloNETClient_OnDisconnected;

private static void HoloNETClient_OnDisconnected(object sender, DisconnectedEventArgs e)
        {
            Console.WriteLine(string.Concat("TEST HARNESS: DISCONNECTED CALL BACK: Disconnected from ", e.EndPoint, ". Resason: ", e.Reason));
            Console.WriteLine("");
        }
````

| Parameter          | Description                                        |
|--------------------|----------------------------------------------------|
| EndPoint           | The URI EndPoint of the Holochain conductor.       |
| Reason             | The reason for the disconnection.                  |


##### OnError

Fired when an error occurs, check the params for the cause of the error.       

````c#
holoNETClient.OnError += HoloNETClient_OnError;

private static void HoloNETClient_OnError(object sender, HoloNETErrorEventArgs e)
        {
            Console.WriteLine(string.Concat("TEST HARNESS: ERROR EVENT HANDLER: Error Occurred. Resason: ", e.Reason, ", EndPoint: ", e.EndPoint, ",Error Details: ", e.ErrorDetails));
            Console.WriteLine("");
        }
````

| Parameter          | Description                                                                                                     |
|--------------------|-----------------------------------------------------------------------------------------------------------------|
| EndPoint           | The URI EndPoint of the Holochain conductor.                                                                    |
| Reason             | The reason for the error.                                                                                       |
| ErrorDetails       | A more detailed description of the error, this normally includes a stacktrace to help you track down the cause. |

##### OnHolochainConductorsShutdownComplete

Fired when all of the Holochain Conductors have shutdown.

````c#
_holoNETClient.OnHolochainConductorsShutdownComplete += _holoNETClient_OnHolochainConductorsShutdownComplete;

private static void _holoNETClient_OnHolochainConductorsShutdownComplete(object sender, HolochainConductorsShutdownEventArgs e)
        {
            CLIEngine.ShowMessage($"TEST HARNESS: OnHolochainConductorsShutdownComplete, EndPoint: {e.EndPoint}, AgentPubKey: {e.AgentPubKey}, DnaHash: {e.DnaHash}, IsError: {e.IsError}, Message: {e.Message}, NumberOfHcExeInstancesShutdown: { e.NumberOfHcExeInstancesShutdown}, NumberOfHolochainExeInstancesShutdown: {e.NumberOfHolochainExeInstancesShutdown}, NumberOfRustcExeInstancesShutdown: {e.NumberOfRustcExeInstancesShutdown}.");
        }
````

| Parameter                             | Description                                                                                                                                                                                                                  |
|---------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| EndPoint                              | The URI EndPoint of the Holochain conductor.                                                                                                                                                                                 |
| AgentPubKey                           | The Agent Public Key of the hApp that was running in the Holochain Conductor.                                                                                                                                                |
| DnaHash                               | The DNA Hash of the hApp that was running in the Holochain Conductor.                                                                                                                                                        |
| NumberOfHcExeInstancesShutdown        | The number of hc.exe instances that were shutdown.                                                                                                                                                                           |
| NumberOfHolochainExeInstancesShutdown | The number of holochain.exe instances that were shutdown.                                                                                                                                                                    |
| NumberOfRustcExeInstancesShutdown     | The number of rustc.exe instances that were shutdown.                                                                                                                                                                        |
| IsError                               | True if there was an error during the initialization, false if not.                                                                                                                                                          |
| Message                               | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank. |


##### OnHoloNETShutdownComplete

Fired when all of the Holochain Conductors have shutdown.

````c#
_holoNETClient.OnHoloNETShutdownComplete += _holoNETClient_OnHoloNETShutdownComplete;

private static void _holoNETClient_OnHoloNETShutdownComplete(object sender, HoloNETShutdownEventArgs e)
        {
            string msg = $"TEST HARNESS: OnHoloNETShutdownComplete, EndPoint: {e.EndPoint}, AgentPubKey: {e.AgentPubKey}, DnaHash: {e.DnaHash}, IsError: {e.IsError}, Message: {e.Message}";
            
            if (e.HolochainConductorsShutdownEventArgs != null)
                msg = string.Concat(msg, $", NumberOfHcExeInstancesShutdown: {e.HolochainConductorsShutdownEventArgs.NumberOfHcExeInstancesShutdown}, NumberOfHolochainExeInstancesShutdown: { e.HolochainConductorsShutdownEventArgs.NumberOfHolochainExeInstancesShutdown}, NumberOfRustcExeInstancesShutdown: { e.HolochainConductorsShutdownEventArgs.NumberOfRustcExeInstancesShutdown}");

            CLIEngine.ShowMessage(msg);
        }
````

| Parameter                                                                  | Description                                                                                                                                                                                                                  |
|----------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| EndPoint                                                                   | The URI EndPoint of the Holochain conductor.                                                                                                                                                                                 |
| AgentPubKey                                                                | The Agent Public Key of the hApp that was running in the Holochain Conductor.                                                                                                                                                |
| DnaHash                                                                    | The DNA Hash of the hApp that was running in the Holochain Conductor.                                                                                                                                                        |
| HolochainConductorsShutdownEventArgs.NumberOfHcExeInstancesShutdown        | The number of hc.exe instances that were shutdown.                                                                                                                                                                           |
| HolochainConductorsShutdownEventArgs.NumberOfHolochainExeInstancesShutdown | The number of holochain.exe instances that were shutdown.                                                                                                                                                                    |
| HolochainConductorsShutdownEventArgs.NumberOfRustcExeInstancesShutdown     | The number of rustc.exe instances that were shutdown.                                                                                                                                                                        |
| IsError                                                                    | True if there was an error during the initialization, false if not.                                                                                                                                                          |
| Message                                                                    | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank. |

<a name="ondatasent"></a>
##### OnDataSent

Fired every time raw data is sent to the Holochain conductor over the WebSocket. Useful for low-level debugging, logging wire traffic, or performance measurement.

| Parameter | Description |
|---|---|
| EndPoint | The URI EndPoint of the Holochain conductor. |
| RawBinaryData | The raw binary data that was sent. |
| RawJSONData | The JSON representation of the data sent (if available). |
| IsError | True if there was an error sending the data. |
| Message | Error message if IsError is true. |

<a name="onholochainconductorstarting"></a>
##### OnHolochainConductorStarting

Fired just before HoloNET attempts to start the Holochain Conductor process. Only raised in Embedded mode (`HolochainConductorMode = UseEmbeddedHolochainConductor` or when using `HoloNET.Client.Embedded`).

<a name="onholochainconductorstarted"></a>
##### OnHolochainConductorStarted

Fired once the Holochain Conductor process has been started and HoloNET is about to connect to it. Only raised in Embedded mode. After this event fires, `OnConnected` will fire once the WebSocket connection is established.

<a name="onclonecellcreatedcallback"></a>
##### OnCloneCellCreatedCallBack

Fired when a new clone cell has been created via `CreateCloneCellAsync`. Contains the new `ClonedCell` info including its `CellId`, `CloneId`, `DisabledReason`, and `OriginalDnaHash`.

<a name="onclonecellenabledcallback"></a>
##### OnCloneCellEnabledCallBack

Fired when a previously disabled clone cell has been re-enabled via `EnableCloneCellAsync`.

<a name="onclonecelldisabledcallback"></a>
##### OnCloneCellDisabledCallBack

Fired when a clone cell has been disabled via `DisableCloneCellAsync`.

<a name="onmemproofsprovided"></a>
##### OnMemproofsProvidedCallBack

Fired when membrane proofs have been successfully submitted to the conductor via `ProvideMemproofsAsync`. Membrane proofs are used to gate entry into a DNA network — each agent must present a valid proof when joining.

<a name="onwasmhostfunctionslistedcallback"></a>
##### OnWasmHostFunctionsListedCallBack

Fired when the list of host functions available to WASM zomes is returned via `ListWasmHostFunctionsAsync`. Returns `WasmHostFunctions` in the event args.

<a name="oncountersigningsessionstate"></a>
##### OnCountersigningSessionStateReturnedCallBack

Fired when the current state of a countersigning session is returned via `GetCountersigningSessionStateAsync`. Countersigning allows multiple agents to co-sign a shared entry atomically.

<a name="oncountersigningsessionabandoned"></a>
##### OnCountersigningSessionAbandonedCallBack

Fired when a countersigning session is abandoned via `AbandonCountersigningSessionAsync` (e.g. because a participant timed out or rejected the session).

<a name="onpublishcountersigning"></a>
##### OnPublishCountersigningSessionTriggeredCallBack

Fired when publication of a completed countersigning session has been triggered via `PublishCountersigningSessionAsync`. After this the signed entry is committed to all participants' source chains.

<a name="HoloNETClientMethods"></a>
#### Methods

HoloNETClient contains the following methods:

| Method                                                                                    | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
|-------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|                                                                                                     
| [Connect](#connect)                                                                       | This method simply connects to the Holochain conductor. It raises the [OnConnected](#onconnected) event once it has successfully established a connection. It then calls the [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash) method to retrieve the AgentPubKey & DnaHash. If the `connectedCallBackMode` flag is set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the [OnConnected](#onconnected) event once it has finished connecting.                                                                                                                                                                                                                                                                |
| [StartConductor](#startconductor)                                                         | This method will start the Holochain Conducutor using the appropriate settings defined in the [HoloNETConfig](#holonetconfig).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash)                           | This method will retrieve the AgentPubKey & DnaHash from either the Holochain Conductor or HC Sandbox depending on what params are passed in. It will default to retrieving from the Conductor first. It will call [RetrieveAgentPubKeyAndDnaHashFromConductor](#retrieveagentpubkeyanddnahashfromconductor) and [RetrieveAgentPubKeyAndDnaHashFromSandboxAsync](#RetrieveAgentPubKeyAndDnaHashFromSandboxAsync) internally.                                                                                                                                                                                                                                                                                                                                                                                                              |
| [RetrieveAgentPubKeyAndDnaHashFromSandbox](#retrieveagentpubkeyanddnahashfromsandbox)     | This method gets the AgentPubKey & DnaHash from the HC Sandbox command. It will raise the [OnReadyForZomeCalls](#onreadyforzomecalls) event once it successfully retrieves them and the WebSocket has connected to the Holochain Conductor. If it fails to retrieve the AgentPubKey and DnaHash from the HC Sandbox and the optional `automaticallyAttemptToRetrieveFromConductorIfSandBoxFails` flag is true (defaults to true), it will call the |[retrieveAgentPubKeyAndDnaHashFromConductor](#retrieveAgentPubKeyAndDnaHashFromConductor) method to attempt to retrieve them directly from the conductor (default).                                                                                                                                                                                                                   |
| [RetrieveAgentPubKeyAndDnaHashFromConductor](#retrieveagentpubkeyanddnahashfromconductor) | This method gets the AgentPubKey & DnaHash from the Holochain Conductor (the [Connect](#connect) method will automatically call this by default). Once it has retrieved them and the WebSocket has connected to the Holochain Conductor it will raise the [OnReadyForZomeCalls](#onreadyforzomecalls) event. If it fails to retrieve the AgentPubKey and DnaHash from the Conductor and the optional `automaticallyAttemptToRetrieveFromSandBoxIfConductorFails` flag is true (defaults to true), it will call the |[retrieveAgentPubKeyAndDnaHashFromSandbox](#retrieveAgentPubKeyAndDnaHashFromSandbox) method.                                                                                                                                                                                                                         |
| [SendHoloNETRequest](#sendholonetrequest)                                                 | This method allows you to send your own raw request to holochain. This method raises the [OnDataReceived](#ondatareceived) event once it has received a response from the Holochain conductor. Please see the [Events](#events) section above for more info on how to use this event. You would rarely need to use this and we highly recommend you use the [CallZomeFunctionAsync](#callzomefunctionasync) method instead. You can specify if HoloNET should wait until it has finished disconnecting and shutting down the conductors before returning to the caller or whether it should return immediately and then use the [OnDisconnected](#OnDisconnected), [OnHolochainConductorsShutdownComplete](#OnHolochainConductorsShutdownComplete) & [OnHoloNETShutdownComplete](#OnHoloNETShutdownComplete) events to notify the caller. |
| [CallZomeFunction](#callzomefunction)                                                     | This is the main method you will be using to invoke zome functions on your given zome. It has a number of handy overloads making it easier and more powerful to call your zome functions and manage the returned data. This method raises the [OnZomeFunctionCallBack](#onzomefunctioncallback) event once it has received a response from the Holochain conductor.                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| [Disconnect](#disconnect)                                                                 | This method disconnects the client from the Holochain conductor. It raises the [OnDisconnected](#ondisconnected) event once it has successfully disconnected. It will then automatically call the [ShutDownHolochainConductors](#ShutDownHolochainConductors) method (if the `shutdownHolochainConductorsMode` flag (defaults to `UseConfigSettings`) is not set to `DoNotShutdownAnyConductors`). If the `disconnectedCallBackMode` flag is set to `WaitForHolochainConductorToDisconnect` (default) then it will await until it has disconnected before returning to the caller, otherwise it will return immediately and then raise the [OnDisconnected](#ondisconnected) once it is disconnected.                                                                                                                                  |
| [ShutDownHolochainConductors](#ShutDownHolochainConductors)                               | Will automatically shutdown the current Holochain Conductor (if the `shutdownHolochainConductorsMode` param is set to `ShutdownCurrentConductorOnly`) or all Holochain Conductors (if the `shutdownHolochainConductorsMode` param is set to `ShutdownAllConductors`). If the `shutdownHolochainConductorsMode` param is set to `UseConfigSettings` then it will use the `HoloNETClient.Config.AutoShutdownHolochainConductor` and `HoloNETClient.Config.ShutDownALLHolochainConductors` flags to determine which mode to use. The [Disconnect](#disconnect) method will automatically call this once it has finished disconnecting from the Holochain Conductor. The [ShutdownHoloNET](#ShutdownHoloNET) will also call this method.                                                                                                      |     
| [ShutdownHoloNET](#ShutdownHoloNET)                                                       | This method will shutdown HoloNET by first calling the [Disconnect](#disconnect) method to disconnect from the Holochain Conductor and then calling the [ShutDownHolochainConductors](#ShutDownHolochainConductors) method to shutdown any running Holochain Conductors. This method will then raise the [OnHoloNETShutdown](OnHoloNETShutdownComplete) event.                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| [ClearCache](#clearcache)                                                                 | Call this method to clear all of HoloNETClient's internal cache. This includes the responses that have been cached using the [CallZomeFunction](#callzomefunction) methods if the `cacheData` param was set to true for any of the calls.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| [ConvertHoloHashToBytes](#ConvertHoloHashToBytes)                                         | Utility method to convert a string to base64 encoded bytes (Holochain Conductor format). This is used to convert the AgentPubKey & DnaHash when making a zome call.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| [ConvertHoloHashToString](#ConvertHoloHashToString)                                       | Utility method to convert from base64 bytes (Holochain Conductor format) to a friendly C# format. This is used to convert the AgentPubKey & DnaHash retrieved from the Conductor.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| [WaitTillReadyForZomeCallsAsync](WaitTillReadyForZomeCallsAsync)                          | This method will wait (non blocking) until HoloNET is ready to make zome calls after it has connected to the Holochain Conductor and retrieved the AgentPubKey & DnaHash. It will then return to the caller with the AgentPubKey & DnaHash. This method will return the same time the [OnReadyForZomeCalls](#OnReadyForZomeCalls) event is raised. Unlike all the other methods, this one only contains an async version because the non async version would block all other threads including any UI ones etc.                                                                                                                                                                                                                                                                                                                            |
| [MapEntryDataObject](#MapEntryDataObject)                                                 | This method maps the data returned from the Conductor zome call onto a dynamic data object passed into the [CallZomeFunction](#callzomefunction) method. Alternatively the type of the data object can be passed in, for which an instance of it will be created. Either way the now mapped and populated data object is then returned in the `ZomeFunctionCallBackEventArgs.EntryData.EntryDataObject` property during the [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) event. Please see [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) for more info. This method is called internally but can also be called manually and is used by the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) and [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass).                                                                       |
| [GetAppInfoAsync](#getappinfoasync-app)                                                   | Gets AppInfo for the running hApp (role, cell ids, status). |
| [CreateCloneCellAsync](#createclonecellasync)                                             | Creates a new clone cell from an existing role's DNA with optional modifiers. |
| [EnableCloneCellAsync](#enableclonecellasync)                                             | Re-enables a previously disabled clone cell. |
| [DisableCloneCellAsync](#disableclonecellasync)                                           | Disables a clone cell without deleting it. |
| [ProvideMemproofsAsync](#providememproofsasync)                                           | Submits membrane proofs to the conductor for gated DNA networks. |
| [ListWasmHostFunctionsAsync](#listwasmhostfunctionsasync)                                 | Returns the list of host functions exposed to WASM zomes by the conductor. |
| [GetAppPeerMetaInfoAsync](#getapppeermetainfoasync)                                       | Returns peer meta info for a given agent URL within the app network. |
| [DumpOpTimingsAsync (App)](#dumpoptimingsasync-app)                                       | Returns paginated DHT op timing data for a DNA via the app interface (new in 0.7.0). |
| [GetCountersigningSessionStateAsync](#getcountersigningsessionstateasync)                 | Returns the current state of an in-progress countersigning session. |
| [AbandonCountersigningSessionAsync](#abandoncountersigningsessionasync)                   | Abandons (cancels) an in-progress countersigning session. |
| [PublishCountersigningSessionAsync](#publishcountersigningsessionasync)                   | Triggers publication of a completed countersigning session to the DHT. |

**NOTE:** All methods contain both a non async version and async version to cater for all use case scenarios.

##### Connect

This method simply connects to the Holochain conductor. It raises the [OnConnected](#onconnected) event once it has successfully established a connection. It then calls the [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash) method to retrieve the AgentPubKey & DnaHash. If the `connectedCallBackMode` flag is set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the [OnConnected](#onconnected) event once it has finished connecting. Please see the [Events](#events) section above for more info on how to use this event.

```c#
public async Task ConnectAsync(ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public void Connect(bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = false, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
```

| Parameter                                                 | Description                                                                                           
| ----------------------------------------------------------| -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| connectedCallBackMode                                     | If set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the [OnConnected](#onconnected) event once it has finished connecting.                                                 |
| retrieveAgentPubKeyAndDnaHashMode                         | If set to `Wait` (default) it will await until it has finished retrieving the AgentPubKey & DnaHash before returning, otherwise it will return immediately and then call the [OnReadyForZomeCalls](#onreadyforzomecalls) event once it has finished retrieving the DnaHash & AgentPubKey.|
| retrieveAgentPubKeyAndDnaHashFromConductor                | Set this to true for HoloNET to automatically retrieve the AgentPubKey & DnaHash from the Holochain Conductor after it has connected. This defaults to true.                                                                                                                             |
| retrieveAgentPubKeyAndDnaHashFromSandbox                  | Set this to true if you wish HoloNET to automatically retrieve the AgentPubKey & DnaHash from the hc sandbox after it has connected. This defaults to true.                                                                                                                              |
| automaticallyAttemptToRetrieveFromConductorIfSandBoxFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.                                                                                           |   
| automaticallyAttemptToRetrieveFromSandBoxIfConductorFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.                                                                                           |
| updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved        | Set this to true (default) to automatically update the [HoloNETConfig](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.                                                                                                                                                  |

**NOTE: If both params are set to true it will first attempt to retrieve the AgentPubKey & DnaHash from the Conductor, if that fails it will then attempt to retrieve them from the hc sandbox command (it will still do this even if retrieveAgentPubKeyAndDnaHashFromSandbox is set to false).**


##### StartHolochainConductor

This method will start the Holochain Conducutor using the appropriate settings defined in the [HoloNETConfig](#holonetconfig).

```c#
public async Task StartHolochainConductorAsync()
public async Task StartHolochainConductor()
```

##### RetrieveAgentPubKeyAndDnaHash

This method will retrieve the AgentPubKey & DnaHash from either the Holochain Conductor or HC Sandbox depending on what params are passed in. It will default to retrieving from the Conductor first. It will call [RetrieveAgentPubKeyAndDnaHashFromConductor](#retrieveagentpubkeyanddnahashfromconductor) and [RetrieveAgentPubKeyAndDnaHashFromSandboxAsync](#RetrieveAgentPubKeyAndDnaHashFromSandboxAsync) internally.

```c#
public async Task<AgentPubKeyDnaHash> RetrieveAgentPubKeyAndDnaHashAsync(RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public AgentPubKeyDnaHash RetrieveAgentPubKeyAndDnaHash(bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = false, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
```

| Parameter                                                 | Description                                                                                           
| ----------------------------------------------------------| -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| retrieveAgentPubKeyAndDnaHashMode                         | If set to `Wait` (default) it will await until it has finished retrieving the AgentPubKey & DnaHash before returning, otherwise it will return immediately and then raise the [OnReadyForZomeCalls](#onreadyforzomecalls) event once it has finished retrieving the DnaHash & AgentPubKey. |
| retrieveAgentPubKeyAndDnaHashFromConductor                | Set this to true for HoloNET to automatically retrieve the AgentPubKey & DnaHash from the Holochain Conductor after it has connected. This defaults to true.                                                                                                                               |
| retrieveAgentPubKeyAndDnaHashFromSandbox                  | Set this to true if you wish HoloNET to automatically retrieve the AgentPubKey & DnaHash from the hc sandbox after it has connected. This defaults to true.                                                                                                                                |
| automaticallyAttemptToRetrieveFromConductorIfSandBoxFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.                                                                                             |   
| automaticallyAttemptToRetrieveFromSandBoxIfConductorFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.                                                                                             |
| updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved        | Set this to true (default) to automatically update the [HoloNETConfig](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.                                                                                                                                                    |

**NOTE: If both params are set to true it will first attempt to retrieve the AgentPubKey & DnaHash from the Conductor, if that fails it will then attempt to retrieve them from the hc sandbox command (it will still do this even if retrieveAgentPubKeyAndDnaHashFromSandbox is set to false).**



##### RetrieveAgentPubKeyAndDnaHashFromSandbox

This method gets the AgentPubKey & DnaHash from the HC Sandbox command. It will raise the [OnReadyForZomeCalls](#onreadyforzomecalls) event once it successfully retrieves them and the WebSocket has connected to the Holochain Conductor. If it fails to retrieve the AgentPubKey and DnaHash from the HC Sandbox and the optional `automaticallyAttemptToRetrieveFromConductorIfSandBoxFails` flag is true (defaults to true), it will call the |[retrieveAgentPubKeyAndDnaHashFromConductor](#retrieveAgentPubKeyAndDnaHashFromConductor) method to attempt to retrieve them directly from the conductor (default).

```c#
public async Task<AgentPubKeyDnaHash> RetrieveAgentPubKeyAndDnaHashFromSandboxAsync(bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true)
public AgentPubKeyDnaHash RetrieveAgentPubKeyAndDnaHashFromSandbox(bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true)
```

| Parameter                                                 | Description                                                                                           
| ---------------------------------------------------- -----| -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| automaticallyAttemptToRetrieveFromConductorIfSandBoxFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.                                                                                           |   
| updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved        | Set this to true (default) to automatically update the [HoloNETConfig](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.                                                                                                                                                  |


##### RetrieveAgentPubKeyAndDnaHashFromConductor

This method gets the AgentPubKey & DnaHash from the Holochain Conductor (the [Connect](#connect) method will automatically call this by default). Once it has retrieved them and the WebSocket has connected to the Holochain Conductor it will raise the [OnReadyForZomeCalls](#onreadyforzomecalls) event. If it fails to retrieve the AgentPubKey and DnaHash from the Conductor and the optional `automaticallyAttemptToRetrieveFromSandBoxIfConductorFails` flag is true (defaults to true), it will call the [RetrieveAgentPubKeyAndDnaHashFromSandbox](#retrieveAgentPubKeyAndDnaHashFromSandbox) method. 

```c#
 public async Task<AgentPubKeyDnaHash> RetrieveAgentPubKeyAndDnaHashFromConductorAsync(RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true)
 public AgentPubKeyDnaHash RetrieveAgentPubKeyAndDnaHashFromConductor(bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true)
```

| Parameter                                                 | Description                                                                                           
| --------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| retrieveAgentPubKeyAndDnaHashMode                         | If set to `Wait` (default) it will await until it has finished retrieving the AgentPubKey & DnaHash before returning, otherwise it will return immediately and then raise the [OnReadyForZomeCalls](#onreadyforzomecalls) event once it has finished retrieving the DnaHash & AgentPubKey. |
| automaticallyAttemptToRetrieveFromSandBoxIfConductorFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.                                                                                             |
| updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved        | Set this to true (default) to automatically update the [HoloNETConfig](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.                                                                                                                                                    |


##### SendHoloNETRequest

This method allows you to send your own raw request to holochain. This method raises the [OnDataRecived](#ondatareceived) event once it has received a response from the Holochain conductor. Please see the [Events](#events) section above for more info on how to use this event.

You would rarely need to use this and we highly recommend you use the [CallZomeFunctionAsync](#callzomefunctionasync) method instead.

````c#
public async Task SendHoloNETRequestAsync(string id, HoloNETData holoNETData)
public async Task SendHoloNETRequest(string id, HoloNETData holoNETData)
 ````

| Parameter | Description                                                                                                                                       |
|-------------|-------------------------------------------------------------------------------------------------------------------------------------------------|
| id          | The id of the request to send to the Holochain Conductor. This will be matched to the id in the response received from the Holochain Conductor. |
| holoNETData | The raw data packet you wish to send to the Holochain conductor.                                                                                |



##### CallZomeFunction

This is the main method you will be using to invoke zome functions on your given zome. It has a number of handy overloads making it easier and more powerful to call your zome functions and manage the returned data.

This method raises the [OnDataReceived](#OnDataReceived) event and then either the [OnZomeFunctionCallBack](#onzomefunctioncallback) or [OnSignalCallBack](#OnSignalCallBack) event once it has received a response from the Holochain conductor. Please see the [Events](#events) section above for more info on how to use this event.

| Parameter                           | Description                                                                                    
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| id                                  | The unique id you wish to assign for this call. This id is then returned in OnDataReceived, OnZomeFunctionCallBack and OnSignalCallBack events. There are overloads that omit this param, use these overloads if you wish HoloNET to auto-generate and manage the id's for you.                                                                                                                                                                                                                                                                                                       |
| zome                                | The name of the zome you wish to target.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| function                            | The name of the zome function you wish to call.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| callback                            | A delegate to call once the zome function returns. This delegate contains the same signature as the one used for the OnZomeFunctionCallBack event. (optional param).                                                                                                                                                                                                                                                                                                                                                                                                                  |
| paramsObject                        | A basic CLR object containing the params the zome function is expecting (optional param).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| matchIdToInstanceZomeFuncInCallback | This is an optional param, which defaults to true. Set this to true if you wish HoloNET to give the instance, zome  zome function that made the call in the callback/event. If this is false then only the id will be given in the callback. This uses a small internal cache to match up the id to the given zome/function. Set this to false if you wish to save a tiny amount of memory by not utilizing this cache. If it is false then the `Zome` and `ZomeFunction` params will be missing in the ZomeCallBack, you will need to manually match the `id` to the call yourself.  |
| cachReturnData                      | This is an optional param, which defaults to false. Set this to true if you wish HoloNET to cache the response retrieved from holochain. Subsequent calls will return this cached data rather than calling the Holochain conductor again. Use this for static data that is not going to change for performance gains.                                                                                                                                                                                                                                                                 |                                                     
| entryDataObjectTypeReturnedFromZome | This is an optional param, where the caller can pass in the type of the dynamic data object they wish the entry data returned to be mapped to. This newly created data object will then be returned in the ZomeFunctionCallBackEventArgs.Entry.EntryDataObject property.                                                                                                                                                                                                                                                                                                              |
| entryDataObjectReturnedFromZome     | This is an optional param, where the caller can pass in an instance of the dynamic data object they wish the entry data returned to be mapped to. This data object will then be returned in the ZomeFunctionCallBackEventArgs.Entry.EntryDataObject property.                                                                                                                                                                                                                                                                                                                         |
| zomeResultCallBackMode              | This is an optional param, where the caller can choose whether to wait for the Holochain Conductor response before returning to the caller or to return immediately once the request has been sent to the Holochain Conductor and then raise the [OnDataReceived](#OnDataReceived) and then the [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) or [OnSignalCallBack](#OnSignalCallBack) events depending on the type of request sent to the Holochain Conductor.                                                                                                                   |

**NOTE** - If you pass in the entryDataObjectTypeReturnedFromZome type then you need to make sure on that type definition (class) you specify the Holochain Property Names defined in the hApp rust code as shown in the following example:

**NOTE** - You can alternatively use other overloads below that take a optional param of entryDataObjectReturnedFromZome instead of entryDataObjectTypeReturnedFromZome. You then pass in an instance of the object you wish to have the properties mapped to the data returned from the zome call.

````c#
public class Avatar
    {
        [HolochainFieldName("first_name")]
        public string FirstName { get; set; }

        [HolochainFieldName("last_name")]
        public string LastName { get; set; }

        [HolochainFieldName("email")]
        public string Email { get; set; }

        [HolochainFieldName("dob")]
        public DateTime DOB { get; set; }
    }
 ````

 This would then be used like this:

 ````c#
 _holoNETClient.CallZomeFunctionAsync("oasis", "get_entry_avatar", ZomeCallback, e.ZomeReturnHash, true, false, typeof(Avatar));
  ````

Where e.ZomeReturnHash is the hash of the entry to load. This is part of the example used in the [HoloNET Test Harness](https://github.com/holochain-open-dev/holochain-client-csharp/tree/main/NextGenSoftware.Holochain.HoloNET.Client.TestHarness), and the e.ZomeReturnHash is the hash returned from the previous call to CallZomeFunctionAsync where the zome function "create_oasis_entry" was called.

Please see the [OnZomeFunctionCallBack](#onzomefunctioncallback) event for more info on how to then map the data returned to your custom class.


###### Overload 1

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string id, string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string id, string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
````

######  Overload 2

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string id, string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string id, string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
````

This overload is similar to the one above except you pass in the actual dynamic data object that will be populated/updated with the results from the zome function response using the entryDataObjectReturnedFromZome paramerter.

######  Overload 3

````c#
 public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool cachReturnData = false, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool cachReturnData = false, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

This overload is similar to the top one except it omits the `id` and `matchIdToInstanceZomeFuncInCallback` param's forcing HoloNET to auto-generate and manage the id's itself. 

######  Overload 4

````c#
 public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool cachReturnData = false, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool cachReturnData = false, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

This overload is similar to overload 2 except it omits the `id` and `matchIdToInstanceZomeFuncInCallback` param's forcing HoloNET to auto-generate and manage the id's itself. 


###### Overload 5

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string id, string zome, string function, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string id, string zome, string function, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

This overload is similar to the first one, except it is missing the `callback` param. For this overload you would subscribe to the `OnZomeFunctionCallBack` event. You can of course subscribe to this event for the other overloads too, it just means you will then get two callbacks, one for the event handler for `OnZomeFunctionalCallBack` and one for the callback delegate you pass in as a param to this method. The choice is yours on how you wish to use this method...


###### Overload 6

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string id, string zome, string function, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunctionAsync(string id, string zome, string function, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

This overload is similar to the one above, except you pass in the actual dynamic data object that will be populated/updated with the results from the zome function response using the entryDataObjectReturnedFromZome paramerter.


###### Overload 7

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, object paramsObject, bool cachReturnData = false, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, object paramsObject, bool cachReturnData = false, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

This overload is similar to the one above except it omits the `id` and `matchIdToInstanceZomeFuncInCallback` param's forcing HoloNET to auto-generate and manage the id's itself. It is also missing the `callback` param. For this overload you would subscribe to the `OnZomeFunctionCallBack` event. You can of course subscribe to this event for the other overloads too, it just means you will then get two callbacks, one for the event handler for `OnZomeFunctionalCallBack` and one for the callback delegate you pass in as a param to this method. The choice is yours on how you wish to use this method...


###### Overload 8

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, object paramsObject, bool cachReturnData = false, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, object paramsObject, bool cachReturnData = false, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

This overload is similar to the one above, except you pass in the actual dynamic data object that will be populated/updated with the results from the zome function response using the entryDataObjectReturnedFromZome paramerter.


###### Overload 9

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, object paramsObject, bool cachReturnData = false, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, object paramsObject, bool cachReturnData = false, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

###### Overload 10

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, object paramsObject, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, object paramsObject, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

###### Overload 11

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, object paramsObject, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, object paramsObject, dynamic entryDataObjectReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

 This overload is similar to the one above, except you pass in the actual dynamic data object that will be populated/updated with the results from the zome function response using the entryDataObjectReturnedFromZome paramerter.

###### Overload 12

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string id, string zome, string function, object paramsObject, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string id, string zome, string function, object paramsObject, Type entryDataObjectTypeReturnedFromZome = null, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

###### Overload 13

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, ZomeFunctionCallBack callback, object paramsObject, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, ZomeFunctionCallBack callback, object paramsObject, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

###### Overload 14

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool cachReturnData = false, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool cachReturnData = false, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

###### Overload 15

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string id, string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
public ZomeFunctionCallBackEventArgs CallZomeFunction(string id, string zome, string function, ZomeFunctionCallBack callback, object paramsObject, bool matchIdToInstanceZomeFuncInCallback = true, bool cachReturnData = false, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 ````

###### Overload 16

 ````c#
 public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, object paramsObject, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
 public CallZomeFunction(string zome, string function, object paramsObject, ZomeResultCallBackMode zomeResultCallBackMode = ZomeResultCallBackMode.WaitForHolochainConductorResponse)
  ````

###### Overload 17

 ````c#
 public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, object paramsObject)
 public ZomeFunctionCallBackEventArgs CallZomeFunctionAsync(string zome, string function, object paramsObject)
  ````

###### Overload 18

````c#
public async Task<ZomeFunctionCallBackEventArgs> CallZomeFunctionAsync(string zome, string function, ZomeFunctionCallBack callback, object paramsObject)
public ZomeFunctionCallBackEventArgs CallZomeFunctionAsync(string zome, string function, ZomeFunctionCallBack callback, object paramsObject)
````

##### Disconnect

This method disconnects the client from the Holochain conductor. It raises the [OnDisconnected](#ondisconnected) event once it has successfully disconnected. It will then automatically call the [ShutDownAllHolochainConductors](#ShutDownAllHolochainConductors) method (if the `shutdownHolochainConductorsMode` flag (defaults to `UseConfigSettings`) is not set to `DoNotShutdownAnyConductors`). If the `disconnectedCallBackMode` flag is set to `WaitForHolochainConductorToDisconnect` (default) then it will await until it has disconnected before returning to the caller, otherwise it will return immediately and then raise the [OnDisconnected](#ondisconnected) once it is disconnected. Please see the [Events](#events) section above for more info on how to use this event.

```c#
public async Task DisconnectAsync(DisconnectedCallBackMode disconnectedCallBackMode = DisconnectedCallBackMode.WaitForHolochainConductorToDisconnect, ShutdownHolochainConductorsMode shutdownHolochainConductorsMode = ShutdownHolochainConductorsMode.UseConfigSettings)
public void Disconnect(DisconnectedCallBackMode disconnectedCallBackMode = DisconnectedCallBackMode.WaitForHolochainConductorToDisconnect, ShutdownHolochainConductorsMode shutdownHolochainConductorsMode = ShutdownHolochainConductorsMode.UseConfigSettings)
```

| Parameter                           | Description                                                                                    
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| disconnectedCallBackMode            | If this is set to `WaitForHolochainConductorToDisconnect` (default) then it will await until it has disconnected before returning to the caller, otherwise (it is set to `UseCallBackEvents`) it will return immediately and then raise the [OnDisconnected](#ondisconnected) event once it is disconnected.                                                                                                                                                                                                                                                                          |
| shutdownHolochainConductorsMode     | Once it has successfully disconnected it will automatically call the [ShutDownAllHolochainConductors](#ShutDownAllHolochainConductors) method if the `shutdownHolochainConductorsMode` flag (defaults to `UseConfigSettings`) is not set to `DoNotShutdownAnyConductors`. Other values it can be are 'ShutdownCurrentConductorOnly' or 'ShutdownAllConductors'. Please see the [ShutDownConductors](#ShutDownConductors) method below for more detail.                                                                                                                                |                                                                                                                                                                                                                                                                                                                                                            


##### ShutDownHolochainConductors

Will automatically shutdown the current Holochain Conductor (if the `shutdownHolochainConductorsMode` param is set to `ShutdownCurrentConductorOnly`) or all Holochain Conductors (if the `shutdownHolochainConductorsMode` param is set to `ShutdownAllConductors`). If the `shutdownHolochainConductorsMode` param is set to `UseConfigSettings` then it will use the `HoloNETClient.Config.AutoShutdownHolochainConductor` and `HoloNETClient.Config.ShutDownALLHolochainConductors` flags to determine which mode to use. The [Disconnect](#disconnect) method will automatically call this once it has finished disconnecting from the Holochain Conductor. The [ShutdownHoloNET](#ShutdownHoloNET) will also call this method.

```c#
public async Task<HolochainConductorsShutdownEventArgs> ShutDownHolochainConductorsAsync(ShutdownHolochainConductorsMode shutdownHolochainConductorsMode = ShutdownHolochainConductorsMode.UseConfigSettings)
public HolochainConductorsShutdownEventArgs ShutDownHolochainConductors(ShutdownHolochainConductorsMode shutdownHolochainConductorsMode = ShutdownHolochainConductorsMode.UseConfigSettings)
```

| Parameter                           | Description                                                                                    
| ----------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| shutdownHolochainConductorsMode     | If this flag is set to `ShutdownCurrentConductorOnly` it will shutdown the currently running Holochain Conductor only. If it is set to `ShutdownAllConductors` it will shutdown all running Holochain Conductors. If it is set to `UseConfigSettings` (default) then it will use the `HoloNETClient.Config.AutoShutdownHolochainConductor` and `HoloNETClient.Config.ShutDownALLHolochainConductors` flags to determine which mode to use. |


##### ShutdownHoloNET

This method will shutdown HoloNET by first calling the [Disconnect](#disconnect) method to disconnect from the Holochain Conductor and then calling the [ShutDownHolochainConductors](#ShutDownHolochainConductors) method to shutdown any running Holochain Conductors. This method will then raise the [OnHoloNETShutdown](OnHoloNETShutdownComplete) event. This method works very similar to the [Disconnect](Disconnect) method except it also clears the loggers, does any other shutdown tasks necessary and then returns a `HoloNETShutdownEventArgs` object. You can specify if HoloNET should wait until it has finished disconnecting and shutting down the conductors before returning to the caller or whether it should return immediately and then use the [OnDisconnected](#OnDisconnected), [OnHolochainConductorsShutdownComplete](#OnHolochainConductorsShutdownComplete) & [OnHoloNETShutdownComplete](#OnHoloNETShutdownComplete) events to notify the caller. 

```c#
public async Task<HoloNETShutdownEventArgs> ShutdownHoloNETAsync(DisconnectedCallBackMode disconnectedCallBackMode = DisconnectedCallBackMode.WaitForHolochainConductorToDisconnect, ShutdownHolochainConductorsMode shutdownHolochainConductorsMode = ShutdownHolochainConductorsMode.UseConfigSettings)
public HoloNETShutdownEventArgs ShutdownHoloNET(ShutdownHolochainConductorsMode shutdownHolochainConductorsMode = ShutdownHolochainConductorsMode.UseConfigSettings)
```

| Parameter                           | Description                                                                                    
| ----------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| disconnectedCallBackMode            | If this is set to `WaitForHolochainConductorToDisconnect` (default) then it will await until it has disconnected before returning to the caller, otherwise (it is set to `UseCallBackEvents`) it will return immediately and then raise the [OnDisconnected](#ondisconnected) once it is disconnected.                                                                                                                                                 |
| shutdownHolochainConductorsMode     | Once it has successfully disconnected it will automatically call the [ShutDownAllHolochainConductors](#ShutDownAllHolochainConductors) method if the `shutdownHolochainConductorsMode` flag (defaults to `UseConfigSettings`) is not set to `DoNotShutdownAnyConductors`. Other values it can be are 'ShutdownCurrentConductorOnly' or 'ShutdownAllConductors'. Please see the [ShutDownConductors](#ShutDownConductors) method below for more detail. |                                                                                                                                                                                                                                                                                                                                                            


##### ClearCache

Call this method to clear all of HoloNETClient's internal cache. This includes the responses that have been cached using the [CallZomeFunction](#callzomefunction) methods if the `cacheData` param was set to true for any of the calls.

````c#
public void ClearCache()
````


##### ConvertHoloHashToBytes

Utility method to convert a string to base64 encoded bytes (Holochain Conductor format). This is used to convert the AgentPubKey & DnaHash when making a zome call.|

````c#
public byte[] ConvertHoloHashToBytes(string hash)
````

##### ConvertHoloHashToString

Utility method to convert from base64 bytes (Holochain Conductor format) to a friendly C# format. This is used to convert the AgentPubKey & DnaHash retrieved from the Conductor.|

````c#
public string ConvertHoloHashToString(byte[] bytes)
````

##### WaitTillReadyForZomeCallsAsync

This method will wait (non blocking) until HoloNET is ready to make zome calls after it has connected to the Holochain Conductor and retrieved the AgentPubKey & DnaHash. It will then return to the caller with the AgentPubKey & DnaHash. This method will return the same time the [OnReadyForZomeCalls](#OnReadyForZomeCalls) event is raised. Unlike all the other methods, this one only contains an async version because the non async version would block all other threads including any UI ones etc.

````c#
public async Task<ReadyForZomeCallsEventArgs> WaitTillReadyForZomeCallsAsync()
````

##### MapEntryDataObject

This method maps the data returned from the Conductor zome call onto a dynamic data object passed into the [CallZomeFunction](#callzomefunction) method. Alternatively the type of the data object can be passed in, for which an instance of it will be created. Either way the now mapped and populated data object is then returned in the `ZomeFunctionCallBackEventArgs.EntryData.EntryDataObject` property during the [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) event. Please see [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) for more info. This method is called internally but can also be called manually and is used by the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) and [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass).

````c#
public async Task<dynamic> MapEntryDataObjectAsync(Type entryDataObjectType, Dictionary<string, string> keyValuePairs)
public dynamic MapEntryDataObject(Type entryDataObjectType, Dictionary<string, string> keyValuePairs)
public async Task<dynamic> MapEntryDataObjectAsync(dynamic entryDataObject, Dictionary<string, string> keyValuePairs)
public dynamic MapEntryDataObject(dynamic entryDataObject, Dictionary<string, string> keyValuePairs)
````

| Parameter           | Description                                                                                    
| --------------------| ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| entryDataObjectType | The type of the data object to map the KeyValuePairs returned from the Holochain Conductor onto.                                                                                    |
| entryDataObject     | The dynamic data object to map the KeyValuePairs returned from the Holochain Conductor onto.                                                                                        |
| keyValuePairs       | The KeyValuePairs returned from the Holochain Conductor (after they have been decoded by an internal function called `DecodeRawZomeData`) that will be mapped onto the data object. |

<a name="getappinfoasync-app"></a>
##### GetAppInfoAsync (App Client)

```csharp
public async Task<AppInfoCallBackEventArgs> GetAppInfoAsync(
    string installedAppId = null, string roleName = null,
    ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
public async Task<AppInfoCallBackEventArgs> GetAppInfo(
    string installedAppId = null, string roleName = null, ...)
```

Returns the `AppInfo` for the connected hApp: status, cell IDs, agent pub key, manifest, and role info. Both sync and async variants are available. When called without arguments it uses the `InstalledAppId` from `HoloNETDNA`. Fires `OnAppInfoCallBack` when the response arrives.

<a name="createclonecellasync"></a>
##### CreateCloneCellAsync

```csharp
public async Task<CloneCellCreatedCallBackEventArgs> CreateCloneCellAsync(
    string roleName,
    dynamic modifiers = null,
    byte[] membraneProof = null,
    string name = null,
    ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Creates a new clone cell from an existing role's DNA. Optionally supply `modifiers` (network seed, properties, origin time, quantum time) to produce a distinct DHT network from the same DNA. Returns the new `ClonedCell` info including its `CellId` and `CloneId`. Fires `OnCloneCellCreatedCallBack`.

<a name="enableclonecellasync"></a>
##### EnableCloneCellAsync

```csharp
public async Task<CloneCellEnabledCallBackEventArgs> EnableCloneCellAsync(
    dynamic cloneCellId,
    ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Re-enables a clone cell that was previously disabled. `cloneCellId` can be a `CloneId` string, `byte[][]` cell ID, or `CellId` object. Fires `OnCloneCellEnabledCallBack`.

<a name="disableclonecellasync"></a>
##### DisableCloneCellAsync

```csharp
public async Task<CloneCellDisabledCallBackEventArgs> DisableCloneCellAsync(
    dynamic cloneCellId,
    ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Disables a clone cell without deleting it. The cell's data is preserved; use `EnableCloneCellAsync` to bring it back, or `DeleteCloneCellAsync` (Admin) to permanently remove it. Fires `OnCloneCellDisabledCallBack`.

<a name="providememproofsasync"></a>
##### ProvideMemproofsAsync

```csharp
public async Task<MemproofsProvidedCallBackEventArgs> ProvideMemproofsAsync(
    Dictionary<string, byte[]> membraneProofs,
    ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Submits membrane proofs to the conductor keyed by role name. Required for gated DNA networks where agents must prove eligibility before they can join. Fires `OnMemproofsProvidedCallBack`.

<a name="listwasmhostfunctionsasync"></a>
##### ListWasmHostFunctionsAsync

```csharp
public async Task<WasmHostFunctionsListedCallBackEventArgs> ListWasmHostFunctionsAsync(
    ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Returns the full list of host functions that the conductor exposes to WASM zomes (e.g. `hdk_entry_get`, `hdk_link_create`). Useful for diagnostics and for verifying conductor version compatibility. Fires `OnWasmHostFunctionsListedCallBack`.

<a name="getapppeermetainfoasync"></a>
##### GetAppPeerMetaInfoAsync

```csharp
public async Task<AppPeerMetaInfoReturnedCallBackEventArgs> GetAppPeerMetaInfoAsync(
    string url,
    List<byte[]> dnaHashes = null,
    ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Returns peer meta info (agent key, agent URLs) for a specific peer identified by its URL, optionally filtered to the given DNA hashes. Fires `OnAppPeerMetaInfoReturnedCallBack`.

<a name="dumpoptimingsasync-app"></a>
##### DumpOpTimingsAsync (App)

```csharp
Task<AppOpTimingsDumpedCallBackEventArgs> DumpOpTimingsAsync(byte[] dnaHash, OpTimingsCursor cursor = null, uint? limit = null, ...)
```

New in Holochain 0.7.0. Returns paginated DHT op timing information for a DNA via the app interface — the same data as the admin-interface variant but callable without admin privileges. Pass the `OpTimingsCursor` from one call's result as `cursor` in the next call to page through results. Fires `OnAppOpTimingsDumpedCallBack`.

<a name="onappoptimingsdumpedcallback"></a>
##### OnAppOpTimingsDumpedCallBack

Fired when DHT op timing data is returned from the conductor in response to `DumpOpTimingsAsync` (app interface). The `AppOpTimingsDumpedCallBackEventArgs` carries an `OpTimingsDump` with a list of `OpTimingDump` records (op hash, receive/integrate/abandon timestamps, validation status, locally-validated flag) and an `OpTimingsCursor` for the next page.

<a name="getcountersigningsessionstateasync"></a>
##### GetCountersigningSessionStateAsync

```csharp
public async Task<CountersigningSessionStateReturnedCallBackEventArgs>
    GetCountersigningSessionStateAsync(
        CellId cellId,
        ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Returns the current state of an in-progress countersigning session for the given cell. Countersigning allows two or more agents to co-sign a single Holochain entry atomically — all participants must accept the session before it commits. Fires `OnCountersigningSessionStateReturnedCallBack`.

<a name="abandoncountersigningsessionasync"></a>
##### AbandonCountersigningSessionAsync

```csharp
public async Task<CountersigningSessionAbandonedCallBackEventArgs>
    AbandonCountersigningSessionAsync(
        CellId cellId,
        ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Cancels an in-progress countersigning session. Should be called when a participant times out, rejects the entry, or needs to abort for any reason. Fires `OnCountersigningSessionAbandonedCallBack`.

<a name="publishcountersigningsessionasync"></a>
##### PublishCountersigningSessionAsync

```csharp
public async Task<PublishCountersigningSessionTriggeredCallBackEventArgs>
    PublishCountersigningSessionAsync(
        CellId cellId,
        ConductorResponseCallBackMode conductorResponseCallBackMode = ...)
```

Triggers publication of a completed countersigning session. Once all participants have accepted the session, calling this method commits the co-signed entry to each participant's source chain and publishes it to the DHT. Fires `OnPublishCountersigningSessionTriggeredCallBack`.

<a name="HoloNETClientProperties"></a>
#### Properties

HoloNETClient contains the following properties:

| Property                                                            | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
|---------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| [Config](#config)                                                   | The `HoloNETDNA` configuration object. Contains all settings for how HoloNET connects to and manages the Holochain Conductor: `AgentPubKey`, `DnaHash`, `InstalledAppId`, `HolochainConductorAdminURI` (default `ws://localhost:8000`), `HolochainConductorAppAgentURI` (default `ws://localhost:8888`), `HolochainConductorMode`, `FullPathToRootHappFolder`, `FullPathToCompiledHappFolder`, `FullPathToExternalHolochainConductorBinary`, `FullPathToExternalHCToolBinary`, `SecondsToWaitForHolochainConductorToStart`, `AutoStartHolochainConductor`, `AutoShutdownHolochainConductor`, `ShutDownALLHolochainConductors`, `OnlyAllowOneHolochainConductorToRunAtATime`, `EnforceRequestToResponseIdMatchingBehaviour`, `NetworkConfig` (Kitsune2/QUIC/bootstrap), `Kitsune2Config`, `QUICConfig`, `KeystoreConfig`, `WASMConfig`, `CacheConfig`, and all logging settings (`LogToConsole`, `LogToFile`, `LogPath`, `LogFileName`, `ShowColouredLogs`, `ErrorHandlingBehaviour`, etc.). See [Config](#config) below for full details. |
| [WebSocket](#websocket)                                             | This property contains the internal [NextGenSoftware WebSocket](https://www.nuget.org/packages/NextGenSoftware.WebSocket) that HoloNET uses. You can use this property to access the current state of the WebSocket as well as configure more options.                                                                                                                                                                                                                                                                                                   |
| [State](#state)                                                     | This property is a shortcut to the State property on the [WebSocket](#websocket) property above.                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| [EndPoint](#endpoint)                                               | This property is a shortcut to the EndPoint property on the [WebSocket](#websocket) property above.                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| [IsReadyForZomesCalls](#IsReadyForZomesCalls)                       | This property is a boolean and will return true when HoloNET is ready for zome calls after the [OnReadyForZomeCalls](OnReadyForZomeCalls) event is raised.                                                                                                                                                                                                                                                                                                                                                                                               |
| [RetrievingAgentPubKeyAndDnaHash](#RetrievingAgentPubKeyAndDnaHash) | This property is a boolean and will return true when HoloNET is retrieving the AgentPubKey & DnaHash using one of the [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash), [RetrieveAgentPubKeyAndDnaHashFromSandbox](#retrieveagentpubkeyanddnahashfromsandbox) or [RetrieveAgentPubKeyAndDnaHashFromConductor](#retrieveagentpubkeyanddnahashfromconductor) methods (by default this will occur automatically after it has connected to the Holochain Conductor).                                                                          |

##### Config
<a name="HoloNETConfig"/>

This property contains a struct called `HoloNETConfig` containing the following sub-properties:

| Property                                   | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
|--------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| AgentPubKey                                | The AgentPubKey to use for Zome calls. If this is not set then HoloNET will automatically retrieve this along with the DnaHash after it connects (if the [Connect](#connect) method defaults are not overridden).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| DnaHash                                    | The DnaHash to use for Zome calls. If this is not set then HoloNET will automatically retrieve this along with the AgentPubKey after it connects (if the [Connect](#connect) method defaults are not overridden).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| FullPathToRootHappFolder                   | The full path to the root of the hApp that HoloNET will start the Holochain Conductor (currently uses hc.exe) with and then make zome calls to.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| FullPathToCompiledHappFolder               | The full path to the compiled hApp that HoloNET will start the Holochain Conductor (currently uses hc.exe) with and then make zome calls to.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| HolochainConductorMode                     | Tells HoloNET how to auto-start the Holochain Conductor. It can be one of the following values: `UseExternal` - Will use the hc.exe specified in the `FullPathToExternalHCToolBinary` property if `HolochainConductorToUse` property is set to `Hc`. It will use the holochain.exe specified in the `FullPathToExternalHolochainConductorBinary` property if `HolochainConductorToUse` property is set to `Holochain`. If `HolochainConductorMode` is set to `UseEmbedded` then it will use the embedded/integrated hc.exe/holochain.exe if the app is using the [NextGenSoftware.Holochain.HoloNET.Client.Embedded](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded) package, otherwise it will throw an exception. Finally, if `HolochainConductorMode` is set to `UseSystemGlobal` (default), then it will automatically use the installed version of hc.exe & holochain.exe on the target machine.  |
| HolochainConductorToUse                    | This is the Holochain Conductor to use for the auto-start Holochain Conductor feature. It can be either `Holochain` or `Hc`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| FullPathToExternalHolochainConductorBinary | The full path to the Holochain Conductor exe (holochain.exe) that HoloNET will auto-start if `HolochainConductorToUse` is set to `Holochain`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| FullPathToExternalHCToolBinary             | The full path to the Holochain Conductor exe (hc.exe) that HoloNET will auto-start if `HolochainConductorToUse` is set to `Hc`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| SecondsToWaitForHolochainConductorToStart  | The seconds to wait for the Holochain Conductor to start before attempting to [connect](#connect) to it.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| AutoDownloadConductor                      | Defaults to true. When HoloNET needs a Holochain Conductor and cannot find one (none on the PATH, no cached copy), it downloads the official `holochain` and `hc` for this operating system and processor, checks them against a SHA-256, and caches them in `%APPDATA%/NextGenSoftware/HoloNET/<version>/` so it only happens once. Set it to false on machines that must not download (use an Embedded package, `UseExternal`, or copy the binaries into the cache folder; the `HOLONET_CONDUCTOR_FOLDER` environment variable changes the folder). See [Where the conductor comes from](docs/conductor.md). |
| HolochainConductorVersion                  | The Holochain release `AutoDownloadConductor` fetches, for example `0.7.1`. Empty (default) uses `EmbeddedHolochainVersion`. |
| AllowUnverifiedConductorDownload           | Defaults to false. Only for a release with no known SHA-256: set it to true to download it unchecked. |
| AutoStartHolochainConductor                | Set this to true if you with HoloNET to auto-start the Holochain Conductor defined in the `FullPathToExternalHolochainConductorBinary parameter if `HolochainConductorToUse` is `Holochain`, otherwise if it`s `Hc` then it will use `FullPathToExternalHCToolBinary`. Default is true.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| ShowHolochainConductorWindow               | Set this to true if you wish HoloNET to show the Holochain Conductor window whilst it is starting it (will be left open until the conductor is automatically shutdown again when HoloNET disconnects if `AutoShutdownHolochainConductor` is true.)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| AutoShutdownHolochainConductor             | Set this to true if you wish HoloNET to auto-shutdown the Holochain Conductor after it [disconnects](#disconnect). Default is true.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| ShutDownALLHolochainConductors             | Set this to true if you wish HoloNET to auto-shutdown ALL Holochain Conductors after it [disconnects](#disconnect). Default is false. Set this to true if you wish to make sure there are none left running to prevent memory leaks. You can also of course manually call the [ShutDownAllConductors](#ShutDownAllConductors) if you wish.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| OnlyAllowOneHolochainConductorToRunAtATime | Set this to true if you wish HoloNET to allow only ONE Holochain Conductor to run at a time. The default is false.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| LoggingMode                                | This passes through to the static LogConfig.LoggingMode property in [NextGenSoftware.Logging](https://www.nuget.org/packages/NextGenSoftware.Logging) package. It can be either `WarningsErrorsInfoAndDebug`, `WarningsErrorsAndInfo`, `WarningsAndErrors` or `ErrorsOnly`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| ErrorHandlingBehaviour                     | An enum that specifies what to do when anm error occurs. The options are: `AlwaysThrowExceptionOnError`, `OnlyThrowExceptionIfNoErrorHandlerSubscribedToOnErrorEvent` & `NeverThrowExceptions`). The default is `OnlyThrowExceptionIfNoErrorHandlerSubscribedToOnErrorEvent` meaning it will only throw an error if the `OnError` event has not been subscribed to. This delegates error handling to the caller. If no event has been subscribed then HoloNETClient will throw an error. `AlwaysThrowExceptionOnError` will always throw an error even if the `OnError` event has been subscribed to. The `NeverThrowException` enum option will never throw an error even if the `OnError` event has not been subscribed to. Regardless of what enum is selected, the error will always be logged using whatever ILogger`s have been injected into the constructor or set on the static Logging.Loggers property.                        |

| HolochainConductorAdminURI                  | The URI for the Admin WebSocket interface on the Holochain Conductor. Defaults to ws://localhost:8000. Used by HoloNETClientAdmin. |
| HolochainConductorAppAgentURI               | The URI for the App Agent WebSocket interface on the Holochain Conductor. Defaults to ws://localhost:8888. Used by HoloNETClient for zome calls. |
| InstalledAppId                              | The installed app ID the App Agent WebSocket connects to. Optional — if not set HoloNET uses the first available installed app. |
| EnforceRequestToResponseIdMatchingBehaviour | Controls what happens when a conductor response ID doesn't match a pending request. Options: AlwaysError, WarnOnly (default), Ignore. |
| NetworkConfig                               | Advanced network config: BootstrapUrl, RelayUrl, TargetArcFactor, DefaultTTLSeconds. Leave null for defaults. (SignalUrl and WebrtcConfigJson were removed in Holochain 0.7.0 when tx5/WebRTC transport was dropped.) |
| Kitsune2Config                              | Sub-configuration for Kitsune2 P2P networking (Holochain 0.4+). Sole network backend in 0.7.0 (iroh/QUIC). Leave null to use conductor defaults. |
| QUICConfig                                  | QUIC transport configuration (iroh backend). Leave null to use conductor defaults. |
| KeystoreConfig                              | Keystore connection config — set if using an external Lair keystore over IPC instead of the built-in keystore. |
| WASMConfig                                  | WASM compilation and runtime settings. Leave null to use conductor defaults. |
| CacheConfig                                 | HoloNET client-side response cache: EvictionPolicy, MaxEntries, TimeoutSeconds. Not part of the conductor config — HoloNET-specific only. |
| HolochainConductorConfigPath                | Path to the Holochain Conductor config file. Defaults to AppData\Roaming\holochain\. Used when auto-starting the conductor. |
##### WebSocket

This property contains a refrence to the internal [NextGenSoftware WebSocket](https://www.nuget.org/packages/NextGenSoftware.WebSocket) that HoloNET uses. You can use this property to access the current state of the WebSocket as well as configure more options.

###### WebSocket.Config

It has a sub-property called Config that contains the following options:

| Property                    | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
|-----------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| TimeOutSeconds              | The time in seconds before the connection times out when calling either method `SendHoloNETRequest` or `CalLZomeFunction`. This defaults to 30 seconds.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |
| NeverTimeOut                | Set this to true if you wish the connection to never time out when making a call from methods `SendHoloNETRequest` and `CallZomeFunction`. This defaults to false.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| KeepAliveSeconds            | This is the time to keep the connection alive in seconds. This defaults to 30 seconds.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| ReconnectionAttempts        | The number of times HoloNETClient tries to connect again after an established connection drops. The default is 5; 0 turns it off. `IsReconnecting` is true while it is trying, and calling `Disconnect` stops it.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| ReconnectionIntervalSeconds | The time to wait before each attempt to connect again. The default is 5 seconds.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| SendChunkSize               | The size of the buffer to use when sending data to the Holochain Conductor. The default is 1024 bytes.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| ReceiveChunkSizeDefault     | The size of the buffer to use when receiving data from the Holochain Conductor. The default is 1024 bytes.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          | 
| ErrorHandlingBehaviour      | An enum that specifies what to do when anm error occurs. The options are: `AlwaysThrowExceptionOnError`, `OnlyThrowExceptionIfNoErrorHandlerSubscribedToOnErrorEvent` & `NeverThrowExceptions`). The default is `OnlyThrowExceptionIfNoErrorHandlerSubscribedToOnErrorEvent` meaning it will only throw an error if the `OnError` event has not been subscribed to. This delegates error handling to the caller. If no event has been subscribed then HoloNETClient will throw an error. `AlwaysThrowExceptionOnError` will always throw an error even if the `OnError` event has been subscribed to. The `NeverThrowException` enum option will never throw an error even if the `OnError` event has not been subscribed to. Regardless of what enum is selected, the error will always be logged using whatever `ILogger`s have been injected into the constructor or set on the static Logging.Loggers property. |

###### WebSocket.State

Contains an enumeration that can be one of the following values:

None,
Connecting,
Open,
CloseSent,
CloseReceived,
Closed,
Aborted

##### State

Is a shortcut to the WebSocket.State enumeration above.

##### EndPoint

Is the endpoint URI that HoloNET is running on.

#### Logging

Both HoloNET & the [NextGenSoftware.WebSocket](https://www.nuget.org/packages/NextGenSoftware.WebSocket) package that HoloNET uses allow either a ILogger or collection of ILogger's to be injected in through Constuctor DI (Depenecy Injection). 

````c#
 public HoloNETClient(string holochainConductorURI = "ws://localhost:8888", bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
{
    Logging.Logging.Loggers.Add(new DefaultLogger(logToConsole, logToFile, releativePathToLogFolder, logFileName, addAdditionalSpaceAfterEachLogEntry, showColouredLogs, debugColour, infoColour, warningColour, errorColour));
    Init(holochainConductorURI);
}

public HoloNETClient(ILogger logger, string holochainConductorURI = "ws://localhost:8888")
{
    Logging.Logging.Loggers.Add(logger);
    Init(holochainConductorURI);
}

public HoloNETClient(IEnumerable<ILogger> loggers, string holochainConductorURI = "ws://localhost:8888")
{
    Logging.Logging.Loggers = new List<ILogger>(loggers);
    Init(holochainConductorURI);
}
````

````c#
public WebSocket(string endPointURI, bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "NextGenSoftwareWebSocket.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
{
    EndPoint = endPointURI;
    Logging.Logging.Loggers.Add(new DefaultLogger(logToConsole, logToFile, releativePathToLogFolder, logFileName, addAdditionalSpaceAfterEachLogEntry, showColouredLogs, debugColour, infoColour, warningColour, errorColour));
    Init();
}

public WebSocket(string endPointURI, IEnumerable<ILogger> loggers)
{
    EndPoint = endPointURI;
    Logging.Logging.Loggers = new List<ILogger>(loggers);
    Init();
}

public WebSocket(string endPointURI, ILogger logger)
{
    Logging.Logging.Loggers.Add(logger);
    EndPoint = endPointURI;
    Init();
}
````

##### DefaultLogger

All NextGen Software libraries such as HoloNET, WebSocket etc use [NextGenSoftware.Logging](https://www.nuget.org/packages/NextGenSoftware.Logging). By default if no ILogger is injected in then they will automatically use the built in `DefaultLogger`, which comes with both File & Animated Coloured Console logging out of the box. Under the hood it uses the [NextGenSoftware.CLI.Engine](https://www.nuget.org/packages/NextGenSoftware.CLI.Engine) package to enable the colour and animation.

The DefaultLogger has the following options that can also be configured:

| Property                            | Description                                                                          |
|-------------------------------------|--------------------------------------------------------------------------------------|
| LogDirectory                        | The directory where logs will be created.                                            |
| LogFileName                         | The name of the log file to create.                                                  |
| LogToConsole                        | Set this to true to log to the console. The default is true.                         |
| LogToFile                           | Set this to true to log to the file. The default is false.                            |
| AddAdditionalSpaceAfterEachLogEntry | Set this to true to add additional space after each log entry. The default is false. |
| ShowColouredLogs                    | Set this to true to enable coloured logs in the console. This default to true.       |
| DebugColour                         | The colour to use for `Debug` log entries to the console.                            |
| InfoColour                          | The colour to use for `Info` log entries to the console.                             |
| WarningColour                       | The colour to use for `Warning` log entries to the console.                          |
| ErrorColour                         | The colour to use for `Error` log entries to the console.                            |

You are welcome to create your own loggers to inject in, you simply need to implement the simple ILogger interface:

````c#
public interface ILogger
    {
        void Log(string message, LogType type, bool showWorkingAnimation = false);
        void Log(string message, LogType type, ConsoleColor consoleColour, bool showWorkingAnimation = false);
        void Shutdown();
    }
````

The Shutdown method is not used by the `DefaultLogger`, and so far is only used by the [NextGenSoftware.Logging.NLog](https://www.nuget.org/packages/NextGenSoftware.Logging.Nlog) package.


<a name="holonetclientadmin"></a>
### HoloNETClientAdmin

`HoloNETClientAdmin` is the full implementation of the **Holochain Conductor Admin API** — it is on complete parity with the official JavaScript and Rust clients. It connects to the conductor's admin interface (default `ws://localhost:8000`) and lets you install, enable, disable, and uninstall hApps; manage agent keys; register and inspect DNAs; attach app interfaces; grant and revoke capability tokens; and diagnose network/storage state — all from .NET with async/await and rich event callbacks.

> **Quick-start** — for most use cases you will only need the two composite helpers `InstallEnableSignAndAttachHappAsync` and `InstallEnableSignAttachAndConnectToHappAsync`. They call all the individual steps in the right order for you.

#### Constructors

```csharp
// Connect to default admin port ws://localhost:8000
var admin = new HoloNETClientAdmin();

// Specify admin websocket URI
var admin = new HoloNETClientAdmin("ws://localhost:8000");

// With custom HoloNETConfig
var admin = new HoloNETClientAdmin(holoNETConfig);

// With injected logger(s)
var admin = new HoloNETClientAdmin(logger);
var admin = new HoloNETClientAdmin(loggers);
```

#### Events

`HoloNETClientAdmin` fires all the same base events as `HoloNETClient` (`OnConnected`, `OnDisconnected`, `OnError`, etc.) plus a dedicated callback event for every admin API call:

| Event | Fired by |
|---|---|
| `OnInstallEnableSignAndAttachHappCallBack` | `InstallEnableSignAndAttachHappAsync` |
| `OnInstallEnableSignAttachAndConnectToHappCallBack` | `InstallEnableSignAttachAndConnectToHappAsync` |
| `OnAgentPubKeyGeneratedCallBack` | `GenerateAgentPubKeyAsync` |
| `OnAppInstalledCallBack` | `InstallAppAsync` |
| `OnAppUninstalledCallBack` | `UninstallAppAsync` |
| `OnAppEnabledCallBack` | `EnableAppAsync` |
| `OnAppDisabledCallBack` | `DisableAppAsync` |
| `OnAppInterfaceAttachedCallBack` | `AttachAppInterfaceAsync` |
| `OnZomeCallCapabilityGrantedCallBack` | `AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync` |
| `OnZomeCallCapabilityRevokedCallBack` | `RevokeZomeCallCapabilityAsync` |
| `OnAppsListedCallBack` | `ListAppsAsync` |
| `OnDnasListedCallBack` | `ListDnasAsync` |
| `OnCellIdsListedCallBack` | `ListCellIdsAsync` |
| `OnAppInterfacesListedCallBack` | `ListInterfacesAsync` |
| `OnCapabilityGrantsListedCallBack` | `ListCapabilityGrantsAsync` |
| `OnAppInfoCallBack` | `GetAppInfoAsync` |
| `OnDnaRegisteredCallBack` | `RegisterDnaAsync` |
| `OnDnaDefinitionReturnedCallBack` | `GetDnaDefinitionAsync` |
| `OnCoordinatorsUpdatedCallBack` | `UpdateCoordinatorsAsync` |
| `OnStateDumpedCallBack` | `DumpStateAsync` |
| `OnFullStateDumpedCallBack` | `DumpFullStateAsync` |
| `OnNetworkStatsDumpedCallBack` | `DumpNetworkStatsAsync` |
| `OnNetworkMetricsDumpedCallBack` | `DumpNetworkMetricsAsync` |
| `OnStorageInfoReturnedCallBack` | `GetStorageInfoAsync` |
| `OnAgentInfoReturnedCallBack` | `GetAgentInfoAsync` |
| `OnAgentInfoAddedCallBack` | `AddAgentInfoAsync` |
| `OnCloneCellDeletedCallBack` | `DeleteCloneCellAsync` |
| `OnRecordsGraftedCallBack` | `GraftRecordsAsync` |
| `OnCompatibleCellsReturnedCallBack` | `GetCompatibleCellsAsync` |
| `OnPeerMetaInfoReturnedCallBack` | `GetPeerMetaInfoAsync` |
| `OnAppAuthenticationTokenIssuedCallBack` | `IssueAppAuthenticationTokenAsync` |
| `OnAppAuthenticationTokenRevokedCallBack` | `RevokeAppAuthenticationTokenAsync` |
| `OnAdminOpTimingsDumpedCallBack` | `DumpOpTimingsAsync` (admin interface) |

<a name="HoloNETClientAdminMethods"></a>
#### Methods

<a name="installenablesignandattachhappasync"></a>
##### InstallEnableSignAndAttachHappAsync

```csharp
Task<InstallEnableSignAndAttachHappEventArgs> InstallEnableSignAndAttachHappAsync(
    string hAppId, string hAppPath, string agentKey = null, ...)
Task<InstallEnableSignAndAttachHappEventArgs> InstallEnableSignAndAttachHappAsync(
    string hAppId, AppBundle appBundle, string agentKey = null, ...)
```

**Composite helper** — performs in sequence: `GenerateAgentPubKey` (if no agentKey supplied) → `InstallApp` → `EnableApp` → `AuthorizeSigningCredentials` → `AttachAppInterface`. Returns a single `InstallEnableSignAndAttachHappEventArgs` with the app info, agent pub key, cell IDs, and the attached port. This is the recommended entry point for installing a new hApp.

> **Keep the app that's there.** Versions up to and including 4.6.6 delete an app that's already installed, with its agent key and usually its data, unless you pass `uninstallhAppIfAlreadyInstalled: false`. Always pass it. Pass `true` only when you want to start again from nothing.

<a name="installenablesignattachandconnecttohappasync"></a>
##### InstallEnableSignAttachAndConnectToHappAsync

```csharp
Task<InstallEnableSignAttachAndConnectToHappEventArgs> InstallEnableSignAttachAndConnectToHappAsync(
    string hAppId, string hAppPath, string agentKey = null, ...)
```

Same as above but also creates and returns a connected `HoloNETClient` instance (app websocket) ready to make zome calls immediately. The most convenient way to go from a `.happ` file to fully connected and ready to call zomes.

> **Keep the app that's there.** Versions up to and including 4.6.6 delete an app that's already installed, with its agent key and usually its data, unless you pass `uninstallhAppIfAlreadyInstalled: false`. Always pass it. Pass `true` only when you want to start again from nothing.

<a name="generateagentpubkeyasync"></a>
##### GenerateAgentPubKeyAsync

```csharp
Task<AgentPubKeyGeneratedCallBackEventArgs> GenerateAgentPubKeyAsync(
    ConductorResponseCallBackMode mode = ConductorResponseCallBackMode.WaitForResponse)
```

Asks the conductor to generate a new agent key pair (Ed25519). Returns the agent public key as both a byte array and a Base64 string. You need this before installing a hApp.

<a name="installappassync"></a>
##### InstallAppAsync

```csharp
Task<AppInstalledCallBackEventArgs> InstallAppAsync(
    string installedAppId, string hAppPath, string agentKey, ...)
Task<AppInstalledCallBackEventArgs> InstallAppAsync(
    string installedAppId, AppBundle appBundle, string agentKey, ...)
```

Installs a hApp from a `.happ` file path or a pre-loaded `AppBundle` object. The `installedAppId` is the human-readable name you give the installation (e.g. `"my-app"`). The app is installed in the **disabled** state; call `EnableAppAsync` next.

<a name="uninstallappassync"></a>
##### UninstallAppAsync

```csharp
Task<AppUninstalledCallBackEventArgs> UninstallAppAsync(string installedAppId, ...)
```

Permanently removes a hApp installation. All cells are deleted; the DHT data remains on the network but the local agent is removed.

<a name="enableappassync"></a>
##### EnableAppAsync

```csharp
Task<AppEnabledCallBackEventArgs> EnableAppAsync(string installedAppId, ...)
```

Transitions the hApp from `Disabled` → `Enabled` (active). Must be called after `InstallAppAsync` before you can connect an app websocket or make zome calls.

<a name="disableappassync"></a>
##### DisableAppAsync

```csharp
Task<AppDisabledCallBackEventArgs> DisableAppAsync(string installedAppId, ...)
```

Pauses a hApp without uninstalling it. Useful for maintenance or temporarily suspending an agent.

<a name="attachappinterfaceasync"></a>
##### AttachAppInterfaceAsync

```csharp
Task<AppInterfaceAttachedCallBackEventArgs> AttachAppInterfaceAsync(
    UInt16? port = null, ...)
```

Instructs the conductor to open an app WebSocket interface on the given port (or a random port if `null`). The returned event args include the actual port. You then connect a `HoloNETClient` to that port to make zome calls.

<a name="authorizesigningcredentialsandgrantzomecallcapabilityasync"></a>
##### AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync

```csharp
Task<ZomeCallCapabilityGrantedCallBackEventArgs>
    AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(
        byte[][] cellId, GrantedFunctions grantedFunctions, ...)
Task<ZomeCallCapabilityGrantedCallBackEventArgs>
    AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(
        string agentPubKey, string dnaHash, GrantedFunctions grantedFunctions, ...)
```

Generates a signing key pair and writes a zome-call capability grant into the conductor so the agent can sign zome calls. Call this once after `EnableAppAsync`. Pass `GrantedFunctions.All()` to grant all zomes/functions, or `GrantedFunctions.Listed(...)` to restrict to a specific set.

```csharp
// Grant access to all zome functions
var result = await admin.AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(
    agentPubKey, dnaHash, GrantedFunctions.All());

// Grant access to specific zome functions only
var result = await admin.AuthorizeSigningCredentialsAndGrantZomeCallCapabilityAsync(
    agentPubKey, dnaHash,
    GrantedFunctions.Listed(new List<(string, string)>
    {
        ("oasis", "create_entry_avatar"),
        ("oasis", "get_entry_avatar"),
        ("oasis", "update_entry_avatar"),
        ("oasis", "delete_entry_avatar"),
    }));
```

<a name="revokecallcapabilityasync"></a>
##### RevokeZomeCallCapabilityAsync

```csharp
Task<ZomeCallCapabilityRevokedCallBackEventArgs> RevokeZomeCallCapabilityAsync(
    byte[] actionHash, CellId cellId, ...)
```

Revokes a previously granted capability token identified by its action hash.

<a name="listappsasync"></a>
##### ListAppsAsync

```csharp
Task<AppsListedCallBackEventArgs> ListAppsAsync(AppStatusFilter appStatusFilter, ...)
```

Returns all installed hApps matching the filter (`Running`, `Stopped`, `Disabled`, `Paused`, or `All`).

<a name="listdnasasync"></a>
##### ListDnasAsync

```csharp
Task<DnasListedCallBackEventArgs> ListDnasAsync(...)
```

Returns the hashes of all DNA bundles registered with the conductor.

<a name="listcellidssasync"></a>
##### ListCellIdsAsync

```csharp
Task<CellIdsListedCallBackEventArgs> ListCellIdsAsync(...)
```

Returns all cell IDs (agentPubKey + dnaHash pairs) currently held by the conductor.

<a name="listinterfacesasync"></a>
##### ListInterfacesAsync

```csharp
Task<AppInterfacesListedCallBackEventArgs> ListInterfacesAsync(...)
```

Returns all app WebSocket interface ports currently open on the conductor.

<a name="listcapabilitygrantsasync"></a>
##### ListCapabilityGrantsAsync

```csharp
Task<CapabilityGrantsListedCallBackEventArgs> ListCapabilityGrantsAsync(
    string installedAppId, bool includeRevoked = false, ...)
```

Lists all capability grants for a hApp, with an option to include revoked ones.

<a name="getappinfoasync"></a>
##### GetAppInfoAsync

```csharp
Task<GetAppInfoCallBackEventArgs> GetAppInfoAsync(string installedAppId, ...)
```

Returns the full `AppInfo` for the given hApp: status, cell IDs, agent pub key, manifest, and more.

<a name="registerdnaasync"></a>
##### RegisterDnaAsync

```csharp
Task<DnaRegisteredCallBackEventArgs> RegisterDnaAsync(string path, string network_seed = null, ...)
Task<DnaRegisteredCallBackEventArgs> RegisterDnaAsync(byte[] hash, ...)
Task<DnaRegisteredCallBackEventArgs> RegisterDnaAsync(DnaBundle bundle, ...)
```

Registers a DNA with the conductor from a `.dna` file path, hash, or pre-loaded bundle. Optionally provide a `network_seed` to create a separate DHT network for the same DNA (useful for testing isolation).

<a name="getdnadefinitionasync"></a>
##### GetDnaDefinitionAsync

```csharp
Task<DnaDefinitionReturnedCallBackEventArgs> GetDnaDefinitionAsync(byte[] dnaHash, ...)
Task<DnaDefinitionReturnedCallBackEventArgs> GetDnaDefinitionAsync(string dnaHash, ...)
```

Returns the full DNA definition (name, network seed, properties, integrity zomes, coordinator zomes) for the given DNA hash.

<a name="updatecoordinatorsasync"></a>
##### UpdateCoordinatorsAsync

```csharp
Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(
    byte[] dnaHash, string path, ...)
Task<CoordinatorsUpdatedCallBackEventArgs> UpdateCoordinatorsAsync(
    byte[] dnaHash, CoordinatorBundle bundle, ...)
```

Hot-swaps coordinator zome bytecode without touching integrity zomes or DHT data. Enables live upgrades to hApp business logic.

<a name="dumpstateasync"></a>
##### DumpStateAsync

```csharp
Task<StateDumpedCallBackEventArgs> DumpStateAsync(byte[][] cellId, ...)
Task<StateDumpedCallBackEventArgs> DumpStateAsync(string agentPubKey, string dnaHash, ...)
Task<StateDumpedCallBackEventArgs> DumpStateAsync(...)  // uses current agent/dna
```

Dumps the source chain and DHT state for the given cell as JSON. Useful for debugging.

<a name="dumpfullstateasync"></a>
##### DumpFullStateAsync

```csharp
Task<FullStateDumpedCallBackEventArgs> DumpFullStateAsync(byte[][] cellId, int? dHTOpsCursor = null, ...)
Task<FullStateDumpedCallBackEventArgs> DumpFullStateAsync(string agentPubKey, string dnaHash, ...)
Task<FullStateDumpedCallBackEventArgs> DumpFullStateAsync(...)
```

Like `DumpStateAsync` but includes full DHT operations. Supports paging via `dHTOpsCursor`.

<a name="dumpnetworkstatsasync"></a>
##### DumpNetworkStatsAsync

```csharp
Task<NetworkStatsDumpedCallBackEventArgs> DumpNetworkStatsAsync(...)
```

Returns JSON statistics from the Kitsune2 P2P networking layer: peer counts, bandwidth, gossip metrics.

<a name="dumpnetworkmetricsasync"></a>
##### DumpNetworkMetricsAsync

```csharp
Task<NetworkMetricsDumpedCallBackEventArgs> DumpNetworkMetricsAsync(...)
```

Returns detailed timing and throughput metrics from the networking layer.

<a name="dumpoptimingsasync-admin"></a>
##### DumpOpTimingsAsync (Admin)

```csharp
Task<AdminOpTimingsDumpedCallBackEventArgs> DumpOpTimingsAsync(byte[] dnaHash, OpTimingsCursor cursor = null, uint? limit = null, ...)
```

New in Holochain 0.7.0. Returns paginated DHT op timing information for a DNA: when each op was received, integrated, or abandoned, its validation status, and whether it was locally validated. Pass the `OpTimingsCursor` from one call's result as `cursor` in the next call to page through results.

<a name="getstorageinfoasync"></a>
##### GetStorageInfoAsync

```csharp
Task<StorageInfoReturnedCallBackEventArgs> GetStorageInfoAsync(...)
```

Returns disk usage information for all cells: source chain size and DHT store size in bytes.

<a name="getagentinfoasync"></a>
##### GetAgentInfoAsync

```csharp
Task<AgentInfoReturnedCallBackEventArgs> GetAgentInfoAsync(byte[][] cellId, ...)
Task<AgentInfoReturnedCallBackEventArgs> GetAgentInfoAsync(string agentPubKey, string dnaHash, ...)
Task<AgentInfoReturnedCallBackEventArgs> GetAgentInfoAsync(...)
```

Returns gossip peer info for the given cell from the local node's perspective.

<a name="addagentinfoasync"></a>
##### AddAgentInfoAsync

```csharp
Task<AgentInfoAddedCallBackEventArgs> AddAgentInfoAsync(AgentInfo[] agentInfos, ...)
```

Manually injects agent peer info records, useful for bootstrapping isolated test networks or seeding known peers.

<a name="deleteclonecellasync"></a>
##### DeleteCloneCellAsync

```csharp
Task<CloneCellDeletedCallBackEventArgs> DeleteCloneCellAsync(string appId, string roleName, ...)
Task<CloneCellDeletedCallBackEventArgs> DeleteCloneCellAsync(string appId, byte[][] cellId, ...)
Task<CloneCellDeletedCallBackEventArgs> DeleteCloneCellAsync(string appId, string agentPubKey, string dnaHash, ...)
Task<CloneCellDeletedCallBackEventArgs> DeleteCloneCellAsync(string appId, ...)
```

Permanently removes a clone cell from a hApp. The role can be identified by role name, cell ID, or agent/DNA hash pair.

<a name="graftrecordsasync"></a>
##### GraftRecordsAsync

```csharp
Task<RecordsGraftedCallBackEventArgs> GraftRecordsAsync(
    byte[][] cellId, bool validate, object[] records, ...)
```

Inserts pre-existing source chain records into a cell, optionally running validation. Used for migrating or recovering data.

<a name="getcompatiblecellsasync"></a>
##### GetCompatibleCellsAsync

```csharp
Task<CompatibleCellsReturnedCallBackEventArgs> GetCompatibleCellsAsync(byte[] dnaHash, ...)
```

Returns cell IDs that share the same integrity DNA hash, indicating they can share data.

<a name="getpeermetainfoasync"></a>
##### GetPeerMetaInfoAsync

```csharp
Task<PeerMetaInfoReturnedCallBackEventArgs> GetPeerMetaInfoAsync(
    string url, List<byte[]> dnaHashes = null, ...)
```

Returns the meta info (agent key, URLs, etc.) for a peer identified by its agent URL.

<a name="issueappauthenticationtokenasync"></a>
##### IssueAppAuthenticationTokenAsync

```csharp
Task<AppAuthenticationTokenIssuedCallBackEventArgs> IssueAppAuthenticationTokenAsync(
    string installedAppId, ...)
```

Issues a one-time authentication token that allows an app WebSocket client to connect to the app interface without knowing the admin credentials. Used when exposing hApps to end-user clients.

<a name="revokeappauthenticationtokenasync"></a>
##### RevokeAppAuthenticationTokenAsync

```csharp
Task<AppAuthenticationTokenRevokedCallBackEventArgs> RevokeAppAuthenticationTokenAsync(
    byte[] token, ...)
```

Invalidates a previously issued app authentication token.

---

### HoloNETEntryBaseClass

This is a new abstract class introduced in HoloNET 2 that wraps around the HoloNETClient so you do not need to interact with the client directly. Instead it allows very simple CRUD operations ([Load](#loadHoloNETEntryBaseClass), [Save](#saveHoloNETEntryBaseClass) & [Delete](#deleteHoloNETEntryBaseClass)) to be performed on your custom data object that extends this class. Your custom data object represents the data (Holochain Entry) returned from a zome call and HoloNET will handle the mapping onto your data object automatically.

It has two main types of constructors as can be seen below, one that allows you to pass in a HoloNETClient instance (which can be shared with other classes that extend the HoloNETEntryBaseClass or [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass)) or if you do not pass a HoloNETClient instance in using the other constructor it will create its own internal instance to use just for this class.

Here is a simple example of how to use it:

````c#
    /// <summary>
    /// This example creates its own internal instance of the HoloNETClient, you should only use this if you will be extending only one HoloNETAuditEntryBaseClass/HoloNETEntryBaseClass otherwise use the Multiple Class Example.
    /// </summary>
    public class Avatar : HoloNETEntryBaseClass
    {
        public Avatar() : base("oasis", "get_entry_avatar", "create_entry_avatar", "update_entry_avatar", "delete_entry_avatar") { }
        public Avatar(HoloNETConfig holoNETConfig) : base("oasis", "get_entry_avatar", "create_entry_avatar", "update_entry_avatar", "delete_entry_avatar", holoNETConfig) { }

        [HolochainFieldName("first_name")]
        public string FirstName { get; set; }

        [HolochainFieldName("last_name")]
        public string LastName { get; set; }

        [HolochainFieldName("email")]
        public string Email { get; set; }

        [HolochainFieldName("dob")]
        public DateTime DOB { get; set; }
    }
````

And here is the rust code in the hApp that this maps onto:

```rust
#[hdk_entry_helper]
#[derive(Clone)] 
pub struct Avatar {
    pub id: String,
    pub first_name: String,
    pub last_name: String,
    pub email: String,
    pub dob: String
}

#[derive(Serialize, Deserialize, Debug)]
pub struct UpdateEntryAvatarInput {
  original_action_hash: ActionHash,
  updated_entry: Avatar
}

#[hdk_entry_defs]
#[unit_enum(UnitEntryTypes)]
pub enum EntryTypes {
#[entry_def()]
Avatar(Avatar),
}

#[hdk_extern]
pub fn create_entry_avatar(avatar: Avatar) -> ExternResult<ActionHash> {
  create_entry(&EntryTypes::Avatar(avatar.clone()))
}

#[hdk_extern]
pub fn get_entry_avatar(action_hash: ActionHash) -> ExternResult<Option<Record>> {
  get(action_hash, GetOptions::default())
}

#[hdk_extern]
pub fn update_entry_avatar(input: UpdateEntryAvatarInput) -> ExternResult<ActionHash> 
{
  update_entry(input.original_action_hash, &input.updated_entry)
}

#[hdk_extern]
pub fn delete_entry_avatar(action_hash: ActionHash) -> ExternResult<ActionHash> {
  delete_entry(action_hash)
}
````

**NOTE:** Each property that you wish to have mapped to a property/field in your rust code needs to have the HolochainFieldName attribute applied to it specifying the name of the field in your rust struct that is to be mapped to this c# property.

**NOTE:** This is a preview of some of the advanced functionality that will be present in the upcoming [.NET HDK Low Code Generator](#net-hdk-low-code-generator), which generates dynamic rust and c# code from your metadata freeing you to focus on your amazing business idea and creativity rather than worrying about learning Holochain, Rust and then getting it to all work in Windows and with C#. HAppy Days! ;-)

<a name="HoloNETEntryBaseClassConstructors"></a>
#### Constructors

The HoloNETEntryBaseClass has the following constructors:

````c#
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, ILogger logger, bool alsoUseDefaultLogger = false, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, ILogger logger, bool alsoUseDefaultLogger = false, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, IEnumerable<ILogger> loggers, bool alsoUseDefaultLogger = false, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, IEnumerable<ILogger> loggers, bool alsoUseDefaultLogger = false, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, HoloNETConfig holoNETConfig, bool autoCallInitialize = true, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, HoloNETClient holoNETClient, bool autoCallInitialize = true, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
````

| Parameter                                                 | Description                                                                                                                                                                                                                                                                                                                                                       |
|-----------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| zomeName                                                  | This is the name of the rust zome in your hApp that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will also update the [ZomeName](#ZomeName) property.                                                                                                                                                                     |
| zomeLoadEntryFunction                                     | This is the name of the rust zome function in your hApp that will be used to load existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be used by the [Load](#Load) method. This also updates the [ZomeLoadEntryFunction](#ZomeLoadEntryFunction) property.                                   |
| zomeCreateEntryFunction                                   | This is the name of the rust zome function in your hApp that will be used to save new Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be used by the [Save](#Save) method. This also updates the [ZomeCreateEntryFunction](#ZomeCreateEntryFunction) property.                                    |
| zomeUpdateEntryFunction                                   | This is the name of the rust zome function in your hApp that will be used to save existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be used by the [Save](#Save) method. This also updates the [ZomeUpdateEntryFunction](#ZomeUpdateEntryFunction) property.                               |
| zomeDeleteEntryFunction                                   | This is the name of the rust zome function in your hApp that will be used to delete existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be used by the [Delete](#Delete) method. This also updates the [ZomeDeleteEntryFunction](#ZomeDeleteEntryFunction) property.                         |
| holoNETConfig                                             | This is the [HoloNETConfig](#HoloNETConfig) object that controls how HoloNET operates. This will be passed into the internally created instance of the HoloNET Client.                                                                                                                                                                                            |
| holoNETClient                                             | This is to allow callers to pass in an instance of the HoloNET client, which can also be shared with other instances of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass).                                                                                                                                                                                      |
| logger                                                    | An implementation of the ILogger interface. [DefaultLogger](#DefaultLogger) is an example of this and is used by the constructor (top one) that does not have ILogger as a param. You can injet in (DI) your own implementations of the ILogger interface using this param.                                                                                       |
| loggers                                                   | Allows you to inject in (DI) more than one implementation of the ILogger interface. HoloNET will then log to each logger injected in.                                                                                                                                                                                                                             |
| alsoUseDefaultLogger                                      | Set this to true if you wish HoloNET to also log to the DefaultLogger as well as any custom logger injected in.                                                                                                                                                                                                                                                   |
| autoCallInitialize                                        | Set this to true if you wish [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) to auto-call the [Initialize](#Initialize) method when a new instance is created. Set this to false if you do not wish it to do this, you may want to do this manually if you want to initialize (will call the [Connect](#connect) method on the HoloNET Client) at a later stage.  |                                                                                                                                                                   
| holochainConductorURI                                     | The URI of the Holochain Conductor to connect to. Will default to 'ws://localhost:8888'.                                                                                                                                                                                                                                                                          |
| connectedCallBackMode                                     | If set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the [OnConnected](#onconnected) event once it has finished connecting.                                                                                                                          |
| retrieveAgentPubKeyAndDnaHashMode                         | If set to `Wait` (default) it will await until it has finished retrieving the AgentPubKey & DnaHash before returning, otherwise it will return immediately and then call the [OnReadyForZomeCalls](#onreadyforzomecalls) event once it has finished retrieving the DnaHash & AgentPubKey.                                                                         |
| retrieveAgentPubKeyAndDnaHashFromConductor                | Set this to true for HoloNET to automatically retrieve the AgentPubKey & DnaHash from the Holochain Conductor after it has connected. This defaults to true.                                                                                                                                                                                                      |
| retrieveAgentPubKeyAndDnaHashFromSandbox                  | Set this to true if you wish HoloNET to automatically retrieve the AgentPubKey & DnaHash from the hc sandbox after it has connected. This defaults to true.                                                                                                                                                                                                       |
| automaticallyAttemptToRetrieveFromConductorIfSandBoxFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.                                                                                                                                                                    |   
| automaticallyAttemptToRetrieveFromSandBoxIfConductorFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.                                                                                                                                                                    |
| updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved        | Set this to true (default) to automatically update the [HoloNETConfig](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.                                                                                                                                                                                                                           |
| logToConsole                                              | Set this to true (default) if you wish HoloNET to log to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                                    |
| logToFile                                                 | Set this to true (default) if you wish HoloNET to log a log file. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                                        |
| releativePathToLogFolder                                  | The relative path to the log folder to log to. Will default to a sub-directory called `Logs` within the current working directory. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                       |
| logFileName                                               | The name of the file to log to. Will default to `HoloNET.log`. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                                           |
| addAdditionalSpaceAfterEachLogEntry                       | Set this to true to add additional space after each log entry. The default is false. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                     |
| showColouredLogs                                          | Set this to true to enable coloured logs in the console. This default to true. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                           |
| debugColour                                               | The colour to use for `Debug` log entries to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                                                |
| infoColour                                                | The colour to use for `Info` log entries to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                                                 |
| warningColour                                             | The colour to use for `Warning` log entries to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                                              |
| errorColour                                               | The colour to use for `Error` log entries to the console. **NOTE**: This is only relevant if the built-in [DefaultLogger](#DefaultLogger) is used.                                                                                                                                                                                                                |

<a name="HoloNETEntryBaseClassEvents"></a>
#### Events

The HoloNETEntryBaseClass has the following events you can subscribe to:

| Event                           | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| --------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [OnError](#OnError)             | Fired when there is an error either in HoloNETEntryBaseClass or the HoloNET client itself.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| [OnInitialized](#OnInitialized) | Fired after the [Initialize](#Initialize) method has finished initializing the HoloNET client. This will also call the [Connect](#Connect) and [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash) methods on the HoloNET client. This event is then fired when the HoloNET client has successfully connected to the Holochain Conductor, retrieved the AgentPubKey & DnaHash & then fired the [OnReadyForZomeCalls](#OnReadyForZomeCalls) event. See also the [IsInitializing](#IsInitializing) and the [IsInitialized](#IsInitialized) properties.                                                                                                                                                                                                                                                                                                                                  |
| [OnLoaded](#OnLoaded)           | Fired after the [Load](#Load) method has finished loading the Holochain entry from the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeLoadEntryFunction` or property `ZomeLoadEntryFunction` and then maps the data returned from the zome call onto your data object.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| [OnSaved](#OnSaved)             | Fired after the [Save](#Save) method has finished saving the Holochain entry to the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeCreateEntryFunction` or property [ZomeCreateEntryFunction](#ZomeCreateEntryFunction) if it is a new entry (empty object) or the `zomeUpdateEntryFunction` param and [ZomeUpdateEntryFunction](#ZomeUpdateEntryFunction) property if it's an existing entry (previously saved object containing a valid value for the [EntryHash](#EntryHash) property). Once it has saved the entry it will then update the [EntryHash](#entryHash) property with the entry hash returned from the zome call/conductor. The [PreviousVersionEntryHash](#PreviousVersionEntryHash) property is also set to the previous EntryHash (if there is one). |
| [OnDeleted](#OnDeleted)         | Fired after the [Delete](#Delete) method has finished deleting the Holochain entry and has received a response from the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeDeleteEntryFunction` or property `ZomeDeleteEntryFunction`. It then updates the HoloNET Entry Data Object with the response received from the Holochain Conductor.                                                                                                                                                                                                                                                                                                                                                                                                                              |
| [OnClosed](#OnClosed)           | Fired after the [Close](#Close) method has finished closing the connection to the Holochain Conductor and has shutdown all running Holochain Conductors (if configured to do so). This method calls the [ShutdownHoloNET](#ShutdownHoloNET) internally.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |

##### OnError

Fired when there is an error either in HoloNETEntryBaseClass or the HoloNET client itself.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         

````c#
holoNETEntryBaseClass.OnError += holoNETEntryBaseClass_OnError;

 private static void holoNETEntryBaseClass_OnError(object sender, HoloNETErrorEventArgs e)
        {
            CLIEngine.ShowErrorMessage($"TEST HARNESS: holoNETEntryBaseClass_OnError, EndPoint: {e.EndPoint}, Reason: {e.Reason}");
        }
````

| Parameter          | Description                                         |
|--------------------|-----------------------------------------------------|
| EndPoint           | The URI EndPoint of the Holochain conductor.        |
| Reason             | The reason for the error.                           |


##### OnInitialized

Fired after the [Initialize](#Initialize) method has finished initializing the HoloNET client. This will also call the [Connect](#Connect) and [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash) methods on the HoloNET client. This event is then fired when the HoloNET client has successfully connected to the Holochain Conductor, retrieved the AgentPubKey & DnaHash & then fired the [OnReadyForZomeCalls](#OnReadyForZomeCalls) event. See also the [IsInitializing](#IsInitializing) and the [IsInitialized](#IsInitialized) properties.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         

````c#
holoNETEntryBaseClass.OnInitialized += holoNETEntryBaseClass_OnInitialized;

 private static void holoNETEntryBaseClass_OnInitialized(object sender, ReadyForZomeCallsEventArgs e)
        {
            CLIEngine.ShowMessage($"TEST HARNESS: holoNETEntryBaseClass_OnInitialized, EndPoint: {e.EndPoint}, AgentPubKey: {e.AgentPubKey}, DnaHash: {e.DnaHash}, IsError: {e.IsError}, Message: {e.Message}");
        }
````

| Parameter   | Description                                                                                                                                                                                                                  |
|-------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| EndPoint    | The URI EndPoint of the Holochain conductor.                                                                                                                                                                                 |
| AgentPubKey | The Agent Public Key of the hApp that was running in the Holochain Conductor.                                                                                                                                                |
| DnaHash     | The DNA Hash of the hApp that was running in the Holochain Conductor.                                                                                                                                                        |
| IsError     | True if there was an error during the initialization, false if not.                                                                                                                                                          |
| Message     | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank. |


##### OnLoaded

Fired after the [Load](#Load) method has finished loading the Holochain entry from the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeLoadEntryFunction` or property `ZomeLoadEntryFunction` and then maps the data returned from the zome call onto your data object.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         

````c#
holoNETEntryBaseClass.OnLoaded += holoNETEntryBaseClass_OnLoaded;

 private static void holoNETEntryBaseClass_OnLoaded(object sender, ZomeFunctionCallBackEventArgs e)
        {
            CLIEngine.ShowMessage($"TEST HARNESS: holoNETEntryBaseClass_OnLoaded: {ProcessZomeFunctionCallBackEventArgs(e)}");
        }

        private static string ProcessZomeFunctionCallBackEventArgs(ZomeFunctionCallBackEventArgs args)
        {
            string result = "";
            
            result = string.Concat("\nEndPoint: ", args.EndPoint, "\nId: ", args.Id, "\nZome: ", args.Zome, "\nZomeFunction: ", args.ZomeFunction, "\n\nZomeReturnData: ", args.ZomeReturnData, "\nZomeReturnHash: ", args.ZomeReturnHash, "\nRaw Zome Return Data: ", args.RawZomeReturnData, "\nRaw Binary Data: ", args.RawBinaryData, "\nRaw Binary Data As String: ", args.RawBinaryDataAsString, "\nRaw Binary Data Decoded: ", args.RawBinaryDataDecoded, "\nRaw Binary Data After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecode, "\nRaw Binary Data After MessagePack Decode As String: ", args.RawBinaryDataAfterMessagePackDecodeAsString, "\nRaw Binary Data Decoded After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecodeDecoded, "\nRaw JSON Data: ", args.RawJSONData, "\nIsCallSuccessful: ", args.IsCallSuccessful ? "true" : "false", "\nIsError: ", args.IsError ? "true" : "false", "\nMessage: ", args.Message);

            if (!string.IsNullOrEmpty(args.KeyValuePairAsString))
                result = string.Concat(result, "\n\nProcessed Zome Return Data:\n", args.KeyValuePairAsString);

            if (args.Entry != null && args.Entry.EntryDataObject != null)
            {
                AvatarEntryDataObject avatar = args.Entry.EntryDataObject as AvatarEntryDataObject;

                if (avatar != null)
                    result = BuildEntryDataObjectMessage(avatar, "Entry.EntryDataObject", result);
            }
            
            if (_avatarEntryDataObject != null)
                result = BuildEntryDataObjectMessage(_avatarEntryDataObject, "Global.EntryDataObject", result);

            return result;
        }

        private static string BuildEntryDataObjectMessage(AvatarEntryDataObject avatar, string header, string message)
        {
            message = string.Concat(message, "\n\n", header, ".FirstName: ", avatar.FirstName);
            message = string.Concat(message, "\n", header, ".LastName: ", avatar.LastName);
            message = string.Concat(message, "\n", header, ".Email: ", avatar.Email);
            message = string.Concat(message, "\n", header, ".DOB: ", avatar.DOB);

            return message;
        }
````

**NOTE:** This uses the same `ZomeFunctionCallBackEventArgs` as the [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) event so please check there for the list of parameters returned by this event.

##### OnSaved

Fired after the [Save](#Save) method has finished saving the Holochain entry to the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeCreateEntryFunction` or property [ZomeCreateEntryFunction](#ZomeCreateEntryFunction) if it is a new entry (empty object) or the `zomeUpdateEntryFunction` param and [ZomeUpdateEntryFunction](#ZomeUpdateEntryFunction) property if it's an existing entry (previously saved object containing a valid value for the [EntryHash](#EntryHash) property). Once it has saved the entry it will then update the [EntryHash](#entryHash) property with the entry hash returned from the zome call/conductor. The [PreviousVersionEntryHash](#PreviousVersionEntryHash) property is also set to the previous EntryHash (if there is one).

````c#
holoNETEntryBaseClass.OnSaved += holoNETEntryBaseClass_OnSaved;

 private static void holoNETEntryBaseClass_OnSaved(object sender, ZomeFunctionCallBackEventArgs e)
        {
            CLIEngine.ShowMessage($"TEST HARNESS: holoNETEntryBaseClass_OnSaved: {ProcessZomeFunctionCallBackEventArgs(e)}");
        }

        private static string ProcessZomeFunctionCallBackEventArgs(ZomeFunctionCallBackEventArgs args)
        {
            string result = "";
            
            result = string.Concat("\nEndPoint: ", args.EndPoint, "\nId: ", args.Id, "\nZome: ", args.Zome, "\nZomeFunction: ", args.ZomeFunction, "\n\nZomeReturnData: ", args.ZomeReturnData, "\nZomeReturnHash: ", args.ZomeReturnHash, "\nRaw Zome Return Data: ", args.RawZomeReturnData, "\nRaw Binary Data: ", args.RawBinaryData, "\nRaw Binary Data As String: ", args.RawBinaryDataAsString, "\nRaw Binary Data Decoded: ", args.RawBinaryDataDecoded, "\nRaw Binary Data After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecode, "\nRaw Binary Data After MessagePack Decode As String: ", args.RawBinaryDataAfterMessagePackDecodeAsString, "\nRaw Binary Data Decoded After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecodeDecoded, "\nRaw JSON Data: ", args.RawJSONData, "\nIsCallSuccessful: ", args.IsCallSuccessful ? "true" : "false", "\nIsError: ", args.IsError ? "true" : "false", "\nMessage: ", args.Message);

            if (!string.IsNullOrEmpty(args.KeyValuePairAsString))
                result = string.Concat(result, "\n\nProcessed Zome Return Data:\n", args.KeyValuePairAsString);

            if (args.Entry != null && args.Entry.EntryDataObject != null)
            {
                AvatarEntryDataObject avatar = args.Entry.EntryDataObject as AvatarEntryDataObject;

                if (avatar != null)
                    result = BuildEntryDataObjectMessage(avatar, "Entry.EntryDataObject", result);
            }
            
            if (_avatarEntryDataObject != null)
                result = BuildEntryDataObjectMessage(_avatarEntryDataObject, "Global.EntryDataObject", result);

            return result;
        }

        private static string BuildEntryDataObjectMessage(AvatarEntryDataObject avatar, string header, string message)
        {
            message = string.Concat(message, "\n\n", header, ".FirstName: ", avatar.FirstName);
            message = string.Concat(message, "\n", header, ".LastName: ", avatar.LastName);
            message = string.Concat(message, "\n", header, ".Email: ", avatar.Email);
            message = string.Concat(message, "\n", header, ".DOB: ", avatar.DOB);

            return message;
        }
````

**NOTE:** This uses the same `ZomeFunctionCallBackEventArgs` as the [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) event so please check there for the list of parameters returned by this event.

##### OnDeleted

Fired after the [Delete](#Delete) method has finished deleting the Holochain entry and has received a response from the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeDeleteEntryFunction` or property `ZomeDeleteEntryFunction`. It then updates the HoloNET Entry Data Object with the response received from the Holochain Conductor.                                                                                                                                                                                                                                                                                                                                                                                                                            

````c#
holoNETEntryBaseClass.OnDeleted += holoNETEntryBaseClass_OnDeleted;

private static void holoNETEntryBaseClass_OnDeleted(object sender, ZomeFunctionCallBackEventArgs e)
        {
            CLIEngine.ShowMessage($"TEST HARNESS: holoNETEntryBaseClass_OnDeleted: {ProcessZomeFunctionCallBackEventArgs(e)}");
        }

        private static string ProcessZomeFunctionCallBackEventArgs(ZomeFunctionCallBackEventArgs args)
        {
            string result = "";
            
            result = string.Concat("\nEndPoint: ", args.EndPoint, "\nId: ", args.Id, "\nZome: ", args.Zome, "\nZomeFunction: ", args.ZomeFunction, "\n\nZomeReturnData: ", args.ZomeReturnData, "\nZomeReturnHash: ", args.ZomeReturnHash, "\nRaw Zome Return Data: ", args.RawZomeReturnData, "\nRaw Binary Data: ", args.RawBinaryData, "\nRaw Binary Data As String: ", args.RawBinaryDataAsString, "\nRaw Binary Data Decoded: ", args.RawBinaryDataDecoded, "\nRaw Binary Data After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecode, "\nRaw Binary Data After MessagePack Decode As String: ", args.RawBinaryDataAfterMessagePackDecodeAsString, "\nRaw Binary Data Decoded After MessagePack Decode: ", args.RawBinaryDataAfterMessagePackDecodeDecoded, "\nRaw JSON Data: ", args.RawJSONData, "\nIsCallSuccessful: ", args.IsCallSuccessful ? "true" : "false", "\nIsError: ", args.IsError ? "true" : "false", "\nMessage: ", args.Message);

            if (!string.IsNullOrEmpty(args.KeyValuePairAsString))
                result = string.Concat(result, "\n\nProcessed Zome Return Data:\n", args.KeyValuePairAsString);

            if (args.Entry != null && args.Entry.EntryDataObject != null)
            {
                AvatarEntryDataObject avatar = args.Entry.EntryDataObject as AvatarEntryDataObject;

                if (avatar != null)
                    result = BuildEntryDataObjectMessage(avatar, "Entry.EntryDataObject", result);
            }
            
            if (_avatarEntryDataObject != null)
                result = BuildEntryDataObjectMessage(_avatarEntryDataObject, "Global.EntryDataObject", result);

            return result;
        }

        private static string BuildEntryDataObjectMessage(AvatarEntryDataObject avatar, string header, string message)
        {
            message = string.Concat(message, "\n\n", header, ".FirstName: ", avatar.FirstName);
            message = string.Concat(message, "\n", header, ".LastName: ", avatar.LastName);
            message = string.Concat(message, "\n", header, ".Email: ", avatar.Email);
            message = string.Concat(message, "\n", header, ".DOB: ", avatar.DOB);

            return message;
        }
````

**NOTE:** This uses the same `ZomeFunctionCallBackEventArgs` as the [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) event so please check there for the list of parameters returned by this event.

##### OnClosed

Fired after the [Close](#Close) method has finished closing the connection to the Holochain Conductor and has shutdown all running Holochain Conductors (if configured to do so). This method calls the [ShutdownHoloNET](#ShutdownHoloNET) internally.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          

````c#
holoNETEntryBaseClass.OnClosed += holoNETEntryBaseClass_OnClosed;

private static void holoNETEntryBaseClass_OnClosed(object sender, HoloNETShutdownEventArgs e)
        {
            CLIEngine.ShowMessage($"TEST HARNESS: holoNETEntryBaseClass_OnClosed, EndPoint: {e.EndPoint}, AgentPubKey: {e.AgentPubKey}, DnaHash: {e.DnaHash}, NumberOfHcExeInstancesShutdown: {e.HolochainConductorsShutdownEventArgs.NumberOfHcExeInstancesShutdown}, NumberOfHolochainExeInstancesShutdown: {e.HolochainConductorsShutdownEventArgs.NumberOfHolochainExeInstancesShutdown}, NumberOfRustcExeInstancesShutdown: {e.HolochainConductorsShutdownEventArgs.NumberOfRustcExeInstancesShutdown}, IsError: {e.IsError}, Message: {e.Message}");
        }
````

| Parameter                             | Description                                                                                                                                                                                                                  |
|---------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| EndPoint                              | The URI EndPoint of the Holochain conductor.                                                                                                                                                                                 |
| AgentPubKey                           | The Agent Public Key of the hApp that was running in the Holochain Conductor.                                                                                                                                                |
| DnaHash                               | The DNA Hash of the hApp that was running in the Holochain Conductor.                                                                                                                                                        |
| NumberOfHcExeInstancesShutdown        | The number of hc.exe instances that were shutdown.                                                                                                                                                                           |
| NumberOfHolochainExeInstancesShutdown | The number of holochain.exe instances that were shutdown.                                                                                                                                                                    |
| NumberOfRustcExeInstancesShutdown     | The number of rustc.exe instances that were shutdown.                                                                                                                                                                        |
| IsError                               | True if there was an error during the initialization, false if not.                                                                                                                                                          |
| Message                               | If there was an error this will contain the error message, this normally includes a stacktrace to help you track down the cause. If there was no error it can contain any other message such as status etc or will be blank. |

<a name="HoloNETEntryBaseClassMethods"></a>
#### Methods

The HoloNETEntryBaseClass has the following methods:

| Method                                                              | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| --------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| [Initialize](#Initialize)                                           | This method will Initialize the HoloNETEntryBaseClass along with the internal HoloNET Client and will raise the [OnInitialized](#OnInitialized) event once it has finished initializing. This will also call the [Connect](#Connect) and [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash) methods on the HoloNET client. Once the HoloNET client has successfully connected to the Holochain Conductor, retrieved the AgentPubKey & DnaHash & then raised the [OnReadyForZomeCalls](#OnReadyForZomeCalls) event it will raise the [OnInitialized](#OnInitialized) event. See also the [IsInitializing](#IsInitializing) and the [IsInitialized](#IsInitialized) properties.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | 
| [Load](#Load)                                                       | This method will load the Holochain entry from the Holochain Conductor using either the [EntryHash](#entryHash) property or `entryHash` param passed into one of the overloads for this method. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeLoadEntryFunction` or property `ZomeLoadEntryFunction` and then maps the data returned from the zome call onto your data object. It will then raise the [OnLoaded](#OnLoaded) event. **NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info...                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| [Save](#Save)                                                       | This method will save the Holochain entry to the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeCreateEntryFunction` or property [ZomeCreateEntryFunction](#ZomeCreateEntryFunction) if it is a new entry (empty object) or the `zomeUpdateEntryFunction` param and [ZomeUpdateEntryFunction](#ZomeUpdateEntryFunction) property if it's an existing entry (previously saved object containing a valid value for the [EntryHash](#EntryHash) property). Once it has saved the entry it will then update the [EntryHash](#entryHash) property with the entry hash returned from the zome call/conductor. The [PreviousVersionEntryHash](#PreviousVersionEntryHash) property is also set to the previous EntryHash (if there is one). Once it has finished saving and got a response from the Holochain Conductor it will raise the [OnSaved](#OnSaved) event. **NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info... **NOTE:** The parmeterless overload will automatically extrct the properties that need saving (contain the HolochainFieldName attribute). This method uses reflection so has a tiny performance overhead (negligbale), but if you need the extra nanoseconds use the other Save overload passing in your own params object.          |
| [Delete](#Delete)                                                   | This method will soft delete the Holochain entry (the previous version can still be retrieved). This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeDeleteEntryFunction` or property [ZomeDeleteEntryFunction](#ZomeDeleteEntryFunction). It then updates the HoloNET Entry Data Object with the response received from the Holochain Conductor and then finally raises the [OnDeleted](#OnDeleted) event. **NOTE:** The parmeterless overload will automatically extrct the properties that need saving (contain the HolochainFieldName attribute). This method uses reflection so has a tiny performance overhead (negligbale), but if you need the extra nanoseconds use the other Save overload passing in your own params object.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           | 
| [Close](#Close)                                                     | Will close this HoloNET Entry and then shutdown its internal HoloNET instance (if one was not passed in) and its current connection to the Holochain Conductor and then shutdown all running Holochain Conductors (if configured to do so) as well as any other tasks to shut HoloNET down cleanly. This method calls the [ShutdownHoloNET](#ShutdownHoloNET) method internally. Once it has finished shutting down HoloNET it will raise the [OnClosed](#OnClosed) event. You can specify if HoloNET should wait until it has finished disconnecting and shutting down the conductors before returning to the caller or whether it should return immediately and then use the [OnDisconnected](#OnDisconnected), [OnHolochainConductorsShutdownComplete](#OnHolochainConductorsShutdownComplete) & [OnHoloNETShutdownComplete](#OnHoloNETShutdownComplete) events to notify the caller.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| [WaitTillHoloNETInitializedAsync](#WaitTillHoloNETInitializedAsync) | This method will call the [WaitTillReadyForZomeCallsAsync](#WaitTillReadyForZomeCallsAsync) method on the HoloNET Client.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| [ClearCache](#clearcache)                                           | Clears the PropertyInfo cache used during the Save methods that use reflection to dynamically build the params for the zome function (save/update).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |

##### Initialize

This method will Initialize the HoloNETEntryBaseClass along with the internal HoloNET Client and will raise the [OnInitialized](#OnInitialized) event once it has finished initializing. This will also call the [Connect](#Connect) and [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash) methods on the HoloNET client. Once the HoloNET client has successfully connected to the Holochain Conductor, retrieved the AgentPubKey & DnaHash & then raised the [OnReadyForZomeCalls](#OnReadyForZomeCalls) event it will raise the [OnInitialized](#OnInitialized) event. See also the [IsInitializing](#IsInitializing) and the [IsInitialized](#IsInitialized) properties.                                                                                                                                                                                                                   

````c#
public virtual async Task InitializeAsync(ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public virtual void Initialize(bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
````

| Parameter                                                 | Description                                                                                           
| --------------------------------------------------------- | -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| connectedCallBackMode                                     | If set to `WaitForHolochainConductorToConnect` (default) it will await until it is connected before returning, otherwise it will return immediately and then call the [OnConnected](#onconnected) event once it has finished connecting.                                                 |
| retrieveAgentPubKeyAndDnaHashMode                         | If set to `Wait` (default) it will await until it has finished retrieving the AgentPubKey & DnaHash before returning, otherwise it will return immediately and then call the [OnReadyForZomeCalls](#onreadyforzomecalls) event once it has finished retrieving the DnaHash & AgentPubKey.|
| retrieveAgentPubKeyAndDnaHashFromConductor                | Set this to true for HoloNET to automatically retrieve the AgentPubKey & DnaHash from the Holochain Conductor after it has connected. This defaults to true.                                                                                                                             |
| retrieveAgentPubKeyAndDnaHashFromSandbox                  | Set this to true if you wish HoloNET to automatically retrieve the AgentPubKey & DnaHash from the hc sandbox after it has connected. This defaults to true.                                                                                                                              |
| automaticallyAttemptToRetrieveFromConductorIfSandBoxFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the Holochain Conductor if it fails to get them from the HC Sandbox command. This defaults to true.                                                                                           |   
| automaticallyAttemptToRetrieveFromSandBoxIfConductorFails | If this is set to true it will automatically attempt to get the AgentPubKey & DnaHash from the HC Sandbox command if it fails to get them from the Holochain Conductor. This defaults to true.                                                                                           |
| updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved        | Set this to true (default) to automatically update the [HoloNETConfig](#holonetconfig) once it has retrieved the DnaHash & AgentPubKey.                                                                                                                                                  |

##### Load

This method will load the Holochain entry from the Holochain Conductor using either the [EntryHash](#entryHash) property or `entryHash` param passed into one of the overloads for this method. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeLoadEntryFunction` or property `ZomeLoadEntryFunction` and then maps the data returned from the zome call onto your data object. It will then raise the [OnLoaded](#OnLoaded) event.                                                                                                                                                                                                                                                                                                                                                                                                                           

**NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info...

````c#
public virtual async Task<ZomeFunctionCallBackEventArgs> LoadAsync(string entryHash, Dictionary<string, string> customDataKeyValuePairs = null, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Load(string entryHash, Dictionary<string, string> customDataKeyValuePairs = null, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual async Task<ZomeFunctionCallBackEventArgs> LoadAsync(Dictionary<string, string> customDataKeyValuePairs = null, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Load(Dictionary<string, string> customDataKeyValuePairs = null, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual async Task<ZomeFunctionCallBackEventArgs> LoadAsync(string customFieldToLoadByValue, string customFieldToLoadByKey = "", Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Load(string customFieldToLoadByValue, string customFieldToLoadByKey = "", Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
````

| Parameter                                                 | Description                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| ----------------------------------------------------------| -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| entryHash                                                 | The hash of the Holochain Entry you wish to load. For the overloads that do not take the entryHash as a paramater it will use the [EntryHash](#EntryHash) property.                                                                                                                                                                                                                                                                            |                                                
| customFieldToLoadByValue                                  | The custom field value to load by (if you do not wish to load by the EntryHash).                                                                                                                                                                                                                                                                                                                                                               |
| customFieldToLoadByKey                                    | The custom field key to load by (if you do not wish to load by the EntryHash). NOTE: This field is only needed if you also pass in a customDataKeyValuePairs dictionary otherwise only the customFieldToLoadByValue is required. If no customDataKeyValuePairs is passed in then this field (customFieldToLoadByKey) will be ignored.                                                                                                          |
| customDataKeyValuePairs                                   | This is an optional param where a dictionary containing additional params (KeyValue Pairs) can be passed to the zome function. If this is passed in then the entryHash or customFieldToLoadByValue will automatically be added to the new params with key entry_hash (make sure your hApp zome function is expecting this name) or customFieldToLoadByKey.                                                                                     |
| useReflectionToMapKeyValuePairResponseOntoEntryDataObject | This is an optional param, set this to true (default) to map the data returned from the Holochain Conductor onto the Entry Data Object that extends this base class ([HoloNETEntryBaseClass](#HoloNETEntryBaseClass) or [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass)). This will have a very small performance overhead but means you do not need to do the mapping yourself from the ZomeFunctionCallBackEventArgs.KeyValuePair. |

##### Save

This method will save the Holochain entry to the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeCreateEntryFunction` or property [ZomeCreateEntryFunction](#ZomeCreateEntryFunction) if it is a new entry (empty object) or the `zomeUpdateEntryFunction` param and [ZomeUpdateEntryFunction](#ZomeUpdateEntryFunction) property if it's an existing entry (previously saved object containing a valid value for the [EntryHash](#EntryHash) property). Once it has saved the entry it will then update the [EntryHash](#entryHash) property with the entry hash returned from the zome call/conductor. The [PreviousVersionEntryHash](#PreviousVersionEntryHash) property is also set to the previous EntryHash (if there is one). Once it has finished saving and got a response from the Holochain Conductor it will raise the [OnSaved](#OnSaved) event.

**NOTE:** The overloads that do not have the paramsObject param will automatically extrct the properties that need saving (contain the HolochainFieldName attribute). This method uses reflection so has a tiny performance overhead (negligbale), but if you need the extra nanoseconds use the other Save overload passing in your own params object.

**NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info...

````c#
public virtual async Task<ZomeFunctionCallBackEventArgs> SaveAsync(Dictionary<string, string> customDataKeyValuePairs = null, Dictionary<string, bool> holochainFieldsIsEnabledKeyValuePairs = null, bool cachePropertyInfos = true, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Save(Dictionary<string, string> customDataKeyValuePairs = null, Dictionary<string, bool> holochainFieldsIsEnabledKeyValuePairs = null, bool cachePropertyInfos = true, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual async Task<ZomeFunctionCallBackEventArgs> SaveAsync(dynamic paramsObject, bool autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams = true, string updatedEntryRustParamName = "updated_entry", string originalEntryHashRustParamName = "original_action_hash", bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Save(dynamic paramsObject, bool autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams = true, string updatedEntryRustParamName = "updated_entry", string originalEntryHashRustParamName = "original_action_hash", bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
````

| Parameter                                                   | Description                                                                                           
| ------------------------------------------------------------| -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| paramsObject                                                | The dynamic data object containing the params you wish to pass to the Create/Update zome function via the [CallZomeFunction](#CallZomeFunction) method. **NOTE:** You do not need to pass this in unless you have a need, if you call one of the overloads that do not have this parameter [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) will automatically generate this object from any properties in your class that contain the [HolochainFieldName](#HolochainFieldName) attribute.       |
| customDataKeyValuePairs                                     | This is a optional dictionary containing keyvalue pairs of custom data you wish to inject into the params that are sent to the zome function.                                                                                                                                                                                                                                                                                                                                                    |
| holochainFieldsIsEnabledKeyValuePairs                       | This is a optional dictionary containing keyvalue pairs to allow properties that contain the HolochainFieldName to be omitted from the data sent to the zome function. The key (case senstive) needs to match a property that has the HolochainFieldName attribute.                                                                                                                                                                                                                              |                                                         
| cachePropertyInfos                                          | This is an optional param, set this to true (default) if you want HoloNET to cache the property info's for the Entry Data Object (this can reduce the slight overhead used by reflection).                                                                                                                                                                                                                                                                                                       |
| autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams | Set this to true if you want HoloNET to auto-generate the updatedEntry object and originalEntryHash params that are passed to the update zome function in your hApp rust code. If this is false then only the paramsObject will be passed to the zome update function and you will need to manually set these object/params yourself. This is an optional param that defaults to true. NOTE: This is set to true for the Save overloads that do not take a paramsobject (use reflection).        |
| updatedEntryRustParamName                                   | This is the name of the updated entry object param that is in your rust hApp zome update function. This defaults to 'updated_entry'. This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams param is false.                                                                                                                 |
| originalEntryHashRustParamName                              | This is the name of the original entry/action hash param that is in your rust hApp zome update function. This defaults to 'original_action_hash'. This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams param is false.                                                                                                    |
| useReflectionToMapKeyValuePairResponseOntoEntryDataObject   | This is an optional param, set this to true (default) to map the data returned from the Holochain Conductor onto the Entry Data Object that extends this base class ([HoloNETEntryBaseClass](#HoloNETEntryBaseClass) or [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass)). This will have a very small performance overhead but means you do not need to do the mapping yourself from the ZomeFunctionCallBackEventArgs.KeyValuePair.                                                   |

Below is an example of how to override the SaveAsync in a class that extends the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) or [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass):

````c#
public override Task<ZomeFunctionCallBackEventArgs> SaveAsync(Dictionary<string, string> customDataKeyValuePair = null, Dictionary<string, bool> holochainFieldsIsEnabledKeyValuePair = null, bool cachePropertyInfos = true, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
{
    //Example of how to disable various holochain fields/ properties so the data is omitted from the data sent to the zome function.
    if (holochainFieldsIsEnabledKeyValuePair == null)
        holochainFieldsIsEnabledKeyValuePair = new Dictionary<string, bool>();

    holochainFieldsIsEnabledKeyValuePair["DOB"] = false;
    holochainFieldsIsEnabledKeyValuePair["Email"] = false;

    //Below is an example of how you can send custom data to the zome function:
    if (customDataKeyValuePair == null)
        customDataKeyValuePair = new Dictionary<string, string>();

    customDataKeyValuePair["dynamic data"] = "dynamic";
    customDataKeyValuePair["some other data"] = "data";

    return base.SaveAsync(customDataKeyValuePair, holochainFieldsIsEnabledKeyValuePair, cachePropertyInfos, useReflectionToMapKeyValuePairResponseOntoEntryDataObject);
}
````

This example is taken from the Avatar class in the Single Class Example folder in the HoloNET Test Harness.

For additional clarity of what the autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams param does please view an exert from the SaveAsync method on [HoloNETEntryBaseClass](#HoloNETEntryBaseClass):

````c#
    if (string.IsNullOrEmpty(EntryHash))
        result = await HoloNETClient.CallZomeFunctionAsync(ZomeName, ZomeCreateEntryFunction, paramsObject);
    else
    {
        if (autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams)
        {
            dynamic updateParamsObject = new ExpandoObject();
            ExpandoObjectHelpers.AddProperty(updateParamsObject, originalEntryHashRustParamName, HoloNETClient.ConvertHoloHashToBytes(EntryHash));
            ExpandoObjectHelpers.AddProperty(updateParamsObject, updatedEntryRustParamName, paramsObject);

            result = await HoloNETClient.CallZomeFunctionAsync(ZomeName, ZomeUpdateEntryFunction, updateParamsObject);
        }
        else
            result = await HoloNETClient.CallZomeFunctionAsync(ZomeName, ZomeUpdateEntryFunction, paramsObject);
    }
````

NOTE: We would recommend you leave this param as well as the others on their defaults unless you have a specefic use case where you need to override any of the default behaviour.

##### Delete

This method will soft delete the Holochain entry (the previous version can still be retrieved). This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeDeleteEntryFunction` or property [ZomeDeleteEntryFunction](#ZomeDeleteEntryFunction). It then updates the HoloNET Entry Data Object with the response received from the Holochain Conductor and then finally raises the [OnDeleted](#OnDeleted) event.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               

**NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info...

````c#
public virtual async Task<ZomeFunctionCallBackEventArgs> DeleteAsync(Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs DeleteAsync(Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual async Task<ZomeFunctionCallBackEventArgs> DeleteAsync(string entryHash, Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs DeleteAsync(string entryHash, Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual async Task<ZomeFunctionCallBackEventArgs> DeleteAsync(object customFieldToDeleteByValue, string customFieldToDeleteByKey = "", Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs DeleteAsync(object customFieldToDeleteByValue, string customFieldToDeleteByKey = "", Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
````

| Parameter                                                 | Description                                                                                           
| --------------------------------------------------------- | -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| entryHash                                                 | The hash of the Holochain Entry you wish to delete. For the overloads that do not take the entryHash as a paramater it will use the [EntryHash](#EntryHash) property.                                                                                                                                                                                                                                                                          | 
| customFieldToDeleteByValue                                | The custom field value to delete by (if you do not wish to delete by the EntryHash).                                                                                                                                                                                                                                                                                                                                                           |
| customFieldToDeleteByKey                                  | The custom field key to delete by (if you do not wish to delete by the EntryHash). NOTE: This field is only needed if you also pass in a customDataKeyValuePairs dictionary otherwise only the customFieldToDeleteByValue is required. If no customDataKeyValuePairs is passed in then this field (customFieldToDeleteByKey) will be ignored.                                                                                                  |
| customDataKeyValuePairs                                   | This is an optional param where a dictionary containing additional params (KeyValue Pairs) can be passed to the zome function. If this is passed in then the entryHash or customFieldToDeleteByValue will automatically be added to the new params with key entry_hash (make sure your hApp zome function is expecting this name) or customFieldToDeleteByKey.                                                                                 |
| useReflectionToMapKeyValuePairResponseOntoEntryDataObject | This is an optional param, set this to true (default) to map the data returned from the Holochain Conductor onto the Entry Data Object that extends this base class ([HoloNETEntryBaseClass](#HoloNETEntryBaseClass) or [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass)). This will have a very small performance overhead but means you do not need to do the mapping yourself from the ZomeFunctionCallBackEventArgs.KeyValuePair. |

##### Close

Will close this HoloNET Entry and then shutdown its internal HoloNET instance (if one was not passed in) and its current connection to the Holochain Conductor and then shutdown all running Holochain Conductors (if configured to do so) as well as any other tasks to shut HoloNET down cleanly. This method calls the [ShutdownHoloNET](#ShutdownHoloNET) method internally. Once it has finished shutting down HoloNET it will raise the [OnClosed](#OnClosed) event. You can specify if HoloNET should wait until it has finished disconnecting and shutting down the conductors before returning to the caller or whether it should return immediately and then use the [OnDisconnected](#OnDisconnected), [OnHolochainConductorsShutdownComplete](#OnHolochainConductorsShutdownComplete) & [OnHoloNETShutdownComplete](#OnHoloNETShutdownComplete) events to notify the caller.

**NOTE:**: This applies ONLY for the non async version: Unlike the async version, the non async version will not wait until HoloNET disconnects & shutsdown any Holochain Conductors before it returns to the caller. It will later raise the Disconnected, HolochainConductorsShutdownComplete & HoloNETShutdownComplete events. If you wish to wait for HoloNET to disconnect and shutdown the conductors(s) before returning then please use CloseAsync instead. It will also not contain any Holochain conductor shutdown stats and the HolochainConductorsShutdownEventArgs property will be null (Only the CloseAsync version contains this info).

````c#
public virtual async Task<HoloNETShutdownEventArgs> CloseAsync(DisconnectedCallBackMode disconnectedCallBackMode = DisconnectedCallBackMode.WaitForHolochainConductorToDisconnect, ShutdownHolochainConductorsMode shutdownHolochainConductorsMode = ShutdownHolochainConductorsMode.UseConfigSettings)
public virtual HoloNETShutdownEventArgs Close(ShutdownHolochainConductorsMode shutdownHolochainConductorsMode = ShutdownHolochainConductorsMode.UseConfigSettings)
````

| Parameter                           | Description                                                                                    
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| disconnectedCallBackMode            | If this is set to `WaitForHolochainConductorToDisconnect` (default) then it will await until it has disconnected before returning to the caller, otherwise (it is set to `UseCallBackEvents`) it will return immediately and then raise the [OnDisconnected](#ondisconnected) once it is disconnected.                                                                                                                                                                                                                                                                                |
| shutdownHolochainConductorsMode     | Once it has successfully disconnected it will automatically call the [ShutDownAllHolochainConductors](#ShutDownAllHolochainConductors) method if the `shutdownHolochainConductorsMode` flag (defaults to `UseConfigSettings`) is not set to `DoNotShutdownAnyConductors`. Other values it can be are 'ShutdownCurrentConductorOnly' or 'ShutdownAllConductors'. Please see the [ShutDownConductors](#ShutDownConductors) method below for more detail.                                                                                                                                |                                                                                                                                                                                                                                                                                                                                                            


##### WaitTillHoloNETInitializedAsync

This method will call the [WaitTillReadyForZomeCallsAsync](#WaitTillReadyForZomeCallsAsync) method on the HoloNET Client.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               

````c#
public async Task<ReadyForZomeCallsEventArgs> WaitTillHoloNETInitializedAsync()
````

<a name="HoloNETEntryBaseClassProperties"></a>
#### Properties

The HoloNETEntryBaseClass has the following properties:

| Property                                              | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| ------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [HoloNETClient](#HoloNETClient)                       | This is a reference to the internal instance of the HoloNET Client (either the one passed in through a constructor or one created internally.)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| [IsInitializing](#IsInitializing)                     | This will return true whilst HoloNETEntryBaseClass and it's internal HoloNET client is initializing. The [Initialize](#Initialize) method will begin the initialization process. This will also call the [Connect](#Connect) and [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash) methods on the HoloNET client. Once the HoloNET client has successfully connected to the Holochain Conductor, retrieved the AgentPubKey & DnaHash & then raised the [OnReadyForZomeCalls](#OnReadyForZomeCalls) event it will raise the [OnInitialized](#OnInitialized) event. See also the [IsInitialized](#IsInitialized) property.                                                                                                                                                                                                                                                                                |                                                                                                                                                                                                                                                                                                                                                     | 
| [IsInitialized](#IsInitialized)                       | This will return true once HoloNETEntryBaseClass and it's internal HoloNET client have finished initializing and the [OnInitialized](#OnInitialized) event has been raised. See also the [IsInitializing](#IsInitializing) property and the [Initialize](#Initialize) method.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         | 
| [EntryData](#EntryData)                               | The entry dictionary containing the actual user data (after it has been processed/decoded) retrieved from the zome call. This also includes a EntryDataObject property containing a dynamic data object that is mapped to the dictionary using the optional type (or actual data object) passed into the [CallZomeFunctionAsync](#callzomefunctionasync) method. This effectively maps the rust data struct properties contained in the hApp to your C# data object/class. It also contains additional metadata returned from the Holochain Conductor. You will not normally need to use this property because [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) will automatically map all the properties and relevant meta data to the properties defined in any class that extends [HoloNETEntryBaseClass](#HoloNETEntryBaseClass). It does however, contain additional metadata that may be useful to the developer. |
| [EntryHash](#EntryHash)                               | This is the hash generated by the Holochain Conductor for the Holochain Entry that the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be empty until after the first call to the [Save](#Save) method.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| [PreviousVersionEntryHash](#PreviousVersionEntryHash) | This is the previous [EntryHash](#EntryHash) before the last call of the [Save](#Save) method.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| [ZomeName](#ZomeName)                                 | This is the name of the rust zome in your hApp that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| [ZomeCreateEntryFunction](#ZomeCreateEntryFunction)   | This is the name of the rust zome function in your hApp that will be used to create new Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be used by the [Save](#Save) method. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| [ZomeLoadEntryFunction](#ZomeLoadEntryFunction)       | This is the name of the rust zome function in your hApp that will be used to load existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be used by the [Load](#Load) method. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| [ZomeUpdateEntryFunction](#ZomeUpdateEntryFunction)   | This is the name of the rust zome function in your hApp that will be used to update existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be used by the [Save](#Save) method. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| [ZomeDeleteEntryFunction](#ZomeDeleteEntryFunction)   | This is the name of the rust zome function in your hApp that will be used to delete existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be used by the [Delete](#Delete) method. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |


##### HoloNETClient

This is a reference to the internal instance of the HoloNET Client (either the one passed in through a constructor or one created internally.)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       

##### IsInitializing

This will return true whilst HoloNETEntryBaseClass and it's internal HoloNET client is initializing. The [Initialize](#Initialize) method will begin the initialization process. This will also call the [Connect](#Connect) and [RetrieveAgentPubKeyAndDnaHash](#RetrieveAgentPubKeyAndDnaHash) methods on the HoloNET client. Once the HoloNET client has successfully connected to the Holochain Conductor, retrieved the AgentPubKey & DnaHash & then raised the [OnReadyForZomeCalls](#OnReadyForZomeCalls) event it will raise the [OnInitialized](#OnInitialized) event. See also the [IsInitialized](#IsInitialized) property.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | 

##### IsInitialized

This will return true once HoloNETEntryBaseClass and it's internal HoloNET client have finished initializing and the [OnInitialized](#OnInitialized) event has been raised. See also the [IsInitializing](#IsInitializing) property and the [Initialize](#Initialize) method.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        

##### EntryData

The EntryData property contains the following sub-properties:

 | Parameter             | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
 |-----------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
 | Bytes                 | Contains the raw bytes returned from the Holochain Conductor for the data entry.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
 | BytesString           | Contains the raw bytes returned from the Holochain Conductor for the data entry as a comma delimited string, which can be used for logging/debugging etc.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
 | Entry                 | Contains the keyvalue pair dictionary for the entry data returned from the conductor.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
 | EntryDataObject       | If the type of the entry data object (entryDataObjectTypeReturnedFromZome param) or the actual data object (entryDataObjectReturnedFromZome param) is passed into one of the [CallZomeFunctionAsync](#callzomefunctionasync) overloads then HoloNET will attempt to map the hApp rust properties (contained in the struct) to the C# type/class/object passed in and then pass the newly created dynamic object (will update the existing data object if entryDataObjectReturnedFromZome param is used) back to the caller via this property. It will also update the actual data object (by ref) if entryDataObjectReturnedFromZome param is used. |
 | Author                | The author of the entry (AgentPubKey on their device).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
 | Hash                  | The true EntryHash (is Hash in the meta data returned from the Holochain Conductor).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                
 | EntryHash             | This is a metadata property called EntryHash returned from the Holochain Conductor but currently it is unknown what this is? Still investigating... If anyone know's what this is please get in touch and let us know, thank you! :)                                                                                                                                                                                                                                                                                                                                                                                                                |
 | PreviousHash          | The previous Hash (EntryHash).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
 | Signature             | The signature of the entry.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
 | Timestamp             | The Unix timestamp (returned from the Holochain Conductor).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
 | DateTime              | Standard .NET DateTime converted from the Unix timestamp (returned from the Holochain Conductor).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
 | Type                  | Can be Create/Update/Delete.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
 | EntryType             | Can be App, maybe other types?                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |
 | ActionSequence        | The Action Sequence for this entry.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
 | OriginalActionAddress | Is the original Hash for the entry.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
 | OriginalEntryAddress  | Is the original EntryHash for the entry.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |

 **NOTE**: Please see the [OnZomeFunctionCallBack](#OnZomeFunctionCallBack) event handler to see examples of how to use and access this property along with how to map your custom c# data object to the rust properties in your hApp when using the [CallZomeFunction](#CallZomeFunction) method. When using any class that extends the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) this mapping is automatic and built in.


##### EntryHash

 This is the hash generated by the Holochain Conductor for the Holochain Entry that the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. This will be empty until after the first call to the [Save](#Save) method.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          

##### PreviousVersionEntryHash

 This is the previous [EntryHash](#EntryHash) before the last call of the [Save](#Save) method.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       

##### Version

  This is the current version of the HolochainEntry. Each time it is saved with the [Save](#Save) method it will be incremented. **NOTE:** You will need to ensure you add a corresponding property in the rust entry struct for your hApp (pub version: i32), which will then map to this property.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    

##### ZomeName

This is the name of the rust zome in your hApp that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                

##### ZomeCreateEntryFunction

This is the name of the rust zome function in your hApp that will be used to create new Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      

##### ZomeLoadEntryFunction

This is the name of the rust zome function in your hApp that will be used to load existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    

##### ZomeUpdateEntryFunction

This is the name of the rust zome function in your hApp that will be used to update existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                

##### ZomeDeleteEntryFunction

This is the name of the rust zome function in your hApp that will be used to delete existing Holochain enties that this instance of the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) maps onto. You can set this either through this property or through one of the constructors.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 


### HoloNETAuditEntryBaseClass

This is very similar to [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) because it extends it by adding auditing capabilities.

Here is a simple example of how to use it:

````c#
    /// <summary>
    /// This example creates its own internal instance of the HoloNETClient, you should only use this if you will be extending only one HoloNETAuditEntryBaseClass/HoloNETEntryBaseClass otherwise use the Multiple Class Example.
    /// </summary>
    public class Avatar : HoloNETAuditEntryBaseClass
    {
        public Avatar() : base("oasis", "get_entry_avatar", "create_entry_avatar", "update_entry_avatar", "delete_entry_avatar") { }
        public Avatar(HoloNETConfig holoNETConfig) : base("oasis", "get_entry_avatar", "create_entry_avatar", "update_entry_avatar", "delete_entry_avatar", holoNETConfig) { }

        [HolochainFieldName("first_name")]
        public string FirstName { get; set; }

        [HolochainFieldName("last_name")]
        public string LastName { get; set; }

        [HolochainFieldName("email")]
        public string Email { get; set; }

        [HolochainFieldName("dob")]
        public DateTime DOB { get; set; }
    }
````

And here is the rust code in the hApp that this maps onto:

```rust
#[hdk_entry_helper]
#[derive(Clone)] 
pub struct Avatar {
    pub id: String,
    pub first_name: String,
    pub last_name: String,
    pub email: String,
    pub dob: String,
    pub created_date: String,
    pub created_by: String,
    pub modified_date: String,
    pub modified_by: String,
    pub deleted_date: String,
    pub deleted_by: String,
    pub is_active: bool,
    pub version: i32
}

#[derive(Serialize, Deserialize, Debug)]
pub struct UpdateEntryAvatarInput {
  original_action_hash: ActionHash,
  updated_entry: Avatar
}

#[hdk_entry_defs]
#[unit_enum(UnitEntryTypes)]
pub enum EntryTypes {
#[entry_def()]
Avatar(Avatar),
}

#[hdk_extern]
pub fn create_entry_avatar(avatar: Avatar) -> ExternResult<ActionHash> {
  create_entry(&EntryTypes::Avatar(avatar.clone()))
}

#[hdk_extern]
pub fn get_entry_avatar(action_hash: ActionHash) -> ExternResult<Option<Record>> {
  get(action_hash, GetOptions::default())
}

#[hdk_extern]
pub fn update_entry_avatar(input: UpdateEntryAvatarInput) -> ExternResult<ActionHash> 
{
  update_entry(input.original_action_hash, &input.updated_entry)
}

#[hdk_extern]
pub fn delete_entry_avatar(action_hash: ActionHash) -> ExternResult<ActionHash> {
  delete_entry(action_hash)
}
````

**NOTE:** Each property that you wish to have mapped to a property/field in your rust code needs to have the HolochainFieldName attribute applied to it specifying the name of the field in your rust struct that is to be mapped to this c# property.

**NOTE:** You will note that the rust code for using the [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass) is the same as [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) except it adds the audit fields to the Avatar struct.

**NOTE:** This is a preview of some of the advanced functionality that will be present in the upcoming [.NET HDK Low Code Generator](#net-hdk-low-code-generator), which generates dynamic rust and c# code from your metadata freeing you to focus on your amazing business idea and creativity rather than worrying about learning Holochain, Rust and then getting it to all work in Windows and with C#. HAppy Days! ;-)

<a name="HoloNETAuditEntryBaseClassConstructors"></a>
#### Constructors

The [Constructors](#HoloNETEntryBaseClassConstructors) for [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) are very similar to those for [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass) except it adds isVersionTrackingEnabled, isAuditTrackingEnabled & isAuditAgentCreateModifyDeleteFieldsEnabled params.

````c#
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, bool isVersionTrackingEnabled = true, bool isAuditTrackingEnabled = true, bool isAuditAgentCreateModifyDeleteFieldsEnabled = true, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, bool isVersionTrackingEnabled = true, bool isAuditTrackingEnabled = true, bool isAuditAgentCreateModifyDeleteFieldsEnabled = true, ILogger logger, bool alsoUseDefaultLogger = false, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, bool isVersionTrackingEnabled = true, bool isAuditTrackingEnabled = true, bool isAuditAgentCreateModifyDeleteFieldsEnabled = true, ILogger logger, bool alsoUseDefaultLogger = false, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, IEnumerable<ILogger> loggers, bool alsoUseDefaultLogger = false, bool isVersionTrackingEnabled = true, bool isAuditTrackingEnabled = true, bool isAuditAgentCreateModifyDeleteFieldsEnabled = true, bool autoCallInitialize = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, IEnumerable<ILogger> loggers, bool alsoUseDefaultLogger = false, bool isVersionTrackingEnabled = true, bool isAuditTrackingEnabled = true, bool isAuditAgentCreateModifyDeleteFieldsEnabled = true, bool autoCallInitialize = true, bool isVersionTrackingEnabled = true, bool isAuditTrackingEnabled = true, bool isAuditAgentCreateModifyDeleteFieldsEnabled = true, string holochainConductorURI = "ws://localhost:8888", HoloNETConfig holoNETConfig = null, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true, bool logToConsole = true, bool logToFile = true, string releativePathToLogFolder = "Logs", string logFileName = "HoloNET.log", bool addAdditionalSpaceAfterEachLogEntry = false, bool showColouredLogs = true, ConsoleColor debugColour = ConsoleColor.White, ConsoleColor infoColour = ConsoleColor.Green, ConsoleColor warningColour = ConsoleColor.Yellow, ConsoleColor errorColour = ConsoleColor.Red)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, HoloNETConfig holoNETConfig, bool isVersionTrackingEnabled = true, bool isAuditTrackingEnabled = true, bool isAuditAgentCreateModifyDeleteFieldsEnabled = true, bool autoCallInitialize = true, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
public HoloNETEntryBaseClass(string zomeName, string zomeLoadEntryFunction, string zomeCreateEntryFunction, string zomeUpdateEntryFunction, string zomeDeleteEntryFunction, HoloNETClient holoNETClient, bool isVersionTrackingEnabled = true, bool isAuditTrackingEnabled = true, bool isAuditAgentCreateModifyDeleteFieldsEnabled = true, bool autoCallInitialize = true, ConnectedCallBackMode connectedCallBackMode = ConnectedCallBackMode.WaitForHolochainConductorToConnect, RetrieveAgentPubKeyAndDnaHashMode retrieveAgentPubKeyAndDnaHashMode = RetrieveAgentPubKeyAndDnaHashMode.Wait, bool retrieveAgentPubKeyAndDnaHashFromConductor = true, bool retrieveAgentPubKeyAndDnaHashFromSandbox = true, bool automaticallyAttemptToRetrieveFromConductorIfSandBoxFails = true, bool automaticallyAttemptToRetrieveFromSandBoxIfConductorFails = true, bool updateConfigWithAgentPubKeyAndDnaHashOnceRetrieved = true)
````

| Parameter                                                 | Description                                                                                                                                                                                                                                                                                                                                                       |
|-----------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| isVersionTrackingEnabled                                  | Set this to true if you wish to enable Version Tracking (you will need to make sure your hApp rust code has the version field added to your entry struct).                                                                                                                                                                                                        |
| isAuditTrackingEnabled                                    | Set this to true if you wish to enable Audit Tracking (the AuditEntries property will be updated every time the entry/object is saved or deleted).                                                                                                                                                                                                                |
| isAuditAgentCreateModifyDeleteFieldsEnabled               | Set this to true if you wish to update the CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, DeletedData & DeletedBy properties each time the entry/object is saved or deleted (you will need to make sure your hApp rust code has the created_date, created_by, modified_date, modified_by, deleted_date & deleted_by fields in your entry struct).              |

Please see the [Constructors](#HoloNETEntryBaseClassConstructors) for [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for a description for the rest of the parameters.

<a name="HoloNETAuditEntryBaseClassEvents"></a>
#### Events

Please see [Events](#HoloNETEntryBaseClassEvents) for [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) because they share the same events.

<a name="HoloNETAuditEntryBaseClassMethods"></a>
#### Methods

The [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass) shares the same [Methods](#HoloNETEntryBaseClassMethods) as [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) but also has these differences:

| Method                                                              | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| --------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| [Load](#HoloNETAuditEntryBaseClassLoad)                             | This method will load the Holochain entry from the Holochain Conductor using either the [EntryHash](#entryHash) property or `entryHash` param passed into one of the overloads for this method. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeLoadEntryFunction` or property `ZomeLoadEntryFunction` and then maps the data returned from the zome call onto your data object. It will then raise the [OnLoaded](#OnLoaded) event. **NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info...                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| [Save](#HoloNETAuditEntryBaseClassSave)                             | This method will save the Holochain entry to the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeCreateEntryFunction` or property [ZomeCreateEntryFunction](#ZomeCreateEntryFunction) if it is a new entry (empty object) or the `zomeUpdateEntryFunction` param and [ZomeUpdateEntryFunction](#ZomeUpdateEntryFunction) property if it's an existing entry (previously saved object containing a valid value for the [EntryHash](#EntryHash) property). Once it has saved the entry it will then update the [EntryHash](#entryHash) property with the entry hash returned from the zome call/conductor. The [PreviousVersionEntryHash](#PreviousVersionEntryHash) property is also set to the previous EntryHash (if there is one). Once it has finished saving and got a response from the Holochain Conductor it will raise the [OnSaved](#OnSaved) event. **NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info... **NOTE:** The parmeterless overload will automatically extrct the properties that need saving (contain the HolochainFieldName attribute). This method uses reflection so has a tiny performance overhead (negligbale), but if you need the extra nanoseconds use the other Save overload passing in your own params object.          |

<a name="HoloNETAuditEntryBaseClassLoad"></a>
##### Load

This method will load the Holochain entry from the Holochain Conductor using either the [EntryHash](#entryHash) property or `entryHash` param passed into one of the overloads for this method. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeLoadEntryFunction` or property `ZomeLoadEntryFunction` and then maps the data returned from the zome call onto your data object. It will then raise the [OnLoaded](#OnLoaded) event.                                                                                                                                                                                                                                                                                                                                                                                                                           

**NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info...

````c#
public virtual async Task<ZomeFunctionCallBackEventArgs> LoadAsync(string entryHash, int version = 0, Dictionary<string, string> customDataKeyValuePairs = null, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Load(string entryHash, int version = 0, Dictionary<string, string> customDataKeyValuePairs = null, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual async Task<ZomeFunctionCallBackEventArgs> LoadAsync(int version = 0, Dictionary<string, string> customDataKeyValuePairs = null, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Load(int version = 0, Dictionary<string, string> customDataKeyValuePairs = null, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual async Task<ZomeFunctionCallBackEventArgs> LoadAsync(string customFieldToLoadByValue, string customFieldToLoadByKey = "", int version = 0, Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Load(string customFieldToLoadByValue, string customFieldToLoadByKey = "", int version = 0, Dictionary<string, string> customDataKeyValuePairs = null, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
````

| Parameter                                                 | Description                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| ----------------------------------------------------------| -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| entryHash                                                 | The hash of the Holochain Entry you wish to load. For the overloads that do not take the entryHash as a paramater it will use the [EntryHash](#EntryHash) property.                                                                                                                                                                                                                                                                            |                                                
| customFieldToLoadByValue                                  | The custom field value to load by (if you do not wish to load by the EntryHash).                                                                                                                                                                                                                                                                                                                                                               |
| customFieldToLoadByKey                                    | The custom field key to load by (if you do not wish to load by the EntryHash). NOTE: This field is only needed if you also pass in a customDataKeyValuePairs dictionary otherwise only the customFieldToLoadByValue is required. If no customDataKeyValuePairs is passed in then this field (customFieldToLoadByKey) will be ignored.                                                                                                          |
| version                                                   | This is the version of the Holochain Entry you wish to return. The default is 0 which means the latest will be retreived. NOTE: The version will be added to the customDataKeyValuePairs dictionary with key 'version'.                                                                                                                                                                                                                        |
| customDataKeyValuePairs                                   | This is an optional param where a dictionary containing additional params (KeyValue Pairs) can be passed to the zome function. If this is passed in then the entryHash or customFieldToLoadByValue will automatically be added to the new params with key entry_hash (make sure your hApp zome function is expecting this name) or customFieldToLoadByKey.                                                                                     |
| useReflectionToMapKeyValuePairResponseOntoEntryDataObject | This is an optional param, set this to true (default) to map the data returned from the Holochain Conductor onto the Entry Data Object that extends this base class ([HoloNETEntryBaseClass](#HoloNETEntryBaseClass) or [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass)). This will have a very small performance overhead but means you do not need to do the mapping yourself from the ZomeFunctionCallBackEventArgs.KeyValuePair. |

<a name="HoloNETAuditEntryBaseClassSave"></a>
##### Save

This method will save the Holochain entry to the Holochain Conductor. This calls the [CallZomeFunction](#CallZomeFunction) on the HoloNET client passing in the zome function name specified in the constructor param `zomeCreateEntryFunction` or property [ZomeCreateEntryFunction](#ZomeCreateEntryFunction) if it is a new entry (empty object) or the `zomeUpdateEntryFunction` param and [ZomeUpdateEntryFunction](#ZomeUpdateEntryFunction) property if it's an existing entry (previously saved object containing a valid value for the [EntryHash](#EntryHash) property). Once it has saved the entry it will then update the [EntryHash](#entryHash) property with the entry hash returned from the zome call/conductor. The [PreviousVersionEntryHash](#PreviousVersionEntryHash) property is also set to the previous EntryHash (if there is one). Once it has finished saving and got a response from the Holochain Conductor it will raise the [OnSaved](#OnSaved) event.

**NOTE:** The overloads that do not have the paramsObject param will automatically extrct the properties that need saving (contain the HolochainFieldName attribute). This method uses reflection so has a tiny performance overhead (negligbale), but if you need the extra nanoseconds use the other Save overload passing in your own params object.

**NOTE:** The corresponding rust Holochain Entry in your hApp will need to have the same properties contained in your class and have the correct mappings using the [HolochainFieldName](#HolochainFieldName) attribute. Please see [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) for more info...

````c#
public virtual async Task<ZomeFunctionCallBackEventArgs> SaveAsync(Dictionary<string, string> customDataKeyValuePairs = null, Dictionary<string, bool> holochainFieldsIsEnabledKeyValuePairs = null, bool cachePropertyInfos = true, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Save(Dictionary<string, string> customDataKeyValuePairs = null, Dictionary<string, bool> holochainFieldsIsEnabledKeyValuePairs = null, bool cachePropertyInfos = true, bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual async Task<ZomeFunctionCallBackEventArgs> SaveAsync(dynamic paramsObject, bool autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams = true, string updatedEntryRustParamName = "updated_entry", string originalEntryHashRustParamName = "original_action_hash", bool addAuditInfoToParams = true, bool addVersionToParams = true, string createdDateRustParamName = "created_date", string createdByRustParamName = "created_by", string modifiedDateRustParamName = "modified_date", string modifiedByRustParamName = "modified_by", string deletedDateRustParamName = "deleted_date", string deletedByRustParamName = "deleted_by", string versionRustParamName = "version", bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
public virtual ZomeFunctionCallBackEventArgs Save(dynamic paramsObject, bool autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams = true, string updatedEntryRustParamName = "updated_entry", string originalEntryHashRustParamName = "original_action_hash", bool addAuditInfoToParams = true, bool addVersionToParams = true, string createdDateRustParamName = "created_date", string createdByRustParamName = "created_by", string modifiedDateRustParamName = "modified_date", string modifiedByRustParamName = "modified_by", string deletedDateRustParamName = "deleted_date", string deletedByRustParamName = "deleted_by", string versionRustParamName = "version", bool useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
````

| Parameter                                                   | Description                                                                                           
| ------------------------------------------------------------| -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| paramsObject                                                | The dynamic data object containing the params you wish to pass to the Create/Update zome function via the [CallZomeFunction](#CallZomeFunction) method. **NOTE:** You do not need to pass this in unless you have a need, if you call one of the overloads that do not have this parameter [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) will automatically generate this object from any properties in your class that contain the [HolochainFieldName](#HolochainFieldName) attribute.       |
| customDataKeyValuePairs                                     | This is a optional dictionary containing keyvalue pairs of custom data you wish to inject into the params that are sent to the zome function.                                                                                                                                                                                                                                                                                                                                                    |
| holochainFieldsIsEnabledKeyValuePairs                       | This is a optional dictionary containing keyvalue pairs to allow properties that contain the HolochainFieldName to be omitted from the data sent to the zome function. The key (case senstive) needs to match a property that has the HolochainFieldName attribute.                                                                                                                                                                                                                              |                                                         
| cachePropertyInfos                                          | This is an optional param, set this to true (default) if you want HoloNET to cache the property info's for the Entry Data Object (this can reduce the slight overhead used by reflection).                                                                                                                                                                                                                                                                                                       |
| autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams | Set this to true if you want HoloNET to auto-generate the updatedEntry object and originalEntryHash params that are passed to the update zome function in your hApp rust code. If this is false then only the paramsObject will be passed to the zome update function and you will need to manually set these object/params yourself. This is an optional param that defaults to true. NOTE: This is set to true for the Save overloads that do not take a paramsobject (use reflection).        |
| updatedEntryRustParamName                                   | This is the name of the updated entry object param that is in your rust hApp zome update function. This defaults to 'updated_entry'. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams param is false.                                                                                                                                            |
| originalEntryHashRustParamName                              | This is an optional param, set this to true (default) to map the data returned from the Holochain Conductor onto the Entry Data Object that extends this base class (HoloNETEntryBaseClass or HoloNETAuditEntryBaseClass). This will have a very small performance overhead but means you do not need to do the mapping yourself from the ZomeFunctionCallBackEventArgs.KeyValuePair.                                                                                                            |
| addAuditInfoToParams                                        | Set this to true (default) to automatically add the additional audit data such as created_date, created_by, modifed_date, modified_by, deleted_date & deleted_by to the paramsObject passed in. This is an optional param.                                                                                                                                                                                                                                                                       |
| addVersionToParams                                          | Set this to true (default) to automatically add the version number to the paramsObject passed in. This is an optional param.                                                                                                                                                                                                                                                                                                                                                                     |
| createdDateRustParamName                                    | Set this to the name of the rust param in your hApp zome update function for the audit param CreatedBy (default is created_by). This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the addAuditInfoToParams param is false.                                                                                                                                                             |
| createdByRustParamName                                      | Set this to the name of the rust param in your hApp zome update function for the audit param CreatedDate (default is created_date). This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the addAuditInfoToParams param is false.                                                                                                                                                         |
| modifiedDateRustParamName                                   | Set this to the name of the rust param in your hApp zome update function for the audit param ModifedBy (default is modified_by). This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the addAuditInfoToParams param is false.                                                                                                                                                            |
| modifiedByRustParamName                                     | Set this to the name of the rust param in your hApp zome update function for the audit param ModifiedDate (default is modified_date). This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the addAuditInfoToParams param is false.                                                                                                                                                       |
| deletedDateRustParamName                                    | Set this to the name of the rust param in your hApp zome update function for the audit param DeletedBy (default is deleted_by). This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the addAuditInfoToParams param is false.                                                                                                                                                             |
| deletedByRustParamName                                      | Set this to the name of the rust param in your hApp zome update function for the audit param DeletedDate (default is deleted_date). This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the addAuditInfoToParams param is false.                                                                                                                                                         |
| versionRustParamName                                        | Set this to the name of the rust param in your hApp zome update function for the audit param Version (default is version). This is an optional param. NOTE: Whatever name that is given here needs to match the same name in your zome update function. NOTE: This param is ignored if the addVersionToParams param is false.                                                                                                                                                                    |
| useReflectionToMapKeyValuePairResponseOntoEntryDataObject   | This is an optional param, set this to true (default) to map the data returned from the Holochain Conductor onto the Entry Data Object that extends this base class ([HoloNETEntryBaseClass](#HoloNETEntryBaseClass) or [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass)). This will have a very small performance overhead but means you do not need to do the mapping yourself from the ZomeFunctionCallBackEventArgs.KeyValuePair.                                                   |

Below is an example of how to override the SaveAsync in a class that extends the [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) or [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass):

````c#
public override Task<ZomeFunctionCallBackEventArgs> SaveAsync(Dictionary<string, string> customDataKeyValuePair = null, Dictionary<string, bool> holochainFieldsIsEnabledKeyValuePair = null, bool cachePropertyInfos = true, useReflectionToMapKeyValuePairResponseOntoEntryDataObject = true)
{
    //Example of how to disable various holochain fields/ properties so the data is omitted from the data sent to the zome function.
    if (holochainFieldsIsEnabledKeyValuePair == null)
        holochainFieldsIsEnabledKeyValuePair = new Dictionary<string, bool>();

    holochainFieldsIsEnabledKeyValuePair["DOB"] = false;
    holochainFieldsIsEnabledKeyValuePair["Email"] = false;

    //Below is an example of how you can send custom data to the zome function:
    if (customDataKeyValuePair == null)
        customDataKeyValuePair = new Dictionary<string, string>();

    customDataKeyValuePair["dynamic data"] = "dynamic";
    customDataKeyValuePair["some other data"] = "data";

    return base.SaveAsync(customDataKeyValuePair, holochainFieldsIsEnabledKeyValuePair, cachePropertyInfos, useReflectionToMapKeyValuePairResponseOntoEntryDataObject);
}
````

This example is taken from the Avatar class in the Single Class Example folder in the HoloNET Test Harness.

For additional clarity of what the autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams param does please view an exert from the SaveAsync method on [HoloNETEntryBaseClass](#HoloNETEntryBaseClass):

````c#
    if (string.IsNullOrEmpty(EntryHash))
        result = await HoloNETClient.CallZomeFunctionAsync(ZomeName, ZomeCreateEntryFunction, paramsObject);
    else
    {
        if (autoGeneratUpdatedEntryObjectAndOriginalEntryHashRustParams)
        {
            dynamic updateParamsObject = new ExpandoObject();
            ExpandoObjectHelpers.AddProperty(updateParamsObject, originalEntryHashRustParamName, HoloNETClient.ConvertHoloHashToBytes(EntryHash));
            ExpandoObjectHelpers.AddProperty(updateParamsObject, updatedEntryRustParamName, paramsObject);

            result = await HoloNETClient.CallZomeFunctionAsync(ZomeName, ZomeUpdateEntryFunction, updateParamsObject);
        }
        else
            result = await HoloNETClient.CallZomeFunctionAsync(ZomeName, ZomeUpdateEntryFunction, paramsObject);
    }
````

NOTE: We would recommend you leave this param as well as the others on their defaults unless you have a specefic use case where you need to override any of the default behaviour.

NOTE: You will notice that currently you can only edit the audit rust param names for the non reflective versions (that take a paramsObject) because the reflective versions (that use reflection to dynamically generate the paramsObject for you) currently have no way for you to rename the audit param rust names. This will be addressed in a future version...

<a name="HoloNETAuditEntryBaseClassProperties"></a>
#### Properties

The [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass) shares the same [Properties](#HoloNETEntryBaseClassProperties) as [HoloNETEntryBaseClass](#HoloNETEntryBaseClass) but also has these:

| Property                                                                                    | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           
| --------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| [Id](#Id)                                                                                   | This is a unique ID (GUID) given to the entry which is consistent across multiple versions.                                                                                                                                                                                                                                                          |
| [CreatedDate](#CreatedDate)                                                                 | The date that the entry was created.                                                                                                                                                                                                                                                                                                                 |
| [CreatedBy](#CreatedBy)                                                                     | The AgentID of the agent/user that created it.                                                                                                                                                                                                                                                                                                       |
| [ModifiedDate](#ModifiedDate)                                                               | The date that the entry was last modified.                                                                                                                                                                                                                                                                                                           |
| [ModifiedBy](#ModifiedBy)                                                                   | The AgentID of the agent/user that last modified it.                                                                                                                                                                                                                                                                                                 |
| [DeletedDate](#DeletedDate)                                                                 | The date that the entry was deleted.                                                                                                                                                                                                                                                                                                                 |
| [DeletedBy](#DeletedBy)                                                                     | The AgentID of the agent/user that deleted it.                                                                                                                                                                                                                                                                                                       |
| [IsActive](#IsActive)                                                                       | A boolean flag that determines whether the entry is currently active or not.                                                                                                                                                                                                                                                                         |
| [AuditEntries](#AuditEntries)                                                               | This contains a collection of audit enties that allow you to track every action that was taken on the Holochain Entry that this instance of the [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass) maps onto. Each audit entry contains the [EntryHash](#EntryHash), DateTime & the Type (Create, Modify or Delete).                          |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   
| [Version](#Version)                                                                         | This is the current version of the HolochainEntry. Each time it is saved with the [Save](#Save) method it will be incremented. **NOTE:** You will need to ensure you add a corresponding property in the rust entry struct for your hApp (pub version: i32), which will then map to this property.                                                   | 
| [IsVersionTrackingEnabled](#IsVersionTrackingEnabled)                                       | Set this to true if you wish to enable Version Tracking (you will need to make sure your hApp rust code has the version field added to your entry struct).                                                                                                                                                                                           |
| [IsAuditTrackingEnabled](#IsAuditTrackingEnabled)                                           | Set this to true if you wish to enable Audit Tracking (the AuditEntries property will be updated every time the entry/object is saved or deleted).                                                                                                                                                                                                   |
| [IsAuditAgentCreateModifyDeleteFieldsEnabled](#IsAuditAgentCreateModifyDeleteFieldsEnabled) | Set this to true if you wish to update the CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, DeletedData & DeletedBy properties each time the entry/object is saved or deleted (you will need to make sure your hApp rust code has the created_date, created_by, modified_date, modified_by, deleted_date & deleted_by fields in your entry struct). |

##### Id

This is a unique ID (GUID) given to the entry which is consistent across multiple versions.                                                                                                                                                                                                                                                         

##### CreatedDate

The date that the entry was created.

##### ModifiedDate

The date that the entry was last modified.                                                                                                                                                                                                                                                                                                         

##### ModifiedBy

The AgentID of the agent/user that last modified it.                                                                                                                                                                                                                                                                                                

##### DeletedDate

The date that the entry was deleted.

##### IsActive

A boolean flag that determines whether the entry is currently active or not.                                                                                                                                                                                                                                                                      

##### AuditEntries

This contains a collection of audit enties that allow you to track every action that was taken on the Holochain Entry that this instance of the [HoloNETAuditEntryBaseClass](#HoloNETAuditEntryBaseClass) maps onto. Each audit entry contains the [EntryHash](#EntryHash), DateTime & the Type (Create, Modify or Delete).                          |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 

##### Version

This is the current version of the HolochainEntry. Each time it is saved with the [Save](#Save) method it will be incremented. **NOTE:** You will need to ensure you add a corresponding property in the rust entry struct for your hApp (pub version: i32), which will then map to this property.                                                 

##### IsVersionTrackingEnabled

Set this to true if you wish to enable Version Tracking (you will need to make sure your hApp rust code has the version field added to your entry struct).                                                                                                                                                                                        

##### IsAuditTrackingEnabled

Set this to true if you wish to enable Audit Tracking (the AuditEntries property will be updated every time the entry/object is saved or deleted).                                                                                                                                                                                                 

##### IsAuditAgentCreateModifyDeleteFieldsEnabled

Set this to true if you wish to update the CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, DeletedData & DeletedBy properties each time the entry/object is saved or deleted (you will need to make sure your hApp rust code has the created_date, created_by, modified_date, modified_by, deleted_date & deleted_by fields in your entry struct).


<a name="holonetcollection"></a>
### HoloNETCollection

`HoloNETCollection<T>` is a generic typed collection (extends `List<T>`) for working with sets of Holochain entries that all share the same zome. It wraps `HoloNETClient` and handles all the loading, saving, adding, and removing of entries to/from an anchor-based collection on the DHT — including batch save, change tracking, and rollback. `T` must extend `HoloNETEntryBase`.

#### Example

```csharp
// Define your entry class
public class Avatar : HoloNETEntryBaseClass
{
    public Avatar() : base("oasis", "get_entry_avatar", "create_entry_avatar",
                           "update_entry_avatar", "delete_entry_avatar") { }

    [HolochainFieldName("first_name")] public string FirstName { get; set; }
    [HolochainFieldName("last_name")]  public string LastName  { get; set; }
}

// Create and use the collection
var collection = new HoloNETCollection<Avatar>(
    zomeName: "oasis",
    zomeLoadCollectionFunction: "get_all_avatars",
    zomeAddEntryToCollectionFunction: "add_avatar_to_collection",
    zomeRemoveEntryFromCollectionFunction: "remove_avatar_from_collection",
    zomeBatchUpdateCollectionFunction: "batch_update_avatars"
);

collection.OnInitialized += (sender, args) => Console.WriteLine("Ready!");
collection.OnCollectionLoaded += (sender, args) =>
    Console.WriteLine($"Loaded {args.Entries.Count} avatars");

await collection.InitializeAsync();
var result = await collection.LoadCollectionAsync();

// Add a new entry and save in one call
var newAvatar = new Avatar { FirstName = "Jane", LastName = "Doe" };
await collection.AddHoloNETEntryToCollectionAndSaveAsync(newAvatar);

// Save all pending changes (add/remove/update) in one batch call
await collection.SaveCollectionAsync();
```

<a name="HoloNETCollectionConstructors"></a>
#### Constructors

```csharp
// Auto-creates internal HoloNETClient (use when you have only one collection)
public HoloNETCollection(string zomeName,
    string zomeLoadCollectionFunction,
    string zomeAddEntryToCollectionFunction,
    string zomeRemoveEntryFromCollectionFunction,
    string zomeBatchUpdateCollectionFunction,
    bool autoCallInitialize = true,
    string holochainConductorURI = "ws://localhost:8888",
    HoloNETConfig holoNETConfig = null, ...)

// Shares a HoloNETClient with other entries/collections
public HoloNETCollection(string zomeName, ...,
    HoloNETClient holoNETClient, ...)

// With custom HoloNETConfig
public HoloNETCollection(string zomeName, ...,
    HoloNETConfig holoNETConfig, ...)
```

<a name="HoloNETCollectionEvents"></a>
#### Events

| Event | Description |
|---|---|
| `OnInitialized` | Fired when the collection has connected to the conductor and is ready to load/save. |
| `OnCollectionLoaded` | Fired when `LoadCollectionAsync` completes. `args.Entries` contains the loaded items. |
| `OnCollectionSaved` | Fired when `SaveCollectionAsync` completes. Includes lists of added, updated, and removed entries. |
| `OnHoloNETEntryAddedToCollection` | Fired when an entry is added and saved via `AddHoloNETEntryToCollectionAndSaveAsync`. |
| `OnHoloNETEntryRemovedFromCollection` | Fired when an entry is removed and saved via `RemoveHoloNETEntryFromCollectionAndSaveAsync`. |
| `OnClosed` | Fired when `CloseAsync` completes. |
| `OnError` | Fired on any error in the collection or underlying HoloNETClient. |

<a name="HoloNETCollectionMethods"></a>
#### Methods

| Method | Description |
|---|---|
| `InitializeAsync(...)` | Connects to the conductor and retrieves AgentPubKey/DnaHash. Call once before loading. |
| `LoadCollectionAsync(collectionAnchor, ...)` | Loads all entries for the given anchor. Returns `HoloNETCollectionLoadedResult<T>`. |
| `SaveCollectionAsync(...)` | Sends all pending adds, updates, and removes to the conductor in one batch call. |
| `AddHoloNETEntryToCollectionAndSaveAsync(entry, saveHoloNETEntry, collectionAnchor)` | Adds an entry to the collection and immediately persists both the entry and the anchor link. |
| `RemoveHoloNETEntryFromCollectionAndSaveAsync(entry, deleteHoloNETEntry, collectionAnchor)` | Removes an entry from the collection and optionally soft-deletes the entry itself. |
| `CloseAsync(...)` | Disconnects and optionally shuts down the Holochain conductor. |

<a name="HoloNETCollectionProperties"></a>
#### Properties

| Property | Description |
|---|---|
| `HoloNETClient` | The underlying `HoloNETClient` instance. Can be shared with other collections/entries. |
| `ZomeName` | Name of the Rust zome this collection maps onto. |
| `ZomeLoadCollectionFunction` | Rust zome function used to load all entries in the collection. |
| `ZomeAddEntryToCollectionFunction` | Rust zome function used to link a new entry to the anchor. |
| `ZomeRemoveEntryFromCollectionFunction` | Rust zome function used to remove an entry link from the anchor. |
| `ZomeBatchUpdateCollectionFunction` | Rust zome function used for batched saves of all pending changes. |
| `IsInitializing` | `true` while the collection is connecting to the conductor. |
| `IsInitialized` | `true` once connected and ready for zome calls. |
| `IsChanges` | `true` if there are unsaved adds or removes since the last save/load. |
| `EntriesAddedSinceLastSaved` | List of entries added but not yet persisted. |
| `EntriesRemovedSinceLastSaved` | List of entries removed but not yet persisted. |
| `OriginalEntries` | Snapshot of the entries as they were after the last load/save — used for change tracking and rollback. |

---

<a name="holonetobservablecollection"></a>
### HoloNETObservableCollection

`HoloNETObservableCollection<T>` is identical to [HoloNETCollection](#holonetcollection) in every way — same constructors, events, methods, and properties — but it extends `ObservableCollection<T>` instead of `List<T>`. This means it fires `INotifyCollectionChanged` and `INotifyPropertyChanged` events automatically whenever entries are added or removed, making it the right choice for **WPF, MAUI, Uno, and OpenSilver** data-binding scenarios where the UI needs to update automatically.

```csharp
// In a WPF ViewModel — bind directly to the collection in XAML
public HoloNETObservableCollection<Avatar> Avatars { get; } =
    new HoloNETObservableCollection<Avatar>(
        "oasis",
        "get_all_avatars",
        "add_avatar_to_collection",
        "remove_avatar_from_collection",
        "batch_update_avatars");
```

```xml
<!-- XAML data binding — updates automatically as entries load/save/remove -->
<ListView ItemsSource="{Binding Avatars}">
    <ListView.ItemTemplate>
        <DataTemplate>
            <TextBlock Text="{Binding FirstName}" />
        </DataTemplate>
    </ListView.ItemTemplate>
</ListView>
```

The `HoloNET Manager` WPF application (see `NextGenSoftware.Holochain.HoloNET.Manager`) uses `HoloNETObservableCollection` throughout and is the reference implementation for UI-bound Holochain data in .NET.

---

### Test Harness

You can find the Test Harness here:

[NextGenSoftware.Holochain.HoloNET.Client.TestHarness](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.TestHarness)

Read more on how to use the [Test Harness here](https://github.com/holochain-open-dev/holochain-client-csharp/tree/main/NextGenSoftware.Holochain.HoloNET.Client.TestHarness).



<!--
#### NetworkServiceProvider

This is a property where the network service provider can be injected. The provider needs to implement the `IHoloNETClientNET` interface. 

The interface currently looks like this:

````c#
	public interface IHoloNETClientNET
    {
        //async Task<bool> Connect(Uri EndPoint);
        bool Connect(Uri EndPoint);
        bool Disconnect();
        bool SendData(string Data);
        string ReceiveData();

        NetSocketState NetSocketState { get; set; }
    }
````

**NOTE: This is currently not used and is future work to be done...**

The two currently planned providers will be WebSockets & HTTP but if for whatever reason Holochain decide they need to use another protocol then a new one can easily be implemented without having to refactor any existing code.

Currently the WebSocket JSON RPC implementation is deeply integrated into the HoloNETClient so this needs splitting out into its own project. We hope to get this done soon... We can then also at the same time implement the HTTP implementation. 


#### NetworkServiceProviderMode

This is a simple enum, which currently has these values:

````c#
public enum NetworkServiceProviderMode
    {
        WebSockets,
        HTTP,
        External
    }
````

The plan was to have WebSockets and HTTP built into the current implementation (but will still be injected in from a separate project). If there is a need a cut-down lite version of HoloNETClient can easily be implemented with just one of them injected in.

The External enum was to be used by any other external implementation that implements the `IHoloNETClientNET` and would be for future use if Holochain decide they wish to use another protocol.
-->

**More to come soon...**


## HyperNET

HoloNET HyperNET is P2P multiplayer networking for games. Players talk to each other directly over Holochain, with no game server in the middle to become the bottleneck, which is what normally limits how many players an online game (especially an MMO) can hold.

How it keeps the traffic down:

- **Zones.** The world is split into zones (a level, a region, a shard of an open world). A player's presence in a zone is the only thing written to the DHT; everything else is a direct signal between players.
- **Area of interest.** You only send game traffic to the players near you (within `AreaOfInterestRadius`), and only the nearest `MaxFullRatePeers` of those get every update. Everyone else in the zone gets every `FarUpdateEvery`th position update, so they still know roughly where you are. Each player's bandwidth depends on how crowded their surroundings are and, because of those occasional updates, heartbeats and join notices, on how many players are in their zone. HyperNET sends nothing to players in other zones, so grow the world by adding zones.
- **Unreliable and reliable messages.** Position and state updates are fire and forget (the next one replaces them). Events that must arrive (a hit, a trade, a chat line) can be sent reliably: acknowledged, re-sent until they arrive, delivered exactly once, or reported through `OnReliableMessageFailed`.
- **Presence.** Joins and leaves are announced by signal, the zone list is re-read from the DHT every few seconds to catch anything missed, and a small heartbeat keeps idle players from timing out.
- **Latency.** `PingAsync` measures the round trip to a player; `Stats` keeps counters and the average latency.

```csharp
// One HoloNET app agent per player (the OASIS hApp includes the HyperNET zome functions).
var session = new HyperNETSession(appAgentClient, zone: "forest-1", playerName: "Alice",
    new HyperNETOptions { AreaOfInterestRadius = 100, MaxFullRatePeers = 64 });

session.OnPeerJoined += (s, e) => Console.WriteLine($"{e.Peer.PlayerName} arrived");
session.OnPeerMoved  += (s, e) => MoveAvatar(e.Peer.AgentPubKey, e.Peer.Position.Value);
session.OnMessage    += (s, e) => Handle(e.Channel, e.Payload, e.From);

await session.JoinAsync();

// Every frame (or tick): only sent when you actually moved, and only to the players who need it.
await session.UpdatePositionAsync(new HyperNETVector3(x, y, z));

// Game events: to your area of interest by default, or the whole zone, or specific players.
await session.SendAsync("shot", new byte[] { 1 });
await session.SendAsync("trade", new { item = "sword", qty = 1 }, HyperNETTarget.Specific, reliable: true, agentPubKeys: new[] { bob });

// Crossing into the next zone.
await session.ChangeZoneAsync("forest-2");
```

`HyperNETService` wraps all of this for a long-running process: it connects to the conductor (HoloNET's embedded one when you use an `.Embedded` package), installs the hApp if needed, and joins the zone in `HyperNETDNA.json`. WEB5 STAR's `hypernet start | stop | status | config` commands are built on it.

**What to be honest about:** HyperNET removes the central server, so there is no server bill, no server-side player cap and no extra hop through a data centre. It doesn't make the network itself faster: latency is still the real distance between players (and players behind strict NATs relay through a Holochain relay). A very dense crowd in one spot still means more traffic for the players inside it, which `MaxFullRatePeers` caps. Signals aren't guaranteed, which is why reliable messages exist. And with no server there's no server-side authority, so anti-cheat has to come from validation rules in the hApp or from players checking each other.

## HoloOASIS

`HoloOASIS` uses the [HoloNETClient](#how-to-use-holonet) to implement a Storage Provider ([IOASISStorage](https://github.com/NextGenSoftwareUK/OASIS#ioasisstorage)) for the OASIS System. It will soon also implement a Network Provider ([IOASISNET](https://github.com/NextGenSoftwareUK/OASIS#ioasisnet))
 for the OASIS System that will leverage Holochain to create it's own private de-centralised distributed network called `ONET` (as seen on the [OASIS Architecture Diagram](https://github.com/NextGenSoftwareUK/OASIS#the-oasis-architecture)).

This is a good example to see how to use [HoloNETClient](#how-to-use-holonet) in a real world game/platform (OASIS/Our World).

Check out the [full documentation here](https://github.com/NextGenSoftwareUK/OASIS/#holooasis).

## HoloUnity

We will soon be creating a Asset for the Unity Asset Store that will include [HoloNET](#how-to-use-holonet) along with Unity wrappers and examples of how to use [HoloNET](#how-to-use-holonet) inside Unity.

In the codebase you will find a project called [NextGenSoftware.OASIS.API.FrontEnd.Unity](https://github.com/NextGenSoftwareUK/OASIS/tree/master/NextGenSoftware.OASIS.API.FrontEnd.Unity), which shows how the `AvatarManager` found inside the `OASIS API Core` ([NextGenSoftware.OASIS.API.Core](https://github.com/NextGenSoftwareUK/OASIS#project-structure)) is used. When you instantiate the `AvatarManager` you inject into a Storage Provider that implements the [IOASISStorage](https://github.com/NextGenSoftwareUK/OASIS#ioasisstorage) interface. Currently the only provider implemented is the [HoloOASIS](https://github.com/NextGenSoftwareUK/OASIS#holooasis) Provider.

The actual Our World Unity code is not currently stored in this repo due to size restrictions but we may consider using GitHub LFS (Large File Storage) later on. We are also looking at GitLab and other alternatives to see if they allow greater storage capabilities free out of the box (since we are currently working on a very tight budget but you could change that by donating below! ;-) ).

![alt text](https://github.com/NextGenSoftwareUK/OASIS/blob/master/Images/HolochainTalkingToUnity.jpg "Holochain talking to Unity")

Here is a preview of the OASIS API/Avatar/Karma System... more to come soon... ;-)

**As with the rest of the project, if you have any suggestions we would love to hear from you! :)**

### Using HoloUnity

You start by instantiating the `AvatarManager` class found within the [NextGenSoftware.OASIS.API.Core](#https://github.com/NextGenSoftwareUK/OASIS/tree/master/NextGenSoftware.OASIS.API.Core) project.

````c#
// Inject in the HoloOASIS Storage Provider (this could be moved to a config file later so the 
// providers can be swapped without having to re-compile.
ProfileManager = new ProfileManager(new HoloOASIS("ws://localhost:8888"));
````

Now, load the users Profile:

````c#
IProfile profile = await ProfileManager.LoadProfileAsync(username, password);

if (profile != null)
{
	//TODO: Bind profile info to Unity Avatar UI here.
}
````

The full code for the screenshot above that loads the users profile/avatar data from holochain and displays it in Unity is below:

````c#
using NextGenSoftware.OASIS.API.Core;
using NextGenSoftware.OASIS.API.Providers.HoloOASIS.Unity;
using UnityEngine;
using TMPro;
using System.Threading.Tasks;

public class OASISAvatarManager : MonoBehaviour
{
    ProfileManager ProfileManager { get; set; }  //If the ProfileManager is going to contain additional business logic not contained in the providers then use this.
    public GameObject ProfileUsername;
    public GameObject ProfileFullName;
    public GameObject ProfileDOB;
    public GameObject ProfileEmail;
    public GameObject ProfileAddress;
    public GameObject ProfileKarma;
    public GameObject ProfileLevel;

    async Task Start()
    {
    	// Inject in the HoloOASIS Storage Provider (this could be moved to a config file later so the 
        // providers can be sweapped without having to re-compile.
        ProfileManager = new ProfileManager(new HoloOASIS("ws://localhost:8888"));
        ProfileManager.OnProfileManagerError += ProfileManager_OnProfileManagerError;
        ProfileManager.OASISStorageProvider.OnStorageProviderError += OASISStorageProvider_OnStorageProviderError;

        //StorageProvider = new HoloOASIS("ws://localhost:8888");
	
        await LoadProfile();    
    }

    private async Task LoadProfile()
    {
        //IProfile profile = await ProfileManager.LoadProfileAsync("dellams", "1234");
        IProfile profile = await ProfileManager.LoadProfileAsync("QmR6A1gkSmCsxnbDF7V9Eswnd4Kw9SWhuf8r4R643eDshg");

        if (profile != null)
        {
            (ProfileFullName.GetComponent<TextMeshProUGUI>()).text = string.Concat(profile.Title, " ", profile.FirstName, " ", profile.LastName);
            (ProfileUsername.GetComponent<TextMeshProUGUI>()).text = profile.Username;
            (ProfileDOB.GetComponent<TextMeshProUGUI>()).text = profile.DOB;
            (ProfileEmail.GetComponent<TextMeshProUGUI>()).text = profile.Email;
            //(ProfileAddress.GetComponent<TextMeshProUGUI>()).text = profile.PlayerAddress;
            (ProfileKarma.GetComponent<TextMeshProUGUI>()).text = profile.Karma.ToString();
            (ProfileLevel.GetComponent<TextMeshProUGUI>()).text = profile.Level.ToString();
        }
    }

    private void OASISStorageProvider_OnStorageProviderError(object sender, ProfileManagerErrorEventArgs e)
    {
        Debug.Log("Error occurred in the OASIS Storage Provider: " + e.Reason + ", Error Details: " + e.ErrorDetails);
    }

    private void ProfileManager_OnProfileManagerError(object sender, ProfileManagerErrorEventArgs e)
    {
        Debug.Log("Error occurred in the OASIS Profile Manager: " + e.Reason + ", Error Details: " + e.ErrorDetails);
    }

    // Update is called once per frame
    void Update ()
    {
		
    }
}

````

Instead of using the OASIS `ProfileManager` to load the data, we could use [HoloNETClient](#holonet) directly, the code would then look like this:

````c#
using NextGenSoftware.OASIS.API.Core;
//using NextGenSoftware.OASIS.API.Providers.HoloOASIS.Unity;
using NextGenSoftware.Holochain.HoloNET.Client.Unity;
using NextGenSoftware.Holochain.HoloNET.Client.Core;
using UnityEngine;
using TMPro;
using Newtonsoft.Json;
using System.Threading.Tasks;

public class OASISAvatarManager : MonoBehaviour
{
    ProfileManager ProfileManager { get; set; }  //If the ProfileManager is going to contain additional
 business logic not contained in the providers then use this.
    public GameObject ProfileUsername;
    public GameObject ProfileFullName;
    public GameObject ProfileDOB;
    public GameObject ProfileEmail;
    public GameObject ProfileAddress;
    public GameObject ProfileKarma;
    public GameObject ProfileLevel;

    async Task Start()
    {
    	/*
    	// Inject in the HoloOASIS Storage Provider (this could be moved to a config file later so the 
        // providers can be sweapped without having to re-compile.
        ProfileManager = new ProfileManager(new HoloOASIS("ws://localhost:8888"));
        ProfileManager.OnProfileManagerError += ProfileManager_OnProfileManagerError;
        ProfileManager.OASISStorageProvider.OnStorageProviderError += OASISStorageProvider_OnStorageProviderError;
	
        await LoadProfile();
	*/
	
        HoloNETClient holoNETClient = new HoloNETClient("ws://localhost:8888");
        holoNETClient.OnZomeFunctionCallBack += HoloNETClient_OnZomeFunctionCallBack;
        holoNETClient.OnConnected += HoloNETClient_OnConnected;
        holoNETClient.OnError += HoloNETClient_OnError;
        holoNETClient.OnDataReceived += HoloNETClient_OnDataReceived;

        await holoNETClient.Connect();
        await holoNETClient.CallZomeFunctionAsync("test-instance", "our_world_core", "load_profile", new { address = "QmVtt5dEZEyTUioyh59XfFc3KWuaifK92Mc2KTXGauSbS9" });
    }

    private void HoloNETClient_OnDataReceived(object sender, DataReceivedEventArgs e)
    {
        Debug.Log(string.Concat("Data Received: EndPoint: ", e.EndPoint, "RawJSONData: ", e.RawJSONData));
    }

    private void HoloNETClient_OnError(object sender, HoloNETErrorEventArgs e)
    {
        Debug.Log(string.Concat("Error Occurred. Resason: ", e.Reason, ", EndPoint: ", e.EndPoint, ", Details: ", e.ErrorDetails.ToString()));
    }

    private void HoloNETClient_OnConnected(object sender, ConnectedEventArgs e)
    {
        Debug.Log("Connected to Holochain Conductor: " + e.EndPoint);
    }

    private void HoloNETClient_OnZomeFunctionCallBack(object sender, ZomeFunctionCallBackEventArgs e)
    {
        Debug.Log(string.Concat("ZomeFunction CallBack: EndPoint: ", e.EndPoint, ", Id: ", e.Id, ", Instance: ", e.Instance, ", Zome: ", e.Zome, ", ZomeFunction: ", e.ZomeFunction, ", Data: ", e.ZomeReturnData, ", Raw Zome Return Data: ", e.RawZomeReturnData, ", Raw JSON Data: ", e.RawJSONData, ", IsCallSuccessful: ", e.IsCallSuccessful ? "true" : "false"));

        Profile profile = JsonConvert.DeserializeObject<Profile>(string.Concat("{", e.ZomeReturnData, "}"));

        if (profile != null)
        {
            (ProfileFullName.GetComponent<TextMeshProUGUI>()).text = string.Concat(profile.Title, " ", profile.FirstName, " ", profile.LastName);
            (ProfileUsername.GetComponent<TextMeshProUGUI>()).text = profile.Username;
            (ProfileDOB.GetComponent<TextMeshProUGUI>()).text = profile.DOB;
            (ProfileEmail.GetComponent<TextMeshProUGUI>()).text = profile.Email;
            //(ProfileAddress.GetComponent<TextMeshProUGUI>()).text = profile.PlayerAddress;
            (ProfileKarma.GetComponent<TextMeshProUGUI>()).text = profile.Karma.ToString();
            (ProfileLevel.GetComponent<TextMeshProUGUI>()).text = profile.Level.ToString();
        }
    }

    /*
    private async Task LoadProfile()
    {
        //StorageProvider = new HoloOASIS("ws://localhost:8888");

        //IProfile profile = await ProfileManager.LoadProfileAsync("dellams", "1234");
        IProfile profile = await ProfileManager.LoadProfileAsync("QmR6A1gkSmCsxnbDF7V9Eswnd4Kw9SWhuf8r4R643eDshg");

        if (profile != null)
        {
            (ProfileFullName.GetComponent<TextMeshProUGUI>()).text = string.Concat(profile.Title, " ", profile.FirstName, " ", profile.LastName);
            (ProfileUsername.GetComponent<TextMeshProUGUI>()).text = profile.Username;
            (ProfileDOB.GetComponent<TextMeshProUGUI>()).text = profile.DOB;
            (ProfileEmail.GetComponent<TextMeshProUGUI>()).text = profile.Email;
            //(ProfileAddress.GetComponent<TextMeshProUGUI>()).text = profile.PlayerAddress;
            (ProfileKarma.GetComponent<TextMeshProUGUI>()).text = profile.Karma.ToString();
            (ProfileLevel.GetComponent<TextMeshProUGUI>()).text = profile.Level.ToString();
        }
    }

    private void OASISStorageProvider_OnStorageProviderError(object sender, ProfileManagerErrorEventArgs e)
    {
        Debug.Log("Error occurred in the OASIS Storage Provider: " + e.Reason + ", Error Details: " + e.ErrorDetails);
    }

    private void ProfileManager_OnProfileManagerError(object sender, ProfileManagerErrorEventArgs e)
    {
        Debug.Log("Error occurred in the OASIS Profile Manager: " + e.Reason + ", Error Details: " + e.ErrorDetails);
    }
    */

    // Update is called once per frame
    void Update ()
    {
		
    }
}
````

This is how other Unity developers would connect to Holochain using HoloNETClient, because they may not be using the OASIS API. 

Of course if they wanted use the OASIS API then the first code listing is how it would be done.


### Events

### Methods

### Properties

**More to come soon...**

## Why this is important & vital to the holochain community

This is really vital and important to the wonderful holochain community because it will open the doors to the massive .NET, Unity and Enterprise sectors bringing the flood of devs, resources and exposure we all really want holochain to see... :)

So I hope now this has been split out into it's own independent repo and been officially handed over to the holochain open source community others can now jump in and get involved...


## What's Next? 

### Unity Asset

We plan to create a Unity Asset making it easier for other .NET & Unity devs to get involved with Holochain and get building hApps... 

We will release this soon...

In the meantime people can make use of this NuGet package.

### .NET HDK Low Code Generator

We can then get back to the .NET HDK Low Code Generator (will migrate this [repo](https://github.com/NextGenSoftwareUK/OASIS/tree/master/NextGenSoftware.Holochain.HoloNET.HDK.Core) over to here soon...), this uses HoloNET to call into the dynamically generated rust and c# code. The rust code acts as a DAL (Data Access Layer) and the C# code acts as the BLL (Business Logic Layer). The generated C# code wraps around calls to HoloNET. This code has also already been written and is working with the previous version of Holochain (Redux).

This also allows devs to make use of all the libraries and resources available to them in Rust, .NET & Unity! 😊

So it will not take long to get this working with RSM (we just need to create the RSM CRUD templates for it to use).

Then, we can add the WASM compilation option to allow it to directly generate the .NET code to WASM so it can be used directly with the conductor so it will not even need the rust code at all then! :)

All of this helps bring yet more C# devs to Holochain who do not have time to learn Rust... :)

### Restore Holochain Support For The OASIS API

Now HoloNET is working again, we can add support for the OASIS API, which will then support Holochain as well as allow bridging to other Blockchains, DB's etc such as Ethereum, EOS, Solana, MongoDB, SQLLite, Neo4j, ThreeFold, ActivityPub, SOLID, IPFS, etc...

We can now complete HOLOOASIS provider meaning we can bridge holochain to all WEB2 (dbs, clouds, etc) and WEB3 blockchains etc giving a easy migration path to holochain. 

Read more here: \
https://github.com/NextGenSoftwareUK/OASIS

### WEB5 STAR Omniverse Interoperable Metaverse Low Code Generator

It also allows the STAR Omniverse Interoperable Metaverse Low Code Generator to dynamically generate rust and c# code allowing people to focus on their idea rather than the lower level implementations and allow them to build metaverse experiences on top of holochain. 

The back-end is very close to completion and the front-end is in progress... :)

This is an evolution of the .NET HDK Low Code Generator so works the same way in that is generates dynamic rust and c# code, except it now also generates moons, planets, stars, galaxies, universes, etc and allows them to run across any blockchain, web2 cloud/db, IPFS, Holochain, etc. Everything that the OASIS API supports. STAR integrates both the .NET HDK (containing HoloNET) as well as the OASIS API and then expresses it in a cyberspace ontology and soooooo much more! ;-) It also allows other metaverses to be integrated in the Open Omniverse, which is the game of and simulation of life...

Read more here: \
https://oasisomniverse.one/single-post/announcing-star-odk-hdk-cosmic \
https://github.com/NextGenSoftwareUK/OASIS#web5-star-odk

For all of the above you can find more info on the OASIS API main repo as well as the Our World site & blogs:

https://oasisomniverse.one \
https://github.com/NextGenSoftwareUK/OASIS


## Donations Welcome! Thank you!

**HoloNET is totally free and Open Sourced to be used anyway you wish as long as we are credited. If you find it helpful, we would REALLY appreciate a donation to our crowd funding page, because this is our full-time job and so have no other income and will help keep us alive so we can continue to improve it for you all (as well as the WEB4 OASIS API, .NET HDK Low Code Generator & WEB5 STAR ODK Ominverse Interoperable Metaverse Low Code Generator), thank you! :)**

**https://www.gofundme.com/ourworldthegame**

You can alternatively buy some virtual land NFT's (OLAND's) for Our World from our NFT store here:
https://opensea.io/collection/theoasisandourworld

<a name="get-involved"></a>
## Do You Want To Get Involved?

We are always looking for people to jump in and get involved, you do not need to be an existing coder, we can help you with that... you just need a willingness to learn and to have an open heart, we are always more interested with what is in your heart rather than your head! ;-)

The whole world is the Our World team, hence the name... ;-) It is not our project; it is all of humanities...

We also offer FREE training and apprenticeship program with the NextGen Developer Training Programmes.  We will teach you all we know over time and you get to work on this real live commercial codebase rather than wasting time working on throw away dummy apps as most training offers. No previous skills/experience required and is open to everyone, but especially for all disadvantaged people including special needs, homeless, unemployed, prison inmates, kids on the streets etc. We want to help the people the world has forgotten and for people who have stopped believing in themselves, we **BELIEVE IN YOU** and in time you will again too. Everyone has a gift for the world, and we will help you find yours… Find out more by checking out the links below:

<a href="https://c8119036-8b0a-4498-ab07-331841f19b4b.filesusr.com/ugd/4280d8_ad8787bd42b1471bae73003bfbf111f7.pdf">NextGen Developer Training Programme</a><br>
<a href="https://c8119036-8b0a-4498-ab07-331841f19b4b.filesusr.com/ugd/4280d8_999d98ba615e4fa6ab4383a415ee24c5.pdf">NextGen Junior Developer Training Programme</a>

We are looking for Web Devs (with any of these: react, angular, vue, js, html, css), Unity Devs & C# Devs.

If anyone is interested in developing this game/platform, then we would LOVE to hear from you! 😊 There will be opportunities for people to own shares and/or cryptocurrency (as well as other unique perks such as premium locations in both the geolocation and VR versions, personal or business service spotlights, free lifetime access to all premium paid services, massive karma points (allowing your avatar to progress to more advanced stages in the game unlocking new exciting quests, areas to explore & new special abilities/superpowers) plus lots more!) based on the input they are willing to provide.  

Thank you and we hope we find interest from people to join us on this exciting incredible journey.

**Want to make a difference in the world?**

**What will be your legacy?**

**Ready to be a hero?**

If the answer is YES, then please [proceed to here](https://github.com/NextGenSoftwareUK/OASIS/wiki/So-You-Want-To-Get-Involved%3F-Ready-To-Be-A-Hero%3F)...


The Future Is Bright, \
The Future Is Holochain...

In Love, Light & Hope, \
The Our World Tribe.

**Our World Smartphone AR Prototype**

https://github.com/NextGenSoftwareUK/Our-World-Smartphone-Prototype-AR

**Sites**

https://oasisomniverse.one \
https://oasisplatform.world \
https://api.oasisplatform.world \
https://opensea.io/collection/theoasisandourworld \
http://www.nextgensoftware.co.uk \
http://www.yoga4autism.com \
https://www.thejusticeleagueaccademy.icu 

**Social**

|Type  |Link  |
|--|--|
|Facebook| http://www.facebook.com/ourworldthegame  |
|Twitter HoloNET | https://twitter.com/H0L0NET|
|Twitter Our World | http://www.twitter.com/ourworldthegame |
|YouTube| https://www.youtube.com/channel/UC0_O4RwdY3lq1m3-K-njUxA | 
|Discord| https://discord.gg/q9gMKU6 |
|Hylo| https://www.hylo.com/c/ourworld |
|Telegram| https://t.me/ourworldthegamechat (General Chat) |
|| https://t.me/ourworldthegame (Announcements) |
|| https://t.me/ourworldtechupdate (Tech Updates) |
|| https://t.me/oasisapihackalong (OASIS API Weekly Hackalongs) | 

**Blog/Forum**

[Blog](https://oasisomniverse.one/blog) \
[Forum](https://oasisomniverse.one/forum)

**Misc**

[The POWER Of The OASIS API](https://drive.google.com/file/d/1nnhGpXcprr6kota1Y85HDDKsBfJHN6sn/view?usp=sharing) \
[Dev Plan/Roadmap](https://drive.google.com/file/d/1QPgnb39fsoXqcQx_YejdIhhoPbmSuTnF/view?usp=sharing) \
[Join The Our World Tribe (Dev Requirements](https://drive.google.com/file/d/1b_G08UTALUg4H3jPlBdElZAFvyRcVKj1/view) \
[Mission/Summary](https://drive.google.com/file/d/12pCk20iLw_uA1yIfojcP6WwvyOT4WRiO/view?usp=sharing) \
[OASIS API & SEEDS API Integration Proposal](https://drive.google.com/file/d/1G8jJ2aMFU9lObddgHJVwcOKRZlpz12xJ/view?usp=sharing) \
[Our World & Game Of SEEDS Proposal](https://drive.google.com/file/d/1tFSK54mHxuUP1Z1Zc7p3ZxK5gQpoUjKW/view?usp=sharing) \
[SEEDS Campaign Proposal](https://drive.google.com/file/d/1_UFi37UvDPaqW6g8WGJ7SyBPpbSXLfUV/view?usp=sharing) \
[Holochain Forum](https://forum.holochain.org/c/projects/our-world)

**NextGen Developer Training  Programmes**

[NextGen Developer Training Programme](https://docs.wixstatic.com/ugd/4280d8_ad8787bd42b1471bae73003bfbf111f7.pdf) \
[Junior NextGen Developer Training Programme](https://docs.wixstatic.com/ugd/4280d8_999d98ba615e4fa6ab4383a415ee24c5.pdf)

**Business Plan**

[Executive Summary](https://docs.wixstatic.com/ugd/4280d8_8b62b661334c43af8e4476d1a1b2afcb.pdf) \
[Business Plan Summary](https://docs.wixstatic.com/ugd/4280d8_9f8ed61eaf904905a6f94fcebf8650ef.pdf) \
[Business Plan Detailed](https://docs.wixstatic.com/ugd/4280d8_cb55d40e7e1b457c879383561e051fff.pdf) \
[Financials](https://docs.wixstatic.com/ugd/4280d8_698b48f342804534ac73829628799d33.xlsx?dn=NextGen%20Software%20Financials.xlsx) \
[Pitch Deck](https://d4de5c45-0ca1-451c-86a7-ce397b9225cd.filesusr.com/ugd/4280d8_50d17252aa3247eaae80013d0e0bf70d.pptx?dn=NextGen%20Software%20PitchDeck%20Lite.pptx)

**Funding**

**https://www.gofundme.com/ourworldthegame** \
**https://www.patreon.com/davidellams** \

**Key Videos**

[Our World Introduction](https://www.youtube.com/watch?v=wdYa5wQUfrg)  
[OASIS API DEMO SESSION 1 (Overview, Avatar & Karma API)](https://www.youtube.com/watch?v=Zy2QyoYwOAI&t=1072s)  
[OASIS API DEMO With David Ellams (James Halliday)](https://www.youtube.com/watch?v=DB75ldfPzlg&t=7s) \
[Latest preview for the Our World AR Geolocation game](https://www.youtube.com/watch?v=KtaGUxNQu4o&t=11s) \
[Latest prototype for the Our World Smartphone version... :)](https://www.youtube.com/watch?v=2oY4_LZBW4M) \
[Founders Introduction To Our World May 2017 (Remastered Nov 2017)](https://www.youtube.com/watch?v=SB97mvzJiRg&t=1s)  
[Our World Smartphone Prototype AR Mode Part 1](https://www.youtube.com/watch?v=rvNJ6poMduo)  
[Our World Smartphone Prototype AR Mode Part 2](https://www.youtube.com/watch?v=zyVmciqD9rs)  
[Our World - Smartphone Version Prototype In AR Mode](https://www.youtube.com/watch?v=3KIW3wlkUs0)  
[Our World Smartphone Version Preview](https://www.youtube.com/watch?v=U1IEfQQQeLc&t=1s)  
[Games Without Borders Ep 03 ft David Ellams from Our World](https://www.youtube.com/watch?v=3VFp5ltvPEM&t=611s)  
[AWAKEN DREAM SYNERGY DREAM # 19 Our World & The OASIS API By David Ellams - (Presentation Only)](https://www.youtube.com/watch?v=2ntJCTEihnw&t=1s)  
[Interview Between Moving On TV & Our World Founder David Ellams - Part 1](https://www.youtube.com/watch?v=kqTNINBFNV4&t=1s)  
[Interview Between Moving On TV & Our World Founder David Ellams - Part 2](https://www.youtube.com/watch?v=HxZixdkc-Ns&t=1s)  
[Our World Interviews With David Atkinson, Commercial Director of Holochain – Part 1](https://www.youtube.com/watch?v=UICajpltv1Y)  
[Our World Interviews With David Atkinson, Commercial Director of Holochain – Part 2](https://www.youtube.com/watch?v=SsNsEDPglos)  
[ThreeFold, Our World, Protocol Love, Soulfie API Meeting](https://www.youtube.com/watch?v=H5JJyLxGFe0)  

## Contribute

Holochain & HoloNET are open source projects.  Just like with Holochain we at HoloNET welcome all sorts of participation and are actively working on increasing surface areas to accept it.  Please see our [contribution guidelines](/CONTRIBUTING.md) for our general practices and protocols on participating in the community, as well as specific expectations around things like code formatting, testing practices, continuous integration, etc.

* Connect with us on [Discord](https://discord.gg/k55DS5dmPH)

## License

 [![License: CAL 1.0](https://img.shields.io/badge/License-CAL%201.0-blue.svg)](https://github.com/holochain/cryptographic-autonomy-license)

Copyright (C) 2020-2024, Holochain Foundation

This program is free software: you can redistribute it and/or modify it under the terms of the license
provided in the LICENSE file (CAL-1.0).  This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR
PURPOSE.
