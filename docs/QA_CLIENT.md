# Godot client integration QA

## Final rendered verification

**2026-10-02: all-map tour 585 assertions, full gameplay/restart 209 assertions; zero failures and zero engine errors.** Final runs: `map-tour-final-v2` and `rendered-final-v2`. No screenshot or gameplay case was skipped. Summaries and exact source/map hashes are retained in `docs/evidence/`.

The only renderer warning is the cloud Mesa driver not supporting a VSync-mode change (once per native process). No Ogg resource leak remains. All 29 viewport captures were visually reviewed. Three camp placements and the global controls/status overlay were corrected and rechecked in v2.

The earlier clean headless run passed 198 assertions with no engine errors or warnings. Rendered runs add 11 successful screenshot assertions. The all-map tour additionally checks source Tilemap cell/geometry conservation, native mesh counts, exactly disclosed source gaps, real UI/server travel, ambient emitter ownership/release, and actual viewport capture.

## What this proves

`client/QA/Main.Qa.cs` and `Main.Qa.Phase2.cs` add opt-in `--qa-suite` mode to the real Godot client. Ordinary play is unchanged. Fresh disposable accounts are created on a loopback-only server; assertions observe actual TCP replies, authoritative snapshots, and live presentation/UI nodes. The harness never injects packets into the primary client, patches server saves, or changes health/inventory/quest/currency outside actual game actions.

This is **synthetic in-engine integration testing**, not manual desktop/CUA testing:

- Buttons activate their real `Pressed` handlers; forms and chat use actual `LineEdit` signals
- Keyboard actions use `Input.ParseInputEvent` with physical keycodes, which drive the normal movement/input logic
- World mouse events invoke the production `_UnhandledInput` callback with projected viewport coordinates; this bypasses HUD hit interception for distant points, so desktop pointer hit testing is not established
- The social counterpart is a second real TCP connection using production `GameConnection`; its direct protocol actions are explicitly labeled and do **not** count as counterpart frontend coverage
- The primary party/trade invitation, acceptance, cancellation, item/gold offer, current-revision confirmation, and settlement paths use actual primary UI controls

Headless runs mark screenshots `not_run`. Non-headless runs save the engine viewport only after `RenderingServer.FramePostDraw`, with distinct exercise/verify filenames. No external screen capture, OS interaction, CUA, or Xvfb is used by the worker.

## Run

Prerequisites: converted/imported assets, Godot .NET, and the supplied .NET SDK. This script does not run editor import or change asset caches.

```sh
bash client/QA/run-client-qa.sh
```

The runner builds server/client by default, starts both in the **same shell/network execution environment**, chooses an unused loopback port, and allocates a new private save/output directory. `QA_BUILD=0` uses an already built checkpoint; coordinate shared-checkout builds first. The server assembly directory is copied into the run output before startup, ensuring both persistence phases execute the same server binary even if another developer rebuilds later.

Credentials are randomly generated environment variables only; reports contain no password or session token. `umask 077` protects the isolated test save and logs. No original remote game service is contacted. QA accepts only `127.0.0.1`, `localhost`, and `::1`.

Set `DOTNET` and `GODOT_BIN` (or `GODOT`) to override executable paths. .NET may also be resolved from PATH; no machine-specific tool directory is required. The first script argument selects an output directory. The owner of the GUI may use `QA_HEADLESS=0` for rendered viewport evidence; this opens actual game windows and must be coordinated with GUI ownership.

Direct client invocation:

```sh
godot --headless --path client -- --server=127.0.0.1:9001 --qa-suite --qa-output=/absolute/output
```

Individual waits are finite. Each in-engine run is bounded at 900 seconds; the runner enforces 920 seconds plus termination grace. Servers are terminated and waited on through a shell trap, including failed runs.

## Baseline frontend scenarios

- Login/world initial visibility and short-form validation without connecting
- Actual registration, character roster replies, male/female creation and selection
- All four supported appearance IDs: 1011/m2, 1012/m1, 2011/w1, 2012/w2; alternate body model resource paths verified
- Character archive wrong-name disabled confirmation, cancellation without mutation, exact-name archive, active-list exclusion, separate restore confirmation, and restored-character re-entry
- Converted map meshes, actor meshes/animation tracks, authoritative HP/skill bindings
- All four WASD directions and click coordinate/movement binding
- Chat focus, authoritative echo/display, input clearing and focus release
- Inventory select/equip/unequip/re-equip and exactly one hand weapon attachment
- Horse `$mount` attachment, dismount removal, authoritative mounted state
- Training quest accept, target/cast combat, three kills, loot world node/pickup, claim
- Real enemy damage, potion use, death animation/disabled skills/revive overlay, camp revive
- Socket disconnect/reconnect, session resume, logout/password login

## Phase 2 frontend transactions

