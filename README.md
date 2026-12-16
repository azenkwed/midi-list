# MIDI List

[![Build and check](https://github.com/azenkwed/midi-list/actions/workflows/build.yml/badge.svg)](https://github.com/azenkwed/midi-list/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A small, open-source Windows utility that detects and lists MIDI input and output ports. Built with C# and Windows Forms, using Windows' built-in MIDI API without third-party runtime packages.

## Get the app

[**Download MIDI List for Windows x64**](https://github.com/azenkwed/midi-list/releases/latest/download/MidiList-win-x64.exe)

Open the downloaded executable to run the app. For a ZIP containing the app, license, and README, or to verify SHA-256 checksums, see the [latest release](https://github.com/azenkwed/midi-list/releases/latest). Release downloads are public and do not require a GitHub account.

Development builds are also available from successful [GitHub Actions runs](https://github.com/azenkwed/midi-list/actions/workflows/build.yml) as the `midi-list-win-x64` artifact; these require GitHub sign-in and expire according to the repository's retention settings.

The portable build includes .NET. It does not need an installer or administrator access. Builds are unsigned; there is no code-signing certificate bundled with this project.

## Features

- List input and output ports, including installed virtual MIDI ports and software synthesizers.
- Refresh automatically every two seconds, or manually.
- Search by port name or type and filter by direction.
- View port IDs, manufacturer/product IDs, driver versions, and output technology.
- Copy selected rows with Ctrl+C, or export the full scan to JSON.
- Enumerate ports without opening them or sending MIDI messages.

## Run from source

Requires Windows 10/11 and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/azenkwed/midi-list.git
cd midi-list
dotnet run --project src/MidiList
```

Connect and power on your controllers. Ports should appear on the next refresh. Install the manufacturer's MIDI driver if Windows does not expose a device.

## Build a portable executable

```powershell
dotnet publish src/MidiList -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o artifacts/win-x64
```

Run `artifacts/win-x64/MidiList.exe`. The self-contained build does not require .NET to be installed on the destination computer. Use `win-arm64` for Windows on ARM.

## Checks

```powershell
dotnet build src/MidiList -c Release
dotnet run --project tests/MidiList.Checks -c Release
```

The dependency-free checks validate native structure layouts, driver/type decoding, real Windows MIDI enumeration, and JSON round-tripping. Hardware counts vary by machine; no connected controller is required. GitHub Actions runs the build and checks on Windows.

## What the list means

This version uses [Windows Multimedia (WinMM)](https://learn.microsoft.com/en-us/windows/win32/multimedia/querying-midi-devices). It lists MIDI ports, not a physical USB device inventory. A controller can expose multiple ports; inputs and outputs remain separate, even when their names match. Virtual ports and software synthesizers can also appear.

Port IDs are zero-based per direction and may change after devices are connected or removed. Manufacturer and product IDs are WinMM identifiers (displayed in hexadecimal), **not USB VID/PID**. Port names are limited by the WinMM API to 31 characters. Enumeration does not prove that a port can be opened or is available exclusively to another application.

Devices not exposed through WinMM, including endpoints available only through newer MIDI APIs, are outside this first version. MIDI message monitoring, MIDI 2.0 discovery, macOS, and Linux are not implemented.

JSON export includes all ports from the latest scan regardless of the visible filters, along with a timestamp and any scan warnings. The utility has no telemetry or network features.

## Contributing

Issues and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) for development and validation steps, [the architecture notes](docs/architecture.md) for how detection works, and [troubleshooting](docs/troubleshooting.md) for missing ports.

## License

[MIT](LICENSE)
