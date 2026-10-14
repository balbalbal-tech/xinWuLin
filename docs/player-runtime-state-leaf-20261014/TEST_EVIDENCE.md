# Runtime scalar: retained verification evidence

## Final executions

- Debug54 passed,0 failed; successful build,0 warnings,0 errors.
- Release54 passed,0 failed; successful build,0 warnings,0 errors.
- Debug test DLL SHA256: `581c91a69bf28c8e540cab100b32573548176cf6a58b0dc8a96493dd713a4a58`.
- Release test DLL SHA256: `3438972f14365dad4712f06881134fed30e8e127b3f3948a7bc9b8b9dc846e71`.
- Eighteen semantic mutations built successfully and failed the named behavioral assertions. Final unmutated Debug/Release builds and executions followed the controls.
- `shutdown.log` records both MSBuild and VB/C# compiler-server success. A process check found no remaining dotnet/MSBuild/VBCS process. PDB/source sealing uses Python without another SDK invocation.

The complete54 test names are in both run logs. Exact scripted width/address traces cover lazy guards, signed counts, legal slot0, eight-byte table stride, absent state at each reached boundary, fresh second Player index, global/pool loads before negative-second-index rejection, canonical mask results, mask0 reads, mask0x8 versus bit0x100, fresh coefficient globals, retained newly resolved NPC, single WORD level access, signed16 truncation, wrap32 and checked-address failure prefixes.

Two named arithmetic assertions each traverse all65,536 signed16 values. The first uses the independently expressed decoded multiply/shift/sign-correction identity; the second combines that quotient with wide arithmetic and a final explicit low32 conversion under extreme coefficients. They are exhaustive scalar-domain checks inside the54-test suite, not65,536 business scenarios or original-GS executions.

## Identity evidence

`BUILD_INPUTS.json` binds all14 source/project/offline-NuGet inputs, project-reference edges and retained final outputs. `PDB_CLOSURE.json` verifies ten DLL/PDB pairings using PE CodeView identity plus embedded PDB SHA256, then checks every document checksum against actual retained source. All38 unique documents, including generated compiler sources, match.

`FIXED_MAIN_DEPENDENCIES.json` and `FIXED_MAIN_READBACK.json` preserve the nine existing source/project files fetched from immutable main `66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4`, their exact UTF-8 bytes and independently recomputed Git blob identities. The real existing exact-width interface and project graph were used unchanged.

`verify_source.py` rechecks nineteen study files, three study input hashes, eight comparison blobs, six contiguous ASM ranges totaling576 ELF bytes, nine dependency identities, and the entire signed16 mathematical division identity. Original GS was never executed or emulated. The caller-context and sibling-bound ASM are evidence only; no caller stores/clamps were added.

## Semantic controls

Each entry in `logs/negatives.json` records mutation source SHA256, successful build exit0, failed run exit1, intended assertion, and historical executed test/module DLL hashes. Individual successful-build/failing-run logs are retained. The final source and archived replacement script reproduce all eighteen mutated source hashes.

1. Reject otherwise-valid pool slot0.
2. Interpret pool count as unsigned.
3. Admit index==count.
4. Use a four-byte pool-entry stride.
5. Add a null-table shortcut before the required raw read.
6. Cache the first Player index.
7. Reject the second nonpositive index before global/pool reads.
8. Treat mask0x8 as bit index8.
9. Return the masked value rather than canonical0/1.
10. Skip the source flag read for mask0.
11. Cache the first coefficient's global identity.
12. Read scale before base.
13. Interpret the level WORD as unsigned.
14. Widen the level read to Read32.
15. Resolve NPC again instead of using the captured pointer for level.
16. Floor negative division instead of truncating toward zero.
17. Use checked scalar arithmetic rather than wrap32.
18. Clamp scalar results to nonnegative.

Mutation outputs were overwritten by subsequent builds. Their recorded binary hashes are historical evidence; only the final restored DLL/PDB set is currently retained and audited. No compile failure counts as a killed mutation.

## Reproduction

The archived scripts expect a candidate-workspace layout with `source/`, `logs/`, `study/` and `overlay/docs/player-runtime-state-leaf-20261014/` beside them, plus the pinned ELF and recorded input study paths. They are not directly runnable merely by placing them in a repository documentation directory.

`run.sh` builds and runs .NET8 Debug/Release with the pinned8.0.425 SDK, a cleared-source offline NuGet.Config, one MSBuild worker, node reuse disabled and shared compilation disabled. `negative.py` restores the implementation in `finally`; always execute the final `run.sh` afterward. The source/PDB verifiers use Python only. Materialize unchanged dependency projects from the recorded commit before reproducing the build.

The publication overlay contains four new source/project files and documentation/evidence. Existing dependency projects, binaries, generated bin/obj files, the toolchain and root NuGet configuration are excluded. The candidate makes no real pool initialization, Host integration, saved-NPC bridge, scheduling, coefficient-production, task, network, persisted-state, or complete Player-visit claim.
