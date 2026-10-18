# Source TriggerSprite metadata contract

## What is established

The scene conversion omits source `TriggerSprite` script/collider/transform associations. The callbacks contain conditional local Y +1/-1 operations. This establishes missing source metadata and callback code, **not that callbacks actually fired in the original runtime**, and not the cause of an unseen historical screenshot. No automatic trigger adapter is installed.

### Player shapes and creation

The original bytes of `characterController.prefab`, `TagManager.asset`, and `DynamicsManager.asset` match the three SHA-256 identities already required by current `SourcePlayerPhysicsConfiguration.Load`. They were read, not inferred from constants.

- Original `PlayerController.cs:1042–1050`: hero layer18, other player layer15; root tag Player.
- Lines1070–1080: instantiate `BuiltIn/Player/characterController`, parent it to the role, set local position zero and local rotation `AmendQuat * RotationReal`, set its layer from the role, pass it to MovementComponent.
- Original `LocatableController.cs` static initializer: AmendQuat = Euler(60,0,0). Do not treat the trigger capsule as an unrotated foot point or vertical capsule in source coordinates.
- Prefab: CharacterController143 is non-trigger, serialized height0.1/radius0.2/center0/skin0.08/minMove0; CapsuleCollider136 is enabled trigger, height1/radius0.2/center(0,0.5,0), direction1. The source low CC height is retained, not silently normalized to radius*2.
- Prefab has no Rigidbody54. Both full scenes have zero Rigidbody54 records. Inspected root/controller creation code does not add a Rigidbody. This is bounded evidence; it does not assert the absence of a Rigidbody from every possible separately loaded model/effect in the game.
- Other creature prefab: enabled trigger capsule height1.2/radius0.2/centerY0.6. This alone does not prove NPC/monster trigger event delivery.

### Callback and filtering rules

`TriggerSprite` never reads `other`: no tag, layer, owner, actor-kind, or collider-ID check in either callback. The inspected original physics layer matrix is all ones. Do not reinterpret this as “only the local hero”. Engine event eligibility remains a separate gate.

State is one boolean per script instance, initially false:

- Enter A while false: localY +1, bool true.
- Enter B while true: no change.
- Exit A while true: localY -1, bool false, even if B remains. There is no per-collider occupancy set.
- Exit while false: no change.
- No OnTriggerStay/OnDisable/OnDestroy restoration exists in this class. Do not attribute SortingOrderCtrl's cleanup to TriggerSprite.

Map25 has four actual duplicated-script pairs on the **same GameObject and same target/collider**:

- scripts18678+19164 → transform9221 → draw15739
- scripts18677+19163 → transform9222 → draw15738
- scripts18676+19165 → transform9223 → draw15737
- scripts18675+19166 → transform9224 → draw15736

If both scripts receive one entry, each owns its own bool and each applies +1, so the target can gain +2. The same-target scripts must not be deduplicated or changed to a target-wide bool/refcount. This is callback arithmetic only; actual engine event delivery was not observed.

### Remaining engine boundary

`MovementComponent.cs:117–139` disables the CC on assignment/enable/disable. Lines275–302 temporarily enable it, call `CharacterController.Move`, reset local position, disable it, and restore its old world position. Hence a continuously overlapping displayed actor capsule is not a demonstrated substitute for this source event lifecycle.

The fixed asset project identifies Unity2021.3.45f2c1. The official [CharacterController manual](https://docs.unity3d.com/2021.3/Documentation/Manual/class-CharacterController.html) describes non-Rigidbody character movement and warns that controller recreation loses trigger contacts. The [CharacterController API](https://docs.unity3d.com/2021.3/Documentation/ScriptReference/CharacterController.html) lists trigger messages. These establish general engine support, not the original scene's exact callback sequence during this enable→Move→disable pattern. No Unity replay/log exists in this audit; automatic triggering remains blocked on that boundary.

## Data generated now

The two deterministic gzip sidecars total128,587 bytes. They preserve all1,535 script IDs, per-script state contract, original script and scene pins, target resolution, enabled box colliders, full required parent/local transforms, object layer/tag/active data, and affected existing renderer draw IDs. All four map25 scripts with no exported visible draw remain represented with an empty affectedDrawIds list. No placeholder renderer is made.

- Map8:735 scripts /735 collider IDs /765 required transforms /735 affected draw IDs.
- Map25:800 scripts /796 collider IDs /1,076 required transforms /829 affected draw IDs; four shared-target script pairs.

The generator checks fixed source hashes, sourceSceneSha256, exact instance counts, reference closure, collider identity and existing draw identity. It performs gzip decode equality. Initial local extraction failed on a mistaken metadata-key spelling (`sourceSceneSHA`); corrected to the actual `sourceSceneSha256`, then completed. No engine test or SDK pass is implied.

## Scope of this batch

Five new repository leaves carry only data/source extraction: generator, two compressed sidecars, source-pin manifest, and this contract. No MapLoader/ActorView/SourceRenderOrder/material change is included. The runtime reader and automatic entry/exit consumer should remain a later batch after original callback eligibility is established. The data is not read by MapLoader or ActorView. Importing this batch alone cannot change any rendered position or trigger behavior.

## Reproduction

Use Python3 standard library. Read the four exact inputs listed in SOURCE_PINS.json; no texture tree, SDK, or scene loading is needed.

```
python3 tools/export_source_trigger_sprites.py \
  --scene-directory /absolute/path/containing/original-scenes \
  --rendering-directory /absolute/path/containing/8-and-25-rendering-sidecars \
  --output-root /absolute/path/to/independent-rebuild \
  --receipt /absolute/path/to/generation-receipt.json
```

The scene directory must contain 10008_quanzhoufuxi.unity and 10025_quanzhou.unity. The rendering directory must contain 8.rendering.json.gz and 25.rendering.json.gz. Compare both output SHA-256 values with SOURCE_PINS.json. Input mismatch fails before extracting the affected map. Validation uses explicit exceptions and remains active with Python optimization.

Final exporter SHA-256: `bb897051b6d3b51795acb1fb9c52ccbcf3e7487542cf408b984221e829c1f3b6`. Two independent complete regenerations with this exact exporter exited naturally with code 0. Both compressed outputs and decoded payloads matched the candidate byte-for-byte; the earlier successful extraction also matched. All four pinned scene/rendering inputs and all pinned code/physics evidence were rechecked against their byte length, SHA-256 and Git blob identity. A separate read-only scan found no TilemapRenderer descendant under any of the trigger targets in either source scene.

No Godot, Unity, Host, TCP, callback replay or visual validation was run for this data-only batch. The original CC enable/Move/disable event sequence and historical screenshot cause remain unproven.
