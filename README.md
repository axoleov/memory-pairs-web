# Memory Pairs — web edition

The Memory Meadow memory game, running as a web app instead of an Android app.

It is not a reimplementation: the game engine, rules, stages, scoring, validation, every screen and
the stylesheet are the **original compiled sources** from the phone build, re-hosted on ASP.NET Core
Blazor Server. Only the four Android-only pieces were replaced.

| Phone build | Web build |
|---|---|
| `Vault` (SQLCipher database + key file) | `WebStorage` → browser `localStorage` |
| `SecureStorage` key | *(gone — nothing secret is stored)* |
| `DeviceServices` (Android `AudioManager`, haptics) | `WebDevice` → the same `js/audio.js` calls, minus the ringer check |
| `BackupFiles` (Android document picker) | `WebBackup` → browser download / file input |

Everything else is untouched: `MemoryPairs.Core` (engine, `DataRules`, `StageGenerator`,
`ScoreService`, `MeadowJson`), `MeadowState`, `Words` + `Words.resx`, and all Razor components —
`Home`, `Game`, `Map`, `History`, `Settings`, `Profile`, `Guide`, `Parents`, `MainLayout`, `Routes`.

## Live on Render

**https://memory-pairs-web.onrender.com** — free Docker web service
(`srv-dc9t20flk1mc738cjpv0`, region Singapore), auto-deployed from
`github.com/axoleov/memory-pairs-web` on every push to `main`.

Free instances sleep after ~15 minutes idle; the first request then takes ~30 s to wake.
Nothing is lost, because all progress lives in the visitor's browser.

## What works

- Full game: stage peeks, flips, combos, hints/shuffles/peeks, points, star ratings, stage unlocking
- Stage map, score history with personal bests, profile with nickname/avatar/cosmetics, settings
- Parents area (backup export/import, PIN gate, erase), sound + speech, light/dark themes, EN/ES
- Progress is per-browser and survives reloads, redeploys and server restarts

## Storage model (important)

Progress lives in the browser's `localStorage` under `memory-pairs.v1`, as the app's own JSON
(the same `MeadowJson` contract, run back through `DataRules.Read` so a tampered file is rejected).
**Nothing is written on the server**, so there is no database to provision and no data to lose when
the host restarts or redeploys. The trade-off: progress is per browser and per device — clearing site
data or switching browsers starts a fresh meadow. The Parents area's encrypted JSON backup is the way
to carry a meadow between them.

## Run it locally

```bash
cd web
dotnet run --project src/MemoryPairs.Web        # http://localhost:5080
```

Requires the .NET 10 SDK. To pick another port: `ASPNETCORE_URLS=http://localhost:9000 dotnet run --project src/MemoryPairs.Web`.

## Deploy to Render

The repo contains everything Render needs: `Dockerfile`, `.dockerignore` and `render.yaml`.

### Option A — Blueprint (recommended)

1. Push this folder to a GitHub/GitLab repository.
2. Render dashboard → **New → Blueprint** → pick the repository → **Apply**.
3. Render reads `render.yaml`, builds the Dockerfile and deploys. First build takes ~3–4 minutes.

### Option B — manual web service

1. Push this folder to a GitHub/GitLab repository.
2. Render → **New → Web Service** → pick the repository.
3. Language **Docker**, Dockerfile path `./Dockerfile`, instance type **Free**, health check path `/`.
4. Create Web Service.

No environment variables are needed: the app listens on Render's `$PORT` automatically (see
`Program.cs`) and sets `ASPNETCORE_ENVIRONMENT=Production` from the Dockerfile.

### Notes about the free plan

- The service sleeps after ~15 minutes idle; the next visit takes ~30 seconds to wake. Nothing is
  lost when it sleeps (see *Storage model*).
- WebSockets are required (Blazor Server) and Render supports them out of the box.

## Layout

```
web/
├── Dockerfile                 # multi-stage .NET 10 build → runtime image
├── render.yaml                # Render Blueprint
├── src/
│   ├── MemoryPairs.Core/      # game engine, rules, models (unmodified original)
│   ├── MemoryPairs.Components/# all Razor screens as C# components (unmodified original)
│   └── MemoryPairs.Web/       # hosting: Program.cs, App.razor, web service implementations
│       └── wwwroot/           # app.css, js/audio.js (original) + js/store.js (new)
└── screenshots/
```
