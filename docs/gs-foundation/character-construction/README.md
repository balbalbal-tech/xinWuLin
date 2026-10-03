# GS normal Core / Character construction

## What is now executable

This module closes the normal constructor dependency paths at `0x4f3376` (KCoreObject context) and `0x5ff9f8` (KCharacter context). It constructs and holds:

- Two independent fresh tree-header states in the Core child at parent `+0x10`
- A symbol-backed KNode → KIndexNode child at parent `+0xf0`
- The previously restored null-owner child at parent `+0x118`
- The previously restored exact Character reset scalar/location state
- Source virtual-type transitions Core → Character, retained as owned metadata snapshots

This is an actual local state construction operation. It does not merely accept a supplied “callee completed” token. The factories use concrete implementations of every normal callee. No unknown native function is stubbed to succeed.

**The scope is the normal Core/Character construction path.** KNpc/Player construction, attribute initialization, pool block materialization, source identity allocation, world registration, heartbeat and authenticated protocol dispatch remain separate prerequisites. There is no type-authentication or live native vtable dispatch.

## Proof that fresh containers are empty

The Core helper `0xd854ce` first calls `0xd8cd74(this)`, then `0x4f3ebe(this+0x30)`. Both normal chains end in fully inspected allocator-constructor no-ops and the same explicit header writes:

1. DWORD `+8 = 0`
2. QWORD `+0x10 = null`
3. QWORD `+0x18 = null`
4. QWORD `+0x20 = null`
5. QWORD `+0x28 = 0`
6. The finalizer repeats `+8 = 0`, `+0x10 = null`, then writes `+0x18 = this+8`, `+0x20 = this+8`

The two allocator leaves `0xd8d7ca` and `0x4fe85e` each consist only of prologue, storing the argument to the stack, leave and return. They make no calls or object writes. “No allocation” here is proved for the original normal path, not inferred from a familiar C++ container name.

The initial empty state follows from those stores. These are **fresh-only factories**, not methods to clear an arbitrary live container. No existing root/nodes are accepted or silently discarded. Insert/search/remove, nonempty destruction and allocator behavior are not implemented.

Each managed header owns a distinct sentinel object. Its left/right links point to that same sentinel; root is null and count is zero. No native pointer number is invented. Prefix bytes `+0..+7` and padding `+0xc..+0xf` are outside the write set and exposed only as unknown observations, never implicit zero bytes. Each copy is owned.

The second container is connected to an exact `std::map<int,int>` destructor symbol through the paired source destruction path. The first container's concrete source map/value type is not established here. Neither native container API is claimed to have been fully reproduced.

## KNode / KIndexNode

`0x4f24a4` calls `0x4b9cc6`, which writes KNode's symbol-backed vtable address point and nulls links `+8` and `+0x10`. It then writes KIndexNode's vtable address point and zeroes DWORD `+0x18` and `+0x1c`.

The base-only factory retains those last two fields as unknown. The index-node factory establishes them as zero. No intrusive list insertion, membership validation, unlinking or destruction is performed by construction.

## Root constructor order and knownness

Core normal path:

1. KCoreObject vtable assignment
2. Construct the two-header child at `+0x10`

Character normal path:

1. Run that entire Core path
2. KCharacter vtable assignment
3. Construct the KIndexNode at `+0xf0`
4. Run the existing `0x5e9e28` null-owner initialization at `+0x118`
5. Run the existing `0x5ffada` Character reset

The final owner is **known null**, not the new Character instance. Association with a parent in later index setup is a different source operation.

Core does not write identity `+8` or index `+0xc`. Character reset later writes index zero but still does not write identity. Optional prior identity/index observations are accepted as raw facts only: Core preserves both, Character preserves identity and overwrites index with zero. Omitted observations remain unknown. They do not allocate, verify or authenticate an identity.

The two Core headers occupy parent `+0x10..+0x6f`; reset starts the next block at `+0x70`. The reused reset zeroes 60 bytes through `+0xab` then writes byte `+0x94 = 0x20`; `+0xac` is a separate zero store. Fields outside the established write set remain unrepresented/unknown, including the gap `+0x110..+0x117`, NPC kind/heartbeat/queue state and all unproved constructor bytes. A Core-only result exposes derived children as “not constructed by this operation,” not native null embedded objects.

## API and managed choices

Namespace `Jianxia2.Server.GS.Actors`; project `server/GS/CharacterConstruction/GsFoundation.CharacterConstruction.csproj`.

- `Recovered_FreshTreeHeader`: two address-named fresh factories, independent owned sentinel/reference state, unknown prefix/padding snapshots
- `Recovered_FreshCoreChild`: full normal `0xd854ce` composition in source order
- `Recovered_FreshIndexNode`: base KNode and derived KIndexNode factories with exact virtual-type transitions
- `Recovered_CoreCharacterConstruction`: separate Core-only and Character normal factories, read-only current state and owned transition/location snapshots

Original type names are backed by vtable symbols. Function names remain `Recovered_*` plus addresses because exact method symbols are absent. The enum labels represent symbol metadata, not recovered source enum constants.

NEW choices: managed allocation/GC; typed sentinel references; explicit unknown observations; private construction and no publication until the factory returns; owned snapshots; no unsafe/native pointer emulation. Normal field/type order is preserved; this does not promise instruction-by-instruction concurrent visibility or C++ ABI exception equivalence. No partial object is returned on a managed construction exception.

The original code has nine calls in exception-unwind paths. They are preserved and classified in evidence, not mislabeled as ordinary constructor operations or silently claimed implemented. For valid fresh storage, all 20 normal calls resolve to the proved closure or imported memset; none introduces native allocation, a business callback or a script call. Existing native storage faults and C++ unwind are not reproduced.

## Reproduction in the integrated repository

Use the existing .NET8 SDK and Python3. From repository root:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
python tools/gs_character_construction/verify_elf.py
python tests/GsFoundation.CharacterConstruction/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
for configuration in Debug Release; do
  dotnet build tests/GsFoundation.CharacterConstruction/GsFoundation.CharacterConstruction.Tests.csproj \
    -c "$configuration" -p:UseSharedCompilation=false -m:1 --verbosity quiet
  dotnet "runtime/gs-foundation/character-construction/bin/tests/$configuration/net8.0/GsFoundation.CharacterConstruction.Tests.dll"
done
```

The module uses ProjectReferences to the already merged ActorInitialization and ActorSubobjects modules. It does not duplicate or modify their source. Bin/obj remain under root runtime; tests are outside server and module code has no Main.

For isolated staging with a read-only existing checkout, copy only those dependency `.cs` / `.csproj` files into staging `runtime/dependencies/server/GS/{ActorInitialization,ActorSubobjects}`. Set `GS_NETWORK_VERIFIER` to that checkout's existing reader and pass `-p:GsFoundationDependenciesRoot="$PWD/runtime/dependencies/server/GS"` to the build. Dependency builds then also stay below staging runtime. Their byte hashes are recorded in the source manifest. These temporary copies are not integration files.

Default ELF verification is read-only; `--write` regenerates only compact evidence JSON. The verifier checks 20 function fingerprints, 14 spans, 29 exact calls (20 normal and 9 unwind), the normal callee closure, both no-op leaves, memset and four virtual-type symbol mappings. Results are in [validation.txt](evidence/validation.txt).

No original GS, native library or Lua is executed; no worlddb/derived client authority, credentials, real player saves, networking or deployment is used. The next full-NPC blockers remain those in [actor initialization](../actor-initialization/ORDERING.md) and [attribute contract](../actor-subobjects/ATTRIBUTE_CONTRACT.md).
