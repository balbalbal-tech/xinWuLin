# KPackFile release reference and NEW owned lifetime

This component closes the **exclusive normal** source mechanics of KPackFile release, its mode1 four-slot recycler, and the nullable file holder. It couples those proved transitions to actual owned managed byte resources. Native pointers, allocators, virtual calls, and original GS code never execute. Every release receipt explicitly reports `NativeCodeExecuted=false` and NEW managed ownership termination; it does not certify that a native stream was released.

The previous RegionMemberLoading component remains unchanged at `PendingFileRelease`. This stage does not resume it or assign an original outer return to a positively opened member. Such composition requires a later separately tested choice to use this concrete NEW owned lifetime.

## Fixed source and names

Original ELF `SO2GameSvrD.decoder-verified.elf`: 26,589,960 bytes; SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Bounded static code witnesses and dynamic relocation checks accompany the implementation.

Exact dynamic symbols prove:

- `vtable for KPackFile` at 0x1c26840, address point +16
- `KPackFile::ms_Recycle` at 0x48fe1a0, object extent40
- `KRecycleBin<KPackFile, 4, (RECYCLEBIN_ALLOCFREE_MANA)1>::~KRecycleBin()` at 0xf59fb4
- `_Znam` at 0x1355000 and `_ZdaPv` at 0x13543c0

GOT relocations bind 0x1e8dd38 to the KPackFile vtable, 0x1e8cac8 to the IFile vtable, and 0x1e8aaf8 to the exact recycle instance. Individual recovered entry names remain address-based; nearest-symbol disassembly labels are not original method names.

## Exact close and positive release

KPackFile virtual slot+0x60 is 0xf59ba0. Its normal sequence is:

1. Call virtual slot+0x58 at 0xf59bc1, which the concrete KPackFile vtable binds to 0xf59b3e
2. Call 0xf59e02 on the exact recycle object with this file at 0xf59bd4

0xf59b3e first inspects QWORD+0x20. If nonnull, it calls `_ZdaPv` at 0xf59b62, then stores null at +0x20. It then performs exactly these numerical stores in order:

| Store address | Field | Width/value |
|---|---|---|
| 0xf59b77 | +0x08 | DWORD0 |
| 0xf59b82 | +0x0e | WORD0xffff |
| 0xf59b8c | +0x14 | DWORD0 |
| 0xf59b97 | +0x18 | DWORD0 |

WORD+0x0c, DWORD+0x10, DWORD+0x1c and the current virtual-type observation are retained by this close. The managed representation retains nullable observations for the unnamed words; null means unknown. It does not invent a mount/index interpretation for them.

The NEW adapter genuinely drops its private byte-array ownership before those stores. It does not zero the data, erase caller copies, modify the immutable package source, call native delete, or promise immediate physical GC reclamation. A released lease's reads fail and its owned-byte count becomes zero. A test directly inspects the private body reference to verify the array reference was actually dropped, rather than only changing a status flag.

## Four-slot initialization and acquisition

The active pool is always an explicitly constructed instance, never an assumed original warm global. 0xf59dc2 stores mode1 at +0x20 and clears QWORD slots0..3 in ascending order. The startup path 0xf59c7d calls it at 0xf59ca4 under its explicit initialization arguments. The managed factory follows this cold constructor shape; unknown warm modes or arbitrary preexisting pointers cannot be imported.

Acquisition 0xf59edc scans slots0..3. For the first observed occupied slot it calls 0xbd393b with null; that helper executes actual QWORD memory XCHG at 0xbd394f and returns the displaced old value. A nonnull old value is the acquired object. In the normal exclusive domain no competing writer can replace it between the observation and exchange.

If no object is acquired, mode0 calls malloc; nonzero mode requests40 bytes through `_Znam` and calls 0xf5964c. Only the proved mode1 branch is represented here. The complete normal fresh constructor calls IFile constructor 0xf59d3c, then writes the KPackFile address point. It initializes +08/+0c/+10/+14/+18 to zero, +0e to0xffff and +20 to null; +1c is unwritten and remains unknown. The lease captures `AcquiredNumericalObservation` and `AcquiredFromRecycleSlot` **before** NEW byte adoption, so source acquisition preservation and new resource initialization are distinguishable.

## Recycle, full-pool destruction, and race domain

0xf59e02 skips null candidates, scans slots0..3, and attempts insertion only into an observed empty slot. It calls the same XCHG helper with the candidate. A returned nonnull value becomes the remaining candidate for subsequent slots; a returned null ends insertion. This is exchange, not compare-exchange. Native races can displace another object after an earlier empty observation.

The managed component uses `Interlocked.Exchange` under an instance-owned NEW monitor lock. All body/pool/holder operations are serialized. This deliberately restricts equivalence to the exclusive normal ordering and does not claim to reproduce native lock-free interleavings, unrelated global users, or a native thread-safety proof. Managed concurrent-call tests verify the NEW serialized ownership domain only.

