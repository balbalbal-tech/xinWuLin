# Configured-world map point walking acceptance

This explicit QA harness exercises the actual `Business.tscn` configured-world entry, `NewConfiguredWorldMain`, native map UI input, production TCP connection, complete Host and authoritative save. It does not call a gameplay handler directly or replace movement admission.

## Prerequisites

- Linux, .NET 8 and Godot 4.6.3 Mono.
- A current built client project with its original map 25, navigation, ground, rendering, texture, hero, UI/font assets and the calibrated `assets/ui/source/worldmap/local/25.png`. Keep `client/QA/ConfiguredWorldPointWalk.gd` in that project.
- A complete matching built Host output directory, including its dependencies. Build the production client and Host first; this harness does not provision assets or build the game.
- Run with the normal CI memory/disk/time limits and the shared runtime exclusion used by other game tests. Godot gets a 60-second deadline; the fixture Host also has a bounded lifetime. A missing asset, engine error, rejected input or Main startup failure is a failure, never a skipped success.

Build the small fixture controller:

```sh
dotnet build tools/qa/configured-world-point-walk/PointWalkHost.csproj \
  -p:HostBin=/absolute/path/to/current/host/output
```

Run against a fresh output directory:

```sh
python3 tools/qa/configured-world-point-walk/run.py \
  --client-project /absolute/path/to/built/client \
  --host-bin /absolute/path/to/current/host/output \
  --controller /absolute/path/to/PointWalkHost.dll \
  --godot /absolute/path/to/godot-mono \
  --output /absolute/path/to/new/attempt
```

The runner binds only an ephemeral loopback port and creates a separate synthetic configuration, empty population and initial character save under the new output directory. Linux HOME/XDG/temp output is isolated beneath that attempt as well. Its fixed test access string belongs only to that disposable loopback fixture. It never opens or imports an existing player save. The original map/nav geometry remains unchanged. Legacy packed-population digest metadata is deliberately unused, matching the production reader; no asset hash/length validation is introduced.

## Assertions and evidence

1. Actual Main loads original map 25 and its hero at the acknowledged initial position.
2. Native M and pointer input reach the current-map directory and calibrated local canvas.
3. A complete left click requests a nearby target selected using actual Host navigation. Main stays open and renders the authoritative endpoint.
4. A second double-click press does not add another accepted move. Escape closes the map and M reopens it.
5. After normal shutdown, the real saved position matches the clicked endpoint, stays on map 25/epoch 11 and advances revision exactly 21→22.

`MAIN-POINT-RESULT.json`, `PERSISTED-POINT-RESULT.json`, `RESULT.json`, Host/Godot logs and snapshots of the executed runner/driver are kept in the attempt directory. Any first error aborts the attempt; a short graceful shutdown is attempted before termination. Reuse neither failed output directories nor their save data.

This covers this NEW configured-world profile on original map 25 assets. It does not claim natural registration, all-map/portal-network coverage, mobile female-taskflow coverage or physical-device visual acceptance.

The fixture intentionally contains no portals. Its unchanged map/epoch assertion (reported as `noImplicitTravel`) only describes this empty-portal world; it is not a portal-contact or cross-map-travel end-to-end test.
