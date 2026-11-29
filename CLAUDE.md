# Nasty — Claude Code guide

iOS app + small gateway to control a home TrueNAS (Pi-hole, storage, alerts, apps). See README.md for architecture, API and setup.

- `server/` — .NET 10 minimal ASP.NET Core. `dotnet test server/Nasty.slnx`. Pure parsing logic in `Services/HomeLabParsers.cs` (unit-tested); auth in `Auth/ApiKeyMiddleware.cs` (integration-tested via WebApplicationFactory).
- `ios/` — SwiftUI, iOS 17+, XcodeGen (`project.yml`; the .xcodeproj is generated, not committed). Can't be compiled on Linux — CI (`.github/workflows/ios.yml`, macOS runner) is the compile check.
- All config via env vars (`.env.example`); never hardcode hosts or keys.
- Write actions are deliberately allowlisted: Pi-hole toggle, app start/stop. Don't add destructive TrueNAS calls (dataset/pool delete, shutdown) without being asked.
- Keep `ios/Nasty/Sources/Models.swift` in sync with `server/Nasty.Server/Services/HomeLabModels.cs` (camelCase JSON).
