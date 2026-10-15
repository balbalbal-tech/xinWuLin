# Actual serialized Player physics configuration

Three original text files were read from `balbalbal-tech/jianxia2` at commit `10997606fbcb870f23762487239e6a5fa9f7db72`. Local bytes were independently checked with Git blob SHA1 (including `blob <length>\0`), not merely accepted as a text preview:

| Original path | Git blob | Local SHA256 |
|---|---|---|
| Assets/Resources/builtin/player/characterController.prefab | ebc8c30fb054c2b69455684456725acc34a62a35 | 14508cdef9296b861858402d2ffbf7af44ae11f81bb9b6ae193a02b49bc7ce30 |
| ProjectSettings/TagManager.asset | 66688d40ce1583ca58b0f03b0311dd0c6883eb5b | e42a5bfc038e91da6a5e72e3b3aa2b52a4bd4dca5845d7278b9f811a27307645 |
| ProjectSettings/DynamicsManager.asset | abb382fcbb6818cbc77257f82edcc5d8093a3314 | 63d4baef3e25a3dc11bd1b5aac6278eaa714bcef13b1e73197c078f2c6acee73 |

The new finite reader verifies these identities then parses actual fields. It is not a general YAML loader and has no default/missing-resource fallback.

## Values and source linkage

Fixed jian2Code PlayerController.cs1042–1074 chooses MyHeroLayer for Hero, PlayerLayer otherwise; instantiates `BuiltIn/Player/characterController`, sets parent/local position0/local rotation, and overwrites its layer with the Player layer. Recovered asset path uses lowercase builtin/player. Prefab serialized layer14 is therefore NOT the final runtime Player layer.

CharacterController serialized center(0,0,0), radius0.2, height0.1, slopeLimit45, stepOffset0.3, skinWidth0.08, minMoveDistance0, enabled1, trigger0. Height is intentionally retained as0.1 even though it is less than2*radius; whether Unity clamps this at runtime is a separate engine question. The reader does not normalize it to a guessed capsule.

The SAME prefab also has a separate enabled trigger CapsuleCollider radius0.2, height1, center(0,0.5,0), direction1, tag Player. Its NavMeshAgent is disabled and does not supply the CharacterController movement algorithm. PlayerController.SetColider's unrelated waist death trigger radius/height0.7 is not used.

TagManager gives Default0, PlayerLayer15, MyHeroLayer18, RefractLayer21, WaterLayer27, RoadLayer28. AppGame.cs313's short movement ray uses Default|RoadLayer (bits0,28). PlayerController.cs2644's SetPosition ground ray uses Default|RefractLayer (bits0,21). These masks must remain distinct. DynamicsManager has all128 collision-matrix bytes FF, queriesHitTriggers1, queriesHitBackfaces0; no guessed ignore-layer changes are added. This records the pinned project settings, not proof that no external runtime code changes physics settings later.

WaterTrigger.cs6–19 initializes height to+Infinity, then MeshRenderer.bounds.center.y when a renderer exists, and assigns WaterLayer. Lines22–43 accept only a collider tagged Player with a parent PlayerController: enter stores actual water height; exit stores+Infinity and clears swimming. PlayerController.cs2652–2669 applies waterHeight−1.4 and swimming effects. Its downstream PositionReal setter forces final source Y0; renderer height compensation is a separate presentation domain. The current port has no actual water-volume ownership/trigger provider, and this reader does not fabricate one.

## Use and validation

`SourcePlayerPhysicsConfiguration.Load(directory)` reads the three supplied files; Controller and Trigger are separate immutable records. It exposes actual named layers, two masks, query flags and collision matrix lookups. This is configuration for a future mandatory engine provider; it does not enable52, instantiate a Godot body, or claim CharacterController.Move/collision equivalence.

Final driver60762: .NET8 Debug0warnings/errors,12 checks against these actual files passed. Initial69742 also compiled0/0 but the runner had an incorrect output directory; its failure log is retained, only the runner path was corrected. No Unity/Godot runtime or visual test is claimed.

The three exact asset paths have `-text` entries in `.gitattributes` so Windows autocrlf does not alter identity-checked bytes. `git check-attr text` returned unset for all three. The only existing-file preimage is official0becec `.gitattributes`, SHA256 a1c52e3565bb3007dad3b76f440c1285db453b0bb7b3f7eb6fbf519bc6583f83.
