# Nasty — iOS app

SwiftUI app for controlling TrueNAS from your phone. Tabs: **Home** (Pi-hole toggle, storage bars, system, alerts) · **Apps** (start/stop TrueNAS apps) · **Settings**.

## Build & install (free Apple ID)

1. On a Mac with Xcode 16+: `brew install xcodegen`
2. `cd ios && xcodegen generate && open Nasty.xcodeproj`
3. Target **Nasty** → *Signing & Capabilities* → pick your Personal Team; change the bundle id to something unique (e.g. `com.<yourname>.nasty`).
4. Plug in the iPhone, select it, press ▶. First time: iPhone Settings → General → VPN & Device Management → trust your certificate.
5. In the app: server `http://<truenas-tailscale-name>:5080`, key = `NASTY_API_KEY` → Test → Save.

Free-account builds expire after 7 days — press ▶ again.

App icon source: `design/AppIcon.svg` (re-export a 1024×1024 opaque PNG to `Nasty/Resources/Assets.xcassets/AppIcon.appiconset/AppIcon.png`).
