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
