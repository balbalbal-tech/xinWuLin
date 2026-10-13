# Offline reproduction

This overlay adds the input-only integration test project and its evidence. It does not change a production algorithm. Apply it to the same repository containing the exact 35 production source/project files pinned in DEPENDENCIES.json. In particular, do not add references to the legacy standalone Slot7/Reset projects: RelationVectorBinding owns their source-linked types; InplaceAttributeCallers owns the raw-memory interface.

Use the existing SDK 8.0.425 / net8.0.31 pinned in SDK_REFERENCES.json. The commands below run real dotnet restore/build with package sources cleared, not a direct Roslyn substitute. All build outputs are written below --out, never into the source repository. --lock-root must be the shared SDK-owner directory used by all workers; no concurrent dotnet process is allowed.

```
python3 docs/gs-checker-aoi34-integration-20261013/oracle/verify_oracle.py --portable
python3 docs/gs-checker-aoi34-integration-20261013/reproduce.py --root . --sdk /path/to/dotnet-8.0.425 --out /tmp/checker-aoi-positive --lock-root /path/to/shared-lock
python3 docs/gs-checker-aoi34-integration-20261013/run_mutants.py --root . --sdk /path/to/dotnet-8.0.425 --out /tmp/checker-aoi-mutants --lock-root /path/to/shared-lock
python3 docs/gs-checker-aoi34-integration-20261013/run_failclosed.py --positive /tmp/checker-aoi-positive --sdk /path/to/dotnet-8.0.425 --out /tmp/checker-aoi-bad-fixtures --lock-root /path/to/shared-lock
python3 docs/gs-checker-aoi34-integration-20261013/run_aoi_regression.py --root . --sdk /path/to/dotnet-8.0.425 --out /tmp/checker-aoi-regression --lock-root /path/to/shared-lock
python3 docs/gs-checker-aoi34-integration-20261013/summarize_actual.py --actual-root /tmp/checker-aoi-positive --output /tmp/checker-aoi-positive/ACTUAL_METRICS.json
```

The executable accepts only input.jsonl.gz, actual.jsonl.gz and the frozen input SHA256. Expected streams are never passed to it. The independent verifier first validates the source-first freeze, then compares every typed JSON value, event order, actual read, byte/state snapshot and return/error. --portable separately regenerates the independent 27-case source model from its pinned small source-root. --fixtures-only does integrity and exact comparison only; full historic static-source identity can additionally be checked with the oracle's --root option.

The ten compiled mutants alter independent temporary copies of production sources. Each must compile and execute successfully and then fail semantic comparison. No production source, frozen input or expected stream is edited to make a candidate pass. Bad-fixture checks operate on separate copies and require rejection of corrupt/missing/empty/truncated inputs, injected expected data and missing/extra/duplicate/reordered/typed-different/changed actual outputs.

The optional standalone regression command uses the unchanged formal paths and hashes in REGRESSION_DEPENDENCIES.json. Its original AOI fixture freeze is verified before any SDK command. This independent component test remains distinct from the new 27-case integration corpus.
