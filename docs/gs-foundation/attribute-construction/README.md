# Complete normal fresh attribute construction

## Result and exact scope

`Recovered_AttributeConstruction.Recovered_ConstructAt60633c()` now performs the **complete normal fresh-construction operation at `0x60633c`**, using concrete owned managed state for all 26 children and the original final numeric/owner writes. Every normal callee is closed; no supplied “completed callback” token or opaque success stub is used.

The represented attribute prefix is **`[0,0xd38)` (3384 bytes)**, through the last witnessed child region. The 484 source-unwritten bytes counted below are relative to this bounded representation, **not an inferred native `sizeof`**. Fields outside it are not represented.

This is not attribute reset `0x606ee2`, complete KNpc/Player construction, pool block materialization, identity allocation, world registration, heartbeat or authenticated packet processing. These remain separate prerequisites. No original native code, library or Lua is executed.

## Concrete state and source order

The 26 child constructions comprise:

- 17 fresh tree headers from nine distinct source constructor entries
- Four three-null-pointer vector-shaped headers from two entries
- One 16-byte circular self-linked header
- One event child, containing another circular header, a null owner and a zero raw DWORD
- Three dual-KNode-sentinel lists using the same separately published IntrusiveLists implementation

[The contract evidence](evidence/attribute-construction-contract.json) lists each source call, child offset, normal closure and exact ordered writes. The maintained implementation follows source order, including interleaving different container types; it does not group construction by type or bulk-zero a fake C++ object.

After all children have been constructed, the root:

1. Zero-fills exactly `0x7cc` bytes at `+0..+0x7cb`
2. Writes a null QWORD owner at `+0xa90..+0xa97`

All child regions are pairwise disjoint. Every child write/reference stays within its own represented region, and both root scalar writes are disjoint from the children. This proves previously constructed state survives the later normal constructor calls. The first tree starts at `+0x7d0`, leaving four source-unwritten bytes immediately after the fill.

The constructor leaves numeric `+0x2f8` zero. The later reset's value 10, preparation defaults such as `+0xa60=-1`, and later explicit zeroes at `+0x9c0` or `+0xc18` must not be transplanted into this constructor's state.

## Fresh shape equivalence, not invented type equivalence

Each of the nine tree-entry normal closures was checked independently. Their complete fresh writes are identical: DWORD `+8=0`, root `+0x10=null`, left/right `+0x18/+0x20` initially null then both `this+8`, QWORD `+0x28=0`. Prefix `+0..+7` and padding `+0xc..+0xf` are unwritten.

Calls whose source entry is exactly `0x4f3ebe` directly reuse the already published CharacterConstruction fresh-tree representation. The other entries reuse that same finite representation only because their individual byte-proved fresh write sets match. Their actual entry addresses remain in the construction steps. This does not assert identical element types, map names, allocators, nonempty operations or destruction semantics.

The two vector-shaped entries independently write three null QWORDs at `+0/+8/+0x10`. Their value types are not guessed. Circular headers independently zero two words and then set both to their own header address; managed sentinel identity represents this without fabricated native pointer numbers.

All allocation-constructor leaves on these normal paths are actual proved no-ops. No native node allocation, deallocation, destructor, effect handler or event-value factory is called on the normal path. This does not make those operations no-ops on later paths.

## Event state and both owners

Event child constructor `0xb171b8` has a closed normal chain through `0xb1e950 → 0xb1ed0c → 0xb1f11e` and the allocator/finalizer leaves. It constructs a circular header, then writes raw DWORD `+0x18=0`, then owner QWORD `+0x10=null`. Its four padding bytes `+0x1c..+0x1f` remain unknown.

The event owner at attribute `+0xa80` and the root owner at `+0xa90` are separate fields and remain separately represented. Their identical initial null values do not establish a permanent shared-owner invariant. The earlier preparation audit proved they can diverge because an already-bound event owner can reject reassignment while the outer root field changes.

No event registration, callback dispatch, cleanup or factory return is simulated here.

## All source-unwritten bytes remain observable

Within the bounded 3384-byte represented prefix:

- 276 uncontained scalar/gap bytes remain unknown
- 17 tree headers each retain 12 unknown prefix/padding bytes: 204 total
- The event child retains four unknown padding bytes
- Total: **484 source-unwritten bytes**

The static write-union proof gives every exact offset. Managed tests reconstruct the same offset set from the real state, not only the count.

