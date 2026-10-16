# Mobile NPC selection feedback

The existing default-off NPC dialogue test now marks an explicitly selected, current Li Fengshou with the already recovered `sfx_ty1003` effect. The same successful mouse-release/geometry/occlusion checks that admit RPC241 establish the local selected-object token. Selection is visible even if the facade rejects that request locally; selection is not an acknowledgement from the server.

## Original evidence

At fixed jian2Code commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `CreatureController.OnClick` invokes its interaction and then `base.OnClick`. `LocatableController.OnClick` calls `ShowChoosedEffect(this,true,false)`. `PlayerController.ShowChoosedEffect` owns one `sfx_ty1003`, places it on the chosen target root with local position zero and identity rotation, and hides it on dead targets. Matching REMOVE_OBJECT/DEAD_OBJECT events call `ResetTargetNew`. `ClickOnRoad` has no direct selection-clear call. UI interaction and ordinary ground movement therefore do not introduce a new cancellation rule here.

The original resource recovery already exists at `docs/original-target-selection-20261012`. Its source provenance pins prefab9b60acac7a775abee20494f24da56d01a15eec2b, meshc06781a475e93a415d197bedcb357270bfc88fb4 and shader9e010fc06967e2a399f2496d11df9a272ccca200. The three runtime resources are reused without modification: original72-vertex mesh/size curves in selection-source.json, white_01.png and aureole_01.png. Existing alpha blend and normal depth testing are retained. This is not a synthesized circle or always-on-top outline.

The prior renderer's documented bounded particle scheduling remains unchanged; Unity's internal emission timing and visual pixel equivalence are not claimed.

## Ownership and boundaries

A new `BindLocal` entry point accepts an immutable local owner/creation token without manufacturing combat identifiers. Existing combat `Bind` behavior is preserved. The mobile caller checks the actual connection owner, InMap phase, scope, controller instance and creation identity each physics frame. Open UI does not invalidate a chosen target. Removal, scope/connection retirement and the decoded Unit.IsDead flag clear selection. HP0 from85 alone is not used as a death event. A local per-object DeathIdentity token changes only on actual171 death consumption;172 revival does not restore the older token. Thus171→172 in the same Pump still clears a pre-existing selection. This is local presentation metadata, not a wire field. Revival requires another explicit selection.

The marker follows the actual rendered Actor root. Its node belongs to the ordinary-object adapter, so map teardown also retires the effect. Stale actor exit callbacks cannot clear a replacement selection. Only the existing24860 input domain is enabled; this does not add player targeting, attacks, auto-combat, movement or extra packets.

## Verification scope

The focused Godot test loads the exact three original effect resources and checks two-layer geometry, root transform tracking, repeated binding/pulse continuity, stale callback isolation, hide/restore, death/revival/retirement, and compatibility of the pre-existing combat bind entry point. Actor shells and their body mesh in this test are explicitly synthetic; the test does not claim an actual Li Fengshou model screenshot, pixel occlusion verification or a new end-to-end TCP run. The existing production adapter supplies real Actor instances.
