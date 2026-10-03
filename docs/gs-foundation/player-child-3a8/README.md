# Player +0x3a8: bounded fresh construction and cleanup

## Delivered

The next real member call after the already closed +0x35c is `0x4d90ce -> 0x761718`, with `this = Player+0x3a8`. Its complete normal local closure is implemented as owned managed state with explicit knownness. Fresh normal cleanup through `0x76185c` is independently proved and represented in source order.

The enclosing original type and constructor names are unproved; `Recovered_PlayerChild3a8` is deliberately address-qualified. A nearby symbol or the separate `KItemList` static-array symbol does not name this constructor. No item gameplay, DB, owner initialization or complete Player is implemented.

Pinned ELF SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

## Complete normal construction

The root `[0x761718, 0x76185c)` reaches ten local functions, makes 982 expanded calls and performs 1092 stores. There are no reads of previous object bytes and no native allocation/import calls on this path. Stack argument reloads are not object-state reads.

| Source call/store | Relative placement | Exact effect |
|---|---:|---|
| 0x761736 -> 0x4f3ebe | +0x18 | Existing six-function fresh tree closure, nine ordered writes, own symbolic sentinel |
| 0x761751 -> 0x743c20 | +0x50 + i*0x18, i=0..24 | 25 owned small objects; each null QWORD +0, then DWORD zeros +0xc,+0x10,+8,+0x14 |
| 0x7617e5 -> 0x776d26 | +0x2a8 + i*0x14, i=0..949 | 950 owned partial records; only DWORD +0x10 receives 0xffffffff |
| 0x76180a -> 0x4a27ac | +0x4ce0 | Null QWORD +0, zero DWORDs +8 and +0xc |
| 0x761813 | +0x14 | DWORD 0 |
| 0x76181e | +0x4cf0 | DWORD 0 |
| 0x76182c | +0x4d48 | DWORD 0 |
| 0x76183a | +0x4d44 | DWORD 0 |
| 0x761848 | +0x4c | DWORD 0 |

The root's 977 calls include the expanded loops; the tree chain adds five nested calls. Its full chain is `4f3ebe -> 4f620e -> 4f9984 -> {4fcc5e -> 4fe85e, 4fcc78}`. The existing `Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe` is reused unchanged only after independently matching every normal instruction and effect against the pinned prior proof. No factory/shared source edits are made.

The loop counters start at 0x18 and 0x3b5 and execute until decrement reaches -1, giving 25 and 950 elements, not 24 and 949.

## Footprint and actual knownness

The highest write ends at relative `0x4d4c`. This bounded represented extent is not `sizeof`; the next Player member is not used to infer padding or class size.

- 4456 scalar bytes are proved from actual owned fields
- 16 bytes describe two symbolic tree self-links to relative +0x20; native pointer bytes are not fabricated
- 15316 bytes in the represented extent remain unknown, including all 950*16 = 15200 unwritten record-prefix bytes
- Each partial record stores its actual DWORD -1; its preceding bytes are not exposed as zero-filled managed defaults
- Root prefix, tree prefix/padding, inter-member gaps and trailing/out-of-range observations retain unknown status

Public observations are derived from live owned fields rather than a canned evidence array. Two instances own distinct trees/sentinels, 25 small objects and 950 partial records. Source-call/write histories and byte observations return detached arrays. The arrays/objects are NEW managed backing; they are neither a native allocation trace nor native class layout.

## Fresh cleanup and resources

The normal path from `0x76185c` has twelve reached local functions, 59 calls, 125 stores and 27 reads. Every object read has a value proved by construction. Its order is:

1. `0x76187a -> 0x4a27d8 -> 0xf60f78` at +0x4ce0. The pointer is null, so delete[] and reset stores are skipped
2. `0x7618f6 -> 0x743c62 -> 0x743d86`, for small children 24 down to 0. Each null pointer skips delete[]; the five zero stores execute in their original order
3. `0x76192b -> 0x4f33a6` at +0x18. The exact symbol at 0x4f33a6 is the std::map<int,int,...> destructor; it reaches 4f3ef2, 4f62ac, 4f6242, 4f3ed8, 4f6228 and 4f9a10. The proved null root skips the nonempty erase loop; the allocator-destruction leaf has no object effects

