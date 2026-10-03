# NPC +1228 / +1240 fresh construction prerequisites

This finite component closes the two consecutive normal child calls at NPC constructor sites `0x5a900c` and `0x5a901e`: `NPC+0x1228 → 0x4f501a`, then `NPC+0x1240 → 0x5e0904`. It reuses independently matched fresh vector/tree representations. It does not construct a complete NPC or grant pool materialization.

No exact function/type symbol identifies any of the 21 reached function entries. The implementation uses address-qualified `Recovered_*` names and shape descriptions. Disassembler nearest-symbol annotations are not treated as function names or proof of domain type. No vtable write is reached.

## Complete normal local closure

`0x4f501a → 0x4f7dbc → 0x4fb7b2 → 0x4fddea → 0x4be802` establishes three null pointer words at offsets 0, 8 and 16. The final leaf is a decoded no-op, not an assumed allocator success. This is the same exact helper already proved in attribute construction, now exposed through its own fresh factory. No unrelated attribute is created to obtain a child instance.

`0x5e0904` performs these five phases in order:

1. `0x5e091e → 0x5e8802(this+0x18)`: construct the first header
2. `0x5e092e → 0x5e8802(this+0x48)`: construct a separate second header
3. `0x5e093a → 0x5e2022(this)`: initialize scalar fields and bounded byte ranges
4. `0x5e094a → 0x5e889a(this+0x48)`: clear the second fresh header
5. `0x5e095a → 0x5e889a(this+0x18)`: clear the first fresh header

The full finite group has 21 distinct normal function paths, 26 distinct direct call sites, 39 expanded call occurrences, 38 ordered writes, two local object reads and two proved branch decisions. Of the 38 writes, three belong to the preceding vector and 35 belong to `0x5e0904`.

### Header construction

The actual chain is `5e8802 → 5e8b78 → 5e9132`. Its allocator-shaped wrapper `5e9a44 → 5e9c82` reaches a complete decoded no-op body. It writes marker DWORD +8=0, root +10=null, left +18=null, right +20=null, count +28=0; `5e9a5e` then repeats marker/root and assigns left/right to the same embedded +8 sentinel.

All nine ordered writes match the previously published fresh tree representation independently, including temporary null-link values and later self-link assignments. The prefix `[0,8)` and padding `[0xc,0x10)` remain unwritten in each 48-byte represented header. The source element/value type and arbitrary nonempty ownership are not inferred from this shape.

### Scalar helper

`0x5e2022` writes in this exact order:

- DWORD +8=0; DWORD +c=0; BYTE +10=0
- DWORD +0=0; DWORD +4=0
- Zero 12 bytes at +78, 12 at +84, 12 at +90, then 6 at +9c

The four imports are verified to resolve to `memset`; the managed implementation performs those bounded fills itself. No original native function is executed. These ranges are disjoint from both headers, so the constructor-established roots and sentinels survive until the clear calls.

### Why the fresh clear path is complete

`5e889a → 5e8c28` obtains the root through `5e8c16`. At both reads (`5e8c22`), symbolic write provenance identifies the earlier zero store at `5e9a75`. The intervening scalar helper does not touch those bytes. `5e8bac` jumps to its loop condition, observes null, and skips the entire recursive/node destruction body.

The normal continuation writes left=self, root=null, right=self, count=0 through getter helpers `5e9284`, `5e9272`, `5e9296`, and `5e92a8`. These are real same-value writes, recorded after the scalar writes in source order. The managed immutable headers retain the same two instances and the same distinct sentinel identities; they are not replaced by newly fabricated empty headers.

This private fresh path is closed before publication, with no external mutation window. There is no callable arbitrary-state clear/reset API. The skipped nonempty recursive erase/destruction branch, exception-unwind paths, and outer destructor are not claimed complete.

## Bounded state and preservation

`Recovered_NpcChild1240` represents `[0,0xa2)` only, not a recovered native sizeof. Its typed headers occupy `[0x18,0x48)` and `[0x48,0x78)`. It exposes 66 scalar-byte observations outside those ranges: 59 known zero bytes and seven source-unknown bytes at `[0x11,0x18)`.

Including the two headers' twelve unwritten bytes each, exactly **31 bytes** in that bounded prefix remain source-unknown:

