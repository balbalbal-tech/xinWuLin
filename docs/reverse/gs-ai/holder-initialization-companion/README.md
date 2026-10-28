# Actor-holder initialization — bounded408-byte companion

Standalone .NET8 static recovery of original **58B040..58B1BB (379B)** and
**58B22A..58B247 (29B)**. This is ordered holder initialization and owner-pointer
storage, not a constructed live GS actor, allocator/lifetime model, complete AI,
core adapter or Unity bridge. Original GS/Lua is never executed or emulated.
Tests execute only new self-written C# with explicit injected backing/callees.

## Source and scope

Original `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`,
Build ID `89802bf6f9431c8a89b21b19955acd50bf4a07c7`, ELF64LE x86-64.
No DWARF type/sizeof/field-name reconstruction is asserted. ELF is not distributed.

**2 complete FDEs /408B,6 calls,0 Jcc,33 critical instructions** are pinned.
379B is the actual initializer FDE size, not380B through padding. `58B1B4` is a
call instruction inside58B040, **not** another function start. The single owner
setter store is inside the29-byte58B22A FDE.

Four calls to44B268 are identified by the **16-byte PLT**, GOT1E8E7D8 relocation
and exact symbol `memset@GLIBC_2.2.5`. Its implementation/actual memory is still
required, not silently replaced by a built-in default. **591C22..591C60 /62B** is
hash/FDE-pinned but deliberately **unexpanded and mandatory**. No body or effect
is guessed from its location or a nearby symbol name.

Three caller slices /108B and three context-only FDE hashes are verified separately.
Context FDEs are scheduler176B (already compiled elsewhere), full actor driver3633B
(not recovered here), and immediate flag helper28B (not compiled here). These3837
context bytes are **not added to this companion's408 compiled-source-byte scope**.

## Preserve the exact write/call order

Initializer `Initialize58B040(holder,capturedOwner,native)` has no conditional
branch in its source FDE. Its observable boundary sequence is:

| Order | Source operation |
|---|---|
|1|DWORD0 at00,04,08,0C,10, then DWORD-1 at14|
|2|DWORD0 at18,1C,**2C,20,24,28,6C,68**, in that non-sorted order|
|3|BYTE30=0|
|4|memset(holder+34, **int-1**,16), then memset(holder+54,0,16)|
|5|QWORD**A8=0**, then QWORD**B0=0**|
|6|DWORD64=0, then DWORD70=0|
|7|memset(holder+74,0,28), then **BYTE8A=100**|
|8|memset(holder+90,0,20)|
|9|Required **591C22(holder)**; no owner argument is passed|
|10|After normal return,58B22A stores the **captured input owner** at+B8|

Do not sort writes, merge fills, zero the entire holder, move BYTE8A=100 before
its encompassing fill, reduce a QWORD clear to a DWORD, replace first memset's
int-1 argument with255, or move owner binding before the unknown callee.
AddressAt is a pure same-holder+offset projection, not a pointer field load.
Its four trace entries are **not extra native calls or memory reads**.

Prefix byte effects, **only before591C22** and relative to faithful memset:
-00..2F are zero except14..17=FF;30=00.
-34..43=FF;54..A3=00 except8A=64(hex).
-A8..B7 are zero pointers (current then baseline).
-The source prefix does not write31..33,44..53,A4..A7 or ownerB8..BF. The tests
  also preserve trailingC0..CF, but that test buffer is **not** a recovered sizeof.

This is a prefix mask, not a promised final object state. Required591C22 may
change previously initialized fields, those gaps, current, baseline or old owner.
The wrapper does **not** clear them again or roll back its effects. After normal
callee return, the only remaining direct store is the captured owner at+B8.
If the callee never returns normally, there is no claim that final owner is stored.
Tests deliberately mutate00,31,8A,A8,B0,B8 inside the required-callee test double;
all effects exceptB8 survive the final source store. These are test effects, not
a recovered description of591C22.

## Initialization is not Phase27 SetCurrent

A8/B0 are directly zeroed. There is **no call to58B1BC**, no old-current virtual
slot30 invocation and no equality/null/type check in this initializer. Therefore
it must not be composed by calling the Phase27 SetCurrent wrapper, which has a
different observable callback sequence. No destructor/free/refcount policy follows
from these direct pointer writes. Shared registry and live allocation identity
remain outside this companion.

`SetOwner58B22A` is just the direct QWORD+B8 store. It accepts the captured pointer
including null, does not compare it with old owner, clear current/baseline, inspect
an actor or invoke initialization. Both public methods are **void control
projections**. Original C++ declarations and useful ABI return contracts have not
been recovered; incidental RAX contents are not exposed as success bits.

## Actual actor+EF8 provenance — but no live binding

Pinned call-site instructions establish:
- **5A9094..5A90AE**, inside constructor5A8F9C: form actor+EF8 and pass that plus
  the same actor pointer to58B040.
