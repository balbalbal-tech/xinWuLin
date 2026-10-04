# Independent Player+872e8 fresh member

`Recovered_PlayerChild872e8.Recovered_ConstructAt4f42e0()` owns one actual approved fresh tree-header representation for the independently proved original normal closure. It does not modify or extend the frozen first33-call Player prefix. SourceEntry is `4f42e0`, SourcePlayerOffset is `872e8`, and ReusedRepresentationEntry is `4f3ebe`. The original `4f42e0` does **not** call `4f3ebe`: that factory is managed code reuse of an independently matched write sequence.

This candidate covers one independently closable initial member. Inventory accounting for this slice is28 before acceptance and27 only after independent member acceptance. That accounting is separate from the prefix, which still stops before `4d9290 -> 4f42e0`. No whole Player, active pool slot, identity, network session or ServerReady is produced.

## Original authority and exact reuse

The ELF is pinned to SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. `evidence/contract.json` contains complete bytes, hashes and exact FDE bounds for all six normal-construction functions, all seven fresh-cleanup functions, and the original parent placements. The verifier reads the file statically; it never loads or runs native GS or Lua.

The complete normal chain is `4f42e0 -> 4f6882 -> 4fa004 -> 4fd0c0 -> 4fe998`; `4fa004` then calls `4fd0da`. Every edge preserves this. `4fe998` has no object effect. Nine writes execute in order: dword+08=0, qword+10=null, qword+18=null, qword+20=null, qword+28=0, then repeated dword+08=0 and qword+10=null, followed by qword+18=self+08 and qword+20=self+08.

All six functions are compared against the previously approved `4f3ebe` closure. Only encoded relative-call displacements are normalized, at individually specified call opcodes; every other byte must match. The helper `[4fd0da,4fd11b)` is exactly byte-identical to `[4fcc78,4fccb9)`, including SHA256 `eb7abaa8d9f26c773655af73890e49166719ad72f54dbe73f9b5f3ca5c3bb964`. Empty allocator leaves are also byte-identical. These facts support representation reuse without falsifying source call addresses.

The logical represented extent is48 bytes, with36 source-known bytes and12 unknown bytes at +00..+07 and+0c..+0f. The next member is placed at Player+87328 by `4d92a2 -> 4f2a98`. The16 bytes from+87318 to+87327 stay unknown. Neither placement difference nor CLR allocation provides native sizeof. There is no native-sized byte array, node storage, raw fabricated pointer or map implementation.

No exact dynamic symbols name these entry points. The nearby `std::map<int,int>` label printed by objdump is a nearest-symbol annotation, not evidence of the original class, member name or key/value types. Managed names therefore retain the source address and Player placement.

## Fresh cleanup and retained ownership

The original parent EH inventory calls `4f3660` at4d9f50 with this=Player+872e8. This establishes a member cleanup callsite, not a complete normal Player destructor. Its fresh body is closed independently:

- `4f3660 -> 4f4314` calls `4f6920`, which reads the actual header root at+10
- The root is null in the constructed state. `4f68b6` jumps directly to the null test and skips every nonempty recursive erase and node-release call
- The normal tail calls `4f42fa -> 4f689c -> 4fa090`; the last leaf has no object effect

The proved fresh source path performs one object read, zero object writes and zero node-release operations. The managed owner really reads the same held header's RootAt10. Additional color/count/self-link checks are explicitly NEW fresh-shape guards. An invalid shape throws, closes observations, and retains that same header. A later explicit retry must satisfy the precondition; the code performs no automatic repair.

Successful cleanup drops the private managed reference. That is a NEW reference drop, not an original write/free, physical scrubbing or immediate garbage collection. The immutable old header remains unchanged if a test retains it. Public views retain only this owner and reject reads after completed or failed cleanup. Dispose is idempotent after completion; use is exclusive/serial.

A managed construction failure preserves its original exception identity when cleanup succeeds. If actual cleanup also refuses, an AggregateException orders the operation first and a NEW owner-retaining cleanup exception second. `New_RetryCleanup()` retries that exact owner. Partial-failure provenance survives a later retry and never advertises a recovered native EH call history. Tests explicitly restore only deliberately poisoned test state before a successful retry; this is not production repair.

## Explicit boundaries

`4fa004` contains the landing pad at4fa068, and `4f4314` contains the landing pad at4f4343. Their full bytes and FDE ranges are pinned. LSDA callsite selection, complete native EH semantics, nonempty erasure, node destruction, allocators and the complete original Player destructor remain unclosed. The NEW managed before/after-header fault seams do not claim instruction-level source throw points or real process OOM equivalence.

The public wrapper is an independently owned prerequisite. Actual first34-call prefix integration, further members, later root stores and pool materialization are separate work. No frozen earlier slice or target source is changed by this delivery.

## Validation and reproduction

Only the new member and the necessary existing CharacterConstruction/shared-header suite run. Existing dependency source, tests and the shared-header contract are copied byte-exact; no historical matrix is recursively rebuilt. Debug and Release each pass881 new assertions and8 managed failure/refusal cases; the unchanged shared-header regression passes395,186 assertions per configuration. The static verifier rejects35 byte mutations, and10 compiled behavioral mutants fail after a passing baseline. A fresh source-only copy also passes both configurations with the same881 assertions and8 cases; all21 source/tool/project files match. Detailed results are recorded in evidence.

Set GAME_DEV_ENV to the approved SDK environment script, ELF to the original pinned ELF and PUBLISHED_ROOT to the reviewed dependency checkout:

```sh
source "$GAME_DEV_ENV"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export UseSharedCompilation=false DOTNET_CLI_USE_MSBUILD_SERVER=0 MSBUILDDISABLENODEREUSE=1
python -B tools/gs_player_child_872e8/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_child_872e8/run_checks.py --elf "$ELF"
python -B tools/gs_player_child_872e8/test_compiled_mutants.py --output runtime/mutants-review
python -B tools/gs_player_child_872e8/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only-review
```

From the fresh source-only root, run the same `run_checks.py --elf "$ELF" --new-only` for both configurations. Source snapshots copy no bin/obj/cache. All builds use `-m:1` and default project references. A full server build is left to independent integration acceptance.
