# Female10212 first mobile profile: client

This is an independent, default-off NEW map25 profile, not a replacement for any male, combat, equipment or multiplayer profile. Both endpoints explicitly negotiate `FemaleProfile`; the client accepts the true saved `Player.CreateConfigId=10212` from original82 and selects the original Body2 model. An unnegotiated/male client still rejects that female82. The existing male1011 gates remain intact.

## Scope and entry

Use `scripts/Start-MobileRepeatedLocal.ps1 -Target Server -FemaleMap25`, then the same script with `-Target Client -FemaleMap25`. The fresh-only save is `runtime/saves-mobile-female-map25-v1`; this does not migrate another save. Only the already configured Maps, NativeLibrary and Godot paths are reused. Shared JSON gameplay flags are ignored by this isolated entry; combining any other explicit mode/flag is rejected. No new BAT or stable-menu item is added in this batch.

The server must return only the original female creation choice and policy `new-quanzhou-female-onboarding-v2`. The existing original creator now selects the available female choice when no male choice exists, rather than requiring a male choice. This profile is single-client map25, original female appearance and repeated basic movement, with empty inventory and no NPC,261, growth, combat, cross-map, multiplayer or equipment claim. The movement speed remains the existing NEW server4m/s policy, not an original female speed claim.

## Original actor and movement

- `player_unity_10212.gltf` and its existing bin/four textures are original converted repository resources. Loading follows the current safe-path/format/data-only asset checks; no new digest-based runtime lock is added.
- Body2, empty weapon class0 uses original rows20000/20002/20003. Stand/run use the existing embedded `k_stand2_w1` / `k_walk_w1` aliases. This batch does not rewrite or trim those original embedded clips.
- Original `z_move_w1.anim` supplies Walk2:123 literal tracks,30Hz, actual last key0.9333334s, loop wrap2. The exporter preserves all component keys/tangents and deterministic gzip; the runtime uses the existing Hermite/coordinate conversion and exact current-node binding.
- Every82 has a distinct creation identity. Existing scope/load cancellation and retirement gates are reused; identity comes from82, not a local gender toggle or a renamed male actor.

## Validation status and limits

Actual validation completed on the integrated tree after the accepted two-map movement layer:

- Deterministic original Walk export `--check`: 123 literal tracks, natural exit 0. Actual production PowerShell setup/argument checks: 19, natural exit 0.
- Host and linked Networking compiled with 0 warnings/errors. The finite fresh TCP chain passed 44 checks, including the real saved female10212, movement, disconnect and cold login. Its first run exited 134 on the cold-start source gate; the backend's exact one-line correction and both logs are retained.
- The focused production networking/codec consumer compiled with 0 warnings/errors and passed 35 checks, natural exit 0. Inputs are synthetic protocol samples, separately identified from the actual Host TCP chain. Before the first SDK build, static review corrected the female projection to accept the real metric-resource setting and added the corresponding HP/MP/AP fixture values.
- Both Godot C# compilations completed with 0 warnings/errors. The first actual actor node probe exited 1 because the fixture searched only descendant Node names while the original hand anchors are Skeleton3D joints. The QA-only correction calls the same exact source socket resolver used by production equipment, verifies the independent current-actor anchors and cache identity, and does not change production assets or loading.
- The second actual headless actor probe passed 13 checks, natural exit 0: the six-file original model, four source meshes, Body2/hand anchors, Stand/Walk2/Run selection, all 123 Walk2 targets, looping and retirement. All earlier failure logs remain retained.

The actor probe does not load the entire map25 or perform GUI/visual acceptance. Full map25 rendering needs the official 39,790,637-byte `map.json`, three sidecars and its exact referenced textures. Those are not replaced with placeholders or inferred from the actor probe. Current local verification intentionally does not download the full map solely for this batch.

Original source pins are in `CLIENT_SOURCE_PINS.json` and `client/LocomotionSource/female-walk-manifest.json`. The later female flute/piano/spirit-branch sources are not enabled by this profile.
