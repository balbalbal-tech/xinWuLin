# Tianlao 518: verified static Godot import, not open

Based on `924f234ee0b03d00ce30fa5afc46fef88f6fdf72` (glTF resources), which depends on render components `94b34c04` and source recovery `961efe3a`. This commit adds isolated import preparation and verification, not runtime installation. No main merge, spawn, map admission, navigation activation, collision, source animation, sorting-layer implementation, screenshot or visual acceptance is claimed. Raw original bundles and PNGs are not duplicated.

## Findings and conversion fixes

The first bounded execution reached import but crashed because default Godot user-data/config directories were unavailable. Following official [Godot data paths](https://docs.godotengine.org/en/stable/tutorials/io/data_paths.html), the explicitly authorized retry used process-local absolute XDG_DATA_HOME, XDG_CONFIG_HOME and XDG_CACHE_HOME under the owned stage. No /home permissions were changed. It loaded the scene but failed strict material and pixel checks; that failure is retained.

Godot's default image importer enables `process/fix_alpha_border`, modifying transparent-edge RGB. Preparation now explicitly disables this operation and premultiplication, selects lossless compression and no mipmaps, preserving the source RGBA hash. See [image importer documentation](https://docs.godotengine.org/en/4.6/tutorials/assets_pipeline/importing_images.html). All 73 texture references retain identical PNG bytes (71 unique files).

The glTF BLEND import did not match ordinary alpha transparency. A scoped EditorScenePostImport adapter sets imported sprite materials to TRANSPARENCY_ALPHA, preserving their remaining properties. This is a conversion policy for this static review resource, not a general change to Godot or other maps. The probe still requires exactly ALPHA, unshaded, double-sided and exact original pixel hashes; no assertion was relaxed. Total failure counting supplements the capped diagnostic list.

## Actual validation

- Two lightweight preparation tests passed, including no engine side effects, hash preservation, importer configuration and refusing to overwrite an existing stage.
- A fresh isolated stage was imported once after the policy fix with Godot 4.6.3 Mono, then loaded by the GDScript probe.
- 20,915 checks, zero failures; 1,731 MeshInstance3D instances. All instance transforms, local mesh bounds, index counts, vertex/UV presence and material flags passed.
- 47 unique textures referenced by initial-scene instances were decoded and matched original RGBA SHA256. Unused sprite-frame textures were not claimed as engine-instantiated.
- Existing guard unchanged (SHA256 `30bdf1313d7f0460100a000e0bde6880e315e80e3573aa6a571aa0684f614139`), 60 seconds, 2048 MiB group, 1024 MiB single-process; exit 0 in 6.02 seconds, sampled group peak 875136 KiB, process peak 873312 KiB. Four other work routes yielded the window, and no Godot/Host processes remained.
- Explicitly approved historical lock restored at `/workspace/scratch/82170c2f696a/recovery-2350/runtime.lock`; only its empty directory/file was restored, no old project.
- Godot executable SHA256 `cabf9ac16c55f8ca662da62e1f5908d3c35f765e312be62f104097bd8f78b987`.

## Reproduction, only in a coordinated runtime window

1. Run `python3 tests/Map518EngineResources/prepare_engine.py --stage <fresh-absolute-stage>`; it verifies all source hashes, reserves disk space and never launches Godot.
2. Set XDG_DATA_HOME, XDG_CONFIG_HOME and XDG_CACHE_HOME to that stage's `user-data`, `user-config`, `user-cache` directories. They contain `.gdignore` to prevent import of user settings/logs.
3. Under the verified shared lock and unchanged authorized guard, run the pinned Godot with `--headless --editor --import --path <stage>` followed only on success by `--headless --path <stage> --script res://probe.gd`.
4. Inspect stage `result.json` and guard receipt. Stop on guard, importer or probe failure; do not auto-retry or infer success from cached resources.

The committed PASS.json is actual engine output. The prior failed probe report and guard receipts are kept separately. Full execution logs remain in the owned cloud stages, not distributed as extra binary resources.
