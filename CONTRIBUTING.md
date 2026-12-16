# Contributing to MIDI List

## Development setup

Use Windows 10 or 11, Git, and the .NET 10 SDK. No IDE is required; Visual Studio or VS Code can open the project if you prefer.

```powershell
git clone https://github.com/azenkwed/midi-list.git
cd midi-list
dotnet run --project src/MidiList
```

Application code is in `src/MidiList`. Native API and serialization checks are in `tests/MidiList.Checks`. See [architecture](docs/architecture.md) for responsibilities and limitations.

## Before opening a pull request

```powershell
dotnet build src/MidiList -c Release
dotnet run --project tests/MidiList.Checks -c Release
git diff --check
```

Keep changes focused. Explain the problem, the resulting behavior, and how you verified it. For UI changes, include a screenshot and check both an empty list and a populated list where possible. Do not commit `bin`, `obj`, `artifacts`, generated executables, or personal device exports.

The check project is a console executable, so use `dotnet run` as shown above rather than `dotnet test`. Checks must work on Windows without a connected controller. Add checks for meaningful changes to native interop, decoding, or export behavior.

Match the existing C# style: four-space indentation, nullable annotations, descriptive names, and small focused methods. Preserve separate input/output ports and duplicate port names; names are not unique hardware identifiers.

## Reporting bugs and requesting features

Use the [issue tracker](https://github.com/azenkwed/midi-list/issues). For detection problems include Windows version, app version or commit, controller model, driver version, and which ports you expected. Mention whether another MIDI app can see the ports. See [troubleshooting](docs/troubleshooting.md) first.

Review screenshots and JSON exports before posting them. Share only information relevant to reproducing the issue.

## License

Contributions are provided under this repository's [MIT license](LICENSE).
