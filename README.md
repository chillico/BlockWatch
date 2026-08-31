# BlockWatch

A small Windows desktop reminder for Amazon Flex delivery blocks.

Amazon releases a new batch of blocks for selection every 15 minutes. It is easy to lose
track of time while working at the computer and miss one. BlockWatch counts down to the
next selection window, counts down again while the window is open, and fills the whole
window green while you can actually select something.

The colour fill is the alert. It is designed to catch your eye from a second monitor at
the edge of your vision, where a small status light or a coloured line of text does not.

It has no direct interaction with the Flex mobile app. It is a clock that knows the
release schedule, nothing more.

![BlockWatch during and between selection windows](docs/screenshot.png)

## Install

Grab the latest build from the [Releases page](https://github.com/chillico/BlockWatch/releases):

- **`BlockWatch-Setup-x.y.z.exe`** — installer. Installs for the current user only, so it
  raises no administrator prompt, and adds Start-menu and optional desktop shortcuts plus
  an entry in Add/Remove Programs.
- **`BlockWatch-x.y.z-portable.exe`** — the same app as a single file. No install, no
  shortcuts; run it from wherever you like.

Both are self-contained: **no .NET runtime is required**. Windows 10 or 11, 64-bit.

### About the SmartScreen warning

The downloads are not code-signed, so Windows will likely show *"Windows protected your
PC"* the first time you run one. Click **More info**, then **Run anyway**. This is a
statement about the absence of a paid signing certificate, not about the file — the
source for exactly what you are running is in this repository, and the release binaries
are built from it by [GitHub Actions](.github/workflows/release.yml) rather than uploaded
by hand.

## The schedule

Windows open on the quarter hour and stay open for four minutes.

| Phase | Minutes past the hour | Display |
| --- | --- | --- |
| Selection window | :00–:04, :15–:19, :30–:34, :45–:49 | "Selection Ends in..." counting 4:00 down to 0:00, on green |
| Between blocks | :04–:15, :19–:30, :34–:45, :49–:00 | "Selection Opens in..." counting 11:00 down to 0:00 |

The countdown is mirrored into the title bar, so it stays readable from the taskbar when
the window is minimised.

## Alerts

The green fill always happens. Two optional alerts back it up for when the screen is not
in view, both fired at the moment a window opens:

- **Chime when selection window opens** — a built-in two-tone alert, repeated three times.
  It is shipped with the app rather than taken from the Windows sound scheme, so it sounds
  the same everywhere and still works with Windows sounds switched off.
- **Flash taskbar button** — flashes until you focus the window, and never steals focus.

Both are off by default and are remembered between runs in
`%APPDATA%\BlockWatch\settings.json`.

The title bar and taskbar icon also track the state: green wedges while a window is open,
grey wedges between blocks, an empty dial when the timer is stopped. The four wedges are
the selection windows drawn to scale on a 60-minute dial.

## Building

Requires the .NET 8 SDK on Windows.

```
dotnet build -c Release
dotnet run
```

That produces a framework-dependent build, which needs the .NET 8 Desktop Runtime present.
Release builds are self-contained instead, and are produced by pushing a version tag:
the [release workflow](.github/workflows/release.yml) publishes a single-file binary,
wraps it with [Inno Setup](installer/BlockWatch.iss), and attaches both to the release.

## Icons and sound

`tools/IconGen` generates the three `.ico` files into `logo/`. It is not part of the app
build. Run it when the mark or its colours change:

```
dotnet run --project tools/IconGen -- logo
```

The `--` separator matters: without it, `dotnet run`'s own flags are forwarded to the
generator and get treated as the output path.

`tools/SoundGen` does the same for the alert chime, writing `sound/chime.wav`:

```
dotnet run --project tools/SoundGen -- sound/chime.wav
```

Each icon holds seven sizes, and every size is drawn natively rather than resampled from
one master — below about 32px a to-scale wedge is thinner than the antialiasing, so the
small sizes widen the wedge and thicken the ring to survive.

## License

MIT — see [LICENSE](LICENSE).

Not affiliated with, endorsed by, or connected to Amazon. "Amazon Flex" is a trademark of
Amazon.com, Inc. BlockWatch is a clock: it does not connect to Amazon's services, and it
cannot see or select blocks for you.
