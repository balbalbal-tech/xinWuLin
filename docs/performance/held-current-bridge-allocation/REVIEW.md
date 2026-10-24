# Allocation regression compatibility: approved map + fixed-task B closure

This is a new compatibility review, not a rewrite of the earlier E1 review. Production remains the identical single HeldRootCurrentBridge.cs leaf (SHA256 e7806996f2217aeb2ed97c903bf1dd60fd653d324363758efcb26a06a27c47fe).

## Required publication order

Publish this performance batch only after the approved map and fixed-task adapter B leaves. Its test inputs were copied individually from the reviewed 221-leaf core-with-fixed-tasks candidate. The runner does not claim compatibility with earlier main revisions. In particular, SourceSingleMapPlayerContract is an input supplied by the map closure, not a reason to add unrelated production code to this optimization.

The new exact-path allowlist contains 569 inputs: the earlier 566 plus shared/CombatTestEquipmentDirectory.cs, shared/SourceWorld/SourceFixedTextPreviewWire.cs and shared/SourceFixedTaskAdapterContract.cs. All source inputs were copied from that latest candidate, not merely the three added files. Only HeldRootCurrentBridge.cs was replaced with the previously reviewed optimized leaf. No candidate or earlier review file was edited. SOURCE_PROOF.json records the closure manifest hash and input identity proof.

## Isolation

The runner still does not scan/copy runtime or server-business trees. It copies only allowlisted source/project/resource regular files, rejects symlinks, and validates an external output path before creating it. It does not copy NuGet.Config, runtime saves/logs or local credentials. A fresh synthetic sensitive-sentinel test passed with 569 copied files and zero forbidden open/listdir/scandir events. A source symlink and nested output were both rejected before reading/creating their targets. See INPUT_ISOLATION_STATUS.json.

## Scope of validation

The new source-only build passed in 156.56 seconds with zero warnings/errors. All 87,243 old/new byte comparisons passed; 10,000 miss reads allocated 2,480,000 bytes old versus 0 new. These results are recorded in SOURCE_ONLY_STATUS.json and differential.json. The 13 scenarios and 10,000-read allocation probe are unchanged; neither the oracle nor production logic was altered to accommodate this closure.

The earlier semantic review, pure-production DLL/PDB checks and original test red reproduction remain historical evidence in the earlier review. This compatibility run does not assert those integration suites were rerun on this latest closure. Maintenance528, FiniteHeartbeat Ownership fixture red and WalkAuthority missing reflection backing field must not be relabeled all-green. Real 212-NPC allocation measurements were not rerun here and are not production FPS proof.

The earlier source-level reasoning is unchanged: eager group reads and short-circuit order, claimed-unknown true return (no compact historical fallback), trigger/metric precedence, physical queue semantics and exception behavior are preserved. Collision checks, clocks, world snapshots and NPC count remain outside the change.

Only the explicit delivery manifest is publishable. Exclude all temporary source copies, build trees, binaries/PDBs, raw game resources, saves and Python caches. The parent remains the sole publisher.

The delivered test-source-proof.json, production-pdb.json and REGRESSION_RESULTS.json are explicitly retained historical evidence from the earlier E1 review, not new executions against the 221-leaf closure. All earlier local review directories and results remain unchanged.
