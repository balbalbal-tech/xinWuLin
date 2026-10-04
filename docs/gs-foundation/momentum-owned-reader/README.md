# Owned INI reader composition for momentum rules

This slice adds an executable composition: the same already parsed, resource-owned KIniFile lease supplies General and every Specified query, then performs actual Clear and four-slot recycle before an independent rule/vector/map owner is returned. The original package produces 16 rules and 464 WorldID bindings, and the returned body can be acquired again with the same identity and a new generation. This closes the parsed-reader/resource combination only. Player +0x871a8 remains an unresolved initial member; the count of unresolved initial members remains 29.

## API and ownership

`New_OwnedMomentumGeneralRule.Recovered_ApplyGeneralAtA8d446(Recovered_IIniRead)` borrows the existing reader; the old KIniFile overload and internal test overload remain. It neither resets existing General values nor releases the reader. Missing keys, no-comma values and second-before-first partial writes therefore preserve the actual same rule priors.

`New_OwnedMomentumSpecified.New_LoadParsedOwnedReaderAndRelease(Recovered_KIniLease, limits)` requires a live, exclusively held lease whose caller has already supplied the desired parsed state. It does not certify that prior parsing succeeded, infer host provenance or accept a synthetic ready token. Argument and lease checks happen before ownership transfers. After those checks, the method owns the Release obligation, including result construction failure. The caller must not read, mutate or release the lease concurrently. The owner uses the same actual General array, temporary array, vector and managed red-black registry throughout its loop. No reader or arena backing is retained by the result.

Known bounded loop refusals retain the real rule/map prefix as before and return a Stopped owner only after Release returns. A normal returned owner can have LoopEnded or Stopped; neither means the full native loader or Player is complete. The parsed-reader observation leaves Origin and InputSha256 null because this entry neither opened nor observed source bytes. Its actual bytes may have been modified by the caller before parsing; no unverified file provenance is imported.

Unexpected loop exceptions destroy the unpublished result and propagate after Release. If Release itself throws, the unpublished result is also actually disposed and the Release exception wins over any loop exception, following this explicit NEW CLR finally policy. No owner escapes that failure. The caller still holds the lease/pool reference and is responsible for terminal cleanup; for example a partial Clear requires the existing explicit terminal emergency disposal path. We do not retry a source Clear, cache a failed partial Clear or describe the exceptional path as a completed native return. As usual, process termination or CLR fail-fast cannot promise finally execution.

The old FileSource entry keeps its eager supplied-input behavior and now calls the identical shared query loop after constructing its old local immutable reader. Its origin, result, byte clearing and exceptions remain unchanged. Input absence remains Unobserved, not a proven native open-null return. This slice does not implement f56b28, file Open/Length/Allocate/Read/FileRelease, global publication, the attempt flag or a parallel Player context.

## Source and exact shared changes

General source `991f7225...` gains the existing reader-interface overload and widens its private executor argument. Specified source `63a4b709...` extracts the exact query block into one reader-driven method; every statement in the General → section → temporary → pair/fallback/scalar → append → WorldID → next-section sequence is preserved. The new transfer/release entry and internal failure test seam are explicit managed composition. The complete exact transformations, before images and diffs are in `evidence/shared-delta.json` and checked by `tools/gs_momentum_owned_reader/delta.py`. No Configuration, Resource, Files or registry source changes are included.

The prior proofs bind General query sites a8d482–a8d62f, Specified a8d631–a8dbc4 and actual INI Release f59222 → virtual Clear → f59450. This slice additionally pins normal cleanup a8dbfb → 45b8e8 → 45bade, the nonnull virtual slot +0x10 call at 45bb11, and the holder-null store after returned Release at 45bb17. The native exception path at a8dbe1 invokes the same holder destructor before `_Unwind_Resume`; that is evidence for cleanup intent, not equivalence with the NEW CLR exception policy. The new entry holds a checked lease, not a reconstructed native smart-pointer ABI.

Native allocator/provider hooks, the process-global tracker, native unwind behavior and standard container ABI remain the explicit boundaries documented by the reused components. The NEW 16 MiB aggregate arena and 32 active-instance profile, native ten-block/four-cache-slot limits, 256-rule/8192-ID/range/262144-attempt bounds are unchanged. CLR backing capacity is not original capacity proof.

## Validation and reproduction

The new test project deliberately uses the pre-existing friend assembly identity `GsFoundation.IniClearRecycle.Tests` in its own isolated output directory to inspect real held nodes/backing without changing Resource. Specified adds that friend identity only for test access. Old test files and projects remain byte-identical. Builds are serial with the default .NET 8 project references; this does not claim the separately recorded unexplained bare parallel Restore exit1 issue is resolved.

Set `GAME_DEV_ENV` to the official SDK environment script, and set `ELF`, `PACKAGES` and `LOOSE_NPCS` to the authorized static ELF, original package directory and existing supplied NPC text used by unchanged Tab regressions. Run from this snapshot:

```sh
source "$GAME_DEV_ENV"
python3 -B tools/gs_momentum_owned_reader/run_checks.py --elf "$ELF" --packages "$PACKAGES" --loose-npcs "$LOOSE_NPCS"
python3 -B tools/gs_momentum_owned_reader/test_compiled_mutants.py --settings "$PACKAGES/settings_s.pak" --output runtime/mutants-new
python3 -B tools/gs_momentum_owned_reader/run_history.py --elf "$ELF" --packages "$PACKAGES" --loose-npcs "$LOOSE_NPCS" --output runtime/history-new
python3 -B tools/gs_momentum_owned_reader/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python3 -B tools/gs_momentum_owned_reader/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/snapshot-new
```

The strict prior 134-file INI snapshot is reconstructed with the exact prior General/Specified images and its old checker. Its old behavior runs separately from current-assembly regressions. Earlier 102-file Specified, 32-file General and original Configuration manifests retain their original hashes; exact historical bridges verify identity without silently repinning them. The current raw package result is compared byte-for-byte across Debug, Release and the source-only fresh snapshot. Detailed counts and exits are frozen in `evidence/validation.txt`.

Constructor-allocation failure is covered by the finally structure only; this slice has no deterministic constructor-allocation refusal case and does not claim a real OOM test.

The tests inspect actual arena arrays, body reference identity, cache cells, generation changes, stale reader guards, source-order partial values, stopped results, real resource and result cleanup, retained views, every loop boundary and eight partial Release failure positions. They also cover simultaneous loop and Release exceptions, full-cache repeated Clear/destruction and a second real load using the same body while the first rule owner remains live. No original GS/native/Lua code or world database is executed.
