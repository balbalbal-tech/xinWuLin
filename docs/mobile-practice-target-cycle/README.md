# NEW switch-practice-target convenience

The current mobile Practice HUD has pointer-only combat selection. Its original `$TargetBtn` is disabled by the finite HUD whitelist. This adds a button labelled **切换练习目标** using that existing control and original TargetOff/TargetOn art.

This is an explicitly NEW local convenience. Original `MainWindow.OnClick_TargetBtn` toggles `mTargetState` and emits `SpellInfoRefresh`; the new stable-ID cycle is not presented as recovered original targeting behavior.

## Bounded behavior
Only the current accepted Practice profile, current Hero creation, live ordinary scope and living Hero may request one local cycle. The request is consumed once in the existing PhysicsProcess path and rechecks facade, connection/authentication generation, scope epoch and Hero identity. Typing, open modal or system menu, reset, death, disconnect and map replacement cannot operate an old control or request.

Candidates come only from that existing scope's received Entries and current source-rendered actors. They must be supported practice NPCs with current creation/life identity and alive status. A current visible source-mesh center must lie in the camera frustum/viewport and pass the same `PickMobileNpc(..., checkPhysics:true)` gate used by pointer selection. Another current actor, remote player, or existing solid scene obstruction rejects that sample. This conservative gate can omit a partly visible actor whose mesh centers are obscured. It does not fetch or scan server-wide entities and does not assert the current scene has a complete original collision world.

Eligible current identities cycle in ascending GUID UID order. One candidate stays selected. An empty set clears selection and gives a single foreground notice. Assignment bypasses the existing repeated-pointer-click basic-attack path, so cycling never requests attack or movement. Existing selection lifecycle checks continue to clear death/removal and never automatically select a new creation.

## Validation
First-run pure model build completed with 0 warnings / 0 errors, and all 8 pure selection checks exited naturally with code 0. The first full Godot client build exited naturally with code 0 but reported two CS8602 warnings in the new cycle UI notice path. A single production leaf was corrected to capture and explicitly validate the current UI before processing. The second Godot build completed with 0 warnings / 0 errors and natural exit 0. The pure model and fixture were unchanged and were not rerun. The actual MSBuild closure was locked before compilation: 5 projects and 940 existing source/project/resource inputs, then rechecked after the exact single-leaf revision and after the final build.

The pure checks cover empty and stable-order selection, wrap, a single remaining target, invalid/dead/nonvisible entries, creation/life identity replacement, and removal. They do not execute transport, attacks, movement or a rendered scene. Full compilation does not establish real button rendering, pointer/physics/occlusion acceptance or a two-client play test; those remain user-visible acceptance.

Evidence is retained in the local task validation bundle: `PRE_BUILD_INPUTS.json`, `PRE_BUILD_REVISION_INPUTS.json`, both build logs (including the first warnings), the pure run log and their natural `.exit` files, and `FINAL_VALIDATION_RECEIPT.json`.

## Scope
No server/shared protocol, damage, resource, permission, automatic attack, or movement rule changes. Base: locally accepted login-feedback58; independent overlay. External publication is left to the original writer sequence.