- Mounted 10001 → 10002 → 10001 travel through actual travel buttons; map scene, NPC positions, old-monster removal, camera, and mount attachment checked
- Map-specific hunt accepted before combat, authoritative progress/claim, exact advertised XP/gold, claimed action disabled
- Merchant catalog, potion purchase and exact debit, unused weapon sale and exact credit
- Armor/accessory purchases and simultaneous weapon/armor/accessory equipment; HP/defense bonuses
- Forge upgrade with exact advertised currency and material consumption
- Skill upgrade with exact currency and rank increase
- Actual private dungeon entry, in-instance disconnect/reconnect, three waves, final boss, reward amount/single-claim UI, and return to original overworld camp
- Friend addition and roster; private chat delivered only to intended counterpart and absent from world history
- Party invitation in both directions, recipient consent, roster, party chat, leave
- Trade invitation with no premature confirmation control; cancellation; incoming invitation explicitly accepted by primary UI
- Primary UI gold and owned item picker/quantity/add/submit; counterpart revised offer revokes confirmation; UI displays current revision before fresh bilateral confirmation
- Exact settled gold/item conservation and removal of completed trade controls

## Persistence

After gameplay, the primary client logs out. The runner cleanly terminates the actual server process, restarts its pinned binary with the same isolated disk save, and launches a fresh Godot client.

Checks compare character identity, map, exact gold/XP/level, full inventory including equipment/upgrade state, quest progress/claims, stopped position, mount, skill ranks, and stored friend. Transient party/trade state must be absent. Both client phases must pass; exercise alone never establishes restart persistence.

## Artifacts and exact-checkpoint verification

- `results-exercise.json`, `results-verify.json`: individual checks and limitations
- `summary.json`: both phases, hard engine errors, separate warnings, manifest links
- `checkpoint.json`, `phase2-checkpoint.json`: non-secret expected persistent game state
- `source-before.sha256`, `binaries-before.sha256`: exact source/server/client hashes
- `source-after-check.log`, `binaries-after-check.log`: drift checks; failed hashes fail aggregate validation
- `client-exercise.log`, `client-verify.log`: verbose engine logs including leaked-object diagnostics
- `server-initial.log`, `server-restarted.log`: server lifecycle
- `exercise-*.png`, `verify-*.png`: renderer-only screenshots when supported

Hard `ERROR:`, `SCRIPT ERROR:`, unhandled exceptions, missing phases, and source/binary drift fail the aggregate. Warnings remain visible separately. Fatal failures stop dependent scenarios; only recorded completed assertions count as passed. For an interrupted/failed run, generate its aggregate with:

```sh
python3 client/QA/summarize-client-qa.py OUTPUT_DIRECTORY
```

Test saves and logs live under ignored `client/QA/runs/`; **exclude this directory from distribution**. It contains disposable account persistence and pinned server copies, not game assets.

## Validation history

- 2026-10-02 17:16 UTC baseline: 91 assertions passed, 0 failed, 0 engine errors, on the earlier phase-A server. `client/QA/runs/baseline-20261002-1715/summary.json`
- 17:52 expanded trial: 155 assertions passed through complete dungeon progression and initial social flows, then the synthetic counterpart hit the legitimate one-second invitation rate limit. This was test pacing, not a production failure; spacing was corrected. This run was not final-source acceptance because archive UI landed concurrently.
- Verbose trial identified shutdown leaks specifically in Ogg music resources/playback. Production `GameAudio` owner added explicit stop/stream cleanup and source disposal for final retesting.
- **2026-10-02 17:57 UTC frozen-source full run: 198 assertions passed (179 gameplay/UI + 19 restart), 0 failed, 0 hard engine errors.** `client/QA/runs/final-20261002-1755/summary.json`. Both builds had zero warnings/errors. All 37 source hashes and all four binary hashes remained unchanged across both phases. Eleven screenshot checks were explicitly not run in headless mode; no transaction scenario was skipped.
- Both full-run exits still emitted the four-object Ogg shutdown warning after `_ExitTree` cleanup. A separate minimal native Godot script, `client/QA/probes/audio_shutdown.gd`, reproduced the same leak without client C# or TCP. Its `stop_wait` mode explicitly stopped music, cleared the stream/source, waited 250 ms, freed the player and then quit: zero warnings. Logs are `audio-probe-late.log` and `audio-probe-stop_wait.log` beside the final results. The production owner subsequently added `QuitCleanlyAsync`, which stops audio and flushes for 250 ms before quitting. QA now uses that same path. The 18:02 full rerun below verified zero warnings.

- **2026-10-02 18:02 UTC definitive clean run:** `client/QA/runs/final-clean-20261002-1800/summary.json`; 179 gameplay/UI + 19 restart assertions passed, no failures/errors/warnings. Both builds succeeded with zero warnings/errors; source/binary hashes stayed fixed and both server processes stopped cleanly.

## Remaining limitations

This suite samples two travel maps and one full map hunt, not all 29 maps' gameplay. It tests all three dungeon waves in one solo private instance; multiplayer instance balance and party-dungeon UI are separate concerns. The counterpart's UI, native desktop focus/pointer interaction, visual quality, animation aesthetics, and audible sound cannot be established by headless synthetic input. The independent protocol/server suite and root-owned manual native GUI checks complement these tests; none is silently substituted for another.

