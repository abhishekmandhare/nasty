# Nasty

Control your TrueNAS box from your iPhone: pause Pi-hole, check free space, see alerts, start/stop apps.

```
iPhone (Nasty, SwiftUI) ──Tailscale──► nasty-server :5080 ──┬─► Pi-hole v6 REST   (/api/dns/blocking)
     Bearer NASTY_API_KEY                                    └─► TrueNAS JSON-RPC  (wss://…/api/current)
```

The phone only holds `NASTY_API_KEY`; Pi-hole and TrueNAS credentials stay on the server.

| Folder | What |
|---|---|
| `server/` | ASP.NET Core (.NET 10) gateway, one Docker container. Tests: `cd server && dotnet test Nasty.slnx` |
| `ios/` | SwiftUI app — build steps in [`ios/README.md`](ios/README.md) |

## API (all `/api/*` need `Authorization: Bearer $NASTY_API_KEY`; `/health` is open)

| Method | Path | Notes |
|---|---|---|
| GET | `/api/overview` | Pi-hole + storage + system + alerts; each section fails independently (`{ "error": … }`) |
| GET | `/api/pihole` | `{ blockingEnabled, secondsUntilReEnable }` |
| POST | `/api/pihole` | `{ "enabled": false, "minutes": 10 }` — minutes optional (1–1440), auto re-enables |
| GET | `/api/storage` | pools (size/used/free) + datasets (used/available) |
| GET | `/api/info` | hostname, version, RAM total, uptime, load average |
| GET | `/api/alerts` | TrueNAS alerts |
| GET | `/api/apps` | TrueNAS apps + state |
| POST | `/api/apps/{name}/start` · `/stop` | queued TrueNAS job → 202 |

401 bad/missing key · 503 not configured · 502 Pi-hole/TrueNAS call failed.

## Setup on TrueNAS

1. `cp .env.example .env` and fill it in:
   - `NASTY_API_KEY`: `openssl rand -hex 32`
   - Pi-hole → Settings → Web interface/API → **app password** → `PIHOLE_PASSWORD`
   - TrueNAS → user menu → **API Keys** → `TRUENAS_API_KEY`. `TRUENAS_URL` **must be https** (TrueNAS revokes keys used over http).
2. `docker compose up -d` (image is built and pushed to GHCR by CI on `main`).
3. Install Tailscale on TrueNAS (Apps) and the iPhone.
4. Check: `curl -H "Authorization: Bearer $KEY" http://<truenas>:5080/api/overview`

## Roadmap

- **Claude connector:** expose the same actions as an MCP server so the Claude iOS app can control TrueNAS on your existing subscription. Write access stays allowlisted (Pi-hole toggle, app start/stop).
- Widgets, Siri Shortcuts ("pause Pi-hole").
- Push notifications (needs a paid Apple Developer account).

## Gotchas

- TrueNAS **revokes API keys used over plain http** — always `https://` (self-signed OK with `TRUENAS_VERIFY_TLS=false`).
- Pi-hole v6 doesn't like chunked request bodies — `PiholeClient` sends `StringContent` with Content-Length.
- `TrueNasClient` targets TrueNAS 25.04+ (JSON-RPC over WebSocket); the old 24.x REST API isn't supported.
- Free Apple ID builds expire after 7 days; re-run from Xcode.
