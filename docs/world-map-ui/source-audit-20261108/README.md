# Static original-map coverage audit, 2026-11-08

Independent data/tooling change based on b40e2c87871573553ad2340f415fc12a3b67d7a2. It does not contain the zoom-center or exact-ID-search candidates and does not change game code, source images, navigation, saves or entry rules.

## Findings

- All three map profiles contain **189 configuration rows**. Each retains **29 NativeNavigationAvailable** rows. The NEW168-170 profile separately adds two experimental navigation definitions. A 31-map runtime scope is therefore **29 native + 2 experimental**, not 31 recovered native maps.
- All **31 materialized original UI PNGs** pass byte-count, SHA256, Git-blob and PNG-header/dimension verification against their committed provenance. Total size: **29,874,964 bytes**. These comprise the world/title art plus **29 local-map images**.
- Every native-navigation map has both source calibration and its materialized local image. The two experimental maps **168 胭脂小筑 and 170 洞房花烛 have calibration but no local-map PNG** in this asset subset. Opening detail therefore follows the existing missing-image notice, not a recovered bottom map. Their retained source image paths and Git blobs are in the existing missing-resource report.
- **173** source calibrations and **78** overview anchors are internally valid and agree with provenance counts. **16** of the 189 configured maps lack calibration: 130, 131, 132, 133, 135–144, 167 and 512. No coordinates are invented for these maps.
- The existing **160-row missing-local-map-resource report is current** for the base profile, including scene IDs, availability and calibration presence.
- Map **1** is native and has a local image but lacks a source overview anchor. This agrees with the recorded original overview exclusion of map1; it is not grounds to fabricate an anchor or remove the existing searchable directory entry.
- **25** local maps have authored logical dimensions that differ from the PNG's physical pixel dimensions. These are separate source facts. For example, Quanzhou's logical size is 1440×864 and its stored PNG is 1024×512. **Do not “fix” calibration to PNG dimensions** based on this comparison. The existing client intentionally uses source `auto_map_setting` logical dimensions. The initial audit prototype wrongly asserted equality; that assertion was removed after checking this distinction, without modifying any game data.

## Reproduce

From the repository root:

    python3 tools/map-source-audit/audit.py --output coverage.json
    python3 -m unittest discover -s tools/map-source-audit -p 'test_*.py' -v

The audit is standard-library-only, reads the bounded source subset, and writes only its explicit report destination. The test suite has **15 passing cases**, including corrupt hashes/blob IDs/byte lengths/dimensions, path rejection, malformed/duplicate calibration rows, invalid bounds, and the actual repository audit. One asset is read at a time. No downloads, package installs, .NET compilation, Godot, Host or save mutation is required.

`coverage.json` contains input SHA256 pins, every base map's coverage, and each profile's separate experimental/native/missing coverage. `test-results.txt` records the actual run.

## Boundaries and next useful step

This verifies committed original-source evidence and PNG headers, not a fresh upstream re-download or independent full pixel decode. It does not prove native navigation artifacts, collision, reachable destinations, NPC population, completed gameplay, Windows rendering or original GS identity.

A later bounded asset task can materialize the already-pinned original PNGs for maps168/170 and verify their exact source bytes before wiring a visual acceptance test. That work has **not** been performed here. The 16 missing calibrations need source evidence, not synthetic bounds inferred from NPC positions.