- `[0x11,0x18)`
- `[0x18,0x20)` and `[0x24,0x28)`
- `[0x48,0x50)` and `[0x54,0x58)`

The combined two-child represented range is NPC `[0x1228,0x12e2)`. All proved reads/writes and self references stay in that local range. No global/TLS lookup, node allocation, callback, script, event factory or native release is reached. The bounded write proof therefore preserves earlier Character, attribute and +ef8 sibling memory across these particular two calls. It is not a proof that all earlier/later original NPC calls or native allocator hooks preserve the whole object. The later gap through the next child at +1388 is outside the represented prefix and is not filled with invented zeros.

The scalar read API rejects typed-header ranges and out-of-bounds offsets. All observation arrays are owned copies. Source-unwritten bytes are not inferred from CLR zero-filled memory. There are no fabricated native pointers.

## Managed API and narrow shared changes

Namespace `Jianxia2.Server.GS.Actors`:

- `Recovered_NpcChild1240.Recovered_ConstructAt5e0904()` creates the independently held +1240 state
- `Recovered_NpcChildren1228And1240.Recovered_ConstructSourceOrder()` creates only the two consecutive prerequisites, retaining an independent vector and the child component
- `Recovered_FreshVectorHeader.Recovered_ConstructAt4f501a()` is one additive public factory on the existing representation
- `Recovered_FreshTreeHeader.Recovered_ConstructAt5e8802()` is one additive public factory for the independently matched nine-store shape

The two shared files are included in the integration whitelist. `evidence/shared-factory-changes.json` records their old and new SHA256 values. Static tests remove precisely those added lines and verify that the original full-file hashes are restored. All existing fields, constructors and methods remain unchanged; no old test assertion is edited.

The source clear writes are represented as same-value writes to the immutable fresh header facts plus an exact owned write history. No additional clear capability is exported. Managed allocation failure/exception behavior is not presented as the original C++ unwind ABI.

## Verification

Debug and Release each pass **12 scenarios / 150,482 assertions**, with zero build warnings/errors. The new static suite passes **18/18**. Unchanged regression suites pass CharacterConstruction **12/395,186**, AttributeConstruction **14/713,693**, and AttributeFreshReset **14/697,234** against the isolated overlaid dependencies. The new project has exactly one production C# compile item.

The new managed tests compare all 35 +1240 writes to the independently decoded source report, verify phase order, distinct/same-instance sentinel relations, all scalar and padding unknowns, fill boundaries, immutable output ownership, source-order siblings, address/bounds guards, and 2,000 repeated constructions. Static tests verify exact ELF bytes and operands, reachable callees, unknown preservation under 256 supplied observation patterns, rejection when the constructor's null-root fact is altered, type-name restraint, shared-file hashes and unchanged regression test hashes.

The static checker performs bounded symbolic address/constant/write-set analysis. It does not execute the ELF, emulate native side effects, invoke a dynamic loader, or call any original GS/library/Lua code. No worlddb, deployment state or credential is used.

## Reproduce

From an integrated repository root (.NET 8):

```sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_ELF=/path/to/approved/SO2GameSvrD.decoder-verified.elf
dotnet build tests/GsFoundation.NpcChild1240/GsFoundation.NpcChild1240.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1 --verbosity quiet
dotnet runtime/gs-foundation/npc-child-1240/bin/tests/Release/net8.0/GsFoundation.NpcChild1240.Tests.dll
python3 tools/gs_npc_child_1240/verify_elf.py
python3 tests/GsFoundation.NpcChild1240/test_elf_verifier.py
```

For isolated staging, prepare a new empty snapshot under staging `runtime`:

```sh
python3 tools/gs_npc_child_1240/prepare_isolated_dependencies.py \
  --published-root "$PUBLISHED_REPO" --output "$PWD/runtime/dependency-snapshot"
```

Build with `-p:GsFoundationDependenciesRoot="$PWD/runtime/dependency-snapshot/server/GS"`. Run the static checks with `GS_DEPENDENCY_ROOT="$PUBLISHED_REPO"`. The preparation tool copies the 29 pinned dependency/evidence/test files and applies only the two declared factory overlays. Unchanged CharacterConstruction, AttributeConstruction and AttributeFreshReset test projects in that snapshot can then be built/run normally. All build outputs remain under `runtime`, never the existing server's recursive source glob.
