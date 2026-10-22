# GS source spawn selection: independent pure-library slice

## Scope and result

This slice reconstructs the observed original GS anchor-selection consumer and reference-count ordering. It is adjacent to, not a modification of, the frozen read-only `SourceSpawnCatalog`. It has no Host/Client reference, world registration, online NPC allocator, region membership hook, visibility publisher, scheduler or nav projection.

The standalone default-ProjectReference verification builds copied, byte-identical dependencies with .NET 8.0.415. It runs the new production classes directly, not a shadow Python/C# implementation of the selection algorithm. Current result: 664 checks PASS; 0 warnings, 0 errors. It reads the pinned original GS105 INI/DAT through the existing production catalog, retains five source classes and all 138 anchors, and passes every anchor through the new production selection engine.

The source INI specifies 351 initial attempts. A deliberately synthetic run executes those 351 attempts with injected queries and injected finite RNG results. It observes 120 synthetic pool failures, 236 synthetic null creator returns (pool plus template failures), and 115 synthetic non-null returns without region membership. Those numbers are fixture results, NOT native-world measurements. Reference sum remains 351 because selection precedes creation and this caller does not undo the selection. Actual allocation, region-membership, live population and visibility counts remain UNKNOWN. In particular, this slice does NOT establish that 351 monsters are alive.

## Source evidence

