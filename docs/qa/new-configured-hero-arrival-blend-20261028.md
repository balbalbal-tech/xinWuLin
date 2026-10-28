# NEW configured hero arrival blend candidate (2026-10-28)

Status: complete Client compilation, isolated actual Godot Actor A/B, ownership checks and actual Main family interaction regression passed. This narrow presentation change is prepared for publication after main `d437b22e0788b6cf1826ac0820b2630383f83001`. Windows GPU presentation and visible stop-quality acceptance were not performed and are not claimed passed.

## Product change and source boundary

Two files: `client/World/ActorView.cs` and `client/World/ActorView.NewWorldSourceMotion.cs`. The explicit native1011 hero initializer captures its original model/player references after successful initialization. Only a live, exact owned hero, snapshot `stopWhenCaughtUp` opt-in, active snapshot movement, no prediction, unmounted/alive/unblocked, and a `run -> idle` transition selects `.04` seconds. Same-role transitions remain0 and ordinary other transitions remain `.12`. Hurt, attack, death and mounted transitions do not select the NEW short run-to-idle branch; their existing selection/behavior is unchanged. NPCs and an ordinary same-path model initializer do not gain the new eligibility. Moving a captured body/player outside ownership denies eligibility; restoring the same ancestry can regain it. This is not permanent retirement and not a new universal animation security guard.

`.04` is a NEW local presentation policy, not recovered original GS/Unity timing. Position buffering, speed, heading, authority, movement inputs, source resource checks and server damage/quest/save behavior are unchanged. No file-length/hash check was added. This work does not implement old-save compatibility.

## Complete compilation

- Parent Client: `28dbce5fa0cb76d0566c88b68edf4ccb54da7a57dc7a1d56b656043289871031`.
- Candidate Client: `cccf4c9262ec521224195a8ee81a6a7b88d74e7c88f88e05953743cbf5fba2af`.
- Shared: `2b0dc2a507b0ffb2d8cafe61d3c518f9b86a2003687bf8e9f63889a994c290f0`.
- 1,228 source files,167 references,7 resources; only the two Actor source rows differ from the parent. Exact same reference/resource/compiler settings.
- 40.573s complete implementation emit,0 errors/0 warnings,5 existing informational CS9258 diagnostics. Seven generators produce2,223 fresh units, old generated inputs0. Managed closure has no unresolved references.
- Three generated Actor units change (ScriptSerialization, ScriptMethods, ScriptProperties); no added/deleted generated units. This record does not claim unchanged ABI.

## Actual same-parent isolated Actor comparison

Each arm uses the real compiled ActorView, original native1011 model/animation data and natural Godot processing. Disk identity and loaded-module MVID are checked. Both use the exact same three harness C# bodies, original seven captured State positions/forwarding intervals, observer and assets. Each passes the original19 ordered capture assertions. No forced animation Stop/Seek/Advance, manual delta, synthetic stop State or disabled processing is used.

Both fresh runs calibrate initial idle CPU-pose errors to position `5.26835597369768e-9`, rotation0. There are66 transform tracks (59 bone tracks,7 node tracks), not66 unique bones. No scale track exists: scale is unmeasured/null, not zero.

Observed time from the idle animation name to the first three consecutive calibrated pose samples:

- Parent:116.967ms.
- Candidate:34.356ms.
- Observed reduction:82.612ms.

From displayed root within `.001` of the final point to the same pose recovery:125.349ms/18frames versus42.670ms/6frames. Both switch to idle one natural frame after reaching that root threshold (8.381ms versus8.314ms). Final desired/rendered points match exactly. Natural delivered-frame lateness and frame quantization differ between independent runs and are retained in evidence; this is not a forced identical-clock experiment or an exact40ms guarantee.

The first idle sample still contains the outgoing pose. The measured change concerns pose mixing after arrival, not a claim that network movement is faster. Initial largest position error belongs to the Footsteps node; node and bone measurements are distinguished.

## Actual ownership checks

A separate candidate-only SDK-generated Godot scene passes14 ordered checks with clean logs and engine exit0. It checks exact candidate bytes/MVID, explicit initialized hero, ordinary same-path initializer, body/player moved outside and restored, and queued actor/body/player before deletion. Every node is test-owned; no Actor fields, server state or save is overwritten. The unrelated sibling check is not a replacement-field test; exact replacement-reference negatives remain managed component coverage, not falsely claimed as an actual Godot replacement test.

The earlier component suite includes8,192 role/state combinations and20 managed ownership cases. These are reported separately from actual engine checks.

## Actual Main regression after the isolated comparison

A fresh fixture binds candidate Client `cccf4c92…`, Shared `2b0dc2a5…` and combined Host `67902c9a6ad2d223a389eb7a33ce2e381e33e3b136e22edffccf463e7027f036`. It preserves the already-validated family probe, expected-check list and proxy byte-for-byte. Two independent fresh Career2/3 saves pass104 ordered UI checks each and16 outer checks in111.049s. Both Host and both engine processes exit0; the two proxies terminate intentionally with-15. All3,385 canonical input pins,741 assets and staged copies remain exact; no watchdog or native/Host errors occur.

The actual Main loads native map1, loads the complete275-entity source roster with210 health actors and8 read-only source monsters, performs real pointer walks, approaches the selected NPC from the strict1.5–1.8m gap, and opens exactly once after the authoritative endpoint State. The original final-roster-ACK delay (observed305.234/318.546ms) still gates commands. Both source Talk tasks accept, cancel/reopen, explicitly ACK source text, and submit once for70 experience. A single actual same-root manual upgrade spends10, leaving60; no duplicate reward, implicit Travel or attack occurs.

This confirms the new compiled Client still works through the actual Main movement/interaction path. The unchanged Main source explicitly initializes native motion heroes and enables snapshot stopWhenCaughtUp on native road maps. This run does not add a bone observer to Main and therefore does not convert the isolated34.356ms pose result into a measured Main/Windows result. Field combat, cross-map travel and Windows GPU appearance are outside this particular regression.

The first cold metadata attempt is preserved as a failure: new fresh-output paths changed argument bytes while its wrapper still carried parent argument pins. A fresh r2 legally recomputed exact fixture pins, retained the guard, and freshly passed metadata before stage/run. No product check or runtime assertion was removed.

## Evidence and remaining limits

- `hero-arrival-short-blend-client-full-preparation-r1-20261028/logs/client.json`
- `hero-arrival-short-blend-baseline-runtime-r1-20261028/evidence/final-result.json`
- `hero-arrival-short-blend-candidate-runtime-r2-20261028/evidence/final-result.json`
- `hero-arrival-short-blend-ab-preparation-r2-20261028/comparison.json`
- `hero-arrival-short-blend-actual-author-review-r1-20261028/endpoint-comparison.json`
- `hero-arrival-short-blend-owner-runtime-r2-20261028/evidence/final-result.json`
- `hero-arrival-short-blend-main-family-preparation-r2-20261028/run-once/runner-result.json`
- `hero-arrival-short-blend-main-author-postreview-r2-20261028/receipt.json`

All three isolated Actor engine processes exit0, all postflight pins pass and all serial locks are released. The old f4/a134 capture remains historical and is not substituted for this same-parent28db/Shared2b comparison. Isolated replay has an explicit test owner facade and fixed captured height; it is not Main/Host/network/terrain/GPU/Windows acceptance. The added actual Main regression is scoped as described above. Windows GPU verification and visible running-quality acceptance were not performed.
