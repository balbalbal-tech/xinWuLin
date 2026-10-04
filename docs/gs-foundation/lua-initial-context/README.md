# Actual initial context array and slot0

This slice executes the finite source block `f8e3bf..f8e50c` on actual held context/selection/table objects. It produces the real initial context table in slot0. It does not write a global variable, pop the startup closure, execute Lua or complete protected receiver initialization.

## The root must come from its producer

The original global-table consumer reads the table pointer in `receiver+e0 + 24*contextIndex`, not the moving table-list head at receiver+50. Startup creates the slot0 table by calling FreshTable(16) at f8e4e8 and storing that exact returned identity at f8e4ed. Later FreshTable(0) for reference0 changes +50 to a different table. Tests perform those actual operations and verify slot0 still retains the original table.

Previously `NewFromObservedArray` could import a read-only fixture into an owned array, and f86a67 could append a new context, but neither executed the initial5120-slot producer. This entry uses neither observed-array import nor a separately constructed substitute root.

`Recovered_TableOwner.Recovered_CreateInitialFieldsAtF8e654()` creates a NEW managed field fragment, then performs exactly root50=null at f8e654 and accounting b0=0xf0 at f8e6a8. It accepts no prior root/counter value and does not call NewFromObservedEmptyRoot. The read-only store record describes only these executed writes. It is not a VM certificate: the original240-byte receiver allocation, other receiver stores and protected call have not been executed. Those field stores are separated only by other receiver writes, with no omitted callee in between. An observed fixture containing identical null/240 values cannot pass the new initial-context entry. The actual root, accounting and held-object state must still be in the admitted initial domain.

## Source order and actual storage

`Recovered_ContextArrayOwner.Recovered_BeginInitialContextAtF8e3bf(tables)` creates an operation with two genuinely unknown selection words and borrows that actual TableOwner. It performs:

1. f8e3c3: write DWORD dc=0x1400, or5120
2. f8e3f6: allocate the actual122,880-byte raw array; f8e402: publish its identity
3. For each of5120 entries, write DWORD+14=0, DWORD+10=0, QWORD+8=0, then QWORD+0=null at f8e437/f8e460/f8e489/f8e4b3
4. f8e4d5: capture this exact array's slot0 before the fresh-table call
5. f8e4e8: call the existing real FreshTable(16) on the same TableOwner, preserving its two allocation stages and strict rounding to32 nodes
6. On actual normal table completion, f8e4ed: store that returned table into the captured slot0
7. f8e4f4: write count d4=1; then f8e502: write current d8=0, on the same held Selection object

The returned `New_InitialContextOperation` exposes partial capacity/array/word/table observations and effect flags. `NewAdvance(tables)` completes the real pending table and source tail. Only then `CompletedArrayOwner` exposes the already held original ArrayOwner, without import, recopy or replacing identities. This delayed external access is NEW safety; it is separate from original array publication.

All24 bytes of every initial slot have explicit source writes. Slot0's numerical native pointer bytes stop being known null after table publication; `ObserveTableAt00(0)` retains the real managed identity while byte observations report ManagedTable/unknown numerical bits. The other5119 source-null slots remain unchanged. Count/current remain unknown until the tail in this finite subset; omitted earlier receiver operations are not used to invent a value.

The source array adds no b0 charge. Only the fresh table changes accounting: initial240 + header40 + nodes32*40 =1560. Source raw allocation122,880 is distinct from managed raw/evidence/reference-array backing `5120*(48+IntPtr.Size)`, or286,720 bytes on the admitted64-bit environment. CLR object headers, claim bookkeeping and other metadata are not included in that backing total. Fixed slot/object limits and the existing table limits bound those resources separately.

## Failure prefixes and lifetime

The source capacity store happens before the allocation boundary. NEW capacity/backing admission failure preserves dc5120 with e0 still unknown. It does not simulate a native allocator return. Real process OOM is not injected in tests; a managed allocation exception is separately reported with no original return and no array publication.

If fresh-table admission fails, the actual published and initialized array survives. If node allocation/admission fails after header publication, the real header/root/+40 accounting prefix also survives. Slot0 remains source null and d4/d8 remain unknown. No failed operation can be advanced again as normal success. Foreign owners, duplicate exclusive fragments and detected dependency changes have explicit NEW boundaries.

