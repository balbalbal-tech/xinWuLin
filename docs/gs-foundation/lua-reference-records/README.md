# Actual reference-record save and release

This slice implements the bounded original `f86477` save and `f86763` release effects on a real owned reference array, borrowing the same actual StackStorageOwner and TableOwner. The startup test creates a real table, saves that same object in record0, and pops the actual stack. This reference array at receiver+0x98 is distinct from the context array at +0xe0 and the script-registry lookup tree. No VM, script registry or protected startup completion is asserted.

The original ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The complete save function is 399 bytes at `f86477..f86606`, SHA256 `011bce9de188bd0286505f497540cfb8ca2c0313660c8b426aaada456e32ed09`. Release is 79 bytes at `f86763..f867b2`, SHA256 `304f30a495b335777bd4c9b85c4dd7aff44dde81a619d299d7a22fea6e59d6ba`. No exact symbol was found for either function; nearby objdump names are not adopted.

## Source state and initialization

`Recovered_ReferenceRecordOwner.NewUninitialized(stack)` holds an actual new fragment whose +0x98 pointer, +0xa0 DWORD and +0xa4 DWORD are initially unobserved. CLR null/zero values are not reported as source facts. `Recovered_InitializeAtF8e67d` applies only the three proved writes: pointer null at f8e67d, count0 at f8e68c, and free head-1 at f8e69a. It does not allocate an array, alter the borrowed counter, execute receiver allocation, or establish that native protected initialization ran. A NEW fresh-fragment guard rejects repeated initialization rather than overwriting held resources.

The same actual TableOwner supplies +0xb0 accounting. The same StackStorageOwner supplies held 16-byte cells and top. A NEW exclusive claim permits only one reference fragment per TableOwner. No arbitrary public count, head, pointer, stack type or ready setter is exposed.

## Save order at f86477

The source first reads the type DWORD at top-16. A known type1 branch sets return-1 and skips all reference-field reads to the final stack pop. The implementation preserves that order, so an actually known type1 does not require initialized reference fields. Tests for this branch are explicitly private observed-state fixtures in real held stack memory. They do not claim a reachable original nil producer, and no public producer or state setter is added. Other observed types are explicitly unsupported except the actually held table value produced by the previous recovered function. Unknown type or payload is not treated as nil, zero or a valid table.

For a table value, the source reads +0xa4. If it names a free record, f864e3 reads that record's +0x10 and f864ea updates the head before copying the new value. This branch neither grows the array nor changes count or +0xb0.

With free head-1, f86531 calls the existing recovered growvector using the sign-extended int32 count, increment1, element size24, limit0x7ffffffd and the actual `reference table overflow` literal. The original strict rounding allocates capacity4 on the first append; count4 requires capacity8. Keeping an existing allocation still leads to source pointer publication. At f8653d the array is published; f86557 adds exactly24 to the single counter; f86562 re-reads the DWORD count; f86572 increments it. The returned record index is the old count.

Only then does f8659e re-read top-16. The first QWORD is copied at f865a5/f865a8 and the second at f865ab/f865af. At f865e7 the record +0x10 DWORD becomes -4 for any nonzero mode, or -2 for mode0. Those are raw proved status values; their broader GC meanings are not invented. In particular, -2 reproduces the observed marker only: typed CLR retention does not implement original weak-reference or garbage-collector behavior. f865ee finally re-reads top, f865f9 stores top-16 and f865fc returns the index. The actual startup caller supplies mode1 at f8e551 and calls this function at f8e559, after the real table-to-stack call at f8e548.

The normal managed result's `OriginalReferenceReturn` is the proved integer index or the known type1 branch's -1. It is not a native pointer or an NPC identifier. Unavailable/unsupported/error-boundary results have no such return. NativeExecutionOccurred remains false.

## Real records, copying and growth

Each allocation owns a 24-byte raw record array, equally sized byte evidence, and a typed table-reference array. Bytes +0..7 are copied from the actual stack's first QWORD: its type DWORD is known, and its original padding +4..7 remains unknown. Bytes +8..15 represent the second QWORD and preserve the same actual managed table identity; the original numeric pointer bits remain unknown. The status at +0x10..13 is a known DWORD. Bytes +0x14..17 remain unknown. Newly allocated spare records are entirely unknown, including pointer and status observations.

The copy uses actual source/destination arrays and two ordered 8-byte copies. The arrays are distinct; no overlapping-copy semantics are asserted. Evidence travels with the bytes, so copying an unknown managed placeholder never turns it into an observed source zero. A typed reference is not encoded as a CLR address.

Growth uses the already proved f8af60 arithmetic. The NEW moving-realloc adapter allocates bounded actual backing, copies the whole preserved old allocation including unknownness and typed references, then drops the old backing before publishing the new one. Old array views become released; the referenced tables keep their identities and lifetime. First allocation requests 4×24=96 raw bytes but original accounting increases only24. Every appended record adds24, even if no reallocation occurs. Reuse adds nothing.

