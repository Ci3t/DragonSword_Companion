# DragonSword Companion

DragonSword Companion is an offline-first native Windows companion for Dragon Sword. The project is being built as a C#/.NET 8 WPF application; it is not a website wrapper and does not require a browser or local web server.

## Current status

Phase 0 established the solution boundaries and contracts. Phase 1 verified exact-one-process discovery, executable hashing, supported-build rejection, bounded read-only process access, native code identity, and decoded sheet-stat candidates. The native calculation oracle is rejected because a safe callable ABI and detached-input behavior are not proven. Character identity and full live account/inventory reconciliation remain unresolved; the attempted UE4SS reflection route is disabled after a bounded live probe triggered an access violation.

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
- `DragonSword.Companion.Capture`: exact process identity and bounded read-only process access using `PROCESS_QUERY_INFORMATION | PROCESS_VM_READ` (`0x0410`).
- `DragonSword.Companion.Storage`: local storage boundary; no implementation in Phase 0.
- `DragonSword.Companion.Desktop`: native WPF composition root.
- `tests/`: contract, architecture, capture, parity, and UI test projects.
- `tools/DragonSword.Companion.Phase1Probe`: a diagnostic process/build/read feasibility probe; it does not write game memory.

No telemetry, account data, captures, logs, or local planning reports belong in the repository.
