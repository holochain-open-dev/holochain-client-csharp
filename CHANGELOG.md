# Changelog

## v4.6.7 - 2027-01-01 (Holochain 0.7.3, safer start and install, faster replies)

HoloNET supports Holochain 0.7.3, 0.7.1 and 0.7.0. The Embedded packages bundle 0.7.1 and 0.7.0, as before. For 0.7.3, set `HolochainConductorVersion = "0.7.3"` and HoloNET downloads it, or run your own conductor. Going back from 0.7.3 to an earlier Holochain with the same conductor data has not been tested, so keep a copy of that data before you move up. HyperNET is tested on 0.7.1 and 0.7.0, not yet on 0.7.3.

### Upgrading from 4.6.6

- **Update every HoloNET package to 4.6.7 together.** The NextGenSoftware libraries move to 2.0.6.
- **Existing code still compiles and runs.** Nothing public was removed. Settings that never did anything are marked obsolete.
- **Three defaults changed:** the one-call install keeps an app that is already installed, `LogToFile` is off, and a request with no answer ends with an error after 60 seconds (15 minutes for an install).
- **Rebuild your app to get the new install default.** An app compiled against 4.6.6 or earlier keeps the old one, which removes and reinstalls the hApp.

### Client

- **New: Holochain 0.7.3.** Its downloads are checked against known SHA-256 hashes, and the live tests run on it.
- **Changed default:** the one-call install methods now keep an app that is already installed (and its agent). Pass `uninstallhAppIfAlreadyInstalled: true` to get the old reinstall behaviour.
- Fixed: disconnecting a client that shares an already running conductor no longer stops it.
- Fixed: a second connect call, or a failed one, no longer leaves the client stuck as "already connecting".
- Fixed: admin calls, app calls and the wait for zome calls now end with an error after `NetworkConfig.RequestTimeoutS` (60 seconds by default; 15 times that for installs) instead of waiting for ever.
- Fixed: records kept for each request are removed once it is answered, times out or the connection closes.
- Changed: logs record the size of messages, signals and returned entries, not their contents.
- Fixed: a HoloNETDNA file that cannot be read is reported in a warning (and `HoloNETDNAManager.LoadError`) instead of being ignored silently.
- Fixed: a cached zome result is only returned for the same id, zome, function and arguments, and errors are not cached.
- Changed: `HoloNETDNA.LogToFile` is now false by default. Writing every line to one locked file slowed busy apps; set it to true to get the log file.
- Fixed: decoding a returned entry took time and memory that grew with the square of its size.
- New: `DecodeRecords` decodes records that a zome function returns inside its own type, such as a page of records with a cursor.
- New: when an established connection drops, HoloNET connects again (and signs in again) up to `WebSocket.Config.ReconnectionAttempts` times (5), waiting `ReconnectionIntervalSeconds` (5) before each try. These settings had no effect before. `IsReconnecting` (also on `IHoloNETClientBase`) shows when it is happening, `Disconnect` stops it, and 0 attempts turns it off. Calls that were waiting when the connection dropped still end with an error.
- Fixed: a sign-in token that Holochain refuses is always reported as an error. Before, a refusal that took longer than 25 ms was reported as connected.
- The Holochain conductor is started directly with an argument list on every system, not through a command shell.
- Fixed: a conductor reply that is empty, or of a type HoloNET does not know, is now reported as an error. Before, it could be treated as the result of a zome call.
- Faster: each reply is decoded once, and lists of records no longer raise and catch an exception inside. Log text is only built when that log level is on.
- Changed: `SignalDataAsString`, `Record.BytesString` and the raw data text properties are made the first time they are read, instead of for every message.
- Removed: the YamlDotNet package, which HoloNET did not use. Its version 13.7.1 has a known security fault. If your own code uses YamlDotNet only because HoloNET brought it in, reference version 18.1.2 or later yourself.
- Obsolete: `HoloNETDNA.Kitsune2Config`, `QUICConfig`, `KeystoreConfig`, `WASMConfig` and `CacheConfig`. Nothing ever read them, so setting them has no effect. Code that uses them still compiles, files that contain them still load, and they are no longer written to the HoloNETDNA file.

### ORM

- Fixed: saving with your own params object no longer throws when HoloNET adds the audit fields.
- Fixed: lists, removals and deletes follow an entry that has been updated more than once in generated hApps.
- Fixed: the blocking calls no longer deadlock an app with a user interface.
- Fixed: the `build.sh` of a generated hApp works with Rust 1.96 and later. To fix a hApp you generated earlier, add `-C link-arg=--allow-undefined` to `RUSTFLAGS` in its `build.sh`. Rebuilding can change the hApp's DNA hash. A changed hash is a separate network, without the existing data.
- Fixed: a newly generated hApp builds again. Its `Cargo.toml` files now keep Holochain's own crates on the same version as `hdk`. After Holochain 0.7.3 came out, Cargo chose newer ones that do not build with it. A hApp you generated earlier is not affected while it keeps its `Cargo.lock` from before then. Otherwise, add the same crate versions to its `Cargo.toml` files.
- Changed: the blocking calls throw the original exception, not an `AggregateException` around it.
- Fixed: a change to a field, including clearing it, is noticed and saved.
- New: entries and collections can be disposed. Closing one releases the client it shares, and leaves it running for the others.

### Templates

- Fixed: the Unity starter lists the NextGenSoftware library versions that HoloNET 4.6.7 needs (2.0.6, was 2.0.4).

## v4.6.6 - 2026-12-14 (HyperNET: tested end to end)

Improvements to HyperNET. Nothing else in HoloNET changed. HoloNET supports Holochain 0.7.1 and 0.7.0, as before.

### Upgrading from 4.6.5

- **Update every HoloNET package to 4.6.6 together.** The NextGenSoftware libraries stay at 2.0.5.
- **No code changes are needed.** Nothing public was removed or changed.

### HyperNET

- **Tests:** HyperNET now has unit tests, integration tests and a test harness. The integration tests and the harness run real Holochain 0.7.1 conductors, with a network per zone: agents find each other, message each other and move between zones. A CI workflow runs all three.
- **Fixed: leaving a zone.** If the leave call fails or times out, `HyperNETSession.LeaveAsync` now reports it and still lets go of the session, instead of throwing and leaving the session half closed. `HyperNETZonedSession` closes every zone network it opened even when one leave fails.
- **Fixed: restoring the netstandard2.1 target.** When the HoloNET ORM source is not checked out next to HyperNET, the ORM package it references is now pinned to a published 4.6.x version, so the package restores.

## v4.6.5 - 2026-12-09 (HyperNET: a network per zone)

Improvements to HyperNET. Nothing else in HoloNET changed. HoloNET supports Holochain 0.7.1 and 0.7.0, as before.

### Upgrading from 4.6.4

- **Update every HoloNET package to 4.6.5 together.** The NextGenSoftware libraries stay at 2.0.5.
- **No code changes are needed.** Nothing public was removed or changed; the new types are optional.

### HyperNET

- **New: `HyperNETZoneNetworks`.** Each zone can be its own Holochain network: the hApp installed again with the zone as its network seed, under the same agent key. Each agent then only gossips with and stores for its own zone, so its traffic stays the same as the world grows. A zone that was left is closed after `KeepAfterLeaving` (30 s by default).
- **New: `HyperNETZonedSession`.** Moves between zone networks: `PrepareZoneAsync` opens and joins the next zone ahead of time, `ChangeZoneAsync` switches at once, and for a short handover updates go to both zones so nobody at the border misses any. Opening a zone network for the first time can take tens of seconds on some Holochain networks, so prepare neighbouring zones early (for example while loading).
- **New: `HyperNETSession.Greet`.** Introduces agents known to be in the zone some other way, such as from the network's agent list.
- **New: `HoloHashes`.** Builds agent public keys (with their location bytes) from raw keys and from conductor agent infos.
- **Tests:** new unit tests for zones and hashes.

## v4.6.4 - 2026-12-08 (HyperNET: verified senders, steadier zones)

Improvements to HyperNET. Nothing else in HoloNET changed. HoloNET supports Holochain 0.7.1 and 0.7.0, as before.

### Upgrading from 4.6.3

- **Update every HoloNET package to 4.6.4 together.** All HoloNET packages are released at one version and depend on each other at that version. The NextGenSoftware libraries stay at 2.0.5.
- **No code changes are needed.** Nothing public was removed or changed; HyperNET only gains new options.
- **On Holochain 0.7.1, set `HyperNETOptions.Transport = HyperNETTransport.DirectSignals`.** It is recommended there. The default stays `ZomeSignals`, which also works on 0.7.0.

### HyperNET

