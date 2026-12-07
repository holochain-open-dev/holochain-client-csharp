# HoloNET sandbox

What [sandbox.holonet.oasisomniverse.one](https://sandbox.holonet.oasisomniverse.one) runs on: try HoloNET from a browser with nothing to install.

`HoloNET.Sandbox/` is a small ASP.NET Core service that uses the published HoloNET API, Client, ORM and HyperNET packages against a real Holochain conductor, which it downloads and
starts itself. The page is one static file, `HoloNET.Sandbox/wwwroot/index.html`. The service serves it, and it is also deployed as a static site
([HoloNETSandboxWebsite](https://github.com/NextGenSoftwareUK/HoloNETSandboxWebsite)): change it here and copy it there.

## What a visitor can do

| Feature | How it works |
|---|---|
| **Your data** | A private key-value store: `HoloNETAPI.SaveDataAsync`, `LoadDataAsync`, `DeleteDataAsync`. Keys are prefixed with the visitor's id, so the service never shows one visitor another's data. |
| **Shared board** | `HoloNETAPI.SaveSharedDataAsync`: one namespace every visitor reads and writes. |
| **Run a demo** | One click runs the API, Client or ORM demo and shows its output. |
| **HyperNET live** | 2 to 6 players, each its own Holochain agent, join a zone, move, message and leave. The page draws what really happened and the times measured in that run. All the players are on the sandbox's server, so the times don't include the internet between real players. |

## How it is hosted

The page calls the dev WEB4 API. The service runs beside WEB4 as a separate process in the same container, with its own conductor, started when a visitor needs it and stopped when nobody does.

- WEB4 signs each visitor in as a throwaway avatar and passes the request on, with a token that only the two processes know (`SANDBOX_GATEWAY_TOKEN`). Requests without it get a 404.
- The service and the conductor's admin interface listen on the host's own loopback address. The conductor is configured without a public Holochain network.
- Its data is temporary: when the service stops, everything in it, the board included, is deleted.

## Safety

- **It never runs code a visitor sends.** The page can only call the fixed operations in `Program.cs`; a demo is chosen by name from a fixed list.
- **Limits:** keys are 1 to 40 letters, digits, dots, dashes or underscores; values are at most 500 characters; 25 keys per visitor; board messages are 280 characters and the latest 100 are kept.
- **Rate limits, per address:** 240 requests a minute and 6 demo or HyperNET runs a minute. At most 2 run at once, each for up to 90 seconds, and there are at most 500 visitors.
- **Clean-up:** a visitor's keys are deleted after 30 minutes without use.
- **If the conductor stops answering** the service stops, rather than pretending to work, and the next visitor gets a fresh one.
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
| `HOLONET_ADMIN_URI` | none | Use a conductor you started yourself, instead of the service's own. |
| `HOLONET_HAPP_PATH` | `oasis.happ` next to the app | The hApp the demos install. |
| `SANDBOX_STATE_DIR` | a folder in the temp folder | Where the conductor's temporary data goes. |
| `SANDBOX_GATEWAY_TOKEN` | none | Only accept requests from a gateway that sends this token and says who the visitor is. Without it the service hands out visitor sessions itself. |
| `ASPNETCORE_URLS` | `http://localhost:5000` | Where it listens. |

`dotnet run -- --check` starts the conductor, makes one real call and exits.

## Tests

```bash
dotnet test sandbox/HoloNET.Sandbox.UnitTests                # rules and arithmetic, no conductor
dotnet test sandbox/HoloNET.Sandbox.IntegrationTests         # every feature against a real conductor
dotnet run --project sandbox/HoloNET.Sandbox.TestHarness -- http://localhost:5000 2     # two visitors against a running service
cd sandbox/browser-check && npm install && npx playwright install chromium && node check.mjs http://localhost:5000
```

The last one uses the page as a visitor would, at desktop and phone width; give it any address the page is served from. `.github/workflows/sandbox.yml` runs all four.
