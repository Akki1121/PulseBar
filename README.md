# PulseBar

**A lightweight, real-time network speed monitor that lives on your Windows taskbar. Built with .NET 11.**

![PulseBar on the taskbar](docs/screenshot.png)

I used NetSpeedMonitor for years. It sat quietly next to the clock and told me, at a glance, whether my internet was behaving. Then Windows 11 arrived, the old taskbar "deskband" technology it relied on was removed, and the tool stopped working for a lot of people.

PulseBar is my attempt to bring that little convenience back, built from scratch for modern Windows.

---

## What it does today

- Shows your live **download** and **upload** speed, updated every second
- Sits on the **taskbar**, just left of the system tray
- **Drag it** anywhere you like
- Has a **tray icon** with a right-click menu
- Lets you pick which **network adapter** to watch (or combine all active ones with "Auto")
- Can **start with Windows** (one click in the tray menu)
- Only ever runs **one copy** of itself, so no duplicate overlays

## Requirements

- 64-bit Windows 10 or Windows 11
- Nothing else. The download includes everything it needs.

## Getting started

### Download

Grab `PulseBar-v0.1.0-win-x64.zip` from the [Releases](../../releases) page, extract **all** the files into a folder, and run `PulseBar.App.exe`.

### Build from source

```powershell
git clone https://github.com/<your-username>/PulseBar.git
cd PulseBar
dotnet build
dotnet run --project src/PulseBar.App
```

Run the tests with:

```powershell
dotnet test
```

## How to use it

- **Move it:** click and drag the box.
- **Choose an adapter:** right-click the tray icon, then *Network adapter*.
- **Start with Windows:** right-click the tray icon and tick *Run at startup*.
- **Quit:** right-click the tray icon and choose *Exit*.

If PulseBar overlaps your tray icons or the clock, just drag it to where you want it.

---

## Honest shortcomings (for now)

PulseBar is young, and I'd rather tell you what's rough than have you find out. These are the things I already know about:

- **It forgets where you put it.** Drag it somewhere and it jumps back to the default spot next time you launch it.
- **Bottom taskbar only.** It assumes your taskbar is at the bottom of your main monitor. Side/top taskbars, auto-hide, and multiple monitors with different scaling aren't handled well yet.
- **It shows up in Alt+Tab.** It really shouldn't. That's on the fix list.
- **Placeholder tray icon.** It's currently a generic Windows icon, not a proper PulseBar one.
- **One look only.** The overlay is a dark rounded box with white text. It's readable everywhere, but it doesn't follow your Windows theme and you can't change it yet.
- **"Auto" can over-count.** Auto adds up all active adapters, so a VPN or a virtual adapter (like Hyper-V) can inflate the numbers. Picking your adapter manually fixes it for now.
- **Speeds only.** No usage history or totals yet.

## Coming soon

### Settings window
A proper home for everything that's currently buried in the tray menu: network adapter selection, run at startup, and all the appearance options below.

### Themes
This is the next big one. Planned:
- Light, dark, and "follow Windows" themes
- Transparent text with no box, like the original NetSpeedMonitor
- Pick your own font, text colour, and opacity
- A few ready-made presets, so you don't have to fiddle if you don't want to

### Taskbar polish
- Remember the position after you drag it
- Support for taskbars on the side or top, auto-hide, and multiple monitors
- Handle different display scaling properly
- Stay out of Alt+Tab
- A proper PulseBar icon

### Smarter speed display
- Choose your units: KB/s, MB/s, or Mbps
- Auto-scaling that doesn't jitter
- A smarter "Auto" adapter mode that ignores virtual adapters

### Usage tracking
- Session totals in a hover tooltip
- Daily and monthly data usage history, with a simple chart
- A tiny live traffic graph

### Nice to have, later
- Speed alerts (for example, "tell me if my download drops below X")
- Ping/latency display
- Installer and `winget` package
- Update notifications

## Roadmap

| Version | Focus |
|---------|-------|
| **v0.1** | Live speeds, taskbar overlay, tray icon, adapter selection, run at startup |
| **v0.5** | Settings window, themes, saved position, DPI/multi-monitor fixes, units |
| **v1.0** | Usage history and charts, installer, signed release, winget |

---

## Why isn't this a "real" taskbar plugin?

The original NetSpeedMonitor was a *deskband*, a component hosted inside the taskbar itself. Windows 11 removed that feature, so nothing can be embedded in the taskbar that way anymore.

PulseBar takes a different route: a small, borderless, always-on-top window positioned over the taskbar. It looks like part of the taskbar and works on both Windows 10 and 11, with the trade-off that it needs a bit of extra care around positioning (see the shortcomings above).

## How it's built

- **.NET 11** with **WPF** for the overlay
- **WinForms `NotifyIcon`** for the tray icon
- `System.Net.NetworkInformation` for reading adapter byte counters
- **xUnit** for tests

The solution is split so the logic can be tested without any UI:

```
PulseBar/
├── src/
│   ├── PulseBar.Core/    # speed calculation, formatting, network monitor (no UI)
│   └── PulseBar.App/     # WPF overlay, tray icon, startup handling
└── tests/
    └── PulseBar.Core.Tests/
```

## Feedback and ideas

Found a bug, or have a feature in mind? Please [open an issue](../../issues). I'm building this in the open and happy to hear what would make it more useful.

## About

Built by **Akshay Kumar Maurya**, a .NET developer, as a portfolio project and as a replacement for a tool I missed.

## License

MIT. See [LICENSE](LICENSE) for details.
