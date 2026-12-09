# Packages

<!-- Generated from packages.json by `python scripts/holonet_packages.py docs`. Do not edit by hand. -->

HoloNET is 7 libraries, each published as 4 NuGet packages (more for the ones with Linux and macOS conductors), plus a template pack: **77 packages**, all released together at **version 4.6.5**.
Every package has the same version, so you never have to work out which versions go together.

## The libraries

| Library | What it is |
|---|---|
| `NextGenSoftware.Holochain.HoloNET.Client` | Connect to a Holochain conductor, install hApps, call zome functions and receive signals. Everything else builds on it. |
| `NextGenSoftware.Holochain.HoloNET.ORM` | Save, load, change and delete your own C# classes on Holochain, with change tracking and collections. Includes the Client. |
| `NextGenSoftware.Holochain.HoloNET.HyperNET` | Real-time player-to-player messaging for games and apps: zones, area of interest, reliable messages. Includes the Client. |
| `NextGenSoftware.Holochain.HoloNET.HDK` | Everything in one package: the Client, ORM and HyperNET. WEB5 STAR and HoloOASIS are not included yet because the STAR packages cannot be installed at the moment. |
| `NextGenSoftware.Holochain.HoloNET.Manager` | HoloNET Manager: a Windows (WPF) app and library for running a conductor and managing hApps. |
| `NextGenSoftware.Holochain.HoloNET.API` | The simple API: one line to save, load and delete data, share it with every agent and hear when it changes. Includes the Client and the OASIS hApp. |
| `NextGenSoftware.Holochain.HoloNET.Client.TestHarness` | A ready-to-run test harness that exercises the Client and ORM against a live conductor. |

## The four packages for each library

Holochain needs a conductor (the program that runs your hApp). Each library comes in four packages, which differ only in the conductor they bundle:

