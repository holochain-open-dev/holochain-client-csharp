# HoloNET sandbox

What [sandbox.holonet.oasisomniverse.one](https://sandbox.holonet.oasisomniverse.one) runs on: try HoloNET from a browser with nothing to install.

`HoloNET.Sandbox/` is a small ASP.NET Core service that uses the published HoloNET API, Client, ORM and HyperNET packages against a real Holochain conductor: its own, which it downloads and
starts, or one it shares. The page is one static file, `HoloNET.Sandbox/wwwroot/index.html`. The service serves it, and it is also deployed as a static site
([HoloNETSandboxWebsite](https://github.com/NextGenSoftwareUK/HoloNETSandboxWebsite)): change it here and copy it there.

## What a visitor can do

| Feature | How it works |
|---|---|
| **Your data** | A private key-value store: `HoloNETAPI.SaveDataAsync`, `LoadDataAsync`, `DeleteDataAsync`. Keys are prefixed with the visitor's id, so the service never shows one visitor another's data. |
| **Shared board** | `HoloNETAPI.SaveSharedDataAsync`: one namespace every visitor reads and writes. |
| **Run a demo** | One click runs the API, Client or ORM demo and shows its output. |
| **HyperNET live** | 2 to 6 players, each its own Holochain agent, join a zone, move, message and leave. The page draws what really happened and the times measured in that run. All the players are on the sandbox's server, so the times don't include the internet between real players. |
| **Save with HoloNET, read with WEB4** | With WEB4 only: the service saves a record with HoloNET, then WEB4 reads the same record with its own Holochain provider. The page shows both. |
| **Compare** | Times the same save, load and delete (100 characters, 5 to 30 runs after one uncounted warm-up round) in each mode, and shows the median, 95th percentile and errors beside each host's size, region and conductor version. The hosts differ, so it compares two setups, not only WEB4's overhead. |

## The two modes

The same service, page and operations run in two places. `SANDBOX_MODE` is the name each one reports.

| | With WEB4 | Standalone |
|---|---|---|
| **Path** | page, WEB4 API, this service, the conductor WEB4 already runs | page, this service, its own conductor |
| **Where** | a separate process in the WEB4 container, started when a visitor needs it and stopped when nobody does | its own container (`Dockerfile`), or your computer |
| **Who the visitor is** | WEB4 signs each one in as a throwaway avatar and passes the request on with a token only the two processes know (`SANDBOX_GATEWAY_TOKEN`); without it a request gets a 404 | the service hands out a random session |
| **Holochain network** | the conductor is on Holochain's public test network | none: Holochain's own relay runs beside the conductor, on the same host only |

In both, the service's apps on the conductor have names starting with `sbx-`, their own agents and a random network seed made at each start, so they are on a Holochain network of their own.
They are temporary: when the sandbox stops, everything in them, the board included, is removed. On a shared conductor nothing else is touched.

## It runs only while someone uses it

No conductor, relay or Holochain agent runs until a visitor does something that needs one. Opening the page or asking for the status does not start it. After 10 minutes without use everything is stopped and
its memory is given back; the next action starts a fresh, empty one. An open page, status requests and the service's own checks are not use; a running demo is. The page shows how long a start has taken so far and how long the last one took.
`GET holonet/status` never waits for a start: it answers at once with `state` `asleep`, `waking`, `starting`, `ready` or `error` (with a `message`), and `?wake=true` starts the conductor in the background. The page polls it every 1.5 s while it is not ready.
A busy conductor is not an error: while another call is on its way the status stays `ready`. Calls go one at a time, and a list or board read gives up its turn between items.

Standalone, the service does this itself (`OnDemand.cs`). With WEB4, WEB4 starts and stops both this service and the conductor.

## Safety

- **It never runs code a visitor sends.** The page can only call the fixed operations in `Program.cs`; a demo is chosen by name from a fixed list.
- **Limits:** keys are 1 to 40 letters, digits, dots, dashes or underscores; values are at most 500 characters; 25 keys per visitor; board messages are 280 characters and the latest 100 are kept.
- **Rate limits, per address:** 240 requests a minute and 6 demo, comparison or HyperNET runs a minute. At most 2 run at once (1 beside WEB4), each for up to 90 seconds, and there are at most 500 visitors.
- **Clean-up:** a visitor's keys are deleted after 30 minutes without use, and everything is when the conductor stops.
- **A fixed number of agents:** demos and players borrow agents and give them back, at most 12 at once (6 beside WEB4). A conductor keeps some of the memory of every app it removes, so new agents for every run would fill it.
- **If the conductor crashes** the next visitor gets a fresh one. If it is there but stops answering, the service stops rather than pretending to work, and whoever runs it starts it again.
- **It is public and shared:** nothing private belongs in it. The page says so.

## Run it on your computer

You need the .NET 10 SDK. The conductor is downloaded the first time.

```bash
cd sandbox/HoloNET.Sandbox
dotnet run                               # then open the address it prints
```

Settings, all optional:

| Environment variable | Default | What it is |
|---|---|---|
| `HOLONET_ADMIN_URI` | none | Use a conductor that is already running, instead of the service's own. |
| `SANDBOX_IDLE_MINUTES` | `10` | How long without use before the service stops its own conductor. |
| `SANDBOX_DEMOS_AT_ONCE` | `2` | Demos and HyperNET runs at the same time. Each can need 6 Holochain agents, about 100 MB of memory each. |
| `SANDBOX_CONDUCTOR_MEMORY_MB` | `2000` | The service stops its own conductor when it uses more than this (Linux). The next use starts a fresh one. |
| `SANDBOX_CONDUCTOR_VERSION` | `not known` | That conductor's version, shown with results. |
| `SANDBOX_MODE` | `standalone` | The mode shown with results. |
| `SANDBOX_ORIGINS` | none | Other sites whose pages may call the service, separated by commas. |
| `SANDBOX_BEHIND_PROXY` | none | `true` when the host's own proxy adds the caller's address. Leave it out otherwise, or callers could make one up and avoid the rate limits. |
| `HOLONET_HAPP_PATH` | `oasis.happ` next to the app | The hApp the demos install. |
| `SANDBOX_STATE_DIR` | a folder in the temp folder | Where the conductor's temporary data goes. |
| `SANDBOX_GATEWAY_TOKEN` | none | Only accept requests from a gateway that sends this token and says who the visitor is. Without it the service hands out visitor sessions itself. |
| `ASPNETCORE_URLS` | `http://localhost:5000` | Where it listens. |

Or in a container, from the repository root:

```bash
docker build -f sandbox/Dockerfile -t holonet-sandbox .
docker run -p 5000:5000 holonet-sandbox
```

`dotnet run -- --check` starts the conductor, makes one real call and exits.

## Tests

```bash
dotnet test sandbox/HoloNET.Sandbox.UnitTests                # rules, arithmetic and the HTTP routes, no conductor
dotnet test sandbox/HoloNET.Sandbox.IntegrationTests         # every feature against a real conductor
dotnet run --project sandbox/HoloNET.Sandbox.TestHarness -- http://localhost:5000 2     # two visitors against a running service; a third number repeats HyperNET runs that many times, a fourth sets the players in each (2 to 6)
cd sandbox/browser-check && npm install && npx playwright install chromium && node check.mjs http://localhost:5000
```

The last one uses the page as a visitor would, at desktop and phone width; give it any address the page is served from. `.github/workflows/sandbox.yml` runs all four,
and the harness again on a shared conductor.
