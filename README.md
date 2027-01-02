<p align="center">
  <img src="logo/image_logo.svg" alt="GotifyWin Logo" width="128" height="128" />
</p>

<h1 align="center">GotifyWin</h1>

<p align="center">
  <strong>A sleek, minimal, and deeply configurable <a href="https://gotify.net">Gotify</a> push notification client designed for Windows 11.</strong>
</p>

<p align="center">
  <a href="https://github.com/roscocheeta/gotify-win-client/actions/workflows/ci.yml"><img src="https://github.com/roscocheeta/gotify-win-client/actions/workflows/ci.yml/badge.svg" alt="CI Status" /></a>
  <a href="https://github.com/roscocheeta/gotify-win-client/actions/workflows/codeql.yml"><img src="https://github.com/roscocheeta/gotify-win-client/actions/workflows/codeql.yml/badge.svg" alt="CodeQL Security" /></a>
  <a href="https://github.com/roscocheeta/gotify-win-client/releases"><img src="https://img.shields.io/github/v/release/roscocheeta/gotify-win-client?include_prereleases&color=blue" alt="Latest Release" /></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT" /></a>
  <a href="https://microsoft.com/windows"><img src="https://img.shields.io/badge/Platform-Windows%2011%20%7C%20Windows%2010-0078D4?logo=windows" alt="Platform" /></a>
  <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet" alt=".NET 10.0" /></a>
</p>

GotifyWin is built specifically for homelab operators, sysadmins, and developers who route notifications from **Home Assistant, Uptime Kuma, Proxmox, TrueNAS, Docker, Sonarr, Plex, and CI/CD pipelines** to their Windows 11 desktop.

Unlike legacy tray wrappers, GotifyWin brings **Windows 11 Fluent 2 aesthetics**, a **4-tier granular filtering engine**, an **ultra-sleek floating HUD overlay**, and an intelligent **Do Not Disturb (DND) suite**.

---

## 🚀 Quick Download & Install

You do **not** need to install the .NET SDK or any dependencies to use GotifyWin.

