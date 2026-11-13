# Exact destination-map filter evidence

This package records three distinct completed checks: 25 + 25 pure Catalog/filter cases, 17 controlled rebuild flows with 50 snapshots per variant, and one known-Client API-only compilation. It is not a full View/native/Main or server test.

The production candidate is two files. Full real Catalog, ExplicitDrafts and Draft helper sources are reused from the repository at pinned hashes; baseline helper/partial copies and the small test hosts are included here. The fixture compiles actual partial methods, while FixtureUi and BuildControlled are explicit doubles. The full View is source-bound for wiring and was separately compiled by the API window, not executed by either controlled test.

- `RECORDED.json`: actual stage outcomes, times, artifact identities, comparison results and original record hashes.
- `logs/`: all eight raw logs for each controlled run. API stdout has only the canonical source-root prefix removed; original hash/size remain in the record. API stderr is raw and empty.
- `GENERATED-BRIDGES.json`: exact lines from actual generated View methods/ScriptPath files, with whole-file identities and line positions. These excerpts are not runtime observations.
- `SOURCE-BINDING.json`: full-source identities and exact compiler membership for both controlled variants.
- `baseline/OriginalProgram.cs`: old resource-fed contract. The repository Program changes one assertion; its full resource-fed suite was not run.
- Expected matrices are prewritten assertions, distinct from real JSONL stdout.

Read only:
```sh
python3 -B tests/WorldMapPortalExactId.Checks/validate_recorded.py --repo .
```

Prepare offline commands in a fresh directory:
```sh
python3 -B tests/WorldMapPortalExactId.Checks/prepare.py --sdk /path/to/dotnet-8.0.428 --repo . --output /fresh/output
```
This verifies the recorded SDK 8.0.428 / BCL 8.0.34 identities and writes four response/runtimeconfig pairs and COMMANDS.json. It does not download, execute or supervise anything. Run each four-step fixture separately under your own time/process supervision with isolated HOME/XDG/TMP and capture both streams. The generated comparison commands check the exact original JSONL oracles. Separately require empty compiler stdout/stderr and run stderr, plus exit 0 for every stage. This portable recipe has not been executed; future results are new evidence, and relocation can change PE/PDB identities.

The API compile is recorded, not replayed by this small recipe. Reproducing it also requires the complete known Client source graph, official GodotSharp/source-generator dependencies and three existing protocol/shared libraries. Neither those binaries nor source assets are distributed here. Normal project build commands on a restored checkout are separate, unobserved results.

Filter36 is published in base db8584b2. Earlier frozen proposals that called it unpublished describe their preparation-time state. The previous draft-retention 30 + 30 strict-empty-log failure remains unchanged; see the linked QA. No source prefab/GetImage/native constructor/resource chain was executed.

With --repo, all client sources are checked in that target checkout; test fixtures and the migrated original Program are read from this package. A target with different production bytes is rejected, not silently replaced by packaged candidates.
