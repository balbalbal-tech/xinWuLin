# NPC +0x14d8: fresh local constructor with owned managed backing

## Completed component

`Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58()` holds the finite successful local state of source entry `0x6b2a58`, called at `0x5a9054` with `NPC+0x14d8`. The original entries have no exact function-name symbols. Addresses are retained rather than promoting objdump's nearest-symbol labels into names.

The component has four independent held tree headers, one actual 512-byte owned pair array, one independent three-null-word vector header, and explicit per-byte scalar/reference/unknown observations. Tree representation is reused from the published CharacterConstruction component only after independently matching all nine writes for each variant. There is no borrowed attribute child or shared-source change.

This is a source-local constructor adaptation with a NEW managed allocation backend. It does not claim native allocator/global-hook equivalence, complete NPC construction, pool readiness, arbitrary-state reset, or original destruction. Root `NPC+0x1a28=null` and the later `0x5a998c` reset have not been applied. No original executable, native library, allocator, Lua, socket or worlddb data is used at runtime.

## Exact local source order

All offsets below are relative to this child, not the whole NPC.

1. `0x6b2a74 → 0x4a27ac(+0x238)`: pointer +0 is null, DWORD +8 and +c are zero
2. `0x6b2a86 → 0x4f3ebe(+0x248)`: tree header
3. `0x6b2a98 → 0x69ba7c(+0x278)`: independently matched tree header
4. `0x6b2aaa → 0x6bb7b2(+0x2a8)`: independently matched tree header
5. `0x6b2abc → 0x4f5000(+0x2e0)`: independently matched tree header
6. `0x6b2ace → 0x6bb84a(+0x310)`: three null pointer words
7. Memsets: `0x6b2ae8` fills `[0x34,0x234)`, `0x6b2b02` fills `[0x14,0x34)`, `0x6b2b1c` fills `[4,0x14)`
8. `0x6b2b33 → 0xf60fc2(+0x238,64)` initializes the pair array
9. Fresh clears of the SAME first three tree instances: `0x6b2b45 → 0x4f3a26(+0x248)`, `0x6b2b57 → 0x69bb14(+0x278)`, `0x6b2b69 → 0x6bb8d2(+0x2a8)`
10. `0x6b2b72`: DWORD +0x2d8 = 0

The fourth tree at +0x2e0 is constructed but not subsequently cleared by this function. Each fresh clear reads its constructor-written null root, skips the recursive erase/destructor branch and rewrites left=self, root=null, right=self, count=0. The original fresh allocator-shaped leaves `0x69c010`, `0x6bdc2e`, and `0x6bdc90` decode as no-ops; they are not inferred empty from their labels.

The full selected local closure has 57 function entries and 63 expanded calls, including the explicit memset and malloc boundaries. `normal-paths.json` stores unique selected instructions, not 64 copies of the initializer loop. The checker decodes their bytes again and derives branches from prior constants/references and write provenance. It does not run the original code or an emulator with native effects. Exception unwinds and nonempty branches are outside this normal fresh closure.

## Neutral initializer and the two native result paths

At `0xf60fd5`, capacity +8 is read as the constructor's zero. It differs from the caller's signed int32 64, so the same-capacity reset branch is not used. `0xf60f78` reads the null constructor pointer and skips free; it does not even rewrite capacity/count on that null branch.

The requested count is sign-extended and shifted left by 3; for this proved domain the request is exactly 512 bytes. `0xf61006` calls the actual `malloc`/`__libc_malloc` entry `0x1354b00`, whose 217 code bytes are retained as an explicit boundary. Its global/TLS access and runtime tails are not executed, assumed harmless, or replaced by fake callback success. This malloc entry's slow-path tail is `0x1354950`; it is not silently substituted with the previously reviewed new[] entry.

Conditional on a normal nonnull return:

- +0x238 is associated with the new backing region
- +0x240 becomes 64; +0x244 remains the constructor's zero
- signed `setg` loop iterations i=0..63 write int32 pair[i].first=i then pair[i].second=i
- all 512 requested bytes are initialized by those 128 stores, including pair 0
- `0xf61088` returns AL=1

Conditional on a normal null return:

- +0x238 is written null
- +0x240 and +0x244 remain zero
- there is no backing or pair write
- `0xf61088` returns AL=0