`Recovered_ReadUncontainedByte` and `Recovered_CopyScalarObservations` expose the 2280 bytes outside typed children; exactly 2004 of these are known zero after construction (1996 from memset plus eight root-owner bytes). Typed children expose their own pointer/reference, scalar and unknown-padding states. Reading a typed child's bytes through the scalar accessor is rejected, so symbolic references are never mislabeled as unknown or synthesized address bytes.

Snapshots are owned. The child dictionaries are read-only mappings; the list values are the actual held list objects. A caller can use that component's approved finite operations, and the resulting links/query state remain local to that list. No root `Reset`, fake attribute cleanup or NPC-ready API is exposed.

## Dependencies and managed boundaries

Namespace: `Jianxia2.Server.GS.Actors`

Project: `server/GS/AttributeConstruction/GsFoundation.AttributeConstruction.csproj`

Dependencies:

- CharacterConstruction, reusing the proven fresh tree state
- IntrusiveLists, exactly the independently published `9cab7ae65613fdbb572a9fbcc1f96407e4375546` version. Its production source SHA256 is `5e8b8551b19d914b09d93ee1fb78a71b41cbf929c2a3a2c32b9f5e04f48778c5`
- Existing transitive Character reset/owner modules remain unchanged

The module references those projects; it does not duplicate KNode or dual-sentinel-list source. Integration/source hashes are in [source-manifest.json](evidence/source-manifest.json).

NEW managed choices: owned typed state, GC allocation, managed reference identity, nullable scalar observations, range/overlap/access guards, immutable collection mappings and snapshots, and publication only after successful fresh construction. Existing list safety limits/bookkeeping remain explicitly NEW as documented by that component. The source type names are used only when symbol-backed; shape labels and address-named `Recovered_*` APIs do not claim recovered original method names.

The original exception/unwind paths are outside this normal-path implementation. Managed allocation failures do not return a partial object, but no C++ ABI cleanup equivalence is claimed. No arbitrary preexisting nonempty container can be supplied to the fresh factory.

## Static method: decoding and symbolic write analysis only

The verifier checks the approved ELF SHA, all 80 pinned normal instruction paths, every one of their 93 call instructions, and the resulting closed normal graph. GNU objdump independently re-decodes the actual bytes and operands; changing an operand annotation without changing bytes is rejected.

A restricted symbolic address analysis then propagates only `this+offset`, the symbol-backed KNode vtable, and integer constants. Stack argument saves/restores are tracked as symbolic facts. There are no concrete native objects, machine execution, emulator side effects or calls into GS code. Unsupported instructions, conditional normal branches, unknown callees, object reads, nonlocal writes or unexpected global reads cause rejection. The sole external normal import is the verified memset, represented by its exact static zero-fill write range.

The resulting per-function and root write sets prove fresh shape, preservation, unknown bytes and source order. The pinned [normal-paths.json](evidence/normal-paths.json) contains only necessary constructor code, not nearby data or credentials. It is a normal-path artifact, not a claim to have audited every exception/destructor path of those functions.

## Reproduction

From repository root with existing .NET8, Python3 and GNU binutils:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
python tools/gs_attribute_construction/verify_elf.py
python tests/GsFoundation.AttributeConstruction/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
for configuration in Debug Release; do
  dotnet build tests/GsFoundation.AttributeConstruction/GsFoundation.AttributeConstruction.Tests.csproj \
    -c "$configuration" -p:UseSharedCompilation=false -m:1 --verbosity quiet
  dotnet "runtime/gs-foundation/attribute-construction/bin/tests/$configuration/net8.0/GsFoundation.AttributeConstruction.Tests.dll"
done
```

For isolated staging, set `GS_NETWORK_VERIFIER` to the existing reader and copy only frozen dependency `.cs/.csproj` files into staging `runtime/dependencies/server/GS/{ActorInitialization,ActorSubobjects,CharacterConstruction,IntrusiveLists}`. Pass `-p:GsFoundationDependenciesRoot="$PWD/runtime/dependencies/server/GS"` to the build. Dependency hashes are checked before building; copies are not integration files. All output stays beneath runtime, never in target or the server source glob.

Default static verification is read-only; `--write` regenerates derived contract evidence only. Python bytecode writes are disabled. Actual test results are in [validation.txt](evidence/validation.txt).

No worlddb/derived client authority, real player saves, credentials, networking or deployment is involved. The next work may use this complete normal-constructor state to prove specific fresh branches in `0x606ee2`; this slice does not implement or skip those cleanup branches.
