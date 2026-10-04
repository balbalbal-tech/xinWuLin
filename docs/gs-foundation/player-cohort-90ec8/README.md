# Three independent initial members at Player+90ec8, +90fc8 and +91008

This bounded slice implements three actual initial constructor calls and their proved normal fresh cleanup paths. It keeps real owned storage, source-knownness and source-effect journals. It does not change the existing fixed40 owner. The next source call, 4d9344 -> 982888 / +91048, remains outside this slice. The independent unresolved inventory is21 before acceptance and18 only after accepting these three members; later composition makes no additional reduction.

No existing production file changes. Two byte-exact static dependencies are copied: the existing original-ELF reader and the accepted complete Player cleanup audit. The standalone managed module uses no existing GS component project, so no unchanged component regression matrix is required.

## Original effects and naming

Player+90ec8 is constructed by92dba8: memset160 bytes at+00, memset80 bytes at+a0, then DWORD+f0=0. The owner actually allocates240 bytes and stores a separate signed32-bit count. Each of the three source writes executes separately and makes only its own region known. Before those writes, CLR allocation/defaults are not source evidence. Its represented extent is244 bytes; the12-byte placement gap remains Unknown and unallocated. There is no exact original class/method symbol at this constructor or cleanup. The nearby KAntiBotSignMade destructor at92db30 is a different function and is not used as this member's name.

Player+90fc8 is constructed by4f2b8a. Its single source write stores the symbolic `_ZTV11KAntiBotMan+16` vptr. The GOT relocation, complete vtable and RTTI name prove KAntiBotMan. Constructor bytes+08..0f are unknown until cleanup writes them; the following48-byte placement gap remains Unknown. Only this construction/cleanup identity is implemented. No unknown detection/check method, disabled-check behavior, bypass callback or successful placeholder is provided.

Player+91008 is constructed by93c30c: QWORD+28=0, then QWORD+30=0. These are actual separately known scalar fields. The first40 bytes and following8-byte placement gap remain Unknown and unallocated. No class name is inferred from nearby symbols. All represented extents are evidence bounds, not native sizeof or pool-capacity estimates.

## Cleanup evidence and NEW lifetime

The complete original normal Player cleanup was previously proved in [4da29c,4dacd6), with52 direct member/base calls. This slice rechecks its full bytes and actual corresponding rows:4da5fa -> 93c32e at+91008,4da64a -> 4f2ba6 at+90fc8,4da65c -> 92dbf6 at+90ec8. The constructor EH caller rows are also pinned separately. They do not establish all LSDA actions or transitive exception behavior.

Cleanup92dbf6 calls the full92dc10 helper. It first really clears the same160-byte backing region, then reads the held signed count at+f0. The original loop condition is count > index, with index initially0. Fresh count0 skips all pointer-slot reads, delete calls and slot-null stores; the helper then writes the count to0. This yields two source writes and one source read. The80-byte region is not source-cleared during this cleanup. Test poisoning makes that distinction observable before NEW disposal.

Managed support is restricted to the proved fresh zero count. A nonzero count refuses after preserving the already executed original160-byte clear and actual count read, retaining the owner and buffer for retry. Negative values would also skip the original signed loop, but rejecting them is explicitly an additional NEW fresh-scope guard, not a claim about the native predicate. No positive-count pointer loop or native free is implemented. If managed construction fails before the count becomes source-known, cleanup uses NEW-only backing release and never reads a CLR default as an original initialized count.

Cleanup4f2ba6 really rewrites the symbolic vptr and writes QWORD+08=0. Its literal-zero branch skips delete[]. Cleanup93c32e is a complete10-byte function with no object effects. The third member's inline values are left unchanged by source cleanup and discarded only by NEW lifetime management. Neither empty cleanup nor unknown check behavior is replaced by a ready callback.

NEW array clearing, reference dropping and inline metadata discard are separate from original effects. Borrowed views retain the actual owner and close when cleanup begins. A failing cohort continues draining other independently cleanable members in reverse construction order; retained exceptions preserve the real failed owner for explicit retry. Tests restore only their own deliberate poisoning; production performs no repair. Source effects already completed before failure are never rolled back. If a managed construction failure occurs before its factory returns, reusing any available normal fresh cleanup operations is an explicit NEW rollback policy, not a reconstruction of the original native constructor EH sequence. Normal cleanup of fully constructed objects follows the independently proved original path. Construction and latest cleanup journals remain immutable audit data after disposal.

## Source and validation boundary

The original ELF SHA256 is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The contract pins seven complete FDE functions, constructor/caller byte spans, actual normal and EH this offsets, memset call targets, signed loop and literal-zero branches, exact vtable/GOT/RTTI identity, and the next unexecuted initializer. Source class names are recorded only where proved.

Validation uses our managed tests and static original reads only. No original GS/native/Lua code, worlddb, derived client source or paused column16 branch is used. Full Player construction, native EH, populated cleanup, original check methods, pool materialization and ServerReady remain unimplemented.

Source the approved SDK environment and set DOTNET_GCHeapHardLimit=0x20000000, DOTNET_PROCESSOR_COUNT=2, UseSharedCompilation=false, DOTNET_CLI_USE_MSBUILD_SERVER=0 and MSBUILDDISABLENODEREUSE=1. Builds remain serial. Use the new tools to check the whitelist, original ELF and finite managed suite, run bounded compiled mutants, and create a fresh source-only copy. Full server compilation and publishing remain independent parent acceptance work.

The initial Debug/Release suite passes all12 groups with6,241 assertions and54 bounded failure/refusal cases per configuration, including13 member construction callbacks and8 cleanup callbacks; builds have zero warnings/errors. Static validation rejects155 bounded corruptions. All14 compiled behavioral mutants build and are rejected after a passing baseline. The runner validates the suite's structured failed-result JSON and three exact Check/Throws assertion prefixes; its initial unhandled-exception-only assumption and correction are preserved in evidence. No production source or managed assertion changed for that correction.

A source-only copy was prepared and file hashes checked, but the worker deliberately did not build or run that copy: parent acceptance reserves the final fresh Debug/Release check. No fresh managed pass is claimed here. worker-source-freeze.json pins all12 source/tool/project files and marks this pending acceptance explicitly.

```sh
python -B tools/gs_player_cohort_90ec8/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_cohort_90ec8/run_checks.py --elf "$ELF"
python -B tools/gs_player_cohort_90ec8/test_compiled_mutants.py --output runtime/mutants-review
python -B tools/gs_player_cohort_90ec8/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only-review
python -B runtime/source-only-review/tools/gs_player_cohort_90ec8/run_checks.py --elf "$ELF"
```
