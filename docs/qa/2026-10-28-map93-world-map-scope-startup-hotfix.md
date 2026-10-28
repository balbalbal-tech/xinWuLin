# Map93 field world-map scope startup hotfix — 2026-10-28

## Product correction
On published base `dbe51c81e9ef4eed91621b9995ab64db3daeb4ba`, actual map93 V4 Main startup passed navigation input validation but failed during Configure with `world_map_experimental_scope`. `ConfiguredWorldMapView.SetExperimentalMapLock` still allowed only map3, while the negotiated V4 Main correctly requested map93.

The fix is confined to `client/UI/ConfiguredWorldMapView.cs`: accept the explicitly supported map3 or map93 (not arbitrary map IDs), and display the actual locked map in the window title. The reason length/nonblank checks, other-map button disabling, and both portal-action denial gates are unchanged. No protocol, navigation admission, server authority, save, default feature switch or BAT is changed. Source identity/model IDs are not substituted.

## Actual evidence and exact scope
Fresh complete Client1213 implementation build passed in38.08s, with fresh Godot generators; Client SHA256 `899272e9b118bcc0117da30eecaa1999c597fefab31702c71a683063690151df`, Shared SHA256 `4215681161c71fffdcfc5d2d1578fc6b3b2f16a76fd3c1aa64d235a419af87bb`. The independent two-hunk source review restores the old source byte-for-byte when reversed.

Root executed a fresh actual Host + actual Main + original map93 terrain + source actors through a transparent, payload-preserving observer. **31 unique checks passed before a fixture recorder error; the overall run is preserved as FAILED, not46PASS.** Within those31 checks:
- Actual loaded Client/Shared/Godot MVID and disk pins matched.
- Actual control accepted3/93/null and rejected0/1/25/94/uint-max, blank/oversize reason without changing the prior lock.
- Fresh map93 Catalog entry mounted the exact107 source rows,55 monsters and50 NPC bodies. All55 monsters are explicitly Wulai placeholders; original prototype/model identities remain unchanged.
- Actual map93 terrain had4674 render batches and3250 source sprites; one current camera tracked the actual hero.
- All5 real roster pages were acknowledged; full authoritative55-monster health100 and both32/23 V4 frame parts reached Main and actors. Player-health mode was not negotiated.
- Actual M and viewport pointer opened map93 information; title showed map93, other-map buttons and source portal actions stayed disabled, and no Travel was emitted. The actual close button worked.

The run then sent its first real ground-pointer Move, but the observer incorrectly recorded `x/z` instead of the actual DTO wire fields `targetX/targetZ`. The fixture failed while reading its incomplete observation. This is an instrumentation failure after startup, not evidence that the complete route/attack passed. No product Move behavior is changed by this hotfix.

Observed run:18.401s, Host exit0, engine exit1, no nativeERROR,19,660,800B peak private allocation, all postflight input pins unchanged. Evidence: `field-map93-v4-main-world-preparation-r3-20261028/run-once/{facts.log,world-result.json,runner-result.json}`; source review: `world-map-field-scope-hp-crossreview-r1-20261028/receipt.json`.

## Preserved earlier failures and remaining work
R1 missed two admitted road navigation JSONs in its test closure; r2 added them and actual ClientInputs verified all29native+2road identities before exposing this product UI scope bug. Neither prior failure was overwritten, and production navigation validation was not weakened.

A fresh r4 fixture corrects only observer field names and retains all46 planned assertions. At this publication checkpoint, full native-route walking, one authoritative Damage25/HP75, and in-scene NEW attack animation remain pending that run. No Windows/GPU, arbitrary-map, map93-player-HP or complete playable-route claim is made here. The observer adds timing instrumentation and is not direct-TCP timing equivalence.


## Follow-up: real Main scene and pointer attack closed — r6
The pending route/attack scope above is now closed on the same published hotfix Client899272/Shared421568, without any additional product changes. The later main `7c4113d` only added GS research documentation; it did not change this executable graph.

Root executed the new immutable r6 fixture. **All46 unique in-engine assertions and4 unique outer Host/journal assertions passed** in26.348s; Host exit0 and engine exit0. This was actual Main, actual GameConnection, real fresh map93 Host/save, original terrain, source actors and software viewport pointer events—not reflected Move/Attack or injected health. No nativeERROR or warning appeared.

### Observed complete route and one attack
- The real scene contained107 immutable population rows,55 Wulai-placeholder monster bodies and50 NPC bodies. Terrain remained4674 render batches/3250 source sprites; all5 roster ACKs and full55 initial health100 were received before action.
- Starting at the actual Catalog entry `(104.53334426879883,70.40000534057617)`,16 real ground-pointer Move commands followed the verified32.42487291248651m native route. One candidate was rejected by the actual NPC picker; the fixture chose a different visible point on the same verified segment, without invoking movement directly.
- Display-buffer hero/camera were allowed to settle naturally before each projected click. All16 recorded press-frame cameras matched the projection-frame cameras, and all ground rays matched intended native points. The wire-coordinate tolerance remained0.02m; no camera/actor position was assigned by the fixture.
- The player naturally reached `(77.59490203857422,54.14400100708008)`, about1.2000008m from target2009's unchanged source point `(77.59490203857422,55.34400177001953)`, within the unchanged1.5m server rule.
- One real target pointer selected entity100035706, prototype2009/original model4343, emitted exactly one Attack with an actually published pose revision, and received server `Committed`. The full55 health snapshot and mounted actor overhead health both became75.
- The fresh owned map journal contained exactly Genesis followed by one Damage25 for that target; its immutable source identity, domain policy/subset and aggregate combat-transaction ID audit were independently checked. No second attack, hidden Travel, reconnect or player-health request occurred.
- A genuine server NEW cue reached Main. Actual Wulai display animation`act_274` changed skeleton bones and emitted one natural attack Finished. Source attack metadata remained`act_183`; this is explicitly a placeholder presentation, not recovery of original model4343 or original skill level/damage formula. The cue did not cause any extra HP change.
- M/current-map information, supported3/93 scope, invalid scope/reason rejection, other-map disabling and no-Travel behavior remained part of the same46 checks. All107 source rows,55 monster bodies and the one camera remained after the encounter.

### Bounds and preserved history
Peak private fixture allocation19,980,288B; sampled Host RSS1,963,155,456B, engine896,516,096B, proxy18,219,008B, combined2,877,890,560B. Original180s/64MiB/private/free-reserve and per-process/combined RSS monitors were retained. The runtime reported all postflight pins unchanged.

R4 retained the exact Move schema fix but detected a stale camera projection across a fixture frame; r5 waited for natural camera settling and completed the actual route/authoritative attack, then failed because the fixture used public-only reflection on internal overhead-health properties. R6 corrected only those two read-only property lookups. All prior failures remain, and none was relabeled as PASS. No product changes followed the supported-scope UI fix.

Author-lane acceptance receipt: `field-map93-main-world-r6-independent-review-20261028/receipt.json`; root runtime: `field-map93-v4-main-world-preparation-r6-20261028/run-once`. The reviewer checked1234 pinned inputs:1232 rehashed existing files and the two root-reclaimed runtime DLL caches matched their explicit restore-only records and retained canonical hashes. Those caches were removed only after root recorded successful postflight; old runtime reruns require restoration. Logs, private test journals, source and assets remain.

This closes one real fresh cue-only map93 scene/pointer encounter, not all maps, Windows/GPU rendering, map93 player-HP gameplay, original GS behavior or direct-TCP timing equivalence. The separate map-owned-HP work is not included in this pair.
