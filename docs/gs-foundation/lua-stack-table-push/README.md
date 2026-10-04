# Actual new-table-to-stack operation at 0xf861af

This slice applies the source-backed table/stack effects to the existing real stack and its borrowed TableOwner. It actually allocates a fresh table, retains the same table identity in the owner chain and the captured stack slot, writes the source type, and advances the actual top on the normal branch. At the first full-stack branch it preserves the table/slot writes, moves the actual limit through the already allocated reserve, and stops before the unimplemented original error call. That stop is not successful capacity growth or VM initialization.

The fixed ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The complete function `f861af..f86223` is 116 bytes, SHA256 `4f37ef111365dafeb5b38c02d54aaf357dcde94018aae97ce406e748534be6b5`. No exact symbol was found for it or `f88cca`; nearby objdump labels do not supply original names. The production API therefore remains address-qualified.

## Exact call and write order

1. `f861c0` captures the current top in RBX.
2. `f861cf` calls `f8f6e8(receiver, 0)`. The existing actual FreshTable component creates a 40-byte header and four 40-byte nodes. Its source accounting adds 200 to the same receiver +0xb0, in the previously proved header-then-nodes order. Managed backing plus knownness is 400 bytes, separately budgeted by TableOwner.
3. `f861d4` writes that returned table into the captured slot's +8.
4. `f861dc` re-reads current top. `f861df` writes a DWORD type of 4 at this re-read slot's +0. The padding at +4..7 remains unknown.
5. `f861e9` re-reads top again; `f861f0` reads limit. Only equality invokes `f88cca(receiver, 1)` at `f86205`.
6. After normal helper return, or when equality is false, `f8620e` re-reads top and `f86219` writes top+16.

The managed implementation preserves these separate reads rather than caching the original position for every write. An IL assertion verifies a load of the actual `_position00` field between the captured payload store and current-slot type store, and independent reads for the comparison and final increment. There is no injected callback to claim a native allocator or VM changed top.

## The capacity helper is an error boundary

The complete 174-byte helper `f88cca..f88d78` has SHA256 `cb16994b823a3e4695866fab7bd6941854760c54fb78d2e571b814b2a35107db`. It has no allocation call.

It subtracts top from limit as a QWORD, uses signed arithmetic shift right by four, and compares with the sign-extended int32 request. Signed `> request` returns. Otherwise it computes the signed cell distance from base to limit and compares with a DWORD `size-1`, sign-extended *after* that DWORD subtraction.

If the limit is already beyond that original last logical cell, the next call is `f88d45 -> f89a75(receiver, 5)`, with no new limit store. Otherwise `f88d5f` first writes limit+0x280 (40 cells), then `f88d71` calls `f89a38` with the actual `stack overflow` literal at `157f3bc`.

The first full path therefore leaves its table and type in the current slot, keeps top unchanged, and changes limit to the last already allocated reserve cell. It performs no reallocation. This component returns `PendingOriginalErrorAtF89a38`, never normal push completion. Further public calls return `PreviousCallIncomplete` before creating another table; they cannot consume the error reserve as if the original error returned normally.

The other source branch is represented as `PendingOriginalErrorAtF89a75`. A clearly labeled private test fixture supplies a held top/limit beyond the logical last cell to exercise that comparison; it is not a public state-import API or a resumed error path. The normal public producer does not manufacture this state. `f89a38` itself calls unimplemented `f8997e` for the non-null error message, then `f89a75(receiver,1)`. Previous evidence shows f89a75 is not uniformly no-return, so this slice does not invent either its return or an exception transfer.

## Actual state, API and resource limits

`Recovered_StackStorageOwner.Recovered_PushNewTableAtF861af(maximumReferenceBackingBytes)` operates on this existing held stack. The source top must be known and belong to its real cells. No imported success boolean, arbitrary native address, separate counter, table catalogue or general stack setter is used. Initial unknown top is not silently interpreted as cell zero.

The default NEW reference/evidence budget is 16 MiB; the supported explicit bound is 0..64 MiB. It applies to the actual full-capacity parallel reference array and one evidence byte per cell: `capacity * (IntPtr.Size + 1)`. On a 64-bit runtime this is 9 bytes per cell, in addition to the existing 16-byte raw backing. It is not added to original +0xb0. `NewOwnedBackingBytes` preserves its historical raw-stack meaning; `NewStackTableReferenceBackingBytes` reports the additional arrays. CLR object/array metadata, temporary allocation peaks and process heap residency are not included in those exact payload counts.

Metadata allocation completes before calling the source table producer. If a metadata allocation fails, no source table, slot, position or accounting write has occurred. If its second managed allocation fails, the unpublished first local array becomes unreachable rather than remaining owned. No mandatory new heap allocation is introduced after table publication. Result and position observations are value types; the compiled IL and existing FreshTable tests cover that boundary.

