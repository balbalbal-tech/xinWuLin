# Optional verified world resources for wanted observations

`TransferWorldCatalog.Load(packagePath, additionalWorlds)` keeps the existing four-world default and can additionally hold explicitly requested worlds from the exact authorized `maps_s.pak`. Calling `Load(packagePath)` or passing an empty list still holds only maps 100, 713, 718 and 723.

The package is exactly **27,162,910 bytes**, SHA-256 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`. A single file handle supplies all length-checked bytes; their hash is verified before parsing. All stems, enable values, `.wor` metadata and opaque server-region resources come from that verified byte image. No filesystem/worlddb fallback is used.

## Source findings

The independent audit in `source-availability.json` checks the original `killer_pos.txt` Git blob `9209288c1d3691be6eb1de6fce4ba900ff6f331d`, all **329 positions**, and their **22 distinct maps**, against the formal acceptance map list. All 22 maps have enabled source assignments, `.wor` resources and nonempty sets of server-region directory members in the package. No positions are removed from selection.

The 22 requested IDs are 103, 104, 106, 107, 151, 204, 207, 208, 209, 217, 218, 302, 303, 305, 309, 310, 311, 312, 600, 601, 602 and 604. The source audit records each exact GBK stem, `.wor` hash, rectangle, present/missing member counts, declared decoded region bytes and position count. All 22 original `MapName` values equal the final component of the package stem. The lifecycle source copy is byte-identical to the checked monster-configuration source. These are identity/name checks, with no coordinate-conversion implication.

- Together with the defaults, the 26 worlds contain 7,142 present server-region members and 4,056 absent members within their `.wor` rectangles; present members declare 15,031,977 decoded bytes
- Map 312 has a source rectangle with 1,160 cells. Optional worlds use a bounded 2,048-cell ceiling, while the previous default-world 1,024-cell bound is retained
- Map 600 has two byte-identical `World_600=1` assignments. Optional assignment resolution accepts repeated identical values and records both occurrences; conflicting values remain unavailable. Default assignments retain their existing strict one-occurrence requirement
- No explicit disabled value appears in this package's `WorldList`. Source-listed map 117 has no WorldList assignment and remains unavailable. Missing enable values never become implicit permission
- Missing individual region members are counted and remain absent; they are never fabricated or inferred from another map

`audit_sources.py` parses only the archive directory, map/worldset assignments and `.wor` rectangle metadata. It never decompresses or inspects region payloads. The managed loader additionally extracts and retains the actual opaque region bytes, with archive-level decoded-length checks. The test runner compares those runtime results against the independent metadata audit.

## API and integration contract

```csharp
using var worlds = TransferWorldCatalog.Load(packagePath, requestedMapIds);
var held = worlds.Snapshot();
var outcomes = worlds.SnapshotAvailability();
```

`Snapshot()` contains held resources only. `SnapshotAvailability()` contains the four defaults and every distinct requested map, ordered by map ID. Each immutable record exposes `Map`, `Stem`, `Status`, `MapAssignments`, `WorldsetAssignments`, `WorldsetValue` and nullable `Resource`. Request IDs must be positive; repeated IDs normalize deterministically and never duplicate resources.

`Status` is `held`, `map_assignment_missing`, `map_assignment_ambiguous`, `worldset_assignment_missing`, `worldset_assignment_ambiguous`, `world_disabled`, `wor_missing`, or `server_regions_missing`. Only `held` outcomes are admitted by the existing trusted resource-borrow seam. Invalid package identity, malformed metadata/rectangles or exhausted budgets fail the load rather than returning a partially validated catalog.

Safety bounds are implementation budgets, not recovered engine constants: at most 64 input optional IDs (including duplicates), 2,048 rectangle cells per optional world, 32,768 total cells, 4 MiB region bytes per world, 64 KiB per metadata member, and 64 MiB total decoded resource bytes. Declared sizes are checked before member extraction. Total decoded accounting includes list/worldset and `.wor` metadata. The existing four default worlds and their source stems remain unchanged.

The loader returns detached immutable metadata, not byte-buffer references. Catalog ownership of the underlying `.wor` and region arrays lasts until disposal. `Admit` retains the existing lock and borrow guard; reentrant disposal while a resource is borrowed is refused, callback exceptions release the borrow count, and disposal clears all held worlds and availability outcomes.

The integration owner may pass requested maps when creating the catalog and use the existing trusted `SetPositionFromServer` seam with authenticated, server-owned position state. This change adds no client movement/NewWorld opcode, terrain/collision check, coordinate conversion, arrival permission, trigger lifecycle or combat capability. Holding resources is not proof of original world-engine readiness or of navigation/passability at any of the 329 positions. No NPC records, templates, actor attributes or original Lua are parsed/executed here.

## Verification

Verified on 2026-10-06 with .NET SDK 8.0.425: the isolated project built with **0 warnings and 0 errors**, and **347 assertions passed**. `results/report.json` contains actual held-resource totals, per-world outcomes and hashes of the tested source files; `results/verification.json` records the build/run result. No original GS or original Lua was executed.

Regenerate the directory/metadata audit:

```sh
python tests/WantedWorldResources/audit_sources.py \
  /absolute/path/to/maps_s.pak \
  /absolute/path/to/candidate \
  /absolute/path/to/acceptance-config.json \
  tests/WantedWorldResources/source-availability.json
```

Build and execute only under the integration owner's serialized build lease:

```sh
dotnet build tests/WantedWorldResources/WantedWorldResources.Tests.csproj -m:1
dotnet tests/WantedWorldResources/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll \
  /absolute/path/to/maps_s.pak \
  /absolute/path/to/candidate \
  tests/WantedWorldResources/results/report.json
```

The runner checks source identity/all positions, all requested resources against the independent source audit, the unchanged four defaults, duplicate request normalization, source assignment multiplicity, missing assignments, detached snapshots, input work bounds, reentrant/nested borrowing, exception cleanup, idempotent disposal, package length/hash tampering and retained resources after source-path replacement. It uses the existing friend assembly identity to exercise the internal borrow seam without changing production visibility. Mutations are confined to temporary package copies in the test output directory and removed afterward.

The pinned source has no disabled flags or conflicting enable assignments. The report therefore distinguishes actual missing-assignment tests from those defensive implementation paths; it does not claim runtime coverage that was not exercised. Build/runtime verification is recorded in `results/report.json` only after execution; the source audit alone does not establish runtime retention.