- **5A98F3..5A990D**, inside reset5A9844: pass actor+EF8 and same actor to58B040.
- **5AAA37..5AAA6F**, inside actor driver5AA094: immediate flag gate conditionally
  invokes **58B392(actor+EF8)**; then **5AF3CC(actor)** consumer is reached even
  when this local gate skipped scheduling, assuming the intervening calls return.

This is a source chain, not unconditional reachability for every actor. The full
3633-byte driver has earlier maintenance/frame/kind/death paths and is **not**
recovered here. Caller frames, actor/container memory, region/pool membership and
current/owner lifetime are not supplied.

One concrete composition requirement follows from the proved base arithmetic:
holder+04/+08/+28/+2C/+68/+6C are the **same addresses** as
actor+EFC/+F00/+F20/+F24/+F60/+F64. Holder current+A8, baseline+B0 and owner+B8
are actor+FA0/+FA8/+FB0. `actor-holder-alias-requirement.json` records these exact
offset sums and source PCs. This is pure derived address identity, not a runtime
observation, recovered allocation or a gameplay name for every field. A future
adapter must preserve shared backing rather than invent independent actor/holder
state copies. No such adapter is included.

Core Schedule58B392 is already compiled
and **not reimplemented**. Its virtual dispatch target/current identity and real
frame/backing still need an explicit compatible adapter. No fixed registry3
identity, Unity actor mapping or actually running original tick is inferred merely
from the actor+EF8 arithmetic.

## Seven required signatures; no hidden defaults

`required-boundaries.json` gives exact PCs/contracts:
- Five holder storage/address signatures: WriteI32, WriteU8, WriteNullPointer,
  WriteOwnerB8 and AddressAt.
- Identified import boundary Memset44B268.
- Unknown native boundary Unknown591C22.

Every member is mandatory. Library Compile whitelist includes only the two `src`
files; test backing/import fakes are only in the test project. Test memset uses a
new finite byte-array fill, not original libc/GS. It does not supply a production
implementation. Managed interfaces are opaque images, not guessed original
classes or a recovered struct layout.

Supported projection requires valid faithful storage/address images, same-base
identity, ordinary unaliased local arguments, normally returning required callees
and sufficient resources. No native address faults, raw stack aliases, concurrent
memory model, imported-code binding or native/managed exception equivalence is
claimed. Captured owner stays the input pointer even if591C22 changes holder+B8.
No new fallback owner, retry, try/finally, cleanup, allocation or limit is invented.

## Pure tests and domain limits

Recorded **54 scenarios /275 top-level checks /1069 strict boundary operations**;
normal initialization has30 boundary operations (not30 native instructions/calls).
Final build0 warnings/0 errors. Cases include:
- Four initial byte patterns × null/old/new/holder-alias owner: full prefix checked
  at the unknown-callee entrance, including unchanged gaps and still-old owner;
  final exact bytes/reference identity checked after the owner store.
- Three explicit unknown-callee mutation cases; no post-callee re-clear/rollback.
- Four direct-owner setter cases proving no unrelated writes/calls.
- One managed-image identity case with equal artificial token bits but distinct
  objects. It is **not** native-address-alias equivalence or a valid allocation claim.
-30 managed-stop cases, one before each boundary operation, checking exact prior
  prefix and absence of post-stop writes. These record only TestBoundaryStop from
  the new test script, **not** native faults/signals/unwinding/nonreturn behavior.

Every expected call name/argument/order and script position is checked before
hashing. Full traces are in `tests/result.json`. Prefix byte-mask checking is
independent of the order-script: it separately detects clearing untouched gaps,
wrong write width and the8A overwrite. Test pointer tokens/buffers are artificial,
not extracted original runtime memory. Counts are not an AI equivalence percentage.

## Reproduce in an isolated copy

Copy only manifest-listed files plus manifest.json to a temporary directory. Do
not build in frozen evidence packages. .NET8 SDK only, no packages/downloads,
original input, native helper, platform-specific path or older package required.
Ancestor Directory.Build.props/targets/Packages.props imports are disabled before
SDK imports; Compile is explicitly whitelisted and NuGet sources are empty.

```sh
dotnet build tests/InitializationCheck.csproj -c Release --configfile NuGet.Config
dotnet run --project tests/InitializationCheck.csproj -c Release --no-build
```

`evidence/isolated-build.json` records a copied build under deliberately poisoned
ancestor imports and byte-identical result JSON. `control-order-audit.json` maps
all30 boundary operations to exact original instructions and preserves6 call sites,
including the separate58B22A call. All25 prior packages /1453 listed file references
are checked unchanged. No scheduler, ownership, selection or earlier source changed.

Optional read-only static verification of a separately authorized original input:

```sh
python3 verify_source.py --elf /path/to/derived.data
```

Python3/readelf/objdump; verifies ELF hash/architecture/build ID, address mapping,
FDEs, full bounded asm/source bytes, calls/critical anchors/caller/context pins and
memset PLT/GOT relocation. It never runs/emulates the ELF. Optional `--output`
writes only the requested result path; keep it outside frozen packages. Different
objdump formatting requires review. Publication excludes original ELF/full tables,
SDK/binaries/cache, raw local logs, credentials and original runtime data.