The 950 partial records have no reached destructor calls. Cleanup leaves all proved source byte values unchanged on this fresh path; it is still a distinct executed managed operation and records the exact source call/write order. The managed object then drops owned references and marks its lifetime disposed. Retained small/partial/tail handles enforce the owner's lifetime. A retained immutable tree-header reference contains construction facts only and is not a resource/lifetime token.

Nonfresh resource cleanup is not implemented. Before cleanup starts, guards check all owned pointers and fresh tree invariants. A corrupted/nonfresh/unknown state is rejected before emitting cleanup effects. No delete[] or nonempty-tree path is replaced with a successful callback.

## NEW managed failure and lifetime policy

Objects must be used and disposed serially. Disposal is idempotent; live data access after disposal throws. Historical source call/write/cleanup snapshots remain readable.

Bounded metadata/trace storage is allocated before member construction. Once member construction begins, the implementation tracks which members completed. A NEW managed failure cleans only those completed members, using the proved fresh component order: completed tail if any, completed small children in reverse, then the tree. Partial records have no source destructor operation; their NEW managed references are dropped.

The original constructor contains separate unwind blocks, including reverse small-element cleanup and tree cleanup. This delivery does not claim recovery of native EH-table routing or allocator-exception equivalence. In particular, managed allocation may fail during record-object creation even though native 0x776d26 has no allocation. Such cleanup events are explicitly labeled `NewPartialFailureCleanup`; they do not fabricate original callsites or claim the whole native destructor executed.

Internal deterministic tests inject failure before the tree, before each of 25 small children, before each of 950 records, before the tail and before root stores: 978 checkpoints. No partial object is returned, and no unknown successful callback is accepted. Actual CLR failures still propagate; synthetic checkpoints are not proof that every runtime-fatal condition is recoverable. Metadata storage and cleanup history are bounded; normal cleanup introduces no user callbacks or new trace-array allocations.

## Next separate boundary

Later in Player's constructor, `0x4d9584 -> 0x76193c` receives this child and Player's own identity. The verified caller forms +0x3a8 in RDI and supplies Player in RSI. That initializer begins with `0x76195e -> 0xf60fc2`, argument 0x3b6, on +0x4ce0; later room/grid initialization calls also occur. These owner/container/resource effects are not included here and must not be inferred from fresh constructor defaults. The next source-ordered constructor after this member is Player+0x50f8 at `0x4d90e0 -> 0x4f3438`.

## Verification and reproduction

The bounded static analyzer follows normal branches/loops, rejects unproved reads and out-of-range writes, closes every reached local callee, and compares the old tree representation exactly. It never executes original native code. Negative cases cover changed counts/strides, writes into unknown prefixes, sentinel changes, skipped tail construction, moved root writes, symbolic self-target changes and cleanup violations. Two nonzero incoming-byte patterns independently prove unwritten source bytes are preserved.

C# tests compare every represented byte and all expanded source calls/writes, actual child identities/fields, guards, snapshots, fresh cleanup and all 978 failure checkpoints. The unchanged CharacterConstruction suite is rerun through default project references.

Use the already authorized official SDK environment. Build mode is .NET 8 Release with the agreed serial `-m:1`; no dependency-root override is used. Bare parallel build support is not claimed (earlier foundation slices recorded an unexplained parallel Restore exit 1).

```sh
source "$GAME_DEV_ENV"
"$DOTNET" build tests/GsFoundation.PlayerChild3a8/GsFoundation.PlayerChild3a8.Tests.csproj -c Release -m:1
"$DOTNET" run --project tests/GsFoundation.PlayerChild3a8/GsFoundation.PlayerChild3a8.Tests.csproj -c Release --no-build
"$DOTNET" build tests/GsFoundation.CharacterConstruction/GsFoundation.CharacterConstruction.Tests.csproj -c Release -m:1
"$DOTNET" run --project tests/GsFoundation.CharacterConstruction/GsFoundation.CharacterConstruction.Tests.csproj -c Release --no-build
python -B tools/gs_player_child_3a8/verify_elf.py --elf "$GS_ELF"
python -B tools/gs_player_child_3a8/test_static_contract.py --elf "$GS_ELF"
python -B tools/gs_player_child_3a8/check_whitelist.py --published-root "$TARGET"
python -B tools/gs_player_child_3a8/prepare_isolated_validation.py --published-root "$TARGET" --output runtime/a-new-empty-validation-directory
```

Validation outputs belong under runtime. Integration verification documents must stay outside this slice's strict delivery scopes. No Git, original GS/native/Lua, database or credential operation is part of the deliverable.
