# Experimental Passive 1228 v3 coordinator: tested source delta

This isolated snapshot extends the R6 source archive at commit 0b43091122703a7df77de746a804ad6de4662319 (`tests/ExperimentalPassive1228V3`). It contains eight exact tested overlay files and five evidence/dependency documents. It does not replace current production sources or alter the earlier archive.

## Actual result

Two clean builds and three independent fresh-process groups passed: historical 70, multiowner 33, near-capacity 8. All five stages exited naturally; the total is 111 new in-process assertions. Source/PDB/runtime identities were checked before and after. The earlier 269 R6 and 68 pure assertions remain separate evidence.

The actual R6 file with secondary source frame 180 and world frame 20700 was cold-read, reconciled by one all-owner Saved restart transaction, rebound using original Movement.Bind and allowed into the next real Clock frame. Offline intervals were explicitly skipped without healing. Fresh original-executor two-owner tests proved that A Saved/B definite-failed retry does not repeat A, while unknown publication blocks the original Store instance. Recovery cases inside a group copy exact actual Saved bytes to a fresh private file and cold-open it with a new Store, Movement service and coordinator in that same fixture process; they do not start a second OS Host process. Complete selected/movement memberships and actual canonical sequence are checked at commit and frame completion.

The near-capacity negative case also passed: after seven completed real due periods, SourceBytes blocked pending frame 20160. The actual Saved file remained at frame 19980. Reopening that exact file and attempting all-owner Disconnect also failed its budget decision before replacement; all 887474 bytes remained unchanged. This proves bounded fail-closed behavior. It does not mean every valid or full save can restart.

All new ticks exercised here were full-HP zero-heal. Positive injury healing, network authentication, TCP, Client wire/UI integration, public v3 mode, dynamic runtime membership and automatic capacity-close remain outside this test. The supplied selected-owner and auth identity registries are explicit fixture stand-ins.

## Composition and dependencies

Use SOURCE_COMPOSITION.json as an exact source inventory: prior main/R6 archive inputs, these eight overlays, and four obsolete fixture sources to exclude from a private composed tree. Do not glob the old six-source fixture and the new three-source fixture together. These exclusions do not delete the published R6 files. The complete Host/fixture dependency inventory has 384 unique C#/project/Content inputs; the runtime audit includes sixteen assemblies because inherited Client/component identities are additionally preserved.

This is not an out-of-box runnable distribution. Original maps/native dependencies, two private historical saves and exact build controls are not included. The private QA project requires an explicit ProductionRoot. No new composition script or wrapper was executed. A future public reproduction must bind its own exact inputs and complete build/runtime evidence.

Historical PREPARED/not-executed comments in the exact tested C# files are retained verbatim. Current execution status is recorded in EXECUTION.json and ACTUAL_ASSERTIONS.json. No private account, auth payload, save body or SDK binary is included.
