# Serialized hierarchy and reference evidence

Additive follow-on to `export_source_physics_metadata.py`; the previous exporter, its metadata asset and ground data are unchanged. This analyzer consumes metadata schema1 and has no runtime consumer.

## Bounded source access check

An official GitHub `fetch_blob` read for original `balbalbal-tech/jianxia2` blob `d1f9e012948b2d97f108d457d419d7d6bccb15ee` (泉州 scene at pinned original commit) returned `isError: true`, `Transport closed`. The complete response had no bytes, structured content or resource locator. No guessed URL or repeated same-SHA read was used. Together with the earlier empty scene content reads, this leaves the original scene unmaterialized. This work therefore produces no scene or all-map physics inventory.

## Relationship contract

For each inventoried collider, the analyzer follows local serialized Transform parents and records each ancestor GameObject/Transform, local position/rotation/scale and activeSelf. It verifies parent kinds and detects missing/ambiguous transforms, external references and cycles. `serializedHierarchyActive` is the logical AND only when a complete root chain has explicit0/1 activity fields and no stripped/prefab-expansion ambiguity; otherwise it is null. This is serialized hierarchy evidence, never runtime active state. It neither evaluates transforms into engine geometry nor infers a default for missing local fields.

Rigidbody/Rigidbody2D candidates retain their raw fields, object and ancestor depth. The analyzer deliberately does not select an engine owner or classify physical staticness. Same-object MonoBehaviour script references retain fileID/GUID without guessing a class name; a GUID alone does not establish WaterTrigger. Runtime active state, Rigidbody owner and water height remain null. Script GUID resolution and runtime effects remain unknown even when the serialized chain is complete.

The actual pinned characterController metadata SHA256 is `9073b7ba99d5cada38e41f9983e13bac05107bf8608e9f560a46bbcc9d06f9f3`. Its two colliders each have one serialized active root, no serialized Rigidbody candidate and no same-object MonoBehaviour. This says nothing about the PlayerController parent created at runtime. The output copies original source identity and includes the metadata input SHA256; no scene-level completeness is claimed.

## Validation

    python tools/analyze_source_physics_relations.py --input client/assets/source-physics/characterController.metadata.json --output /tmp/characterController.relations.json
    python tests/SourcePhysicsRelations/test_relations.py

Seven unittest methods passed: actual pinned metadata and output recomputation; inactive ancestor/body/GUID evidence; cyclic/missing/wrong-kind parents; prefab/stripped ambiguity; external parent and missing activity; ambiguous transform; schema rejection. Synthetic chains exercise only this parser and are not runtime assets. Original four-file metadata batch remains frozen and supplies the existing input dependency.

No engine/SDK/visual test was run. Ground/47, mandatory physics-provider binding, network rootY0 and display offset+.29 remain unchanged. Both runtimeActivation and completeCollisionWorld remain false.