| Package suffix | Bundles | Use it when |
|---|---|---|
| *(none)* | no conductor | You run a conductor yourself (`hc sandbox`, a launcher, a server), or the app is a browser app, or an Android app using the [Holochain runtime on the phone](templates.md#running-on-mobile-and-in-the-browser). |
| `.Embedded` | Holochain 0.7.1 **and** 0.7.0 | You want HoloNET to start and stop the conductor for you (Windows x64; for Linux and macOS use `.Embedded.LinuxX64`, `.LinuxArm64`, `.MacX64` or `.MacArm64`, below). Choose the version at run time with `HoloNETDNA.EmbeddedHolochainVersion`. |
| `.Embedded.Holochain071` | Holochain 0.7.1 only | The same, with a smaller download. |
| `.Embedded.Holochain070` | Holochain 0.7.0 only | The same, for hApps built against 0.7.0. |

Those are the Windows conductors. For Linux and macOS see the next section; for browser apps use the package with no suffix and run your own conductor; Android apps use the package with no suffix and the Holochain runtime on the phone (see [Templates](templates.md#running-on-mobile-and-in-the-browser)). Use one variant per app: they have the same API and namespaces.
ORM, HyperNET, HDK, Manager, API and TestHarness depend on the Client variant that matches their own, so an `.Embedded.Holochain071` package always pulls in the Client with 0.7.1 and nothing else.

## Offline packages for Windows, Linux and macOS

`Client`, `ORM`, `HyperNET`, `API` also come with the conductor bundled for Windows (the plain `.Embedded` packages above) and for Linux and macOS (the packages below), so an app works with no internet and nothing to install on all three. Each package holds one operating system and processor (so none is bigger than the Windows ones), and the same three Holochain choices:

| Package suffix | For |
|---|---|
| `.Embedded.LinuxX64` | Linux x64 |
| `.Embedded.LinuxArm64` | Linux arm64 |
| `.Embedded.MacX64` | macOS Intel |
| `.Embedded.MacArm64` | macOS Apple Silicon |

Add `.Holochain071` or `.Holochain070` after the platform for a single Holochain version, for example `NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxArm64.Holochain071`. With no version suffix the package holds 0.7.1 and 0.7.0 and you choose with `HoloNETDNA.EmbeddedHolochainVersion`.
You do not have to use these: with the plain package HoloNET downloads the right conductor the first time ([where the conductor comes from](conductor.md)). Use them when the machine is offline or you want a fixed, tested conductor inside the package.
A package built for another system is noticed at run time and HoloNET falls back to the conductor on the PATH or the download.

## Which OASIS hApp each package contains

The HoloNET API and HoloNET Manager packages include the OASIS hApp (`oasis.happ`), which the API uses to store data. A hApp is built for one Holochain version:

| Packages | OASIS hApp built for |
|---|---|
| API and Manager packages ending in `.Holochain070` | Holochain 0.7.0 |
| Every other API and Manager package | Holochain 0.7.1 |

To run a package with the 0.7.1 build on a 0.7.0 conductor, use `oasis-holochain-0.7.0.happ` from the [OASIS hApp release](https://github.com/NextGenSoftwareUK/OASIS-Holochain-hApp/releases/tag/holochain-0.7.1-hypernet): with the 0.7.1 build, signals between agents do not arrive on 0.7.0. The other libraries contain no hApp. `verify-packed` checks the SHA-256 of the hApp in every package.

## All packages

| Package | Version |
|---|---|
| [`NextGenSoftware.Holochain.HoloNET.Client`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxX64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxX64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxX64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxX64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxX64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxX64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxArm64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxArm64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxArm64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxArm64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxArm64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.LinuxArm64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacX64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacX64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacX64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacX64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacX64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacX64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacArm64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacArm64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacArm64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacArm64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacArm64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.Embedded.MacArm64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxX64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxX64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxX64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxX64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxX64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxX64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxArm64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxArm64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxArm64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxArm64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxArm64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.LinuxArm64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacX64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacX64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacX64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacX64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacX64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacX64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacArm64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacArm64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacArm64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacArm64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacArm64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.ORM.Embedded.MacArm64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxX64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxX64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxX64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxX64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxX64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxX64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxArm64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxArm64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxArm64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxArm64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxArm64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.LinuxArm64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacX64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacX64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacX64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacX64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacX64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacX64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacArm64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacArm64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacArm64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacArm64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacArm64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HyperNET.Embedded.MacArm64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HDK`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HDK) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HDK.Embedded`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HDK.Embedded) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HDK.Embedded.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HDK.Embedded.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.HDK.Embedded.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.HDK.Embedded.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Manager`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Manager) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Manager.Embedded`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Manager.Embedded) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Manager.Embedded.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Manager.Embedded.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Manager.Embedded.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Manager.Embedded.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxX64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxX64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxX64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxX64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxX64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxX64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxArm64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxArm64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxArm64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxArm64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxArm64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.LinuxArm64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.MacX64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.MacX64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.MacX64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.MacX64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.MacX64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.MacX64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.MacArm64`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.MacArm64) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.MacArm64.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.MacArm64.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.API.Embedded.MacArm64.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.API.Embedded.MacArm64.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.TestHarness`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.TestHarness) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.TestHarness.Embedded`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.TestHarness.Embedded) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.TestHarness.Embedded.Holochain071`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.TestHarness.Embedded.Holochain071) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Client.TestHarness.Embedded.Holochain070`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Client.TestHarness.Embedded.Holochain070) | 4.6.5 |
| [`NextGenSoftware.Holochain.HoloNET.Templates`](https://www.nuget.org/packages/NextGenSoftware.Holochain.HoloNET.Templates) | 4.6.5 |

## Project templates

`NextGenSoftware.Holochain.HoloNET.Templates` is not a library: it adds `dotnet new` templates that create a ready-to-run project with HoloNET already wired in, for the popular .NET app types. See [Templates](templates).

```bash
dotnet new install NextGenSoftware.Holochain.HoloNET.Templates
dotnet new holonet-blazor -n MyApp --HoloNET orm
```

## Which one do I want?

| You want | Package |
|---|---|
| To save and load data in one line | `NextGenSoftware.Holochain.HoloNET.API` (add `.Embedded` on Windows, or `.Embedded.LinuxX64`, `.LinuxArm64`, `.MacX64` or `.MacArm64` on Linux and macOS, to bundle the conductor) |
| To call your own hApp's zome functions | `NextGenSoftware.Holochain.HoloNET.Client` |
| To work with your own C# classes | `NextGenSoftware.Holochain.HoloNET.ORM` |
| Multiplayer networking | `NextGenSoftware.Holochain.HoloNET.HyperNET` |
| Everything in one reference | `NextGenSoftware.Holochain.HoloNET.HDK` |
| To start a new app | `dotnet new install NextGenSoftware.Holochain.HoloNET.Templates`, then `dotnet new holonet-<app type>` |

## For maintainers: keeping this list complete

The list lives in one file, [`packages.json`](https://github.com/holochain-open-dev/holochain-client-csharp/blob/main/packages.json), and one script,
[`scripts/holonet_packages.py`](https://github.com/holochain-open-dev/holochain-client-csharp/blob/main/scripts/holonet_packages.py), checks, packs and verifies it. A public workflow runs the check on every push,
so a package cannot be forgotten.

| Command | What it does |
|---|---|
| `check` | The manifest and the repository agree: every project that makes a package is listed, every variant exists, every version matches, and this page is current. |
| `pack <folder>` | Builds and packs every package. |
| `verify-packed <folder>` | Every expected package exists, depends only on its own variant, and holds the OASIS hApp built for its Holochain version. |
| `smoke <folder>` | Installs every library into a fresh app, builds it and runs it. Installs the template pack, creates an app, builds it and uninstalls the pack. |
| `compat <folder>` | Every target framework of each library still has everything the last published version had. |
| `verify-nuget` | After publishing: every package is on nuget.org at this version. |
| `set-version X.Y.Z` | Moves the whole family to a new version. |
| `docs` | Regenerates this page. |