`NewCancel` first really cancels the matching incomplete table through its existing owner, then releases the actual array and claims. That rollback is NEW cleanup, not original longjmp/GC. If pending-table cancellation fails, array ownership is retained. If the borrowed TableOwner was prematurely disposed and has actually released the pending header, `Dispose` can release just the operation's array with the explicit `OwnArrayReleasedAfterBorrowedOwnerDisposed` outcome. It does not report a successful native unwind or a successful pending-table cancellation.

Source-effect history is retained after NEW cleanup. A previously published array remains observable as the same released array object, not a manufactured known-null source pointer. Unrelated writes to shared selection words are not rolled back.

On normal completion, ownership of the same ArrayOwner transfers to the caller. Disposing the initialization operation does not destroy it. The caller separately disposes ArrayOwner and the borrowed TableOwner. Array disposal frees its actual raw/evidence/reference arrays while the tables remain owned by TableOwner; historical b0 is not decremented as an invented native destructor. Existing f86a67 append operates on the newly created owner and preserves slot0 identity. The profile is single-thread/exclusive; drift checks do not certify concurrency safety.

## Exact production scope

Only two old source fragments change, with complete before snapshots and reversible whole-file SHA validation:

- `server/GS/LuaContextArrayOwned/Recovered_ContextArrayOwner.cs`: class declaration gains partial; before SHA256 `2829a984343cc2deab7e79a9fa69d8d734fb51f8eab5f4edcec578593f799bca`
- `server/GS/LuaContextSelection/Recovered_ContextSelection.cs`: append two source-evidence enum members; before SHA256 `030f8afeed2e2ec421e8938e5eabe3a309592f7a57e5070f91191534c3d42821`



One additional shared test file has a narrowly reviewed version assertion: `tests/GsFoundation.LuaContextArray/Program.cs`, before SHA256 `4db07368da985acdda810eb1cd56c585c8bda05968140110195ad95b617135b6`, after SHA256 `d314cd03d7a0494f9d38e9871dd676faf9e4bbe4112135664475fc040565f142`. Its one8-member enum assertion becomes an exact10-member assertion with new ordinal8/9 checks. This does not change the old0..7 values, relax a lower bound or alter any other behavioral assertion. The complete old test and single reverse delta are preserved; the first aggregate correctly stopped at this architecture guard before the explicit version adaptation was approved.

The three new files are InitialTableFields, InitialContextWords and InitialContext in their corresponding existing assemblies. Original production function bodies and projects remain unchanged. No generic field/counter setter, ready-root import, executable delegate or registry facade is introduced.

## Reproducible verification

After loading the existing .NET8 environment:

```sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/path/to/foundation-repository \
bash tests/GsFoundation.LuaInitialContext/run-tests.sh
```

All output and source-only reconstructed snapshots are under the ignored runtime directory. The fixed original ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Evidence includes eight bounded ranges/1,194 code bytes. The direct suite verifies actual bytes, identities, accounting, source tail order, ownership transfer, failure prefixes and real cleanup. IL tests cover direct helper order, captured-buffer field use and factory/tail stores. Source review and other tests establish the broader composition; the IL assertions are not a transitive proof of every callee or allocation path.

The aggregate strictly reconstructs240 baseline files and accepts only the reviewed variants in all three affected assemblies. It genuinely builds/runs all13 previous C# suites against the current source (12 unchanged, one exact enum-count assertion adapted) and compares33 outputs with the accepted StartupClosure run. It then invokes eight unchanged strict prepare scripts to reconstruct earlier source variants and runs13 unchanged original-byte/model checkers using the current old-suite vectors. The original8-member enum assertion is also actually built/run once on its exact historical source, with identical outputs to the reviewed10-member assertion. Historical manifests and checkers are not rewritten. The old strict StartupClosure checker still rejects the new source set.

The earlier72 historical Release builds are explicitly reused from the completed StartupClosure acceptance; they are not rerun or counted as current builds. Only the affected original enum-guard suite receives one additional historical build. Their source and publication provenance is in `prior-behavior.json`. Current changed code, current old-suite behavior and the default project-reference graph are always actually built/tested. No original ELF, packages or art assets are copied into snapshots. Full server build remains parent integration acceptance.

## Next dependency, index only

`evidence/next-dependency-index.json` preserves the bounded read-only findings for f86223("_ERRORMESSAGE") and f92c3d. The13-byte key's verified hash maps to main slot6 in this32-node table, but no global write is implemented. Actual lookup/insertion, +e8 context selection, nil/tag-row observations, possible inherited contexts, tag dispatch, collision/rehash paths and the final captured-top pop remain later boundaries. This slice ends at the initial context table and words, before subsequent stack/string/tag startup or protected VM completion.