## Opt-in rendered 29-map tour

Added after native acceptance discovered omitted Unity Tilemap floor layers. **Implementation/build validation only so far; do not run until the map conversion owner freezes its regenerated payloads.** It is separate from the existing 198-assertion gameplay/restart flow and is off by default.

The GUI owner can run, from `target`:

```sh
QA_MAP_TOUR=1 QA_HEADLESS=0 \
  DOTNET=/path/to/dotnet GODOT_BIN=/path/to/Godot_mono \
  bash client/QA/run-client-qa.sh /path/to/tour-output
```

Alternatively launch the actual rendered client with `-- --server=127.0.0.1:PORT --qa-map-tour --qa-output=/absolute/output`. `--qa-map-tour` works without `--qa-suite`; if both are supplied the dedicated tour is selected. Headless mode is rejected, not reported as screenshot success.

The tour registers one fresh disposable account and creates/selects its character through the normal UI, obtains the actual server MapList, and requires exactly 29 unique available destinations. Each subsequent map is entered through its real `Travel_{mapId}` UI action. It checks authoritative map/self state, MapLoader ID, visible unique map root, mesh and player/NPC presentation, then settles and saves an actual post-draw viewport PNG. Corrected Tilemap payloads must contain active layers and visible cells. The tour enforces source-cell conservation (visible + null-sprite + inactive), emitted batch tile/vertex totals, actual native ArrayMesh vertex counts, and the new MapLoader Tilemap counters. A scenery-only payload cannot pass these floor-coverage assertions. It does not fabricate packets, alter saves, reposition the character, or copy map assets.

Outputs:

- `map-tour-map-<mapId>.png`: one engine viewport capture per successfully visited map; filenames contain only map IDs
- `map-tour.json`: incrementally saved map status, exact successes/failures/not-run counts, payload size, load time, capture time, observed FPS, average and p95 wall-clock frame interval, sample count, mesh count, complete Tilemap coverage statistics, engine diagnostics, and five slowest load/frame rankings
- `results-map-tour.json` and `summary.json`: engine checks and complete-tour aggregate; success requires all 29 maps and all screenshots
- `client-map-tour.log`: full verbose log, including shutdown warnings/errors occurring after the in-engine logger is detached
- `maps-before.sha256` / `maps-after-check.log`: payload/catalog immutability verification without copying assets

A Godot `Logger` captures engine, script and shader errors plus warnings, tagged to the map being loaded. Engine errors fail acceptance even if subsequent maps are captured. A fatal travel/assertion failure preserves earlier captures and marks unvisited destinations not run; missing maps are never counted as passes. Source and binary drift checks also remain enabled.

Map loading waits are bounded at 60 seconds. The whole rendered tour has an 1800-second in-engine ceiling and 1840-second external timeout; a blocked renderer is still bounded by the outer process timeout. Current performance sampling settles for at least six frames plus 0.6 seconds, then observes another 1.2 seconds. **FPS and frame time are observational only**, with no fixed threshold on cloud/software renderers. Capturing a map does not prove its floor artwork is correct; the PNGs still require actual visual inspection.

Compile validation: full client build passed with zero warnings/errors; shell syntax and Python reporter compile checks passed. No tour, server, or native GUI was started by the implementing worker.


### Audited textureless source cell

The converter exposes `statistics.sourceNullTextureTileCells` as an explicit **subset** of `nullSpriteTileCells`. Exactly one is permitted on map 10009; every other map must report zero. The tour still requires the unchanged conservation equation `sourceTileCells = visibleTileCells + nullSpriteTileCells + inactiveTileCells`, all visible-cell geometry, and exact native Tilemap batch/vertex counts.

Map 10009's original Sprite has texture fileID 0 in both render-data blocks. Its cell coordinates, original sprite GUID/name, reason and source TileBase reference remain in `tilemaps[].unresolvedCells`, with a source conversion warning. The tour requires and preserves that metadata/warning, reports `SourceNullTextureCells` separately, and does not invent a replacement or count it as rendered. `sourceCoverageComplete` remains false when this audited source gap is present, even when all 29 tour checks/captures pass. This is a known source-data warning, separate from engine warnings/errors. No other floor validation is relaxed.

## Clean tracked checkout and documented launchers

Final code commit `b805f1844cb43e467bde3f546e12b6f2de1bcf16` was checked out separately. Immutable tracked asset bytes were hardlinked to avoid a second multi-gigabyte copy; import/UID sidecars were independently copied. No existing `.godot` import cache was reused. Fresh server/client builds and the complete first editor import succeeded with zero warnings/errors. Both gameplay phases then ran through the shipped `scripts/run-local.sh`, with a real server stop/restart using only the new checkout's disposable saves: 198 assertions passed, 0 failed, 0 engine errors/warnings. Headless captures remain explicitly not run. Source/binary checksums matched and `git status --porcelain` was empty afterward. See `docs/evidence/clean-checkout-summary.json`. Subsequent delivery edits change documentation/evidence only.
