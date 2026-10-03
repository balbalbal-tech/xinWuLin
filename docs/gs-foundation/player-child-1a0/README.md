# CMemberTongInfo normal constructor at Player+0x1a0

## Closed result

`0x828760` is reached by the real KPlayer constructor at callsite `0x4d906c` on Player+`0x1a0`. Its full normal closure has **6 internal functions, 8 calls (5 internal and 3 memset), 10 ordered writes, no object-field reads, no conditional branches and no allocation calls**.

The concrete managed prerequisite holds a symbolic vtable identity, an independently owned typed vector-shaped header, and bounded scalar state. The represented `[0,0xbc)` window consists of **149 scalar bytes, 24 typed null-pointer bytes, 8 symbolic-vptr bytes, and 7 unknown bytes**. Source padding or unobserved surrounding fields are never silently zeroed.

The full Player constructor remains incomplete. No pool materialization, Player readiness, identity, NPC association, heartbeat, task/inventory defaults, dispatch or later reset is enabled.

## Original name and address proof

The original **type name `CMemberTongInfo` is proved**:

- `0x828770` loads GOT `0x1e8c478`, an `R_X86_64_GLOB_DAT` relocation for `_ZTV15CMemberTongInfo`
- Exact vtable value `0x1c230c0`, size 32; `0x828777` adds 16, and `0x82877b` stores its address point
- Vtable RTTI points to `0x1c230e0`; its name pointer is `0x1412920`, containing `15CMemberTongInfo`
- RTTI class kind matches the exact `__class_type_info` vtable symbol

There is no exact constructor method symbol at `0x828760`. The implementation is `Recovered_CMemberTongInfoConstruction`, with the address-qualified `Recovered_ConstructAt828760` factory. Nearest objdump names involving KPiPCore are not names for this component. The original class sizeof remains unproved.

The vptr is represented only as `("_ZTV15CMemberTongInfo", +16)`. Its eight byte observations are classified `SymbolicVtable` with no numeric byte value. No relocated native address is fabricated and no native virtual call is possible.

## Complete normal effects

Source order is retained:

1. Symbolic vptr store at relative +0
2. Vector-shaped constructor at +0x78, through `82eca4 -> 82ef0c -> 82f152 -> 82f272 -> 82f2f2`
3. Zero `[0x14,0x71)` via memset
4. DWORD +0xb0 = 0
5. DWORD +0xb4 = 0
6. Zero `[0x90,0xb0)` via memset
7. DWORD +0xb8 = **1**
8. Zero `[8,0x14)` via memset

The vector closure has exactly three null QWORD writes at relative 0, 8 and 16, with no object reads, allocation or branches. Its terminal allocator-template leaf `0x82f2f2` is fully decoded and has no object/global store or further call; this is a proved no-effect leaf, not an unknown no-op substitute.

The reused `Recovered_FreshVectorHeader` was matched against the complete independently decoded baseline `0x4f501a` closure, requiring exactly `[(0,8,0),(8,8,0),(16,8,0)]`. The sole shared-file edit is one approved factory, `Recovered_ConstructAt82eca4`, retaining exact source provenance without relabeling it as another entry.

All bytes in `[0x71,0x78)` remain unknown. Queries at +0xbc or beyond are also unknown to this constructor. In particular **+0xc0 is not assigned here**. Later Player call `0x4d9b4b -> 0x828876` passes a null second argument, and that different function contains a store at +0xc0. This slice neither assumes intervening Player calls preserve fresh state nor exposes that later reset as implemented.

[Normal closure](NORMAL_CLOSURE.md) and [contract JSON](evidence/player-child-1a0-contract.json) contain all callsites, complete normal instruction witnesses, ordered writes, bounded hashes, exact type/shape proof, and the later-reset boundary. The static checker seeds unknown bytes with different concrete patterns and verifies they remain unchanged.

## Owned managed state and limits

- The vector header is a distinct owned object per construction with actual null fields
- Scalar state is established by explicit mapped stores, including the nonzero DWORD +0xb8
- Byte observations distinguish Scalar, NullPointer, SymbolicVtable and Unknown; known native null-pointer bits are not CLR pointer serialization
- Defensive output copies, negative-offset guards, explicit classification and managed backing are NEW safeguards
- Only the bounded window is held; no 0x92e90-byte pseudo-Player is allocated
- There is no arbitrary-memory reader, native dispatch, reset/destruction facade, injected success callback or caller-supplied freshness claim
- Managed allocations can fail ordinarily; no instance is returned until construction completes. This is not claimed equivalent to native allocation, exception cleanup or allocator hooks

## Shared overlay and tests

Only `server/GS/AttributeConstruction/Recovered_FreshAttributeParts.cs` changes outside this new module, through one additive address-qualified factory:

- Old SHA256: `166dc52ad88fcd07d6c561d2e2e9bc95c8cf509bdea2ebda13f2b59d6d076240`
- New SHA256: `091f60301ea52dbe284e2a61dee128e966ebf0f9302bb545889e043136f317aa`

The manifest pins 28 unchanged dependency/test/evidence inputs. The delivery checker verifies the overlay reduces byte-for-byte to its original hash after removing exactly that factory addition.

Validation uses .NET 8 Release, **serial `-m:1` with default project references**, without dependency-path property overrides. All four projects are tested: this component plus unchanged AttributeConstruction, AttributeFreshReset and PlayerChildC0. Static verification includes 12 negative rejection cases covering altered placement, vptr/type, fills/constants, vector/leaf bytes, incorrect vtable symbol, unclosed leaf, unproved read and unsupported branch. The normalized validation log provides exact assertion totals.

**Parallel-build limitation:** the preceding multi-project slices reproduced an unexplained parallel Restore exit 1 with zero warnings/errors. This slice uses the explicitly accepted serial build mode. A successful bare parallel build is not claimed; serial success does not establish its cause or resolution.

## Reproduction

From the integrated tree or this populated isolated tree:

```sh
source "$GAME_DEV_ENV"  # trusted official-SDK environment script supplied by the task
$DOTNET build tests/GsFoundation.PlayerChild1a0/GsFoundation.PlayerChild1a0.Tests.csproj -c Release -m:1
$DOTNET run --project tests/GsFoundation.PlayerChild1a0/GsFoundation.PlayerChild1a0.Tests.csproj -c Release --no-build
python3 -B tools/gs_player_child_1a0/verify_elf.py --elf "$GS_ELF"
python3 -B tools/gs_player_child_1a0/test_static_contract.py --elf "$GS_ELF"
python3 -B tools/gs_player_child_1a0/check_whitelist.py --published-root "$PUBLISHED_ROOT"
```

Static scripts default to pinned local reader and baseline paths and support `--reader`/`--baseline`. For a fresh validation tree, `prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output "$ISOLATED_OUTPUT"` verifies all input hashes before writing; the output must be new/empty and under this slice's runtime directory. Copied dependency snapshots and runtime output are excluded from delivery.

No target edits, Git actions, original GS/native/Lua execution, worlddb/derived data, credentials, real saves, sockets or deployment were used.
