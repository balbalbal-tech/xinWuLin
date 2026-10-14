# Isolated Player runtime scalar and raw NPC lookup

## Scope and API

`Recovered_PlayerRuntimeStateLeaf` exposes four finite read-only entries over the existing `IRecovered_CheckerRawMemory` interface:

- `PoolPointer4bb42e(pool, index)` returns a raw pool-table pointer.
- `ResolveNpc4e3452(player)` performs the source's fresh Player-to-NPC lookup.
- `HasMask4d48e2(npc, mask)` returns canonical0/1 from the source flag DWORD.
- `Scalar4e4864(player)` computes the source scalar from the freshly resolved NPC and two live global coefficients.

The new project references the real unchanged InplaceAttributeCallers project, including its unchanged ScalarPairAttributeHelpers and AttributePackets dependencies. All nine existing source/project files were fetched through the official connector at fixed main `66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4`; returned Git blob identities and exact UTF-8 bytes matched the retained compiler inputs. The interface is not copied into the new module or replaced by a wider read interface.

No raw memory provider, native pointer dereference, pool constructor, membership/generation policy, movement snapshot, NPC selection policy, coefficient default, Host registration, scheduler, caller write, network packet, task behavior, or persisted-state integration is supplied. Readability and identity remain mandatory external state. A missing read must throw instead of becoming a zero-valued guard result.

## Source identities and closure

- Original ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
- Study report SHA256: `a057b88bb0801dbd75513dc480ff19e28421e9ebd0b475c8e215cf89b2834ef6`.
- Study pins SHA256: `e01ba6274df97b8222aac455d8dbdb75496584e77e8b07e354ff2e42f8a99891`.
- Six pinned contiguous ASM ranges, 576 bytes, were checked against ELF load segments. The four recovered runtime functions occupy 333 of those bytes. The other 243 bytes establish sibling bound/caller context only; they are not implemented by this component.
- All nineteen study files, three pinned study inputs, and eight fixed-main comparison blobs were rechecked. The complete study file set is archived under `evidence/study/`.

Original GS execution and emulation were never used. The signed16 division equivalence was verified by pure integer expressions over all 65,536 inputs; that is arithmetic evidence, not a claim of 65,536 independent gameplay scenarios.

## Exact pool and resolver behavior

`4bb42e` rejects a negative signed index before any pool dereference. Otherwise it reads signed DWORD pool+8 as count. If count<=index, it returns0 without a table read. An eligible index loads QWORD pool+0 as the table pointer, then reads QWORD table+8*index. Index0 is valid when count>0. Actual null entries return0. There are no allocation membership, generation, object-type or active-state checks and no extra pool/table null guards.

`4e3452` reads signed DWORD Player+0x178. Initial index<=0 returns0 after that single read. If positive, the helper reads the same index field again and captures the second value. It then reads the global GOT at0x1e8e4c8 and QWORD global+0x12a9e8 before invoking the pool getter with the second index. There is no second local positive-index guard: second index0 can select slot0, and a second negative index still reaches the global/pool pointer loads before the pool leaf rejects it. A missing global/pool pointer on that path is a reached failure, not permission to return0 early.

This algorithm closes raw lookup, not the actual pool's initialization or live pointer table. The existing segmented ActorPool and movement/profile objects have different meanings and are not substituted for this storage.

## Exact scalar read order and arithmetic

1. Freshly resolve NPC N through `4e3452`. This N is independent of the enclosing visit's earlier saved NPC.
2. If N is null, return0 without flag, coefficient or level access.
3. Read DWORD N+0x1448 through `4d48e2(N,0x8)`. The argument is a mask0x8, not bit index8. A nonzero masked result returns0 without subsequent reads. The public mask helper always reads the DWORD even when its supplied mask is zero and returns canonical0/1.
4. Read the global GOT and then DWORD global1+0x126f54 as the base. Save the base.
5. Read the global GOT again, independently, and DWORD global2+0x126f58 as scale. The first global identity is not reused.
6. Read exactly one WORD at captured N+0xd6 with `Read16`. Interpret it as signed16; do not widen to Read32-and-mask, reread Player's index, or substitute a saved visit NPC.
7. Divide signed16 by5 with truncation toward zero. Multiply by scale with wrap32, add base with wrap32, and return the resulting signed32. There is no positivity shortcut, clamp or checked scalar overflow.

The calculation reads no wall clock, source frame, task value, Player link or owner-index field. Its storage fields' gameplay names and units remain unclaimed.

## Caller boundary and zero results

The separately pinned caller context uses a source frame condition and an earlier saved NPC for its bound calculation, then calls this fresh-NPC scalar. It subsequently reads Player+0x92a98, performs intermediate wrap32 arithmetic before signed division100, reads/stores Player+0x92a90, freshly rereads it, and may apply an upper clamp. Those actions are outside this component.

A scalar result0 does not authorize skipping that caller's field reads, same-value accumulator store, fresh reread, or possible upper clamp. This module neither implements nor removes them. It makes no complete Player-visit or runtime-state-update claim.

## Explicit NEW limits

Opaque address additions and slot-address arithmetic are checked. Source-invalid address overflow is a managed failure after the already-reached read prefix; it is not silently wrapped into another address or interpreted as an observed null. Scalar multiplication/addition remain explicitly unchecked32, preserving source arithmetic.

The existing provider contract is unchanged: exact-width, synchronous, fresh reads; no checker mutation, borrowed-span retention, reentry or asynchronous reads. Tests use either fixed externally prepared values or a scripted observation transcript. Advancing a test transcript is not a live-checker mutation or a claim that original runtime state was observed changing. No production provider or general concurrency guarantee is supplied.

## Verification

Final Debug and Release each pass54 assertions, with zero build warnings/errors. Two assertions exhaust the full signed16 input domain: one compares the decoded multiply/shift/sign correction to division5; the other verifies wrap behavior with extreme coefficients against independent wide arithmetic. These are two exhaustive arithmetic checks within the54-test suite, not additional gameplay scenarios.

Eighteen semantic mutations each build successfully and fail their intended behavioral assertion. The original implementation is restored, then both final configurations are rebuilt and executed. Ten final DLL/PDB bindings and all38 unique compiler source documents match retained bytes; all14 source/project/NuGet inputs remain unchanged from the pre-final-build snapshot. Build-server shutdown completed and no dotnet/MSBuild/VBCS process remained when the SDK slot was released.

See `TEST_EVIDENCE.md`, `BUILD_INPUTS.json`, `PDB_CLOSURE.json`, `FIXED_MAIN_DEPENDENCIES.json`, retained logs and the static verifier. Full repository, live game-server and Host integration tests are not claimed. Independent review and publication approval remain separate.
