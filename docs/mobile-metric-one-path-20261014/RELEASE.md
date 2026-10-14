# NEW one-path metric adapter: bounded release

This is an explicit diagnostic profile, `new-mobile-metric-v1`, with one clear-segment path per selected lifetime. It does not switch the default entry, restore original native movement, or allow repeated movement without retirement/reselection. The client flag is `--mobile-one-path-v1`. The predecessor is `f0922adc86b954c618d17999931af0d190f3dcd8`.

## Frozen source delta

The combined author/test/QA inventory contains 86 paths. Twenty-seven already match the predecessor exactly and are dependencies only. This release changes 59 source/test/docs/QA paths: 24 existing modifications and 35 additions. The original four-author manifests, independent test identities and final QA manifest are preserved in `VALIDATION_BUNDLE.json`. QA's historical “not-rerun” manifest label predates the later passing engine run; it has not been silently rewritten.

All published C#/project/QA bytes are the final independently tested bytes. The important 18D4 regression correction preserves constructor2 for idle, explicit restored0 for metric and fresh metric2. No old baseline tests were weakened. The packet/authority boundary remains one owned source FIFO, one pop per accepted frame, one durable combined snapshot before terminal49, and no per-frame48/owner47 echo. Save failure freezes/retires authority without terminal49 or speculative subsequent callbacks.

## Actual final evidence

- Debug and Release each: 66,572 assertions / 11 authenticated metric groups; 23 persistence checks; 196 independent codec/state checks; 183 author client-state checks; 418 pure metric and 1,049 independent pure metric checks.
- Unchanged idle admission: 87,182 assertions / 10 groups in each configuration. The original full native/source fixture matrix also passed: finite heartbeat264,325, maintenance528, idle553, prefix494, authority510, dispatch225 and finite step7,278; static Host37, CLI104, presentation78 and control72.
- 38 final builds had zero warnings/errors. The complete core graph has 102 evaluated project/configuration records and 806 user Compile occurrences. Godot has six evaluated records and 1,382 user Compile occurrences. Their shared source bytes agree. These are evaluated user items before targets, not every generated compiler input.
- Actual headless Godot4.6.3 Mono passed 20 checks: real BusinessMain/Host, real scene/map/Hero loading, actual transformed ground input, prediction before a held authentic49, exact terminal reconciliation, one path, no echo, retained scene/art identity and real logout ownership disposal. The durable canonical record matches terminal wire coordinates. This is engine/input/wire proof, not human visual acceptance; no video was created.

`FINAL_TEST_REPORT.md` preserves the original tester narrative, including failures and limits. `VALIDATION_BUNDLE.json` contains final summaries, source/project pins, ordered evaluated bindings, historical DLL identities, selected safe results, Godot metadata-only proof, independent review and an exact index of retained raw evidence. The raw102 core evaluations were compared exactly after root normalization. Godot raw per-call evaluation JSON was not retained; its six normalized records were checked against actual source/output identities. Private save files, credentials/tokens, binaries, caches and the large original assets/import cache are excluded.

## Verify without SDK

    python3 tests/MobileMetricTransaction/verify_release.py

This validates the frozen bundle and current repository source/resource closure from any working directory. An optional `--evidence-root /path/to/restored-transaction-evidence` also checks the indexed raw records. The larger historical effective-input inventory is provenance, not a claim that every inherited source compiled.

## Minimal portable regression entry

    python3 tests/MobileMetricTransaction/reproduce_core.py --dotnet /path/to/dotnet --maps /path/to/maps_s.pak --native-dir /path/to/native --nuget-config /path/to/NuGet.Config --output /path/to/fresh-output --plan-only

Use official SDK8.0.425, the exact extracted maps PAK (not its ZIP), the verified Linux native Lua library and an explicit official package source. Hashes are in the bundle. Remove `--plan-only` to run seven selected projects in Debug/Release: authenticated metric, wire, client state, pure action, independent action, unchanged idle admission and persistence. Persistence runs after its metric/idle save fixtures exist. This entry does not claim to rerun the full historical native matrix or Godot engine. Output includes synthetic authenticated private-save state; retain it locally and do not publish it.

## Actual engine QA entry

The four new QA files live under `client/QA`; the scene is `res://QA/MobileOnePathLiveAcceptance.tscn`. Use a complete source/asset checkout, official Godot4.6.3 Mono/.NET8.0.425 and explicit package/native/maps paths. Build `client/Jianxia2.Client.csproj` and `server-business/Online/Jianxia2.BusinessHost.csproj` serially. Start the reconstructed Host with `--mobile-bootstrap-profile new-mobile-metric-v1`, the repository Godot projection, npc-learning data and navigation gzip, an extracted maps PAK, a fresh private data directory and an available loopback port. Then run:

    /path/to/godot --headless --path /path/to/repository/client res://QA/MobileOnePathLiveAcceptance.tscn -- --mobile-one-path-v1 --mobile-qa-host-port PORT --mobile-qa-output /path/to/fresh-client-report

The original exact runner text and its environment-specific setup are retained as historical provenance inside the bundle, not installed as a portable executable. The publisher has run no SDK or engine for this packaging revision. Only static identities and the new command plan were checked. Original headless proof remains the final tester evidence.
