# Source-bound configured stick selection: 5 to 19

Base: `0bc20f8dc69ec9a884c7194096eaa58ce5bdfb32`.
GS source commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

## Configuration change

Only the deployed `configured-equipment.v1.json` selection changes production behavior. Revision 4 becomes 5. The existing five entries remain unchanged and fourteen source-bound stick entries are appended: `0/5/28` and `0/5/30` through `0/5/42`.

The pinned weapon file is 671894 bytes, SHA256 `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`. Tuple28 comes from physical line 67; tuples30–42 from lines 69–81. Every entry retains all 30 original columns and its original raw-row SHA256. The existing production `ParseSelection`, `Derive` and `VerifySources` routines validate the selection against the full six-table pinned catalog. No alternative numeric derivation was introduced.

New levels are 6,16,22,28,34,40,46,52,58,64,70,76,86,96. All 19 entries total 2010 weight. The existing selection limit 32, bag 64 cells and CombatTest capacity 100000 remain unchanged.

## Presentation and behavior boundaries

All fourteen new entries use `static-base-weapon-unmapped-v1`: their historical source appearance and appearance alias remain null. Existing NEW type5 display fallback is not evidence of an original GS item/model mapping. No new historical mapping, original model, visual alias, client icon binding or world.bin mapping is claimed.

This existing admitted profile provides NEW base-weapon behavior only. It does not reconstruct original durability, sharpness, swing speed, five elements, trading, dropping, repairing, or full GS equipment semantics. No production C# was changed.

## Verification design

- Catalog: all six pinned source tables, 15710 rows, nineteen selected definitions, exact source levels and weights, null appearance for the additions, tamper/identity/duplicate/unsupported-field regressions.
- Capacity: all grant families together need 75 bag cells, while the bag remains 64 cells. After old equipment, 990-stock potions and appearance weapons leave 13 cells, the nineteen-item batch must be refused atomically with no partial insertion. Individual grants fill the legal remaining cells; further grants and consumables are refused without mutation. The full bag survives a real Service cold reopen. A full bag after combining menus is expected capacity behavior, not invalid source configuration.
- Policy: real production Policy grant and conservation; all nineteen equip/unequip at a synthetic level 100 boundary fixture. This deliberately is not a Service progression or a claim that level 100 can be reached through the shipped menu.
- Service: real `CombatTestService` and `BusinessStore`, fresh isolated stores only. Actual `level-60`, source-specific grant, equip, skill 116 cast, cold reopen and unequip for the nine new level ≤60 sticks. Five level 64–96 sticks are granted but equip is refused atomically, and cold reopen retains them in the bag. Existing authentication, owner, NPC lease, replay, source identity, consumable and default-loadout regressions remain included.
- Cast fixtures place the actor on a legal source-spawn cell. This tests equipment/cast history, not movement, pathfinding or rendered client GUI.
- Freshly compiled DLL/PDB source checksums and PE linkage are checked with the repository's existing portable-PDB verifier, not old build reports.

## Rollout limitations

This is a candidate selection, not a deployment. The embedded snapshot identity changes; existing configured-item save compatibility/migration has not been established. No user saves are opened, no server is started, no original GS executable is run and no desktop/client GUI validation is claimed. Missing legacy uncommitted generator code was not resurrected by copying algorithms; no new candidate-generation CLI is delivered here.

## Reproduction

Use .NET SDK 8.0.415 (runtime 8.0.21 was used). Restore the pinned repository and its source resources, then apply this selection and test delta. Build each existing project under `tests/ConfiguredEquipment/{Catalog,Policy,Service}`.

- Catalog executable arguments: item-resource directory, independent deployment item-resource directory.
- Policy executable arguments: item-resource directory.
- Service executable arguments: a new test-save parent directory, repository root, item-resource directory. It creates a new GUID-named child and never opens a preexisting user save.
- The item-resource directory is `server-business/Online/CombatTestItems/Resources`.
- Verify DLL/PDB pairs with `tools/jiaye-visual/verify_pdb_sources.py`. The production Host copy in the test output must match the verified production Host DLL/PDB.

Do not use an original GS executable. Source rows are evidence, not executable capability. Do not upload full source tables or generated test stores as part of this delta.

## Verified result (2026-10-23 UTC)

- Catalog: PASS 75 checks; 15710 source rows; 19 active items.
- Policy: PASS 767 checks, including valid full-bag rejection and atomic nineteen-item batch refusal.
- Service and Store: PASS 710 checks, including nine newly selected sticks casting at level 60, five higher-level items rejected and retained in the bag, full-bag refusal and cold reads.
- All three final builds: zero warnings and zero errors.
- Portable-PDB source verification: Catalog 10 documents, Policy 4, Service 6, production Host 584; all matched the current files. PE CodeView and deterministic PDB SHA256 linkage passed. No unmaterialized documents or source checksum mismatches.
- Selection SHA256: `a71f12a7a2d6059097c25b82fae08fd73a666222061f40d03a3234dadf392352`.

The earlier Policy test's assumption that all grant families fit below 64 cells failed after the expansion. The test was replaced with the actual capacity scenarios above; production capacity was not increased. Early incomplete-source build failures were resolved by restoring the pinned source files, not by altering production code.
