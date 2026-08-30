# DragonSword Companion

DragonSword Companion is an offline-first native Windows companion for Dragon Sword. The project is being built as a C#/.NET 8 WPF application; it is not a website wrapper and does not require a browser or local web server.

## Current status

Phase 0 establishes the solution boundaries, versioned contracts, read-only capture interface, supported-build manifest, and architecture tests. It does **not** attach to the game, read memory, calculate builds, or implement Phase 1 feasibility work.

## Safety boundary

The default application design is local-only and fail-closed. It forbids game/save writes, inventory automation, remote-thread execution, automatic network upload, calls against unknown game builds, and silent acceptance of invalid ownership links.

## Build and test

Requirements: Windows and the .NET 8 SDK.

```powershell
dotnet restore DragonSword.Companion.sln
dotnet build DragonSword.Companion.sln --configuration Release --no-restore
dotnet test DragonSword.Companion.sln --configuration Release --no-build
```

## Solution boundaries

- `DragonSword.Companion.Core`: deterministic contracts, validation, provenance, calculation and optimization boundaries; no WPF, process, database, network, or game dependency.
- `DragonSword.Companion.Capture`: read-only capture contracts only in Phase 0.
- `DragonSword.Companion.Storage`: local storage boundary; no implementation in Phase 0.
- `DragonSword.Companion.Desktop`: native WPF composition root.
- `tests/`: contract, architecture, capture, parity, and UI test projects.

No telemetry, account data, captures, logs, or local planning reports belong in the repository.
