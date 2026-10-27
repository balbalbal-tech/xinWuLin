# Independent all31 source/core candidate review

Final: **41 independent cases /303 assertions PASS**, .NET build0 warnings/0 errors, plus independent source reconciliation of6097 complete registry rows. Reviewed production core source bytes equal the author's stable candidate pins and final core package `c4b4a020b402a2f0fb2c995bd6e37c5b539dbc16b4c0863343918ddb6eb0dd90`.

## Source chain

`audit_sources.py` re-reads the pinned original WorldDB, independently enumerates29,896 creature spawns and3,376 prototypes and derives Monster membership for all31 admitted maps. Each6097 registry row is compared as a complete object against source identity, position, model, spawn/prototype flags and both binary-row/canonical-decoded hash domains. The matching typed population contains6097Monster/748NPC/78Portal. This comparison shares the pinned schema decoder with generation, but does not call the author's generator or validator; it is not a second independent binary schema implementation.

The NEW policy admits6088 targets, leaving9 source-undead/noJoin rows readonly. There are11 maps with zero sourceMonster rows, but12 maps with zero admitted HP targets: map67 has one readonly source monster. All11 source `respawn=false` rows are preserved. The new map1 target set is not the frozen210-target1202 contract and must not be silently substituted into that profile.

## Executable boundaries

- Fresh genesis and exact map/subset identity across all31 maps, including empty targets.
- Wrong owner map/attack map rejected without checkpoint change; readonly source entities cannot become HP targets.
- Actual fixed25 damage, repeat sequence refusal, source-gated no-respawn death, opaque per-instance receipt ownership and no reconstructed live receipt on restore.
- Restore requires a strictly greater epoch and preserves exact targets/instance; six correctly rehashed corrupt snapshots exercise model/hash-domain/source-flag/subset/map/no-respawn-generation rejection before publish.
- Rejected/Unknown fatal-hit commits do not change local HP or emit a death receipt; Unknown faults the core.
- A non-map1 source-approved respawn is killed through4 actual attacks, restored, receives no offline time credit, and respawns exactly once after30,000 logical milliseconds into generation2/HP100/revision6.

These tests use a controlled in-memory journal and a synthetic geometry adapter. They do **not** prove real disk durability, native collision, protocol admission, Host integration, multiplayer ownership, original GS balance, dynamic spawn completeness, or all31 scenes playable with combat. The NEW fixed rules and stationary single-owner targets remain explicit.

Earlier review fixture corrections: assembly reference name was corrected to `All31MonsterRegistry`; an initial assertion confused11 source-empty maps with12 policy-empty maps. Neither was a production defect. The40case/293 report is retained as an earlier complete pass; `tests-verified.json` adds the cross-map restored respawn positive case.

## Re-run

```sh
source cumulative-compile-20261025/env.sh
python new-world-all31-combat-independent-review-20261026/audit_sources.py
flock /tmp/new-world-combat-build.lock dotnet build new-world-all31-combat-independent-review-20261026/Review.csproj --configfile new-world-all31-combat-independent-review-20261026/NuGet.Config -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet new-world-all31-combat-independent-review-20261026/bin/Debug/net8.0/Review.dll "$PWD/new-world-all31-combat-registry-20261026/config/registry.v1.json"
```

Requires the pinned workspace resources and built candidate assemblies. No production/frozen prior package was edited. Root owns Git/publication, listeners and engine runs.
