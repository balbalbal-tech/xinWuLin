# 29-map batch observer and audit tools

These are evidence-only tools for the already published NEW-world product, not a replacement launcher. No game assets, compiled assemblies, saves or tokens are packaged.

## Recompute the published result (read-only)

From the repository root:

```sh
python tools/qa/configured-world-map-batches-20261026/summarize-map-batches.py \
  --plan tools/qa/configured-world-map-batches-20261026/batch-plan.json \
  --runs docs/configured-world-map-batches-20261026/runs \
  --display-root .
```

The script prints JSON only. It counts maps only from a complete planned batch with every probe assertion passed, a clean engine/wrapper exit and no engine ERROR lines. Failed attempts remain visible. Server exit/termination is separately evidenced by `host-processes/` and included in the report.

## Probe and plan

- `configured_world_map_batch.gd` / `.tscn`: exact successful observer source. For runtime, materialize them under an **isolated** Godot project's `qa/map_batches/` together with `batch-plan.json`; the scene keeps that `res://` path.
- `batch-plan.json`: Python-precomputed identities for the 29 byte-complete maps, including 6845 ordinary entity ID/name/role records and local PNG metadata. The GDScript does not decompress the 30k-row population. Configuration/population byte hashes are verified at runtime.
- `JX_CONFIGURED_WORLD_BATCH=01` through `06`: select a frozen route without adding unsupported product CLI flags. Each batch needs a fresh isolated host save starting at map 25 and must run serially.
- The normal UI guide label is matched by complete destination name, NEW provenance and the source map's exact guide ID; duplicate matches are rejected. Current-map selection uses the real search control and normal button signals.

The observer has a 75-second total budget and writes per-map phase/checkpoint JSON; the recorded wrapper applies a 117-second hard limit plus 3-second kill grace. It does not interpret headless node checks as GPU pixel or combat acceptance.

## Recorded orchestration

`run-godot-map-batch-bounded.as-run.sh`, `run-real-map-batch.as-run.py` and `prepare-map-batches.as-run.py` preserve the exact scratch-layout recipes used for this evidence. **They are not portable repository launchers:** their paths refer to the recorded isolated project/toolchain layout. Do not run them unmodified against a normal user installation. The root coordinator owned all engine/server starts and fresh private saves; successful servers were terminated and verified stopped.

`history/initial-numeric-array-comparison.gd` is the exact failed first observer, retained only for audit. Its JSON numeric-array equality bug was fixed in the current observer; no product fix was made for that failure.