The evidence is the bounded original disassembly and pseudocode in the independent spawn-selection audit, based on packed GS Git blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`, pinned commit `5988037fa7f800370581c30c23d3b12a37655a9c`. Original unpacked ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The old executable was NOT run.

| Reconstructed operation | Native evidence |
|---|---|
| INI loop, last full-name DAT match, outer Number attempt limit, ignored creation return | `initial-caller.asm`, 0x6dc0ac..0x6dc41e |
| First eligible unreferenced or unscreened fallback, reference increment, one direction and ray | `selection-helpers.asm`, 0x6dca70..0x6dce54 |
| Rebirth full-name lookup and distinct base predicate | `selection-helpers.asm`, 0x6dc642..0x6dca70 |
| Release uses last 32-byte name match, decrement then signed clamp | `selection-helpers.asm`, 0x6dc41e..0x6dc642 |
| Release/reselect order and existing-object reuse | `respawn-order.asm`, 0x5bf981 onward |
| Non-null creator can skip region insertion | `creation-boundaries.asm`, 0x4cac78..0x4cacca and 0x4cb237 |
| RNG recurrence and direction-table lookup | `prng-direction.asm`, 0xf628c6..0xf62903, 0x5d7854..0x5d78a8 |
| Initial/ray versus rebirth-base query distinction | `predicate-chain.asm`, Q_6da50a versus Q_6da05e |

`boundary-report.json` records consumed evidence-file SHA256s. The exact 64-entry direction tables are in production code, and their serialized little-endian hashes are asserted by the tests:

- dx: `b0adf8feaa4796cd6a98e2086a1080b604c4f7d43781481c7ef58b6f33d2befc`
- dy: `25847432cef7b298d7ca158abf6f64d3efc227498b106e6afca060f29ca258d8`

The source GS105 consumed INI SHA256 is `5197be6a82b57ba11551c2e0ef4e6bb2a72ec806ce7ff00a6297c973c01dcb4f` (477 bytes); DAT SHA256 is `b0ac086554b0730bc5025d8f5a0090e3010bb5f18960b7e1bed401538e48e4bf` (1709 bytes).

## Production surface

- `New_GsSelectionData` owns INI Number values, DAT signed point counts, native name bytes and ordered anchors. INI full-name lookup retains the last DAT match, and diagnostics retain name/index mismatches rather than silently repair them.
- `New_GsSelectionCatalogAdapter.FromCatalogWithRawNames` consumes the unchanged catalog and separately supplied original INI Name value bytes plus DAT 32-byte display fields. It verifies decoded consistency and verifies raw-byte joins against the catalog. It never silently regenerates native names from Unicode/GBK. Name-replacement uncertainty is rejected rather than guessed.
- `New_GsSelectionState` owns a private, copied int32 reference array. These are selection references, NOT alive counters. Getters/snapshots do not expose mutable backing storage. This model is single-threaded, and query/RNG/creator callbacks must not re-enter it.
- `Choose` consumes an explicit DAT index, mode, two-query contract and RNG contract. It produces a selection receipt. Only `Status == Complete` has an authoritative model `FinalPoint` for those supplied observations.
- `ReplayInitial` loops over the outer INI Number and calls the chooser with the last matched DAT index. It records creator observations without interpreting a failed/null creator as a retry or rollback. Its required `attemptBudget` is a NEW resource-safety guard. Budget exhaustion marks the replay incomplete; it is not an original GS population cap.
- `Release` and `ReplayRebirthSelection` model only release/reselect, not the scheduler, all NPC states, auxiliary NPC creation, init or movement. Release false preserves old coordinates/index. Release true followed by no exact full-name match writes index -1 and keeps coordinates. Init/move behavior is not invented here.
- `New_GsCreationReceipt` keeps allocation, creator-return, region-membership and visibility as four independent fields. A successful allocation can still produce a null creator due to initialization; a non-null creator can still have no region membership. Unknown visibility is never upgraded to published.

Native names are byte strings with C-NUL termination semantics, not culture-aware strings. A byte array supplied directly to the generic pure model has an implicit terminal NUL at its end. This permits synthetic prefix/strcmp tests without unsafe memory reads. The catalog adapter requires actual 32-byte DAT fields with a NUL, which the frozen parser also requires. Malformed original overreads are not emulated.

## Exact branch/ordering contract

1. The initial outer attempt bound is INI[i].Number. The chooser threshold is INI[d].Number where d is the last matching DAT index. These are intentionally not merged.
2. Signed C <= threshold attempts scanning in anchor order. Only reference == 0 is eligible for a base query. First qualifying base result 0 or 4 wins.
3. Initial base Q_6da50a is truncated to AL. Rebirth base Q_6da05e compares the complete int32 result. Rebirth rays still call Q_6da50a and truncate to AL.
4. Failed scanning or C > threshold selects from all C anchors via RNG(C), without filtering by reference count or checking the chosen base again.
5. The reference increments with int32 wrap BEFORE the direction RNG(64), before ray queries and before creation observation.
6. Exactly one direction is drawn. Offsets use `(2 * rawComponent * step) >> 10`, explicit unchecked int32 arithmetic and signed right shift. Directions 0/16/32/48 mean +Y/-X/-Y/+X.
7. Ray steps are 1..249 inclusive, always relative to the original base. The first nonzero low-byte query stops the ray. The result is the last successful offset or the unchanged base if step 1 fails. Base value 4 is accepted in a scan but stops the ray.
8. No pairwise spacing, random radius, nearest-walkable projection, retry-until-valid, shuffled scan, least-reference balancing or creator-failure rollback is added.
9. Release selects the last `strncmp(name, displayName, 32)` match; decrements int32 with wrap, then clamps if the signed result is negative. Old zero still releases successfully. Rebirth then performs a different, full-name lookup. Re-selecting the same anchor is permitted.

## Query and RNG contracts: known versus UNKNOWN

`INew_GsSelectionQueries` deliberately has two distinct methods. A provider supplies the full numeric return plus an evidence string, or `Unknown`. This slice does not provide a Unity-navigation implementation and does not claim NEW nav equals native region predicates.

Native predicate reconstruction still lacks the complete current inputs and operational writers for region layers. The observed initial/ray query calls region conversion plus region packed kinds/shapes and two byte layers. Rebirth base uses its own bounds/conversion and shaped kind with extra=0, without those two byte layers. Query-provider provenance is a caller claim, not verification of that provider's equivalence to original GS. Supplying a boolean walkability result as though it were original query output would violate this contract.

An unknown query halts the diagnostic operation with `UnknownQuery`; it is NOT treated as blocked/255 or open/0. An unknown base scan returns before a reference increment or RNG draw. An unknown ray can occur AFTER the reference increment and direction draw: the receipt preserves that fact and contains no final coordinate. A failed rebirth replay can already have released the old reference. Such incomplete states cannot be applied to an NPC. Discard the replay state before rerunning with better inputs; there is no silent rollback or resume protocol.

`INew_GsSelectionRandom` allows injected finite draws, with bound validation. No .NET Random is used. `New_GsObservedLcg` is a separate implementation of the statically observed recurrence only: n=0 leaves state unchanged; otherwise state = uint32(state * 0xF25 + 0x7385), result = state % n. Constructor seed is mandatory. Neither original startup seed, interleaved calls nor concurrent access have been reconstructed. Hypothetical seed 0 yields RNG(4)=1 then RNG(64)=62, and is labelled hypothetical in tests. Algorithm equivalence does not establish an actual online replay.

## Boundary tests

The test executable executes the production code for:

- All five original GS105 classes and all 138 original anchor coordinates.
- Original outer bounds 85/100/1/85/80 and C values 29/44/4/31/30.
- Threshold equality, first qualified zero-ref priority, occupied skipping, all-ineligible fallback, C>N direct fallback, and no fallback base recheck.
- Initial AL truncation versus rebirth EAX comparison; accepted base 4 versus blocked ray 4.
- All 64 direction entries against 256 independently precomputed vectors at steps 1/2/248/249, all four cardinal rays, negative-ASR asymmetry, first/last-step rejection, no accumulated-ray mistake, int32 coordinate/reference wrap.
- Creator null/failure without retry/rollback; independently non-null/NotJoined/UNKNOWN visibility receipts.
- Release-before-select, same-anchor rebirth, zero-reference release, int32 decrement-wrap-then-clamp, false release preserving state, last 32-byte match versus full-name reselect and no exact reselect returning -1.
- Unknown before versus after mutation; unknown rebirth after release; missing query does not call the creator.
- Zero/negative attempt count, unmatched INI, zero/negative point count, mismatched point storage, invalid old index, invalid direction/RNG result.
- Actual source DAT reorder, duplicate last match and out-of-range DAT-index Number, via frozen production parsing followed by the new production adapter/engine.
- Exact raw name verification, source ownership/copying, direction-table hashes and separate LCG vectors.

The 256 offset vectors are generated offline from extracted raw tables with integer floor arithmetic; they are not original GS execution traces. The tested engine is independently compiled production C# using signed right shifts.

## Explicit NEW safety differences

Native source shows unsafe behavior for zero/negative C, out-of-range INI[d], malformed native arrays and illegal release indexes other than -1. This managed model refuses those unsafe inputs with diagnostics. This is a NEW safety boundary, not evidence that original GS safely skipped them. An invalid RNG result is an injected-provider contract error, not an observed original RNG path. Unknown-query stopping and explicit replay budgeting are also managed diagnostic behaviors, not native gameplay rules.

Any future online policy for projection, admission, spacing, retries, ref rollback, or NEW-nav exclusion must be labelled NEW_POLICY independently. Specifically, 18 anchors missing from NEW nav do not prove original creation failure, non-allocation or invisibility. This slice neither remeasures that count nor discards those anchors.

## Verification and integration

Files under `server/GS/SourceSpawnSelection` and `tests/GsSourceSpawnSelection` are new. The project defaults to the sibling catalog project; no existing csproj, parser, shared coordinates, pool, Host or Client is edited. For independent verification, copy the exact catalog, Files and Pak source projects into a disposable mirror beside this slice. Do not build against a frozen source tree if doing so would write its obj/bin directories.

After copying dependencies into an isolated tree, run:

```sh
dotnet build tests/GsSourceSpawnSelection/GsSourceSpawnSelection.csproj -m:1 -p:UseSharedCompilation=false
dotnet tests/GsSourceSpawnSelection/bin/Debug/net8.0/GsSourceSpawnSelection.dll /path/to/pinned/raw /path/to/pinned/maps_s.pak
```

Use .NET 8, an independent HOME/CLI/XDG cache, DOTNET_PROCESSOR_COUNT=2, and no GC heap hard limit. No new NuGet package is needed. The verified mirror uses the default project references without catalog or dependency source edits. The default-reference input manifest, build/test logs, result and changeset are external validation records, not bundled source files. The bounded native audit and original raw/package inputs are also external pinned inputs; `boundary-report.json` identifies evidence hashes without claiming those files are included in this ten-file source checkpoint.

This is a reusable non-activated selection library, not a full server integration. Full Host/Client build, runtime template binding, original region-input binding, per-frame scheduling, online allocation/admission and client-render tests remain out of scope for this slice and must be completed before online activation.
