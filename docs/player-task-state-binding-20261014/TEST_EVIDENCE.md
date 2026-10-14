# Task state and configuration: test evidence

## Final executions

- Debug: 62 passed, 0 failed; successful build, 0 warnings, 0 errors.
- Release: 62 passed, 0 failed; successful build, 0 warnings, 0 errors.
- Debug test DLL SHA256: `9617f86bd8fda21ef4f1ff155f3d2d46a91bb9d5ecc888d811921212e1747669`.
- Release test DLL SHA256: `6410b9615d581581ccf444eef614d02e7f8226fcd670cd2141b487a22ce7eb04`.
- Sixteen semantic mutations were compiled successfully, then rejected by the specified test assertion. The implementation was restored and both final configurations were rebuilt and run afterward.
- Shutdown logs record both MSBuild and VB/C# compiler-server completion. A process check afterward found no dotnet/MSBuild/VBCS process. No SDK invocation is needed for subsequent source/PDB sealing.

The suite's full individual names and outcomes are retained in `logs/run-Debug.log` and `logs/run-Release.log`. Tests exercise exact initialization/padding, repeated flag write, explicit owner binding and reset preservation, the distinct timer owner, same-object writable sharing, lifetime/address failures, configuration constructor/FF-load distinctions, all five field calls and packed stores, defaults/duplicates/bounds, prefix retention at every acquisition/reader/release failure, source normal0, NEW completed-only gating including failed reload, NEW dual-failure aggregation, and composition with the unchanged setter. A bound-owner integration test deliberately fails at the unavailable mission mapper after the task store instead of fabricating empty mission slots.

The actual pinned source-table fixture is decoded byte-exact and read by the unchanged strict KTabFile implementation. All 65,536 resulting records are checked against the independently calculated full-image SHA256, not just four prefix keys. Additional actual-parser tests cover first duplicate header, empty/missing named fields, duplicate rows, and a non-ASCII numeric refusal with preserved prefix and cleanup. The original parser's unknown transformation/VFS route is not supplied or claimed.

## Identity closure

`BUILD_INPUTS.json` lists all 17 final source/project/offline-NuGet/fixture files, exact project references, and retained output fingerprints. `PDB_CLOSURE.json` binds each of twelve final test-directory DLLs to its portable PDB using CodeView identity and embedded SHA256 checksum, then compares each document hash with retained actual source bytes. Forty-five unique source documents, including generated compiler inputs, matched. The same fixture bytes copied into each final output directory matched the pinned source fixture.

`FIXED_MAIN_DEPENDENCIES.json` records eleven unchanged existing dependency files, independently fetched at main `66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4`. Their exact returned UTF-8 bytes, SHA256 and computed Git blob identities all matched the final compiler inputs; the current-main reconciliation changed documentation only.

`verify_source.py` checked 38 original study files, five study inputs, eleven supplement pins, and 22 contiguous ASM ranges containing 3,632 original ELF bytes. It also checked the exact original table Git blob and independently reconstructed the 0x80000-byte expected configuration. The original GS was not executed.

## Semantic mutations

`logs/negatives.json` records each build/run exit code, intended assertion, mutated source SHA256, and historical executed test/module DLL hashes. Each original-to-mutated source replacement can be reproduced statically from `negative.py` and the final restored source.

1. Eagerly bind owner in task initialization.
2. Clear owner during reset.
3. Omit the repeated constructor flag write.
4. Initialize source-unknown padding.
5. Reset configuration to zero instead of FF.
6. Omit the pre-open load reset.
7. Exclude the last table row.
8. Reject the valid/default TaskId zero.
9. Use the wrong configuration record stride.
10. Skip the observable ClientModify read.
11. Use ClientModify instead of the overwritten ClearFlag result.
12. Skip required table Release.
13. Lose the primary failure when cleanup also fails.
14. Allow Faulted/Entered configuration through the NEW setter-provider gate.
15. Return success1 rather than the source's unchanged0 accumulator.
16. Lose writes instead of updating the shared backing.

All sixteen final controls built with exit0 and ran with exit1, with the expected semantic assertion in the log. An initial spelling of control13 used a rethrow that the analyzer rejected; it was replaced by a compiled single-error aggregation mutation, then the complete control run was repeated. The rejected build is not counted as a killed mutation. Retained control logs are the successful-build final run. Mutation DLLs were overwritten during later builds; their recorded hashes are historical evidence. Only the final restored DLL/PDB set is claimed as currently retained and fully verified.

## Reproduction and scope

The archived scripts are candidate-workspace scripts. They expect `source/`, `logs/`, `study/`, and `overlay/docs/player-task-state-binding-20261014/` beside them, together with the pinned ELF and study input paths recorded in the evidence. They are not directly runnable from a repository documentation directory without materializing that layout.

`run.sh` uses .NET SDK 8.0.425, one MSBuild worker, disabled node reuse/shared compilation, and an offline NuGet.Config containing only a cleared package-source list. `negative.py` temporarily mutates the implementation and restores it in `finally`; always run `run.sh` afterward. The static/PDB verifiers use Python only. Existing dependency projects must be materialized unchanged from their fixed commit. The base64 fixture belongs under `tests/GsPlayerTaskStateBinding/Fixtures/` and is copied into test output by the project.

The overlay contains five new runtime/test/project/fixture files plus documentation and evidence. Existing dependency files, compiler binaries, generated bin/obj trees, local toolchain and replacement root NuGet.Config are excluded. Some archived evidence pins refer to original study support files kept in the retained candidate workspace rather than copied into the overlay; their exact identities are recorded and were checked before sealing. No original GS execution, Host/network wiring, mobile mapping, persisted-task replay, real mission dispatch, or production readiness claim is included.