The root reloads `this` at `0x6b2b38` without testing AL. BOTH native return paths still run the same three fresh clears and final scalar store. The success path has 188 writes; the null-return path has 59. They have identical 13 final writes and identical call sequences. The contract keeps both paths, and tests explicitly enforce this difference.

No high-level LinkPool or ActorPool API is reused. The component does not allocate/recycle indices, assert active membership, reserve a player slot, or equate 64 raw entries with a pool's usable capacity.

## NEW managed memory and failure behavior

The implementation uses one owned `byte[512]` request and explicit little-endian int32 writes. There is no native pointer number: public entry references carry a managed owner plus an entry index, and constructor observations distinguish self-relative references from owned-backing references.

A successful construction reports one attempted/completed logical request, cumulative=peak=live=512 logical bytes. Limits bound logical backing requests only. They exclude CLR object headers, GC metadata, references, diagnostic arrays/lists and the component's other managed objects; no native or CLR total-heap-budget equivalence is claimed.

NEW request/byte budgets, first-request failure injection and managed allocation failure do not publish a partial child. This fail-before-publication policy is deliberately different from the native null-return continuation above. It is not labeled as original failure semantics. No native result, hook callback or authentication outcome is fabricated. Actual catastrophic CLR OOM is not deterministically induced by tests; the deterministic injection covers the one requested backing allocation before it is published.

Owner checks reject cross-child references; index bounds reject negative or ≥64. After disposal, owned backing reads/reference acquisition and repeated disposal are rejected. Disposal clears/releases this managed backing only and is labeled NEW; the original outer destructor is unaudited. Historical constructor writes/calls/byte observations remain immutable and separately inspectable. Later NEW release events have their own trace. Returned arrays are owned copies, including backing copies that legitimately remain usable after the child releases its own storage.

## Knownness and preservation

The represented prefix is `[0,0x328)`, 808 bytes, ending at NPC+0x1800. This is a bounded observation range, not native sizeof. Exactly 60 bytes are source-unwritten:

- +0..+3
- +0x234..+0x237
- four tree headers' eight-byte prefixes and four-byte padding regions: 48 bytes
- +0x2dc..+0x2df

All these remain unknown instead of exposing CLR zero allocation as source evidence. The gap NPC+0x1800..+0x1928 is unrepresented, not zeroed. Pointer observations use typed facts and do not synthesize pointer bytes.

Every analyzed local store stays within this child prefix or its separately owned 512-byte backing. Earlier Character/attribute/+ef8/+1228/+1240/+1388/+144c storage is outside the local write set. Source-native malloc may have unmodeled global effects, so whole-original-constructor sibling preservation is not claimed. The NEW managed backend receives no prior sibling reference and does not run those native effects; the tests also retain an earlier Character state and verify its observations/identities remain unchanged. This does not authorize moving attribute reset earlier than the original constructor order.

## Reproduce

From the repository root after integration, with the approved ELF already available:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT="$PWD"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
python tools/gs_npc_child_14d8/verify_elf.py --elf "$GS_ELF" --dependency-root "$GS_DEPENDENCY_ROOT"
python tests/GsFoundation.NpcChild14d8/test_elf_verifier.py
dotnet build tests/GsFoundation.NpcChild14d8/GsFoundation.NpcChild14d8.Tests.csproj -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/npc-child-14d8/bin/tests/Release/net8.0/GsFoundation.NpcChild14d8.Tests.dll
```

For isolated staging, set `GS_DEPENDENCY_ROOT` to the published target checkout and add `-p:GsFoundationDependenciesRoot="$GS_DEPENDENCY_ROOT/server/GS"` to the build. All bin/obj output stays under the corresponding repository/staging root's `runtime/`. The project contains library code only; independent test Main is outside server's recursive source glob.

`source-manifest.json` pins unchanged dependencies, including the unchanged CharacterConstruction representation. There is no dependency on the changing AttributeConstruction C# factory file; only its already published immutable shape evidence is read by the static checker.

Validation: Release/Debug 16 scenarios / 821,211 assertions, 24 static tests, unchanged CharacterConstruction regression 12 / 395,186. See `evidence/validation.txt`. No original GS/native/Lua execution was involved.
