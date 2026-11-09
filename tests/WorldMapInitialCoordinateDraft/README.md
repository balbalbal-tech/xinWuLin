# Preserve valid original-map boundary coordinates in the initial draft

The initial coordinate fields used three-decimal formatting. A valid point on
map 2's minimum X (0.025405900552868843) became `0.025`, outside the map. Map 14's
minimum Z (0.003158570034429431) similarly became `0.003`. The existing exact
target-bounds gate then correctly disabled a button whose initial draft had
become invalid solely because of presentation rounding.

The production change is only `0.###` to invariant `R` in the two initial draft
assignments. Target bounds, permission/lifetime checks, movement, and user-edited
draft persistence are unchanged. The separate existing “fill current position”
helper already used round-trip formatting but did not change these assignments.

The regression links the actual `OriginalWorldMapLocalMap.cs` source and checks
native .NET invariant formatting across every defined map's exact minimum,
next representable interior point, midpoint, previous representable maximum,
and exact maximum for both axes. The script statically binds the tested `R`
expression to both production initializers. It retains invalid-value rejection,
32-character field limits, and checks under a comma-decimal current culture.

This is pure formatting and source-binding evidence, not a full View compile or
new Godot input/Host/movement acceptance. The earlier 60-check native UI result
belongs to the earlier source identity and is not relabelled as this fix's run.

Run `bash tests/WorldMapInitialCoordinateDraft/run.sh` only in a coordinated slot
under the unchanged shared runtime.lock and original run_bounded.py. The local
test directory including outputs is capped at 2MiB; keep 2GiB disk free. No old
stage, failed four-leg circuit, or resize/focus-loss blocked draft is touched.

## Recorded run

The single guarded run passed 7,283 checks across all 173 resolved maps and
1,730 coordinate samples. Both production 32-character field expressions were
bound to the tested limit. Elapsed time was 4.02 seconds, sampled group RSS peaked
at 308,124 KiB, and no guard limit triggered. The local test directory including
build outputs was 275,702 bytes at the post-run check (2 MiB budget). See
`report.json` and `validation.log.result.json`. This remains a pure C# formatting
regression, not new native UI acceptance.
