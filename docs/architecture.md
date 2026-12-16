# Architecture

MIDI List is a Windows Forms application targeting `net10.0-windows`. It uses .NET and Windows system libraries, with no third-party runtime packages.

## Detection

`MidiScanner.Scan()` calls `midiInGetNumDevs` and `midiOutGetNumDevs` from `winmm.dll`, then retrieves each port's capabilities with the Unicode `midiInGetDevCapsW` and `midiOutGetDevCapsW` functions. The result is a snapshot of `MidiPort` records plus warnings for individual ports whose capability query failed.

The interop structures use the Windows multimedia API's one-byte packing and fixed-length Unicode name fields. The check project verifies their native sizes and offsets to catch interop regressions.

Enumeration only queries capabilities. It does not open ports, send messages, or prove that another app can open them. A device removed during a scan can produce a warning; the next refresh retries enumeration.

## Window and refresh

`Program.cs` initializes Windows Forms and opens `MainForm`. The form performs the initial scan when shown. A timer requests a scan every two seconds while Auto refresh is enabled; the Refresh button requests an immediate scan. A guard prevents overlapping scans. Native enumeration runs on a worker task, and the form updates the grid on the UI thread.

The grid is rebound only when port records change or the user changes a filter. This preserves the current selection during unchanged automatic scans. Search matches port names and types without case sensitivity. Direction filtering uses the separate input/output designation.

## Export

Export JSON saves the entire latest successful scan, regardless of the grid's filters. The top-level fields are:

| Field | Meaning |
| --- | --- |
| `ScannedAt` | Local scan completion timestamp with UTC offset; null before the first completed scan |
| `Backend` | `Windows Multimedia (WinMM)` |
| `Ports` | Array of port records |
| `Warnings` | Capability-query warnings for that scan |

Each port includes `PortId`, `Direction`, `Name`, `ManufacturerId`, `ProductId`, `DriverVersion`, and `Technology`. Manufacturer and product identifiers are numeric in JSON and hexadecimal in the grid. They are WinMM identifiers, not USB VID/PID.

## Scope and limitations

Ports are not deduplicated by name. One physical device can have multiple inputs and outputs, and virtual ports can share names. Port IDs are temporary indexes scoped to a direction. The WinMM name field holds at most 31 visible characters.

This backend does not discover endpoints exposed only through other APIs, identify physical USB devices, or implement MIDI message monitoring. Adding another backend should retain explicit backend identity and avoid treating port names as stable identifiers.

## Build and validation

The GitHub workflow builds the app, runs the checks on Windows, and publishes a self-contained x64 executable as a workflow artifact. The console checks cover native structure layout, decoding, live enumeration, and serialization. Interactive UI behavior still requires manual verification.

API reference: [Microsoft's MIDI device querying documentation](https://learn.microsoft.com/en-us/windows/win32/multimedia/querying-midi-devices).