If all slots are occupied, mode1 invokes virtual slot+0x70 at 0xf59eb8. The concrete KPackFile slot points to 0xf5973c, which calls 0xf596c4, then `_ZdaPv`. Normal 0xf596c4 restores the KPackFile address point, calls close 0xf59b3e again, then IFile base destructor 0xf59ce0, which writes the IFile address point. Thus a full-pool release closes twice; the second close sees a null buffer and repeats the numerical stores. The NEW adapter marks the body retired after preserving this sequence and records the final IFile type as diagnostic history. The managed object itself is not cast into IFile and is not a readable native freed allocation.

Mode0/mode2, derived or unknown virtual tables, exceptions through native delete/destructors, native allocation failure, and the recycler's exit-time destructor are not implemented. No arbitrary virtual callback or destructor-success stub is accepted. Cached objects hold no owned file bytes after release; four retained managed bodies are bounded metadata until the pool becomes unreachable.

## Holder order and failure

0x6d869e initializes a null pointer. Assignment 0x6d86ce first calls release 0x6d8722, then stores the new pointer and returns it. Destructor 0x6d86b4 calls the same release helper. Release checks null; a positive pointer calls virtual+0x60 at 0x6d8755. The holder stores null at 0x6d875b **only after** that call returns normally.

`Recovered_OwnedFileHolder` holds a real concrete lease. It calls the owned pool's actual close/recycle operation and then clears its reference. Null release/destruction does nothing. The explicit pool argument replaces the original global ownership assumption. A wrong pool, foreign/stale candidate, or duplicate holder assignment is a NEW refusal before source-equivalent writes, preserving the currently held readable resource. These guards are not reclassified as native failures. Direct disposal of a lease currently owned by a holder also refuses; its holder must release it. There are no user-supplied callbacks whose reported success could substitute for disposal.

Leases have NEW generation/lifetime checks. Recycling a body preserves its identity, but a previous released lease can never read the later tenant's bytes. Closed numerical receipts are immutable snapshots, even after reuse. A generation bound rejects before slot exchange. The body identity is an opaque managed object used for identity comparison, not an original address.

## Explicit NEW owned-source profile

Project `server/GS/PackFileRelease/GsFoundation.PackFileRelease.csproj`, namespace `Jianxia2.Server.GS.PackFileRelease`.

- Create a pool with `Recovered_ExclusivePackFilePool.Recovered_ConstructAtF59dc2()`
- `NewOwnPackageBytes(Recovered_FileRead, opaqueObservations)` accepts a supplied package origin and defensively copies its bytes. It records SHA256 and origin, checks budgets, and acquires a real body from the four-slot mechanism
- NEW byte adoption records the supplied package ID, a zero managed initial position, and owned byte length. +0c/+0e/+10/+1c cannot be recovered from FileSource metadata; +0c/+10/+1c accept explicit nullable observations and +0e remains unknown until close writes it. This does not execute or claim the native KPackList/KPackFile open path
- `NewCopyOwnedBytes()` and `NewReadOwnedRange()` return caller-owned copies. Their bounded range semantics are NEW; they do not imitate native cursor/read/seek APIs
- Use the concrete holder for source-shaped ownership transfer/release, or dispose an unattached lease. Duplicate direct disposal is a NEW checked misuse rather than duplicate insertion into the cache

Limits:8 MiB per privately owned member,64 MiB aggregate currently owned buffers per pool, and1,024 active leases including zero-byte resources. These account for active private data, not upstream FileSource/PAK allocations, caller copies, transient input copies/hashing, all CLR object overhead, or GC residency. Pool bodies are bounded by active leases plus four cached objects; detached released leases retained by callers are their own references. Source labels are bounded. Native pointers and unknown source bytes are never used for host memory access.

## Verification and unchanged boundary

Run `tests/GsFoundation.PackFileRelease/run-tests.sh` with `GS_ELF`, `GS_PAK_INPUTS`, and, for isolated staging, `GS_FOUNDATION_REPO`. The runner verifies the unchanged Files/Pak dependencies plus the published RegionMemberLoading/RegionConstruction/RegionArrayLayout hashes, copies only build dependencies into runtime, and runs both an isolated override build and a separate default-ProjectReference build. The resulting tests, identity trace, and source-input files must be identical.

Tests cover real private allocation/relinquishment, fresh/cached constructor observations, all four cache slots, fifth-object destruction, unknown/observed retained words, holder replacement/null behavior, failed-release retention, stale/foreign/duplicate ownership, byte/count budgets, generation refusal before exchange,5,000 deterministic lifecycle operations against an independent identity model, and NEW serialized concurrent calls. An actual original maps_s.pak member is copied into a lease and disposed while the immutable source and caller's bytes remain unchanged. No original native program runs.

The independent Python verifier checks original ELF bytes, call targets, virtual slots, symbols and GOT relocations, then replays the entire5,000-event trace with a separate four-slot model. Compact acceptance and exact input hashes are committed; binaries, full packages/ELF and the large trace stay in runtime. This is an all-new project/test/document slice with no shared production source changes. The previous member loader's pending release remains exactly as published until separate composition work is approved and tested.