1. Head to the **[Latest Release](https://github.com/roscocheeta/gotify-win-client/releases/latest)** page.
2. Download **`GotifyWin-v1.0.0-win-x64-standalone.zip`** (self-contained, runs out of the box).
3. Extract the folder and launch `GotifyWin.exe`.
4. Enter your Gotify server URL (e.g. `https://gotify.homelab.lan`) and Client Token.

> [!NOTE]
> **Windows SmartScreen Notice**: Because GotifyWin is a freshly released open-source project without a paid corporate signing certificate, Windows SmartScreen may display an *"Unrecognized app"* warning on first launch. Click **More info** $\rightarrow$ **Run anyway**. You can verify our full test suite and inspect all source code directly here on GitHub.

---

## 📸 Screenshots & UI Overview

### 🌙 Dark Mode — Message History Feed
![GotifyWin Dark Mode Message Feed](assets/screenshots/gotifywin-dark-feed.png)

### ☀️ Light Mode — Filter Rules & Smart Noise Recommendations
![GotifyWin Light Mode Filter Rules](assets/screenshots/gotifywin-light-rules.png)

---

## Key Features

### 📱 Selective App Management
* **App Auto-Discovery & Instant Sync**: Automatically syncs applications from your Gotify server (`GET /application`) at startup, on reconnect, and immediately when messages arrive from newly created apps—ensuring real app names and icons appear right away.
* **Configurable New-App Default**: Choose whether newly discovered Gotify apps are auto-enabled or muted by default until you approve them, plus 1-click **Mute App** (`🔕`) directly on HUD banners.
* **Per-App Controls**: Toggle notifications per application on/off with one click.
* **Local Icon Caching**: Automatically downloads and caches application icons (`/application/{id}/image`) so notifications display service logos (Home Assistant, Docker, Uptime Kuma, etc.).
* **Per-App Priority Thresholds**: Configure individual minimum priority filters per application.

### ⚡ Intelligent Noise Reduction & Filter Rules
* **Automated Pattern Detection**: Analyzes local notification history using deterministic variable-masking clustering (normalizes timestamps, durations, numbers, IPs, and hashes) to detect repetitive operational noise (minimum 5 occurrences).
* **💡 Smart Noise Recommendations**: 1-click `[🔕 Silent Log]` (suppresses desktop popups/chimes while keeping the record) or `[🔇 Drop]` directly from automated suggestion cards.
* **⚙️ Manual Rule Builder**: Multi-condition rules targeting Application, Field (Title, Message, Application Name), and Operators (Contains, StartsWith, EndsWith, Exact Match, Regex) with custom actions.
* **⚡ 1-Click Rule Creation**: Click "Create Rule" on any past notification in history to instantly pre-fill the builder with its application name and patterns.
* **Audit Tagging & Log Flagging**: Silently logged messages are visibly tagged in the feed with an interactive badge (`🔕 Filtered: <RuleName>`), providing complete transparency.
* **Safety First**: Intelligent safeguards prevent muting high-priority alerts ($\ge 7$) or notifications containing failure keywords (`error`, `down`, `critical`, `failed`, `corrupt`).
* **Anti-Spam / Flap Debounce**: Deduplicates flapping monitor alerts within a configurable time window (3s–60s) with duplicate counters (`x5`).

### 🗂️ Message History Feed
* **Chronological Sorting & Live Relative Times**: Notifications are strictly sorted newest-first by date and message ID across WebSocket streams, history fetches, and re-connections. Relative time badges (*"Just now"*, *"5m ago"*, *"2h ago"*) automatically refresh every 30 seconds.
* **Dual Layout Modes**:
  * **Detailed View**: Rich multi-tier cards with service icons, priority tags, full markdown text, attached image thumbnails, and one-click action buttons.
  * **Compact View**: High-density 36px single-line layout displaying 4× more notifications on screen with inline action buttons.
* **Hide Filtered Messages**: One-click header toggle (`🔕 Hide Filtered`) to instantly hide silenced/dropped messages from view.
* **Full Search & Filter**: Real-time keyword search and per-application filtering.

### 🔔 Maximum Presentation Customization
* **Delivery Modes**:
  * **Custom Fluent HUD Banner (Recommended)**: An ultra-clean, rounded, borderless floating window with Mica/Acrylic material. Features a visual 2px countdown progress bar that pauses on mouse hover, directional screen stacking, and quick action buttons (*Open Link*, *Dismiss*).
  * **Windows 11 Native Action Center Toasts**: Integrates into the Windows 11 notification drawer (`Win + N`) with deep history and protocol activation.
  * **Hybrid Mode**: Instant glanceable floating HUD + Action Center history.
* **Workstation Unlock Missed Summary Alert**: When unlocking your workstation after being away, GotifyWin displays a smart summary alert aggregating notifications received while you were gone (*e.g. "You missed 5 notifications from BackupServer, HomeAssistant, and Plex"*).
* **Interactive Toast Actions**: Supports Gotify `client::notification.actions` and `actions` extras for clickable URL buttons (`view`) and HTTP webhook triggers (`http`) directly within Custom Fluent HUD banners, Windows 11 Native Toasts, and the Message Feed—with strict `http`/`https` scheme validation, method whitelisting, and token-isolated execution.
* **Custom Positioning**: Screen placement in `Bottom-Right`, `Top-Right`, `Top-Left`, `Bottom-Left`, `Top-Center`, or `Bottom-Center`.
* **Adjustable Duration**: Configure auto-dismiss timeout from 2 to 20 seconds.
* **Priority-Tiered Audio Profiles & Sound Schemes**:
  * **4 Curated Schemes**: Choose between **Modern Fluent** (crystalline harmonic chords), **Homelab & Tech** (crisp digital synth pulses), **Subtle Acoustic** (gentle wooden taps and marimba plucks), and **Classic Windows** (standard bell tones).
  * **Priority Tier Differentiation**: Automatically plays distinctive tone variants based on message urgency (Low 1-3, Normal 4-6, High 7-8, Urgent 9-10).
  * **Zero-Disk-I/O In-Memory Playback**: Audio assets are preloaded into memory streams and played in under 1 millisecond.
  * **Acoustic Rate Limiter**: 150ms debounce cooldown prevents overlapping audio popping/distortion during notification bursts while allowing high-priority alerts to supersede immediately.
  * **Chime Volume Slider & Previews**: Set custom volume (0% to 100%) with 1-click in-app audio tier previews.
  * **Per-App & Custom Overrides**: Map custom `.wav` or `.mp3` audio files to specific applications or custom priority tiers with built-in UNC network path rejection, 5 MB file size ceilings, and strict audio header validation (RIFF/WAVE and ID3v2/MPEG frame sync).

### 🌙 Comprehensive Do Not Disturb (DND) Suite
* **System Tray Quick Snooze**: Toggle DND or select timed snooze presets (*30 minutes*, *1 hour*, *4 hours*, or *Until Tomorrow 8:00 AM*).
* **Indefinite Silence**: "On until I turn it off" option in both the tray context menu and header flyout.
* **Scheduled Quiet Hours**: Automatic silent logging during defined sleep/focus periods (e.g., 22:00 to 07:00).
* **Emergency Breakthrough**: Configurable threshold (e.g., Priority $\ge$ 8) that breaks through DND for critical emergencies (e.g. water leak, disk failure, power outage).
* **Smart Gaming & Fullscreen Suppression**: Win32 `SHQueryUserNotificationState` detection automatically suppresses popups during fullscreen DirectX games, movies, and presentations.

### 🔒 Security-Hardened Architecture
* **Automated Security & Supply Chain Auditing**: Every pull request and release is validated by **GitHub CodeQL** (semantic taint tracking), **.NET 10 Built-in Security Analyzers** (`<AnalysisModeSecurity>All</AnalysisModeSecurity>`), **Gitleaks** (secret scanning), **CodeRabbit**, and **.NET 10 NuGetAudit** (transitive vulnerability checking).
* **Windows DPAPI Credential Protection**: Server client tokens are encrypted at rest using Windows Data Protection API (DPAPI) with salted application entropy.
* **Origin Isolation**: Client tokens are strictly restricted to the configured Gotify origin and never transmitted when fetching external app icons.
* **Protocol Whitelisting**: Click action links strictly enforce `http://` and `https://` schemes, preventing arbitrary OS protocol execution.
* **XML 1.0 Sanitization**: Native toast payloads are stripped of invalid ASCII control characters and safely XML-escaped.
* **ReDoS Protection**: Regex evaluation is constrained by a 50ms timeout and cached via pre-compiled expressions.
* **Frame Limits**: WebSocket streams enforce a 512 KB payload ceiling to prevent Large Object Heap memory exhaustion.
* **Atomic File Writes**: Configuration updates use atomic temporary file replacement, preventing config corruption on crashes.
* *For complete threat modeling and architecture details, see [SECURITY_ARCHITECTURE.md](docs/SECURITY_ARCHITECTURE.md).*

---

## 🛠️ Building From Source

### Prerequisites
* Windows 10 (version 19041+) or **Windows 11** (recommended).
* [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

### Build & Run
```powershell
# Clone the repository
git clone https://github.com/roscocheeta/gotify-win-client.git
cd gotify-win-client

# Run all 276 automated tests
dotnet test GotifyWin.sln

# Launch the app
dotnet run --project src/GotifyWin/GotifyWin.csproj
```

### Build Portable Executables
To create standalone executables without an installer:
```powershell
# Self-contained (no .NET required on target machine)
dotnet publish src/GotifyWin/GotifyWin.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish/standalone/

# Framework-dependent (~2.5 MB lightweight)
dotnet publish src/GotifyWin/GotifyWin.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o publish/light/
```

---

## 🧪 Testing & Verification

The project includes an extensive test suite covering filter routing, debounce caches, quiet hour timespans, message parsing, WebSocket resilience, and OS integration contracts:

```powershell
dotnet test GotifyWin.sln
```

```
Test run for GotifyWin.Tests.dll (.NETCoreApp,Version=v10.0)
Total tests: 276
Passed: 276
Failed: 0
Skipped: 0
```

---

## 🗺️ Roadmap

Planned milestones and upcoming platform enhancements:

- [x] **.NET 10 LTS Framework Upgrade**: Upgraded to .NET 10 LTS (supported through November 2028) for improved JIT throughput, GC/WPF enhancements, built-in security analyzers, and active Microsoft security patching.
- [x] **WinGet Distribution**: Added validated WinGet manifests (`Moniker: gotifywin`, `PackageIdentifier: roscocheeta.GotifyWin`), automated `winget-releaser` workflow, and WinGet install-path detection suggesting `winget upgrade gotifywin`.
- [x] **Interactive Toast Actions**: Support Gotify action extras for clickable webhook triggers and URL action buttons directly within Windows notification banners.
- [x] **Custom Audio Profiles**: Priority-tiered sound schemes, per-application audio overrides, and in-memory volume scaling.

---

## 🤝 Contributing

Contributions, bug reports, and suggestions are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) for details on our code style, architecture, and pull request process.

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
