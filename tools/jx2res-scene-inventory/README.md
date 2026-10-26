# Read-only SceneInventory reproduction adapter

Python 3 standard library. The exact, unchanged SceneInventory implementation,
33-test suite and audit snapshot are in `reference-workspace/`. `run_inventory.py`
only relocates the external read-only input root, checks every prerequisite's
byte count/SHA256/Git blob, then invokes that original implementation. It does not
replace its pinned truth with a caller-supplied expected model.

From the repository or overlay root:

```sh
AUDIT=/absolute/path/to/existing/pinned-audit-workspace
python3 -B tools/jx2res-scene-inventory/run_inventory.py --audit-workspace "$AUDIT" verify-inputs
python3 -B tools/jx2res-scene-inventory/run_inventory.py --audit-workspace "$AUDIT" validate
python3 -B tools/jx2res-scene-inventory/run_inventory.py --audit-workspace "$AUDIT" test
python3 -B tools/jx2res-scene-inventory/test_adapter.py
```

`build` prints the full model to stdout. `validate --inventory /existing/file.json`
checks a caller-provided candidate against rebuilt source truth; it never promotes
it into runtime configuration. The adapter has 8 additional synthetic safety tests; these are distinct from
the unchanged source inventory suite. The 33 tests remain 33 original tests, not a new
33-scene gameplay claim.

`external-input-manifest.json` is the exact input contract. The original worlddb,
8.54 MB catalog JSON, 17 MB decoded catalog index, larger map matrix, Unity source
schemas and intake tree are deliberately **not** bundled. Required existing data
must be materialized separately at their listed relative paths with matching
identities. Missing inputs fail closed; this is not a self-contained payload kit
and does not download, install, run the game or modify the source workspace.

See [scope and results](../../docs/resource-audit/scene-inventory-20261026/README.md).