Managed payload storage is `capacity * (48 + IntPtr.Size)` bytes: raw bytes, evidence and typed reference elements. CLR array/object metadata and process heap residency are outside this count. TableOwner's own table/header/node backing and stack backing have their separate existing budgets. NEW limits bound record count/capacity, owned record backing, and old+new reallocation peak. No original native allocator or error callback is executed.

## Release, safeguards and lifetime

f86763 checks negative index before any receiver read. The managed negative branch also precedes its own disposed/knownness checks. Nonnegative release writes the old free head into the selected record +0x10 at f867a0, then stores the selected index as head at f867aa. It does not clear the copied value, release a table, decrease count, decrement accounting or pop the stack. Reuse follows these actual recorded links; it is not a manufactured pool hit.

NEW range, known-active-status, and finite free-chain cycle checks occur before this adapter's own writes. The native release function lacks these checks. They are not presented as original error behavior. A private malformed-link fixture proves cycle rejection without altering the source function or adding a public corruption/import API. Negative indices remain their source no-effect case. Indices are scoped to this owner and are not globally meaningful handles.

Reference-owner disposal drops actual raw, evidence and typed-reference arrays. This is a separate owner: StackStorage.Dispose cannot release these new independent arrays, so the caller must explicitly dispose the reference owner as well. It does not release TableOwner's tables, clear the original popped stack cells, or decrement historical +0xb0. If a borrowed TableOwner was disposed first, retained references still identify the actual now-released table object; this component does not manufacture renewed liveness. Its own cleanup remains available after either borrowed owner is disposed. Initialization, new save and nonnegative release calls reject an already disposed borrowed stack or TableOwner before their own writes; this is an explicit NEW lifetime admission, not a recovered native branch. The original negative release fast path still precedes that gate. Tests verify refusal retains the arrays until the reference owner itself disposes them.

## Failure and supported domain

All NEW allocation/capacity/peak and free-chain checks precede reference writes. A failed growth leaves the old reference array, free head, count, accounting and top unchanged. A real table produced and pushed before this call remains on the stack and in TableOwner's chain. There is no fake original error return or automatic source completion.

The original growvector error call to f89a38 and native allocation/error transfer through f89a75 remain unimplemented. Their static boundaries are retained; no simulated callback returns success. The admitted actual arrays are intentionally far below those native limits. If an exclusive-profile violation makes the stack unavailable after publication, the result preserves the already performed array/count/charge/head effects and blocks replay rather than claiming an untouched transaction.

The domain requires single-thread exclusive use of these actual components. Same-owner drift checks are additional NEW admission, not a concurrency or security proof. Stack underflow, unavailable producer state, an unfinished previous full-stack error, unknown bytes and other value types remain explicit boundaries. The next startup call, f8e571 -> f85b35(receiver, f8e328, 0), is excluded.

## Validation and unchanged prior sources

Run with .NET 8 and the fixed external ELF:

```sh
GS_ELF=/absolute/path/to/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/absolute/path/to/foundation-repository \
bash tests/GsFoundation.LuaReferenceRecords/run-tests.sh
```

GS_FOUNDATION_REPO defaults to the current repository; DOTNET may name the executable. All snapshots and outputs are confined to the invoking repository's ignored runtime/gs-foundation/lua-reference-records. They contain only allowlisted source, tests and compact evidence, not assets, packages or original executables. The supplied foundation repository remains read-only.

No existing production file, project, test, checker or historical manifest changes. The sole new production file is server/GS/LuaFreshTable/Recovered_ReferenceRecords.cs, using the already published partial declarations. The compatibility manifest accepts only the seven exact baseline sources plus this exact eighth file, the unchanged project and required exact evidence. Unknown/missing/altered variants are rejected.

The aggregate runs the unchanged historical stack-push proof on 203 pinned files, then eleven unchanged previous C# suites against the current assembly and compares 28 JSON outputs byte-for-byte. The old strict verifier continues to reject the new source set directly. Default project references rerun the new suite and source verifier with four identical outputs. ELF evidence is regenerated and compared separately. Historical proof is not confused with current behavior.

Direct tests cover actual startup table->record0->pop identity, all record byte kinds, strict growth and source accounting, free-list release/reuse, retained payload, both raw modes, bounded failures, disposal order, known/unknown branches, private observation/corruption fixtures and compiled source-read/write order. The independent model follows 120 actual operations producing 80 table objects, 41 records, five growths and 39 reuses. All native GS/Lua execution, worlddb inputs and VM/script readiness claims remain excluded.

The final whitelist is SHA256SUMS plus itself. Compact verified totals are in evidence/acceptance-summary.json. Source comments and direct tests are finalized before the complete aggregate; all old baseline bytes are preserved.
