# Orbital Command Console — Space Station Operations

**PRG271 / PRG2781 C# console-based operations simulation**

This repository contains a restored C# console application and its original static project showcase. The assessed application is the console program; the website is a presentation layer.

## What the system does

- Tracks station life-support oxygen reserves and station-module status.
- Drains oxygen on an independent background monitoring thread.
- Raises a critical oxygen event when reserves fall below the safety threshold.
- Automatically sheds non-essential module power during a critical oxygen event.
- Restores non-essential modules when oxygen recovers above the restoration threshold.
- Docks a resupply pod and replenishes oxygen exactly once.
- Manages a crew roster, validates EVA buddy availability, and prevents removal of an astronaut while on EVA.
- Demonstrates encapsulation, abstraction, inheritance, polymorphism, interfaces, custom exceptions, delegates/events, threading, locking and file logging.

## Actual console execution evidence

The following transcript was captured by building and running the repository's C# executable on a Windows GitHub Actions runner. The automated session exercised station status, resupply docking, EVA start/end and clean shutdown.

[Read the captured console session](assets/demonstrations/orbital-console-session.txt)

This is authentic process output, not a mock terminal image or a video recording. See [visual evidence provenance and reproduction](docs/VISUAL_EVIDENCE.md) for the capture workflow and its limitations.

## Requirements

- Windows 10 or later
- Visual Studio 2022 or MSBuild
- .NET Framework 4.7.2 Developer Pack
- .NET 10 SDK for the standalone domain regression checks

## Build and run the console application

From the repository root in PowerShell:

```powershell
msbuild "PRG271_Project/CompleteFinalSpaceStation/CompleteFinalSpaceStation.csproj" /p:Configuration=Release /p:Platform=AnyCPU
& ".\PRG271_Project\CompleteFinalSpaceStation\bin\Release\CompleteFinalSpaceStation.exe"
```

The application writes its log to the current Windows user's Local Application Data folder under `OrbitalCommandConsole/log.txt`.

## Menu

1. Check station status
2. Dock resupply pod
3. Start EVA
4. End EVA
5. Exit system
6. Hire astronaut
7. Remove astronaut

The default roster contains a commander and an EVA specialist so the EVA workflow can be demonstrated immediately.

## Run automated domain checks

```powershell
dotnet run --project tests/DomainChecks.csproj --configuration Release
```

The checks cover oxygen bounds, invalid drain values, module power state, EVA lifecycle and invalid transitions, background monitoring, critical alerts, power shedding, oxygen restoration and supply-pod docking.

## Showcase website

The static showcase is in `docs/`. Open `docs/index.html` locally or serve it with a local static server. GitHub Pages can publish from the `docs` folder.

## Repository layout

- `PRG271_Project/CompleteFinalSpaceStation/` — C# console application and project file
- `tests/` — dependency-free domain/integration regression checks
- `docs/` — static portfolio showcase, assets and downloadable source excerpts
- `.github/workflows/ci.yml` — Windows build and automated validation

## Operational limitations

This is an educational simulation, not a real spacecraft control system. Oxygen and power values are simulated, the crew roster is in-memory, and log files are local to one Windows user. It is not designed for real-life safety-critical use.