The typed reference is real and observable with `NewObserveTableReference`. Numeric bytes at slot+8..15 remain unknown and are labeled `ManagedReference`, even though CLR raw backing initially contained zeros. Type bytes are written through `BinaryPrimitives` into the actual existing raw stack array. Both the old `ObserveByte` API and new byte-kind observation expose only proved scalar writes. Unwritten slots, padding and pointers remain unknown. The original stack initializer remains byte-for-byte unchanged and still initializes no cell bytes.

The result reports completed source effects individually, the captured position, actual FreshTable admission/operation, and actual produced table if its lifetime remains live. A produced table can exist while the outer function is stopped at a later error boundary. `NormalPushEffectsCompleted` applies only to the finite managed normal path. No native return address or semantic return code is fabricated.

This is a NEW single-thread exclusive profile over the stack and borrowed TableOwner. Other code must not concurrently mutate or dispose these parts. The admitted arithmetic uses bounded offsets in the same allocation; it does not claim equivalence for forged pointers or native address-overflow domains.

## Failure, cancellation and disposal

A pre-header FreshTable admission failure has no table or slot effects. A node-allocation failure retains the actual published header/root/+40 charge from the existing component, while leaving the captured slot and top untouched. These outcomes are terminal for this stack-push call; they are not native normal returns or automatically retried operations.

`NewCancelFailedFreshTable(stack)` acts only on the corresponding actual incomplete FreshTable operation. It invokes that owner's explicit NEW cancellation, releasing the pending header/nodes and restoring its prior root/counter under the same exclusive contract. It does not release older completed tables or turn the failed push into a successful one; the push domain remains blocked. Foreign, repeated, stale, completed or non-table-failure cancellation requests are rejected.

Stack disposal drops its actual raw array, reference array and evidence array. It does not release TableOwner's tables, including a pending header. A held failed-table receipt can still explicitly cancel that header after stack disposal if TableOwner remains live. If TableOwner was disposed first, it has already released its own tables and cancellation correctly throws rather than claiming another release. Stack cleanup remains available. If a completed table owner is disposed first, the stack may still hold the actual now-released object until its own disposal; that object's released state remains visible and the result no longer exposes it as a live produced table.

## Verification and exact compatibility

```sh
GS_ELF=/absolute/path/to/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/absolute/path/to/foundation-repository \
bash tests/GsFoundation.LuaStackTablePush/run-tests.sh
```

Use .NET 8; `DOTNET` can supply the executable. `GS_FOUNDATION_REPO` defaults to the current repository, accepting only the exact reviewed before/after variant. Every copied project, compiler output, test log, fixture and historical snapshot is beneath the invoking repository's ignored `runtime/gs-foundation/lua-stack-table-push`. The supplied foundation repository is read-only.

The tests exercise actual table identity in owner chain and slot, every known/unknown byte category, original +200 accounting, multiple stack sizes, exact first-full boundaries, no reserve-consuming reentry, the 10020-cell startup size, metadata limits, pre-header and post-header failures, real cancellation, disposed/foreign ownership, prior actual keyword/tag state on the same receiver, and IL data flow. Independent Python modeling uses source widths/order and fixture inputs to predict 69 recorded states. A private observed-state fixture is labeled separately from normal public lifecycle coverage.

Historical proof and integrated behavior remain separate. An exact reversible delta reconstructs 183 prior files and runs the unchanged keyword aggregate, including its nested prior proofs. Current assemblies run ten unchanged earlier C# suites; their 26 JSON outputs must equal the historical outputs byte-for-byte. The old strict keyword verifier directly rejects the new seventh source file. Its checker or historical manifest has not been loosened. The new compatibility gate requires exact before/after bytes, full before snapshot, required new partial and exact manifest; tampering and unknown sources are rejected. The default project-reference graph and regenerated ELF evidence are independently compared.

## Change scope and remaining boundary

Only `server/GS/LuaFreshTable/Recovered_StackStorage.cs` changes among existing production files. Before SHA256: `d147ebbc5f6492fef26dc40baff410580c90b13345197a617ec11c450cf41b36`. The exact delta is two partial declarations, the ObserveByte observation delegation, the real reference-backing release hook, and two comment corrections clarifying subsequent known writes and the added finite operation. The original initializer's entire function body and the project file remain unchanged. `evidence/shared-delta.json` records complete before/after hashes and reversible substitutions. No old checker or manifest is edited. The new behavior resides in `Recovered_StackTablePush.cs`.

The original startup order includes stack -> buckets -> keywords -> tag -> this function; the next call is `f8e559 -> f86477(receiver,1)`, excluded here. Original error callbacks, protected initialization, GC, libraries, runtime script registry and VM readiness remain pending. No original GS/native/Lua execution, host error logging or worlddb-derived inputs were used.

The final copy whitelist is SHA256SUMS plus that manifest itself. Compact validation totals are in `evidence/acceptance-summary.json`. Original ELF bytes are limited to the relevant witnesses; no full executable is included. Retained disassembly replaces the input path with `<input>`.
