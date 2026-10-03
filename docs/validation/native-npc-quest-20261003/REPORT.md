# Native NPC / quest1201 rendered integration, first review

Date:2026-10-03 07:39–07:41 UTC. This is a fresh run in the recovered project, not reused pre-loss evidence.

## Result

**204 automated assertions passed, zero engine errors, standalone TCP server, actual OpenGL window. Visual acceptance remains incomplete:** review caught incorrect clamp sampling on original NPC textures. The original UVs legitimately extend outside0..1; the renderer must preserve original texture wrap instead of sampling border colors. `npc-texture-clamp-failure.png` records the observed defect. It is not an accepted final NPC screenshot.

The original task list also starts with excessive space above its first row because original scroll-reset parameters have not yet been applied by the adapter. The temporary original confirmation bubble is visible in `quest1201-initial-review.png`. These are recorded honestly; no image was edited to hide them.

## Verified in this run

- Original login/registration, native role1011 creation, separate row selection and EnterGame through actual Godot mouse press/release events
- Source player birth position, four body IDs and actual meshes; source-native click movement starts on release and rejects17 physical pixels of held movement
- Native quest1201: original four-line publisher dialogue, explicit accept, verifier dialogue close/reopen without early completion, final dialogue callback, separate claim, exact original Exp70 and no invented gold
- Original task/quest forms actually rendered in the live client, driven by standalone server replies
- All65 Quanzhou NPC IDs/keys unique and instantiated; three exact source bindings have changing skeleton poses during original idle clips
- Original interaction radii enforced by real near/far server responses
- Engine diagnostics zero; client/server assembly hashes unchanged during the run
- NativeActorProbe re-run after raw-font and real-GL material changes:45 assertions passed; no existing actor assertions weakened

The scenario uses original UI for registration, character entry, NPC clicks and quest actions. Long walking and development inspection travel use ordinary TCP commands for setup. It never injects positions, snapshots, health or rewards. Local test text input is assigned to LineEdit then emits TextChanged. This is automated rendered acceptance, not manual play or a production benchmark. Rendering used software Mesa/llvmpipe; no performance result is claimed.

## Not established

- Final NPC texture appearance, later scroll-reset repair, original actor nameplates/selection art
- Active skills, network combat/hurt/death, complete VFX/projectile rendering
- Original portal travel, all29-map visual acceptance, source-Unity side-by-side runtime comparison

The separate StageB server tests cover duplicate claims, relogin/restart and rollback. This GUI run does not by itself repeat all persistence tests.

## Evidence

`automated-results.json` contains the individual checks. Its `passed` field covers automated assertions only; the visual-review failure above is a separate acceptance gate. `engine-diagnostics.json`, `npc-binding-evidence.json`, `scenario-log.txt`, and `binary-stability.txt` provide actual runtime observations. No save file, password, session ticket or credentials are included.

The reproducible opt-in harness is under `client/QA/`, documented in `NATIVE_WORLD_QA.md`. `tested-inputs.json` identifies its tested code and the frozen StageB server checkpoint. Subsequent fixes must be rerun rather than inheriting this result.
