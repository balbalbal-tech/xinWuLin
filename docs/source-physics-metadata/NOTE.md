# Serialized source physics metadata, not a runtime provider

This additive Python/PyYAML exporter inventories one readable Unity YAML file without the ground export's layer/activity/type exclusions. It does not replace `tools/convert_source_ground.py`, any ground payload, the existing 47 path, or the unbound 52/53 provider. It has no runtime consumer or scene-instantiation code.

## Verified input and blocked input

The existing three configuration assets from original jianxia2 commit `10997606fbcb870f23762487239e6a5fa9f7db72` remain unchanged. The actual characterController prefab is tested by its Git blob `ebc8c30fb054c2b69455684456725acc34a62a35` and SHA256 `14508cdef9296b861858402d2ffbf7af44ae11f81bb9b6ae193a02b49bc7ce30`; the generated `characterController.metadata.json` is recomputed and compared structurally in the test.

No original `.unity` scene was present in the current workspace/tmp. Fixed-commit connector reads of `Assets/AssetUse/Scene/10025_quanzhou.unity`, both whole-file and lines1–100, returned empty content with Git blob `d1f9e012948b2d97f108d457d419d7d6bccb15ee`. An empty body is not the scene's bytes or a usable source. No complete scene inventory has therefore been generated. Full original scene YAML, its external prefab assets/overrides, mesh/terrain/material assets and script GUID mappings remain needed for an actual all-map physics world. This delivery makes independent parser progress without asking for resources or inventing those inputs.

The ground converter was examined in the identity-checked local cache and the fixed-commit `convert_maps.py` header was read: ground still selects active enabled Default0/Refract21/Road28 Box/Mesh geometry. Existing 泉州 ground has796 Default trigger boxes and1 Road non-trigger mesh. These are a three-layer ray subset, not blocking collision-world evidence.

## Inventory contract

- All serialized documents are retained with class ID, type name, stripped marker and raw fields. This preserves references and otherwise unrecognized types without asserting support for their engine behavior.
- A convenience collider index includes known3D collider IDs and `*Collider`/`*Collider2D` names. It retains all32 layers, disabled components and inactive objects. `null` means missing/unknown, never false/default0.
- Layer, tag, activeSelf, enabled, trigger and editor-static flags are explicitly serialized values. Editor-static flags are not a physical static-body classification. The prefab's layer14 is preserved; original runtime controller code changes it to Player15/MyHero18. No runtime layer is inferred from this file.
- Raw local transform chains and same-object MonoBehaviour references are retained. Same/ancestor Rigidbody candidates are evidence only; engine ownership, prefab expansion and activity inheritance are not resolved. Cycles, stripped chains and missing references are marked unknown.
- External meshes/materials/script GUIDs are not resolved. No geometry is cooked, no primitive is created, and no trigger is turned into a wall. Runtime additions/removals/overrides remain unknown, including actual WaterTrigger association and renderer-derived water height. A WaterLayer number alone never creates water.
- Serialized CharacterController height0.1/radius0.2 are retained exactly; there is no guessed Unity clamp. The separate trigger CapsuleCollider remains height1/centerY0.5/radius0.2. All other serialized controller fields remain available in raw fields.
- Runtime activation and completeCollisionWorld are both false. Display +0.29 is untouched and never fed to network/root Y0.

## Run and validation

From repository root:

    python tools/export_source_physics_metadata.py --input client/assets/source-physics/characterController.prefab --output /tmp/characterController.metadata.json --source-path Assets/Resources/builtin/player/characterController.prefab --source-commit 10997606fbcb870f23762487239e6a5fa9f7db72
    python tests/SourcePhysicsMetadata/test_metadata.py

Four isolated unittest methods passed with Python/PyYAML6.0.3: actual pinned prefab and generated-output identity; all32 layers/disabled/inactive/raw script+Rigidbody metadata; unknown external/stripped references; empty and duplicate-ID rejection. Synthetic snippets are parser fixtures only, never runtime map inputs. No SDK, Unity, Godot, visual, collision-equivalence or full-map acceptance is claimed.
