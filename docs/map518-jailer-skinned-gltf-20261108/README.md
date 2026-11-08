# Original map 518 jailer: isolated skin and legacy animation conversion

This branch depends on `cd49c6e80c72c5084a6f69f5671e574d1eca1f15` and its original model-table/bundle pins. It does not install an NPC, attach a weapon, enable map 518, implement menu 241/240, or establish prison eligibility. Visual acceptance remains blocked and is not claimed.

## Source and conversion

`tools/map518-jailer-model-source/recover.py` pins the two original jx2Res bundles and the model-table linkage. Model 4138 resolves to `npc_10092`; model 3063 resolves to `wea_npc_10081_stick`. Internal mesh names differ and are preserved rather than used to substitute resources. The generated resources and per-object hashes are in `tests/Map518JailerSkin/resources/source-proof.json`.

- Body: 531 vertices, 618 triangles, 41 original transform nodes and 29 ordered original skin joints. Vertex influence indices are matched by source object identity, not guessed bone names.
- Weapon: 32 vertices, 24 triangles, two original transform nodes, static and unattached. No hand socket or world placement is invented.
- Coordinates: reflect Unity local Z, reverse triangle winding, reflect quaternions and inverse bind matrices, preserve original hierarchy and rest transforms. A separate identity scene-root mesh carrier follows glTF skin semantics; the original renderer transform remains in the source hierarchy.
- Original unweighted component Hermite tangents are exported as glTF CUBICSPLINE, not resampled to approximate linear curves. Both `stand` and `relax` retain 117 TRS channels. Actual last-key durations are 1.8666667938232422 and 2.500000238418579 seconds. The legacy dummy muscle stop-time is not used.
- Original alpha-cutout shader settings become unlit, double-sided MASK materials with cutoff 0.5 and decoded RGBA textures. This is a declared material conversion, not proof of original shader pixel equivalence.
- Original loop wrap and automatic default stand playback are recorded in source metadata. glTF extras alone do not configure a consuming game's loop/autoplay behavior.

## Reproduction and checks

Python dependencies: UnityPy 1.25.4, numpy, Pillow and PyYAML. Run the exporter with `--lfs-root <original LFS objects> --output <fresh directory>`. Run `validate_gltf.py --lfs-root <same> --input <output> --output <report.json>`. The validator independently uses UnityPy MeshHandler for mesh decoding, compares source transforms, ordered joints, inverse binds, UVs, triangle winding, texture pixels, original animation times, values and tangents, and evaluates interpolated curves and skinned world-space vertices.

Recorded result: **9,731 checks**, ten animated poses covering all 531 body vertices per pose, maximum absolute error **5.960464477539063e-08**. Existing tolerances were not enlarged. Khronos glTF Validator 2.0.0-dev.3.10 reports **zero errors, warnings, informational messages or hints** for both models.

`tests/Map518JailerSkin/run_engine.sh <absolute resources directory>` runs only the isolated headless project. Godot 4.6.3 `generate_scene` defaults to removing immutable tracks; this probe explicitly disables that optimization, keeping the 117-channel assertion. Godot imports with its 30 FPS bake setting; exact continuous curve equivalence is checked on the exported glTF, not claimed for the engine's baked representation. Official parameter evidence: https://github.com/godotengine/godot/blob/4.6.3-stable/modules/gltf/doc_classes/GLTFDocument.xml .

All execution uses the unchanged bounded runner and original shared runtime lock, coordinated serially with the other routes. No display access or whole-client build is attempted. Initial Khronos format failures and initial default-import track-count failure are retained in the validation record; they are not successful tests.

## Actual headless engine result

The corrected import passed **56 checks** in 0.5 seconds, exit 0, with no guard trigger. It loads both meshes and their textures, resolves all 29 original binds in order, preserves 117 tracks in each clip, verifies actual last-key durations, and advances the actual Skeleton3D: 11 bones change for stand and 13 for relax at the sampled half-time. The static weapon remains without a skin. No engine errors or leaked-resource warnings were emitted on this successful run.

Both imported loop modes are **0 (non-looping)**. Loop/autoplay setup remains a consuming-client integration task; source wrap metadata is preserved but not silently treated as engine behavior. No pixel rendering, hand attachment, full NPC placement, map admission or original dynamic-menu server behavior is verified.