- **New: `HyperNETOptions.Transport`.** `HyperNETTransport.DirectSignals` (Holochain 0.7.1) sends each packet as a direct signal, signed by the sender's conductor and checked by the receiver's, so every packet uses the sender's verified identity. It is faster too. `ZomeSignals` stays the default and works on 0.7.0.
- **Fixed:** a player whose machine crashed could reappear in the zone list.
- **Fixed:** a late, older position could replace a newer one.
- **Fixed:** one player with a slow connection could hold up a sender's updates to everyone else.
- **Changed:** far updates go to at most `HyperNETOptions.MaxFarPeers` players (16 by default) at a time, taking turns. Heartbeats go only to players who haven't had anything else recently. Players who join together introduce each other directly.
- **Tests:** 13 new unit tests for the session.

## v4.6.3 - 2026-12-08 (parallel calls, connecting to a new address, a hApp for each Holochain version)

Fixes for apps that make several calls at once, move a client from one conductor to another, or run Holochain 0.7.0. HoloNET supports Holochain 0.7.1 and 0.7.0, as before. Nothing public was removed or changed, so for most apps upgrading is only a package update.

### Upgrading from 4.6.2

- **Update every HoloNET package to 4.6.3 together.** All HoloNET packages are released at one version and depend on each other at that version.
- **HoloNET 4.6.3 needs the NextGenSoftware libraries 2.0.5**, which NuGet installs with it. If your project references `NextGenSoftware.WebSocket` (or another NextGenSoftware library) directly, update it to 2.0.5 too. The connection fixes below are split between `NextGenSoftware.WebSocket` and the HoloNET Client, and only work with both.
- **No code changes are needed.** Every public type and member of 4.6.2 is still there, on every target framework (checked with Microsoft's ApiCompat tool against the published 4.6.2 packages). Classes that derive from the HoloNET clients still compile.
- **Two things behave differently, both on purpose:**
  - `ConnectAsync()` with no address now connects to the last address the client used, unless you changed the addresses in `HoloNETDNA` since. It used to always use the `HoloNETDNA` address.
  - A zome call on a connection the conductor cut now tries to reconnect, as a call on any closed connection does. If the conductor is still down, the error says the connection failed and names the address, where it used to say "Not connected to the Holochain conductor".
- **If you use Holochain 0.7.0:** use a package ending in `.Holochain070` (or `.Embedded` with `HoloNETDNA.EmbeddedHolochainVersion` set to 0.7.0). If you use the HoloNET API with a 0.7.0 conductor from any other package, install the OASIS hApp built for 0.7.0 yourself (see the last fix below).

### Fixed

- **Calls made at the same time on one client could fail or never finish.** The client kept track of its requests in collections that were not safe to use from several threads, so parallel calls could throw "Operations that change non-concurrent collections must have exclusive access" or lose an answer. Request tracking is now thread-safe, on the app and admin clients.
- **Connecting a client to a different conductor went back to the first one.** After `DisconnectAsync`, `ConnectAsync` with another address silently used the address of the first connection (fixed in NextGenSoftware.WebSocket 2.0.5). A client that reconnects after a dropped connection now goes back to the address it was using.
- **`DisconnectAsync` threw if the conductor cut the connection while the client was closing it**, for example because the conductor was being stopped. The client now reports that it is disconnected and can connect again (fixed in NextGenSoftware.WebSocket 2.0.5).
- **The packages for Holochain 0.7.0 only contained the OASIS hApp built for 0.7.1.** A hApp is built for one Holochain version. On a 0.7.0 conductor, signals between agents, which HyperNET and the API's change notifications use, did not arrive with the 0.7.1 build and do arrive with the 0.7.0 build. The `.Holochain070` packages of the HoloNET API and HoloNET Manager now contain the 0.7.0 build, and the release check fails if any package holds the wrong one. The other API and Manager packages contain the 0.7.1 build (the other libraries contain no hApp). To run those with a 0.7.0 conductor, use `oasis-holochain-0.7.0.happ` from the [OASIS hApp release](https://github.com/NextGenSoftwareUK/OASIS-Holochain-hApp/releases/tag/holochain-0.7.1-hypernet). We checked that 4.6.2 is affected; earlier versions packed the hApp the same way.
- **New projects from the templates used an older HoloNET.** In the 4.6.2 template pack, 25 templates created projects on HoloNET 4.6.0 and 20 on 4.6.1, because each release only updated the templates that were on the version before it. Every template now creates projects on the version of the template pack (4.6.3), and the release check fails if one does not. If you created a project with the 4.6.2 templates, update its HoloNET packages to 4.6.3.
- **`DumpNetworkStatsAsync` left `NetworkStats` empty.** Holochain 0.7 puts the figures under `transport_stats`. They are now read from there, on the admin and app clients.

### Docs

- The HyperNET guide now says that a player's network traffic also grows with the number of players in the same zone, not only with how often they send.
- [Packages](docs/packages.md) now lists which OASIS hApp build each package contains.

### Release notes on NuGet

- The NuGet release notes of the 4.6.2 library packages showed the 4.6.1 changes under a 4.6.2 heading, so they did not say what 4.6.2 changed (its new templates; see v4.6.2 below). From this release, every package's NuGet release notes are this changelog section, and the release check fails if a package's notes differ from it.

### Tested

On the code in this release: the client test suite (1,763 tests) on Windows, the live tests against real conductors on Holochain 0.7.1 (45/45) and 0.7.0 (45/45), the automatic conductor download on Windows, Linux x64 and arm64, and macOS Intel and Apple Silicon, and all 77 packages installed, built and run in new apps, with the template pack installed, used and uninstalled.

## v4.6.2 - 2026-11-25

**Known issues, found after release (fixed in 4.6.3):**

- The `.Holochain070` packages of the HoloNET API and Manager contain the OASIS hApp built for Holochain 0.7.1, so signals between agents do not arrive on a 0.7.0 conductor (found 7 December 2026).
- The templates create projects on HoloNET 4.6.0 (25 templates) or 4.6.1 (20 templates), not 4.6.2 (found 8 December 2026).
- The NuGet release notes of the library packages show the 4.6.1 changes under a 4.6.2 heading.

More `dotnet new` templates: every common .NET app, library and test project type now has a HoloNET template (45 in all), generated from the standard .NET templates by `templates/build_templates.py`.

- **Web and services:** `holonet-web` (ASP.NET Core Empty), `holonet-webapiaot` (Web API, Native AOT), `holonet-signalr` (a hub that gives browsers a live connection to Holochain), `holonet-mcpserver` (an MCP server, so AI clients such as Claude can use Holochain), `holonet-nativeaot` (Native AOT console), `holonet-orleans` (a grain that wraps HoloNET), `holonet-terminalgui` (a Terminal.Gui app) and `holonet-aspire` (an Aspire AppHost plus a HoloNET service).
- **Desktop and mobile:** `holonet-avalonia-mvvm`, `holonet-avalonia-xplat` (desktop, browser, Android and iOS heads sharing one view) `holonet-androidwear` (Wear OS) and `holonet-maccatalyst`. The Mac Catalyst template is created and restored here but not compiled by us (it needs a Mac).
- **Browser:** `holonet-opensilver` (OpenSilver: Silverlight-style XAML running in the browser, with a desktop simulator).
- **Games:** `holonet-godot` (a Godot 4 C# project).
- **Libraries:** WPF, Windows Forms, Razor (a `<HoloNETPanel />` component), MAUI, Android, iOS and Mac Catalyst class libraries, and WPF user control and Windows Forms control libraries.
- **Tests:** `holonet-mstest` and `holonet-nunit`, alongside `holonet-xunit`.
- **Fixed: templates installed from the NuGet package had no `.gitignore`.** NuGet leaves out dot-files by default; the pack now includes them (`NoDefaultExcludes`), which also keeps `holonet-mcpserver`'s `.mcp/server.json`.
- Each new template's README says how to run it (for example how to add the MCP server to Claude, or how to publish the native executable), and `templates/test_templates.py` builds and run-checks them.

## v4.6.1 - 2026-11-17

- Reuse the persisted app-bound WebSocket listener when reconnecting. If none exists, create a listener bound to that app on loopback.
- Fix the Holochain 0.7.1 coordinator-update request encoding.
- Add bounded diagnostics for managed Linux conductor startup.

## v4.6.0 - 2026-11-01

Every HoloNET package is now released together at one version, in four conductor variants, with project templates.

- **HoloNET downloads the conductor for you (`HoloNETDNA.AutoDownloadConductor`, on by default).** When no conductor is installed, the Client downloads the official `holochain` and `hc` for the computer's OS and CPU (Windows x64, Linux x64/arm64, macOS Intel/Apple Silicon) from Holochain's stable releases, checks them against a pinned SHA-256 (`scripts/update_conductor_hashes.py` builds the table; releases newer than the table use the digest GitHub publishes) and caches them in `%APPDATA%/NextGenSoftware/HoloNET/<version>/` (`HOLONET_CONDUCTOR_FOLDER` overrides it). New settings: `AutoDownloadConductor`, `HolochainConductorVersion`, `AllowUnverifiedConductorDownload`. The conductor now starts without PowerShell on Linux and macOS, so the plain Client works there, and in containers. Embedded packages stay for offline use, and there are now offline Embedded packages for every system: Linux x64/arm64 (`.Embedded.LinuxX64`, `.Embedded.LinuxArm64`) and macOS Intel/Apple Silicon (`.Embedded.MacX64`, `.Embedded.MacArm64`), each with both Holochain versions or `.Holochain071` / `.Holochain070`, for the Client, ORM, HyperNET and API (48 new packages, 77 in all). The conductors are downloaded and SHA-256 checked at pack time, one system per package, so no package is bigger than the Windows one; CI proves each on a real Linux and macOS machine. A CI job proves it on Ubuntu, macOS and Windows. See `docs/conductor.md`.
- **A conductor that already has the app installed no longer fails the first run.** The conductor enables the app before its cells have started, so signing
  credentials could answer `CellNotRunning`; the admin client now asks again for a few seconds. HoloNETAPI also stops the conductor it started when the app exits
  (it used to outlive the app, and the next run attached to it).
- **Android and iOS templates use the Holochain runtime on the phone.** `holonet-android`, `holonet-maui`, `holonet-maui-blazor` and `holonet-uno` start the shared Holochain Service Runtime (falling back to a conductor built into the app) and sign zome calls through it; the libraries (`oasis-holochain-0.7-v1.1.0`) download on the first build. `holonet-ios`, `holonet-maui`, `holonet-maui-blazor` and `holonet-uno` can link the iOS conductor bridge (`oasis-holochain-0.7-v1.1.0`). Ready to test: not yet run on a physical phone, and the iOS wrapper is not compiled on a Mac yet. `HoloNETAPI.UseAppClientAsync` lets the API use an app connection with no admin access.
- **Unity starter works.** `Assets/packages.config` lists the whole dependency closure (NuGetForUnity restores only what is listed), and `templates/test_unity.py`
  restores the packages, compiles and runs the demo in a real Unity 2022.3 editor.
- **28 library packages (7 libraries x 4 variants) plus a template pack.** Client, ORM, HyperNET, HDK, Manager, API and the Test Harness each come as
  no conductor, `.Embedded` (Holochain 0.7.1 and 0.7.0), `.Embedded.Holochain071` and `.Embedded.Holochain070`. Each variant depends on the matching
  Client variant, so conductors are never duplicated. The full list is in [docs/packages.md](docs/packages.md), generated from `packages.json`.
- **`dotnet new` templates:** `NextGenSoftware.Holochain.HoloNET.Templates` adds `holonet-console`, `-worker`, `-webapi`, `-mvc`, `-razor`, `-blazor`,
  `-blazorwasm`, `-wpf`, `-winforms`, `-winui`, `-avalonia`, `-maui`, `-maui-blazor`, `-uno`, `-android`, `-ios` and `-unity`. `--HoloNET api|client|orm|hypernet`
  picks the library, `--Conductor` and `--HolochainVersion` pick the conductor. See [docs/templates.md](docs/templates.md).
- **Fixed: the Client could not be installed from NuGet.** It depended on a `Chaos.NaCl` 1.0.0 package that is not on nuget.org. The assembly is now inside the Client package.
- **HDK:** no longer includes WEB5 STAR and HoloOASIS by default. STAR 2.0.6 pulls in OASIS provider packages that depend on the same missing `Chaos.NaCl`, so a HDK with them could not be installed.
  `-p:HdkIncludeStar=true` turns them back on once those packages are fixed.
- **API:** targets .NET Standard 2.1 as well as .NET 10 (Unity). The default `oasis.happ` is now found next to the app, so `dotnet run` from the project folder works.
- **Embedded by default:** on Windows, a Client with a bundled conductor now uses it by default (`HolochainConductorMode` was `UseSystemGlobal`, which ignored it). The Manager picks the bundled conductor when there is one.
- **.NET 10:** the API, and the Blazor and WinForms templates, are on .NET 10 (the Client, ORM, HyperNET and API keep .NET Standard 2.1 for Unity).
- **One script keeps the list complete:** `python scripts/holonet_packages.py check | pack | verify-packed | smoke | verify-nuget | set-version | docs`. A public workflow
  checks the list on every push, and the publish workflows build everything from it.
- **Sandbox:** [sandbox.holonet.oasisomniverse.one](https://sandbox.holonet.oasisomniverse.one) (service in [`sandbox/`](sandbox/README.md)): try the API, Client, ORM and HyperNET from a browser.
- **Docs and learn sites:** new Templates and Packages pages, and two tutorials ([Up and running in 5 minutes](docs/learn/00-up-and-running-in-5-minutes.md), [A template for every app](docs/learn/07-a-template-for-every-app.md)).

## v4.5.1 - 2026-10-31

HoloNET Client and HyperNET 4.5.0, API 4.5.1, HDK 4.5.0. ORM and Manager are unchanged.

- **Examples.** [`examples/`](examples/README.md) has six runnable, commented examples:
  - the Client;
  - the ORM;
  - every HoloNET API feature;
  - HyperNET (three players);
  - hApp generation, including a WEB5 STAR OAPP;
  - a live web site on Holochain.

  All six run against Holochain 0.7.0 and 0.7.1 in the release tests (`scripts/run-live-tests.sh`, `PROJECTS=examples`).
  `examples/start-conductor.sh` and `.ps1` start a conductor from HoloNET's bundled binaries.
- **Documentation sites:**
  - [docs.holonet.oasisomniverse.one](https://docs.holonet.oasisomniverse.one) has every guide and the full API reference;
  - [learn.holonet.oasisomniverse.one](https://learn.holonet.oasisomniverse.one) has six step-by-step tutorials.

  Both are generated from the Markdown in this repo (`scripts/build-sites.py`).
- **Client.** The app client that `InstallEnableSignAttachAndConnectToHappAsync` creates now inherits the admin client's
  logging settings. It always logged to the console and to file with the defaults, whatever you had set.
- **HoloNET API.** `Configure(holoNETDNA)` and `UseConductor(adminUri, logToConsole)` set the conductor and logging in one line.
- **HyperNET.** `HyperNETSession.AgentPubKey` is your own key, which other players need to message or ping you.
- **Tests.** The generated-hApp test now skips, saying why, when the generated sources are missing.

## v4.5.0 - 2026-10-16

HoloNET API 4.5.0. Everything else is unchanged.

- **Per-key storage.** Each key is its own entry, so saving or loading one key costs the same however big the store is.
  `SaveAllDataAsync` writes only what changed, and keys removed from `Data` are deleted. A store saved by 4.4.2 or earlier
  (one entry) is copied over the first time 4.5 starts. `HoloNETAPIDNA.StorageMode = "SingleEntry"` keeps the old store.
- **Shared data.** `SaveSharedDataAsync`, `LoadSharedDataAsync<T>`, `SaveSharedObjectAsync`, `LoadSharedObjectAsync<T>`,
  `LoadAllSharedDataAsync`, `ListSharedKeysAsync` and `DeleteSharedDataAsync` work on a namespace every agent in the app can read and write.
- **Change notifications.** `SubscribeToChangesAsync(ns)` plus the `OnDataChanged` event (who changed what), sent as remote
  signals to the namespace's subscribers.
- **Broadcast.** `SendSignalToAllAsync(message)` reaches everyone using the API in the app.
- **Typed values.** `LoadDataAsync<int>("score")` and `SaveDataAsync("score", 9001)` cover numbers, bools, dates, Guids
  and enums, stored in the invariant culture.
- **Listing.** `ListKeysAsync()` and `ExistsAsync(key)`.
- **Sync versions** of every common call (`SaveData`, `LoadData<T>`, `DeleteData`, `SaveObject`, `LoadObject<T>`,
  `SaveSharedData`, `SendSignalToAll`, `Exists`, `ListKeys`, ...), for Unity scripts and console apps.
- Tested live on Holochain 0.7.0 and 0.7.1, with a second agent for shared data, notifications and broadcasts.

## v4.4.2 - 2026-10-16

HoloNET API 4.4.2. Everything else is unchanged.

- **HoloNET API: one-line deletes.** `DeleteDataAsync`, `DeleteObjectAsync`, `DeleteAllDataAsync` and `DeleteAllObjectsAsync`
  are safe straight after a restart (the store is loaded first, so the deleted key can't be merged back in). The API also
  remembers the hApp it was initialised with (`HoloNETAPIDNA`), so one-line calls keep using it after `ShutdownAsync` or
  a restart. Before, they silently switched back to the bundled OASIS hApp.

## v4.4.1 - 2026-10-16

HoloNET API, Manager and HDK 4.4.1. Client, ORM and HyperNET stay at 4.4.0, unchanged.

- **HDK is the full metapackage now:** HoloNET Client, ORM and HyperNET, plus WEB5 STAR 2.0.6 and HoloOASIS 2.0.6.
  STAR couldn't be installed from NuGet before, because IPFSOASIS 2.0.4 depended on `Ipfs.Http.Client` >= 0.42.0, which
  was never published. OASIS 2.0.6 fixes that: IPFSOASIS now ships its IPFS client inside the package, and Contracts,
  ArweaveOASIS and STAR.DNA (never published at 2.0.4) are now published. OASIS 2.0.6 also builds HoloOASIS against
  HoloNET 4.4.0, so STAR's hApp generation has the classes it needs. `-p:HdkIncludeStar=false` still gives a HoloNET-only HDK.
- **API and Manager bundle the current OASIS hApp,** with HyperNET. The previous bundled build predated it, so
  `HoloNETAPI.SendSignalAsync` (and HyperNET) failed with the default hApp. A live test now installs both bundled hApps
  on 0.7.0 and 0.7.1 and joins a HyperNET zone, so a stale bundled hApp can't ship again.
- **Every GitHub release has its packages attached:** each `.nupkg` plus a `.zip` of its contents, including
  v4.2.0-v4.4.0, Libraries v2.0.4 and the OASIS hApp. The OASIS `publish-holonet.yml` job's new `release_tag` input does
  this automatically.

## v4.4.0 - 2026-10-16 (Holochain 0.7.0 and 0.7.1)

Every HoloNET package is now 4.4.0: Client, ORM, API, HyperNET, Manager and HDK, including all the Embedded variants.

### hApp generation (WEB5 STAR + HoloNET ORM)
- WEB5 STAR now generates hApps that actually build on Holochain 0.7. Its old Rust templates were written for the pre-RSM
  hdk 0.0.50 (`#[zome]`, `hdk::commit_entry`, `ZomeApiResult`), so nothing it generated could compile on current Holochain.
- New STAR templates in `DNATemplates/RustDNATemplates/Holochain07`, filled by HoloOASIS's template engine. For each zome,
  they produce an integrity zome and a coordinator zome with create, get, update, delete and get-all for every entry, plus
  anchored collections. They also write `dna.yaml`, `happ.yaml`, `build.sh` and the matching HoloNET ORM C# models.
- Choose the version with the HoloOASIS `HolochainVersion` setting (`0.7.1` by default, or `0.7.0`).
- HoloNET ORM has its own code-based generator, `HolochainHappGenerator` (plus `FromStarDnaFolder`), for apps that don't use STAR.
- Tested end to end on both versions. A sample hApp is generated from the STAR templates and compiled with cargo. Its
  generated C# models are compiled with Roslyn and drive the hApp on real 0.7.0 and 0.7.1 conductors: create, load,
  update, change tracking, delete, and collection add, load, batch save and remove (`scripts/build-generated-happ.sh`,
  `LiveGeneratedHappTests`).

### HoloNET API
- **Direct messages.** `SendSignalAsync(message, toAgentPubKeys)` and the `OnSignalReceived` event send and receive
  text messages as remote signals, peer to peer, with nothing stored. `ReceiveSignal()` now returns the last message
  received. `SendSignal()` and `ReceiveSignal()` used to be placeholders; `SendSignal()` is now obsolete.
- XML docs for every public member.

### HoloNET Client
- `IHoloNETClientAdmin` now exposes `AddAgentInfoAsync(IEnumerable<string>)`. Before, only the obsolete pre-0.7
  overload was on the interface.
- More XML docs: `InstallEnableSignAndAttachHappEventArgs`, `HoloNETClientBase` and the admin events.

### HoloNET Manager
- The **Get Storage Info**, **Add Agent Info**, **Delete Clone Cell**, **Graft Records** and **Update Coordinators**
  buttons work now; they used to say "Coming Soon".
- **Dump State**, **Dump Full State**, **Dump Network Stats** and **Dump Network Metrics** now show their results.
  Before, the results went to events nothing listened to.

### HyperNET
- XML docs for every public member. STAR's `hypernet start [zone] | stop | status | config` commands now run on
  `HyperNETService`; they used to say "Coming Soon".

### Documentation
- New `docs/` folder:
  - guides: getting started, Client, ORM, API, HyperNET, Manager, and STAR hApp generation;
  - a generated API reference for every public type and member of Client, ORM, API and HyperNET
    (`scripts/generate-api-docs.sh`).
- The README's package list now covers the four Client/ORM variants, and the stale "Release Coming Soon" text is gone.

## v4.3.0 - 2026-10-16 (HyperNET + HDK)

### HoloNET HyperNET: P2P multiplayer networking, built out
HyperNET was a placeholder until now. It is now a working library, tested live with three players on Holochain 0.7.0 and 0.7.1:
- `HyperNETSession`: join, leave and change zones. Presence in a zone is a DHT link (the only thing stored); everything
  else is a direct remote signal between players, with no server in the middle.
- Area of interest: game traffic goes to the players within `AreaOfInterestRadius`, at most `MaxFullRatePeers` (the nearest)
  at full rate. The rest of the zone gets every `FarUpdateEvery`th position update. Moves smaller than `MinimumMoveToSend` aren't sent.
- Unreliable (fire and forget) and reliable messages (acknowledged, retried, de-duplicated, `OnReliableMessageFailed`),
  typed messages via MessagePack, `PingAsync` latency, `Stats`.
- The zone list is re-read every `PeerRefreshInterval` (5 s) to catch missed join signals, and a heartbeat every
  `HeartbeatInterval` (10 s) keeps idle players from hitting `PeerTimeout`.
- `HyperNETService` and `HyperNETDNA`: start, stop and status for a long-running process (what WEB5 STAR's `hypernet` commands drive).
- The OASIS hApp has the matching zome functions (`hypernet_join`, `hypernet_leave`, `hypernet_peers`, `hypernet_send`,
  `recv_remote_signal`, plus an unrestricted grant for `recv_remote_signal` created in `init`) on main and on `holochain-0.7.0-maintenance`.
  Two bugs found by the live tests are fixed there: `recv_remote_signal` took an `ExternIO`, which failed to decode every
  real remote signal, and a multi-target `send_remote_signal` reached only one of several agents on the same conductor
  (it now sends once per player).

### HDK
- `NextGenSoftware.Holochain.HoloNET.HDK` becomes a real metapackage: HoloNET Client, ORM, HyperNET, WEB5 STAR and HoloOASIS
  (HoloNET Manager ships on its own as a desktop app). For now it carries Client, ORM and HyperNET: STAR and HoloOASIS are
  behind `-p:HdkIncludeStar=true` until their NuGet packages install cleanly (STAR 2.0.3 needs `Ipfs.Http.Client` >= 0.42.0,
  which isn't on NuGet, and HoloOASIS 2.0.4 pins the never-published HoloNET.Client 4.1.0).

### Tests
- The live-test sandbox uses Holochain's in-memory network (offline; no public bootstrap or relay).

## v4.2.0 - 2026-10-16 (Holochain 0.7.0 and 0.7.1)

Published to NuGet as 4.2.0 for every HoloNET package (Client, Client.Embedded, ORM, ORM.Embedded, HDK, HyperNET,
Manager, and HoloNET API for the first time), with NextGenSoftware libraries 2.0.4. 4.1.0 was never published, so this
release includes everything below, newest first.

### Four Client / ORM packages
- `NextGenSoftware.Holochain.HoloNET.Client` / `.ORM`: no conductor (connect to your own).
- `.Embedded`: bundles Holochain 0.7.1 and 0.7.0 (choose with `HoloNETDNA.EmbeddedHolochainVersion`, default 0.7.1).
- `.Embedded.Holochain071` / `.Embedded.Holochain070`: one version only (about half the size). Asking a single-version
  package for the other version uses the one it has and logs a warning; `HoloNETClientBase.IsEmbeddedHolochainVersionBundled`
  says what a build carries. The conductors are now embedded directly (build property `EmbeddedHolochain=both|0.7.1|0.7.0`)
  instead of through Resources.resx.

### HoloNET API overloads
- New overloads take the hApp as a `HoloNETAPIHapp` (installed app id, .happ path, role). The old `(hAppId, hAppPath, hAppRole, ...)`
  string overloads are obsolete: with three or more leading strings C# could pick the zome/function overload instead
  (e.g. `SaveAllObjectsAsync(appId, path, role)` called `SaveAllObjectsAsync(zome, createFunction, updateFunction)`).


### HoloNET ORM, HoloNET API and HoloNET Manager working end to end on Holochain 0.7.0 and 0.7.1

All three are now tested against a real conductor of **both** versions with the OASIS hApp (live tests), plus a fake
conductor / in-memory hApp for the error paths. 1,758 Client/ORM/API tests and 9 Manager tests pass on 0.7.0 and 0.7.1;
line coverage: Client 93.1%, ORM 93.2%, API 93.9%, Manager logic 79% (the rest of the Manager is WPF window code). Before this pass none of them could save and reload data on 0.7.

#### HoloNET ORM (`HoloNETEntryBase`, `HoloNETAuditEntryBase`, `HoloNETCollection`, `HoloNETObservableCollection`)
- **Entries**: updates, `Load()` and `Delete()` used the EntryHash where Holochain needs the ActionHash, so every update
  failed; loading a hash with no record reported success; the `state` field and `IsChanged` made saved entries look
  changed; `PreviousVersionActionHash` was the source-chain previous action; `OrginalEntry` was always null.
- **Audit entries**: a new `Id` on every save, only the first modification recorded, culture-dependent dates,
  `NullReferenceException` when a tracking flag was off, delete wiped `DeletedDate`, no audit trail on 0.7.
- **Collections**: add/remove sent only the anchor (not which entry), the batch couldn't tell adds/removes/updates
  apart, loads never mapped records onto `T`, reloads duplicated entries, change detection broke after the first match.
  The zome contract is now defined (see `HoloNETCollectionCore`); the OASIS hApp has matching
  `get/add/remove/batch_update_avatar_collection` functions (coordinator only, DNA hash unchanged).
- Events were only wired when the ORM object connected the client itself, so a shared client's `OnError` was never
  forwarded and the observable collection never tracked changes. Constructors now all take `IHoloNETClientAppBase`.

#### HoloNET API
Rebuilt on the 0.7 OASIS hApp with the same public methods: one store entry (`StoreId`) holding Data and Objects as JSON;
created then updated by action hash; the installed app is reused (it used to uninstall it, losing the data, on every
start); errors reported (`OnError`, `LastError`, `Message`); loaded objects convert to `T`; `ShutdownAsync`; bundled
`oasis.happ` rebuilt for 0.7. Note: overloads like `SaveAllObjectsAsync(hAppId, hAppPath, hAppRole)` and
`SaveAllObjectsAsync(zome, createFn, updateFn)` take the same string types, so the hApp versions need a fourth argument.

#### HoloNET Manager
- Demo models used zome functions that no longer exist and sent no `id`/`username`; every loaded record opened its
  own conductor connection; the demo hApp path was relative (the conductor couldn't find it).
- App interface connections had no authentication token, which Holochain 0.6+ requires, so no app connection worked.
- Work queued from WebSocket events with `Dispatcher.CurrentDispatcher` never ran; shutdown re-subscribed handlers;
  closing connections modified the list being iterated; recycling reconnected another app's client; status updates to a
  closed popup threw; creating a client from the interface-attached event deadlocked; grant/attach error events were
  treated as success (it connected twice on 0.7.0); the shared entry's hash was saved as an entry hash and couldn't be
  loaded; reboot waited for clients that were already closed and could run twice. Bundled `oasis.happ` rebuilt for 0.7.
- Results: Manager tests 9/9 on both versions (boot, the HoloNET Entry/Collection demos incl. re-enable/reconnect/
  reinstall, the shared install → grant → attach → connect → use flow with the entry form, reboot, admin queries).
- New test project `NextGenSoftware.Holochain.HoloNET.Manager.Tests` drives the Manager headless: boot, the HoloNET
  Entry and Collection demos, and the install → grant → attach → connect → use flow.

#### HoloNET Client fixes found on the way
- **Sync methods called from inside a HoloNET event deadlocked** (since they were made to wait for the conductor):
  inside a conductor callback they now send and report through the matching `On...CallBack` event, as they used to.
- `IHoloNETClientAdmin` defaulted installs to *Unrestricted* grants while the class used *Assigned*; code holding the
  interface got grants Holochain 0.7 rejects (`BadCapGrant`). A test now checks every interface default.
- `uninstallhAppIfAlreadyInstalled: false` tried to install again; it now reuses the installed app.
- `ShutdownHoloNETAsync` on an already disconnected client never completed.
- `WaitTillReadyForZomeCallsAsync` hung forever when the agent key/DNA hash were unknown and retrieval was off.
- **Request ids weren't atomic**: two requests sent at once from different threads (an app call while a HoloNET event sends
  another) could get the same id, and a reply was matched to the wrong call.
- NextGenSoftware.WebSocket: the receive loop ran on the caller's UI thread, so in a desktop app any blocking call froze it.
- NextGenSoftware.Logging: every log line scanned the whole log folder, so with a few hundred files HoloNET calls timed
  out; the folder also grew without limit. The current file is now remembered and only `MaxLogFiles` (default 50) kept.

#### Tests and tools
- `scripts/run-live-tests.sh <version>` now runs the Client/ORM/API project and the Manager project (`PROJECTS=client`
  or `manager` for one; `HAPP_OVERRIDE` to try another hApp).
- `scripts/build-test-happs.sh <version>` builds the OASIS test hApps (0.7.0 from the hApp's `holochain-0.7.0-maintenance`
  branch: the `holochain-0.7.0` tag plus the collection functions).

### Full Holochain 0.7 coverage pass: 1,647 tests, 95% line coverage, ~40 bugs fixed

Every public request method, response type and connection path now has tests, against a real conductor on **both
Holochain 0.7.0 and 0.7.1** and against a fake conductor (`FakeConductor` in the test project) that produces exact 0.7
wire shapes, errors, malformed replies and dropped connections. Results: 1,637 tests pass on each version, plus 10
conductor auto-start tests; HoloNET.Client line coverage 95.1%, branch 85.4%. What isn't covered is listed at the end.

#### Bundled conductors
- The Embedded package now carries **Holochain 0.7.1 (default) and 0.7.0**; choose with
  `HoloNETDNA.EmbeddedHolochainVersion`. Each is extracted to `%APPDATA%\NextGenSoftware\HoloNET\<version>\`.

#### Holochain 0.7 API (completed)
- New: admin `dump_conductor_state`; app-interface `agent_info`, `dump_network_metrics`, `dump_network_stats`,
  `enable_app`; paging for `dump_state` (`SourceChainCursor`) and `dump_full_state` (`DhtOpsCursor`, `limit`).
- 0.7.1: direct-signal sender (`SignalCallBackEventArgs.FromAgentPubKey`, `IsDirectSignal`); system signals raised on the
  new `OnSystemSignalCallBack` (they were dropped).
- `hc sandbox call` no longer exists in 0.7: `RetrieveAgentPubKeyAndDnaHashFromSandbox` now uses `hc client call`.

#### Decoders that never matched the 0.7 wire format
`peer_meta_info` (always empty), DNA definitions (zome dependencies / wasm hash never read), the typed full state dump
(never deserialised), `AppInfo.AppStatus` (always `None` on 0.7), clone cells in `app_info` (decode failed),
countersigning session state ("no session" was an error), scalar zome results (`()`, bool, numbers, strings were
"unknown responses"), HoloHash strings of lengths other than 39 bytes.

#### Calls that hung forever (now fail with a message)
`get_dna_definition` errors; malformed `app_installed` / `app_info` / zome replies; a dropped connection, a call made
while disconnected, or a send that failed; a reply of an unexpected type (e.g. one renamed in a future Holochain);
`RetrieveAgentPubKeyAndDnaHashFromConductor` on an `app_info` error; the conductor ↔ sandbox fallback looping when both
failed; app clients with a token connecting in callback mode; a custom logger that throws.

#### Conductor start / stop
- `UseExternal` ignored `FullPathToExternalHolochainConductorBinary`; `hc` dev-tool mode used the wrong port flag;
  "only one conductor" never detected a running one; `DisconnectAsync` returned before auto-shutdown finished.
- **Shutting down "all" conductors killed every `rustc` process on the machine** (your own builds); "current only"
  killed every holochain/hc process. Both now stop only what they should, and the hidden PowerShell host too.
- Failed config creation still launched an empty PowerShell host; the config port rewrite could hit `report: none`.
- Start waits for the admin port instead of a fixed delay (faster, and no more timeouts under load).

#### Behaviour and API fixes
- Task continuations no longer run on the WebSocket receive thread (`RunContinuationsAsynchronously`): the live suite
  went from ~35 s to ~20 s, and reused request ids (cached zome results) no longer race.
- Sync wrappers: `GetAppInfo` returned a `Task`; several `dynamic` overloads (`CallZomeFunction`, clone cells,
  `MapEntryDataObject`) returned a `Task` or threw; some returned placeholders; `.Result`/`.Wait()` replaced. Sync
  `InstallEnableSignAttachAndConnectToHapp` defaulted to `Unrestricted` grants while async used `Assigned` (now both
  `Assigned`); added the missing sync `InstallEnableSignAndAttachHapp`.
- Entry mapping: `float`, nullable and enum properties, and non-English number formats; `Record.DateTime` is UTC (it
  applied a fixed −5 h offset).
- A null request id crashed `CallZomeFunction` overloads; the void `InstallApp` without an agent key did nothing; a zome
  string parameter that merely decoded as base64 (e.g. a username) was sent as bytes.
- Clients unsubscribe from `AppDomain.UnhandledException` on `Dispose` (they leaked); faulty log providers / loggers can't
  break calls (also fixed in NextGenSoftware.Logging and NextGenSoftware.WebSocket).

**Breaking:** `GetAppInfo()` (sync) returns `AppInfoCallBackEventArgs` instead of a `Task`; `ClonedCell.clone_id` is a
`string`; `DumpFullStateAsync`'s cursor is a `DhtOpsCursor` (the int overload is kept and ignores the value); the
`AppBundle` install overloads are obsolete (an AppBundle can't be packed for 0.7).

#### Not covered (and why)
About 200 lines are `catch` blocks around code that can no longer throw (after the fixes above) and are kept as
defensive handlers; the rest are the `ShowHolochainConductorWindow` branches (would open a visible window during tests),
generated resource code, and fallbacks made unreachable by the fixes. Removing them would reach 100% but make HoloNET
less robust, so they stay.

#### Running the tests
`scripts/run-live-tests.sh 0.7.1` (or `0.7.0`) starts a fresh sandbox and runs everything with coverage; conductor
auto-start tests need `HOLONET_LIVE_AUTOSTART=1` (and `HOLONET_LIVE_EMBEDDED=1` with `-p:Embedded=true`). See
INTEGRATION_TESTING.md. `scripts/classify_uncovered.py` lists what isn't covered.

### Holochain 0.7.0 and 0.7.1 both supported; direct signals

HoloNET now works against **both Holochain 0.7.0 and 0.7.1** conductors. The full live suite (96 tests) passes on each,
on fresh sandboxes.

- **Capability grants:** 0.7.1 changed the `grant_zome_call_capability` payload (`{tag, constraint, grant: {functions}}`
  instead of 0.7.0's `{tag, access, functions}`) with no compatibility shim, so each version rejects the other's shape.
  HoloNET sends the 0.7.1 shape, retries once with the 0.7.0 shape on a "Failed to deserialize request" error, and
  remembers which one the conductor accepts. Nothing changes for callers.
- **Grant listings** (`ListCapabilityGrantsAsync`) decode both versions. Read `AccessInfo`, `Functions` and the new
  `CapabilityType` (`"zome_call"` or `"direct_signal"`) rather than the raw `access` / `functions` fields.
- **New (0.7.1+):** `GrantDirectSignalCapabilityAsync` on the admin and app clients lets other agents send direct
  signals to a cell. On 0.7.0 it returns an error (the request doesn't exist there).
- **New:** `SendDirectSignalAsync(dnaHash, agents, signal, capSecret)` on the app client. `capSecret` is only sent when
  set, so it works on 0.7.0 too. On 0.7.1 a recipient only receives the signal if it granted direct-signal access; it
  arrives on the recipient's `OnSignalCallBack`.
- The generic `ok` response is now routed by request id (`send_direct_signal` vs `provide_memproofs`).

**hApps must be rebuilt for 0.7.1.** 0.7.1 changed the `CapGrant` type, so an integrity zome built against hdk 0.7.0 /
hdi 0.8.0 fails validation on a 0.7.1 conductor ("callback has invalid parameters"). Rebuild with **hdk 0.7.1 /
hdi 0.8.1**. The OASIS hApp main branch now targets 0.7.1; the tag `holochain-0.7.0` is the last 0.7.0 build.

### Synchronous methods now return the result (behaviour change)

**Breaking for anyone relying on the old behaviour.** HoloNET's synchronous methods (the ones without `Async`, e.g.
`ListApps()`, `AttachAppInterface()`, `Connect()`, `Disconnect()`, 66 in all) used to send the request and return an
empty placeholder straight away ("please wait for the ... event"); the real result only arrived through events. They now
**wait for the conductor and return its result**, which is what a synchronous .NET method is expected to do.

- Events (`OnAppsListedCallBack` etc.) are still raised, so event-based code keeps working; it just no longer gets an
  early return.
- They run on the thread pool and are awaited with `GetAwaiter().GetResult()`, so calling them from a UI or Unity main
  thread doesn't deadlock (a live test calls them on xunit's synchronisation context).
- Prefer the `Async` methods where you can. For fire-and-forget, call the `Async` method with
  `ConductorResponseCallBackMode.UseCallBackEvents`.

The previous line of each wrapper is kept commented out next to the new one.

### Coverage push: four more 0.7.0 bugs, shared-state fixes

New live tests (`LiveConductorCoverageTests`) for paths no test reached exposed real bugs. 93 tests; all pass
live against a 0.7.0 conductor on a fresh sandbox. HoloNET.Client coverage with the conductor: **54.9% lines,
49.6% branches** (it was 46.3% / 39.9%; offline-only it is 5.2%).

#### Fixes
- **`app_info` was rejected** ("Failed to deserialize request"): 0.7.0 `AppRequest::AppInfo` is a unit
  variant, but HoloNET sent the old `{ installed_app_id }` object. It now sends no value.
- **`app_info` responses crashed decoding**: a completed `TaskCompletionSource` was completed again and
  threw. All 51 `SetResult` calls are now `TrySetResult`, so duplicate or late responses can't crash
  response handling (and leave callers waiting).
- **`list_app_interfaces` crashed decoding**: 0.7.0 returns `AppInterfaceInfo { port, allowed_origins,
  installed_app_id }`, not bare ports, and an empty list threw in `Substring`. New
  `AppInterfacesListedCallBackEventArgs.AppInterfaces`; `WebSocketPorts` still filled.
- **The synchronous `CallZomeFunction` always returned null** (regression from the earlier deadlock fix):
  every overload passed `UseCallBackEvents`, and C# bound the caller's mode argument to a `dynamic`
  parameter. All sync overloads now go through one helper that honours the mode (default: wait) and
  runs on the thread pool, so a UI/Unity thread still can't deadlock.
- **All clients shared one HoloNETDNA**: `HoloNETClientBase.HoloNETDNA` read and wrote the static
  `HoloNETDNAManager.HoloNETDNA`, so creating any client replaced every other client's DNA (admin URI,
  InstalledAppId, DnaHash, AgentPubKey). Each client now keeps its own; a client given none still
  uses the shared, file-loaded default. `SaveDNA` saves the client's DNA.
- **Shared signing credentials weren't thread-safe**: concurrent clients threw in
  `Dictionary.TryInsert`. Now a `ConcurrentDictionary`.

- **`AddAgentInfoAsync` never completed**: its result handler checked the agent-info-*returned* request map
  (copy-paste), so the waiting call was never resolved. New overload takes the encoded strings that
  `GetAgentInfoAsync` returns (`AgentInfos`); the old `AgentInfo[]` overload is obsolete.
- **New `AddAdminInterfacesAsync`** (`add_admin_interfaces`): the decoder existed but there was no request method.
- **`ListCapabilityGrantsAsync` always returned no grants**: a Holochain 0.7.0 conductor bug
  (`capability_grant_info` skips *every* grant when `include_revoked` is false, not just revoked ones).
  HoloNET now always asks for all grants and drops revoked ones itself when `includeRevoked` is false. Already reported upstream
  ([holochain/holochain#5950](https://github.com/holochain/holochain/issues/5950)) and fixed in Holochain 0.7.1
  ([#5958](https://github.com/holochain/holochain/pull/5958)); the workaround is correct on both.

#### Tests
- Live tests now report as **skipped** without a conductor (they used to pass silently).
- `coverlet.collector` added: `dotnet test --collect "XPlat Code Coverage"`.
- Live test classes run one at a time (shared sandbox; concurrent installs hit conductor DB errors).
- `RegisterDna` is checked to fail cleanly on 0.7.0 (no such admin request; already obsolete).

### Remaining app/admin APIs verified live

Live tests now cover every API area against a real 0.7.0 conductor: clone cells (create,
disable, enable, delete), deferred membrane proofs (provide → enable), WASM host functions, op
timings on both interfaces, DNA definitions, capability grants, both state dumps, token
issue/revoke, and installing from bytes. 85 tests, 14 of them live.

#### Fixes
- **Signals were never delivered**: the dispatcher routed on the inner type (which is `app`,
  `app_direct` or `system` in 0.7.0, never `signal`), and the decoder expected the pre-0.4
  `{"App": [cell, data]}` shape with agent and DNA hash swapped. Signals now route on the outer
  `WireMessage` type, skip request-id matching, and decode `{"type", "value": {cell_id, zome_name,
  signal}}` (new `SignalValue`).
- **Tuple-variant requests** sent `{field: value}` objects where the conductor wants the bare value:
  countersigning (`Box<CellId>`), `revoke_app_authentication_token` (token as an int array),
  `get_compatible_cells` (`DnaHash`). `get_dna_definition` takes a `CellId` in 0.7.0; the DNA-hash
  overload now looks up a matching cell, and a `CellId` overload was added.
- **`dump_full_state`** was routed to the `dump_state` decoder and hung; it's now decoded properly,
  and `DumpedStateJSON` is always set (the typed `DumpedState` is best-effort).
- **Decoder errors no longer hang calls**: `HandleError(args, …)` threw (the default when nothing
  subscribes to `OnError`) before decoders raised their result. It now reports the error on the result.
- **`list_wasm_host_functions`** didn't unwrap the response envelope.
- **`DumpOpTimingsAsync`** was missing from `IHoloNETClientAppBase`.
- **Install from bytes**: new `InstallAppFromBytesAsync` (`AppBundleSource::Bytes`).
- **Embedded binaries**: the hc-tool path wrote the *conductor* binary out as `hc.exe` into the wrong
  variable, and extracted binaries were never refreshed after an upgrade (only written when
  missing). Now `Resources.hc` is used, and stale copies are re-extracted.
- **Large responses hung**: `DataHelper.ConvertBinaryDataToString` (NextGenSoftware-Libraries),
  called on every response, was O(n²); a full-state dump never finished. Fixed in that repo
  (`842296f`).
- **Feature-gated APIs**: countersigning (`unstable-countersigning`) and `GetCompatibleCells`
  (`unstable-migration`) don't exist in the standard 0.7.0 conductor. They're now documented on
  the methods, and they return a clean error instead of hanging.
- CS0162 (unreachable `break`) fixed; the libraries repo's CS4014/CS0162 warnings fixed.

---

### App flow verified live against Holochain 0.7.0

HoloNET has now run the full flow against a real 0.7.0 conductor and the 0.7.0 OASIS hApp
(`C:\Source\OASIS-Holochain-hApp\workdir\oasis.happ`, hdk 0.7.0): install → enable → grant
zome-call capability → attach app interface → issue token → authenticate → zome call.

#### Fixes
- **App authentication**: `InstallEnableSignAttachAndConnectToHapp` now issues an app
  authentication token and gives it to the app agent. Without one, the conductor closes the app
  socket on the first request.
- **Response payloads**: about 17 decoders deserialized the whole `{"type", "value"}` envelope as
  the payload, so their results were empty. Affected: auth token, clone cells, countersigning,
  peer meta info, op timings, capability grants, compatible cells, state dumps, storage info and
  others. New `DeserializeResponseValue` / `DeserializeResponseValueAsJson` helpers unwrap
  `value`.
- **Dispatch hang**: the dispatcher deserialized every payload as `dynamic` just to read `type`.
  Payloads keyed by hashes (e.g. `network_metrics_dumped`) throw under
  `MessagePackSecurity.UntrustedData`, so the response was never routed and the call hung. Dispatch
  now reads only `type`.
- **Conductor errors**: the message was read from `"data"` (it's `"value"`), so it was always lost.
  The base handler also threw before the per-request error event fired, which could hang the
  caller. It now logs, and callers get `IsError` with the conductor's message.
- **Auth token encoding**: `AppAuthenticationToken` is a Rust `Vec<u8>`, which goes on the wire as
  an integer array both when issued and when used to authenticate. Fixed with
  `ByteArrayAsIntArrayFormatter`.
- **Agent info**: the request takes `dna_hashes` (`cell_id` was ignored), and the response is a
  list of encoded strings. New `AgentInfos`; `AgentInfo` is `[Obsolete]`.
- **`dump_network_metrics`** sends `{dna_hash, include_dht_summary}`. Stats and metrics are
  exposed as JSON.
- **`install_app`** sends `source` / `roles_settings`. **`attach_app_interface`** sends the
  required `allowed_origins` (default `"*"`).
- **`RegisterDna` / `GraftRecords`** are `[Obsolete]`; 0.7.0 has no such admin requests.
- **Zome results with real records**: `null` entry fields (`Option::None`) threw a
  `NullReferenceException`, and decode errors called `HandleError` before the result event fired,
  so the zome call hung. Now null-safe and non-fatal; live test decodes real 0.7.0 avatar
  `Record`s down to entry fields.
- **Sync wrappers**: the 73 `XxxAsync(...).Result` wrappers now run via `Task.Run`, so they no
  longer deadlock on a UI `SynchronizationContext`. Unawaited calls (CS4014) go through
  `FireAndForget`, which logs failures.
- **Other bundled binaries**: the `holochain.exe` copies in `Templates.MAUI` and `UnoApp.Mobile`
  were 0.1.5 and are now the verified 0.7.0 build.
- 80 tests, including 11 live tests (`HOLONET_LIVE_ADMIN_URI`, plus `HOLONET_LIVE_HAPP_PATH` for
  the app flow).

---

### Wire-format corrections (verified against holochain-0.7.0 source)

#### Breaking changes
- **`DnaManifest`** now matches 0.7.0 `DnaManifestV0` (`deny_unknown_fields`): `manifest_version`
  defaults to `"0"`; `network_seed`, `properties` and the flat `zomes` list are removed (set
  `integrity.network_seed` / `integrity.properties`, and put zomes in `integrity.zomes` /
  `coordinator.zomes`). Code that set the removed members no longer compiles.
- **`ZomeManifest`**: `bundled` and `url` removed; `path` is the only location field.
- **`IntegrityManifest.zomes` / `CoordinatorManifest.zomes`** are `ZomeManifest[]`.
  `IntegrityZomeManifest` and `CoordinatorZomeManifest` (added earlier in 4.1.0 without
  verification) are `[Obsolete]`. They are not Holochain types.
- **`DesensitizedZomeCallCapGrant.functions`** is now `Dictionary<string, object>`.
- **`ListAppsRequest.status_filter`** is now a `string`. Use `AppStatusFilter.ToWireValue()`.

#### Fixes
- **Request/response envelope (affected every call)**: `AdminRequest`/`AppRequest` and their
  responses are `{"type": ..., "value": ...}` in Holochain 0.6.1 and 0.7.0. HoloNET sent and read
  `"data"`, the pre-0.4 key, so the conductor returned `error` for every call. Confirmed
  against a live 0.7.0 conductor (`Live_OldDataContentKey_IsRejectedByConductor`).
- **Response routing**: added `zome_called`, `storage_info` and `op_timings_dumped`. Before this,
  the DumpOpTimings callbacks never fired. `generate_agent_pub_key` is no longer tagged as a
  capability grant.
- **`AppStatusFilter`** was sent as an integer index, which the conductor reads as a variant
  index (`Running` filtered by `AwaitingMemproofs`). It is now sent as `"enabled"`, `"disabled"`,
  `"awaiting_memproofs"`, `"awaiting_restore"` or `"unrecoverable"`. `Running`/`Stopped`/`Paused`
  are `[Obsolete]`.
- **`EnableApp` response**: 0.6.1/0.7.0 return `AppEnabled(AppInfo)`. HoloNET decoded the old
  `{app, errors}` shape, which left the enabled app's `AppInfo` (and so its `CellId`) null.
- **`HoloNETDNAManager.LoadDNA`** always returned `null` (it deserialized into an interface and
  swallowed the exception). Also fixed: `throw ex;` → `throw;`, and the `StreamWriter` is now disposed.
- **Bundled conductor**: `Resources/holochain.exe` and `hc.exe` are now the official
  holochain-0.7.0 Windows builds. Their SHA-256 hashes match the GitHub release digests.
- **Capability grants**: `CapAccess` and `GrantedFunctions` are serialized as
  `{"type": ..., "value": ...}`, as the conductor expects. HoloNET previously sent
  `{"Assigned": ...}` / `{"All": null}`. 0.6.1 used the same tagging, so this bug predates the
  0.7.0 upgrade. New `CapAccess` builder; `CapGrantAccessUnrestricted/Transferable/Assigned`
  are `[Obsolete]`.
- **Clone cells**: `CloneCellId` is sent as `{"type": "clone_id" | "dna_hash", "value": ...}`.
  The enum has no CellId variant. Existing overloads still accept a clone-id string, a DNA hash, or
  a CellId (its DNA hash is used) via `CloneCellId.Normalize`.
- **`CellInfo` decoding**: the conductor sends `{"type": "provisioned" | "cloned" | "stem",
  "value": {...}}`, but `CellInfo` expected `{"provisioned": {...}}`, so every cell decoded empty.
  `CellInfoType` came back `None`, no `CellId` was captured, and `InstallEnableSignAndAttachHapp`
  aborted with "CellType Is Not Provisioned". Fixed with `CellInfoFormatter`.
- Tests now assert the exact wire JSON for these types. 76 tests in total, including
  `LiveConductorTests` that run against a real conductor when `HOLONET_LIVE_ADMIN_URI` is set.

See [AUDIT.md](AUDIT.md) for the full audit, the evidence for each finding, and what remains open.

---

### Post-upgrade polish (v4.1.0 follow-on)

Further hardening and completeness work on top of the 0.7.0 upgrade:

- **`DesensitizedZomeCallCapGrant` and `CapAccessInfo` typed** (`Data/Admin/Responses/`):
  `CapGrantInfo.cap_grant` is now `DesensitizedZomeCallCapGrant` (typed) instead of `dynamic`.
  `CapAccessInfo` carries `access_type` (string) and optional `assignees` (AgentPubKey[]).
  Verified against `holochain_zome_types` 0.7.0.
- **DNA manifest restructured** (`Data/Admin/Requests/Objects/`). *Correction:* this was written
  without checking the Rust source, and parts were wrong (`origin_time`/`quantum_time`,
  `IntegrityZomeManifest`/`CoordinatorZomeManifest`, string coordinator dependencies). The verified
  0.7.0 shape is in "Wire-format corrections" above; the invented types are `[Obsolete]`.
- **`EnableCloneCellRequest.clone_cell_id`** doc comment updated with wire-format note (matches
  Disable/Delete treatment from the main 0.7.0 pass).
- **`.gitattributes`** added: `* text=auto`, CRLF for `.cs`/`.csproj`/`.sln`/`.md`,
  LF for JSON/YAML — silences persistent CRLF warnings on commit.
- **Test count: 55** — covers `DumpOpTimingsRequest` (with/without cursor), `IntegrityZomeManifest`,
  `CoordinatorZomeManifest` (verifies string deps), `DnaManifest` integrity+coordinator round-trip,
  `CapAccessInfo` (Unrestricted, Assigned), `DesensitizedZomeCallCapGrant`, `OpTimingsDump` ×3;
  all green.
- **TestHarness `v4.1.0`** — Summary/Description updated to Holochain 0.7.0; conductor paths
  configurable via `HOLONET_*` env vars noted in release notes.
- **Sibling packages (ORM, HDK, HyperNET, Manager) bumped to v4.1.0** with updated NuGet
  Summary/Description referencing Holochain 0.7.0 and a `v4.1.0` `PackageReleaseNotes` entry.

---

### Holochain 0.7.0 Wire Protocol Upgrade

Upgrades HoloNET's wire protocol from Holochain 0.6.1 to 0.7.0, verified against the real Rust
source in the [holochain](https://github.com/holochain/holochain) repo at tag `holochain-0.7.0`
(`holochain_conductor_api`, `holochain_types`, `holochain_zome_types`).

Key changes:

- **tx5/WebRTC transport removed**: `signal_url` and `webrtc_config` fields removed from
  `NetworkConfig` / `Kitsune2Config` (`Data/Config/Kitsune2Config.cs`). iroh (QUIC) is now
  the sole network backend. `Kitsune2Config` retains `BootstrapUrl`, `RelayUrl`,
  `TargetArcFactor`, and `AdvancedJson`.
- **`DnaStorageInfo` fields removed** (`Data/Admin/Responses/Objects/DnaStorageInfo.cs`):
  `authored_data_size`, `authored_data_size_on_disk`, `cache_data_size`, and
  `cache_data_size_on_disk` were removed from the conductor wire shape in 0.7.0. Only
  `dht_data_size`, `dht_data_size_on_disk`, and `used_by` remain.
- **`AppStatusFilter.AwaitingMemproofs`** added (`Enums/AppStatusFilter.cs`,
  `Enums/AppInfoStatusEnum.cs`, `Data/App/Responses/AppInfo.cs`): new app status introduced
  in 0.7.0 for apps that have been installed but are waiting for membrane proof submission.
- **`DnaDef` alias** (`Data/Admin/Responses/DnaDef.cs`): the Holochain JS client renamed
  `DnaDefinition` → `DnaDef` in 0.7.0. A `DnaDef` subclass is provided for forward
  compatibility while keeping the existing `DnaDefinition` name.
- **`DumpOpTimings` — new paginated API** (new in 0.7.0): wired in both the admin and app
  interfaces:
  - New request type `DumpOpTimingsRequest` (`Data/Admin/Requests/DumpOpTimingsRequest.cs`)
    with `dna_hash`, optional `cursor` (`OpTimingsCursor`), and optional `limit`.
  - New response types `OpTimingsDump`, `OpTimingDump`, `OpTimingsCursor`
    (`Data/Admin/Responses/OpTimingsDump.cs`).
  - `HoloNETRequestType.AdminDumpOpTimings` / `AppDumpOpTimings` and
    `HoloNETResponseType.AdminOpTimingsDumped` / `AppOpTimingsDumped` added.
  - `AdminOpTimingsDumpedCallBackEventArgs` / `AppOpTimingsDumpedCallBackEventArgs` added
    (`EventArgs/EventArgsAdmin.cs`).
  - `DumpOpTimingsAsync` / `DumpOpTimings` wired in `HoloNETClientAdmin` (admin interface:
    conductor fn `dump_op_timings`) and `HoloNETClientAppBase` (app interface).

---

## v4.0.0 - 2026-10-11 (Holochain 0.6)

### Holochain 0.6.1 Wire Protocol Upgrade

Earlier "version bump" work only updated version strings/comments without changing the actual
wire protocol, leaving HoloNET's real on-the-wire shapes at roughly Holochain 0.2.x-0.3.x while
docs claimed 0.5.6. This upgrade re-verifies and re-implements the wire protocol against the real
Holochain 0.6.1 Rust source (`holochain_conductor_api`, `holochain_types`, `holochain_zome_types`
at tag `holochain-0.6.1` on GitHub) so HoloNET's serialization actually matches a 0.6.1 conductor.

Key changes:

- **Zome call signing payload** (`Data/App/Requests/ZomeCall.cs`, `ZomeCallSigned.cs`): replaced
  the old flattened `cell_id_dna_hash` / `cell_id_agent_pub_key` byte arrays with a proper
  `CellId` tuple type (`Data/App/Requests/CellId.cs`) matching
  `holochain_zome_types::cell::CellId(DnaHash, AgentPubKey)`. Added
  `Data/App/Requests/ZomeCallParamsSigned.cs` mirroring the real 0.6.1 wire shape sent over the
  app websocket interface (`holochain_conductor_api::app_interface::ZomeCallParamsSigned { bytes,
  signature }`), used by `HoloNETClientAppBase` when constructing `call_zome` requests.
- **New Admin/App message types** added to `Enums/HoloNETRequestType.cs` /
  `HoloNETResponseType.cs` with corresponding request/response classes under
  `Data/Admin/Requests`, `Data/Admin/Responses`, `Data/App/Requests`, `Data/App/Responses`:
  RevokeZomeCallCapability, ListCapabilityGrants, PeerMetaInfo, IssueAppAuthenticationToken,
  RevokeAppAuthenticationToken, GetCompatibleCells, CreateCloneCell/EnableCloneCell/
  DisableCloneCell, countersigning, ListWasmHostFunctions, ProvideMemproofs.
- **Typed DumpNetworkStats/DumpFullState responses**: `DumpNetworkStatsResponse` (with nested
  transport stats) and `FullStateDumpedResponse`/`IFullStateDumpedResponse` give typed,
  deserialized access to conductor `dump_network_stats` / `dump_state` data, while the legacy
  raw-JSON string fields (`NetworkStatsDumpJSON`, `DumpedStateJSON`) are kept as an escape hatch
  for callers depending on the old shape.
- **`NetworkConfig`** (`Data/Config/NetworkConfig.cs`) added and wired into `HoloNETDNA` to carry
  `RequestTimeoutS`, matching the move of `request_timeout_s` from `ConductorConfig` directly to
  `ConductorConfig.network` (`NetworkConfig`) in Holochain 0.6.1.
- **`CallZomeOptions`** (`Data/App/Requests/CallZomeOptions.cs`) added as an optional trailing
  parameter on `CallZomeFunctionAsync`, allowing a per-call timeout override that falls back to
  `HoloNETDNA.NetworkConfig.RequestTimeoutS`. Existing overloads remain unchanged/backward
  compatible.
- **Removed dead scaffolding**: `InitializeIntegratedKeystoreAsync` /
  `InitializeCachingLayerAsync` / `InitializeWASMOptimizationAsync` and their `Task.Delay`-only
  helper methods (the "Holochain 0.5.6+ Enhanced Features" block in `HoloNETClientBase.cs`), plus
  the unused `KeystoreConfig`/`CacheConfig`/`WASMConfig` classes and the corresponding
  `HoloNETDNA`/`IHoloNETDNA` properties. None of this mapped to any real Holochain wire protocol
  or conductor config; it was pure unused stub code with no callers outside itself. `Kitsune2Config`
  and `QUICConfig` were removed for the same reason.
- **TestHarness / doc-comment cleanup**: updated hardcoded `holochain-0.1.5` conductor/happ paths
  in `NextGenSoftware.Holochain.HoloNET.Client.TestHarness/HoloNETTestHarness.cs` to `0.6.1`, and
  fixed `docs.rs/holochain_types/0.2.1` doc-comment links (in `InstallAppRequest.cs`,
  `CoordinatorSource.cs`) to point at `docs.rs/holochain_types/0.6.1`, which is the matching crate
  version for the `holochain-0.6.1` release.

#### Not verified

- No authoritative Rust struct could be found for a `CallZomeOptions`-equivalent wire type in
  `holochain_zome_types` / `holochain_conductor_api` / `holochain_types` at tag `holochain-0.6.1`;
  `CallZomeOptions` here is a HoloNET-only client-side convenience type (see its doc comment),
  not a verified mirror of a Rust struct.
