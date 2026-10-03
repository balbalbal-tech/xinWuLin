# GS held NPC index setup

## Result

`Recovered_NpcFreshConstruction.Recovered_SetupIndexAt5ae3ee(int index)` now applies
the complete proved index operation to an already constructed, live **same held root**.
It updates the root's single authoritative current-state store. No separate index
fragment is substituted for that root or its owner. The existing ActorSubobjects
fragment remains unchanged as an independently useful historical boundary.

This operation does not allocate a pool slot, establish membership, assign source
identity, validate a player, load a template, register with a world, or update a
heartbeat stamp. Its int32 argument is deliberately unrestricted by pool policy.
The caller must separately establish the authority and range needed by its own use.
The root can be constructed without ever calling this operation.

## Exact complete local source contract

Two whole-function byte ranges are independently decoded from the pinned GS ELF:

- `0x5ae3ee..0x5ae43d` (end exclusive), 79 bytes
- `0x5e9e48..0x5e9ea3` (end exclusive), 91 bytes

Neither entry has an exact dynamic method symbol. The owner subobject at `+0x118`
has no established source type name. Managed names therefore use `Recovered_*`.
The nearest objdump symbol is not used as the function's name.

The root entry receives `this` in RDI and the 32-bit index in ESI. It performs:

1. `0x5ae404`: DWORD at root `+0x0c` = the index bits
2. `0x5ae40e`: DWORD at root `+0x108` = the index bits
3. `0x5ae429`: call `0x5e9e48(this+0x118, this)`
   - `0x5e9e5c`: QWORD owner at root `+0x118` = that same root reference
   - `0x5e9e63`, `0x5e9e6e`, `0x5e9e79`, `0x5e9e84`, `0x5e9e8f`, `0x5e9e9a`:
     six DWORD zero stores at `+0x120`, `+0x124`, `+0x128`, `+0x12c`, `+0x130`, `+0x134`
4. `0x5ae435`: DWORD at root `+0x14d8` = the index bits

These are ten ordered stores affecting exactly 44 bytes. The functions contain
one direct call in total, no conditionals, no object-state reads, no globals,
no allocator, no virtual call, and no owner dereference. Stack/argument accesses
are decoded but are not misreported as object writes. All int32 bit patterns,
including negatives, zero, and values beyond any pool, are copied unchanged.
There is no stable source return-value contract; the managed method returns void.

## Current state and preserved history

The public API additions are on the existing root in namespace
`Jianxia2.Server.GS.Actors`, assembly `GsFoundation.NpcFreshConstruction`:

- `Recovered_SetupIndexAt5ae3ee(int)` performs the source-mapped writes
- `CurrentOwnerAt118` reads the authoritative typed reference. It is known null
  after fresh construction and `ReferenceEquals(root)` after index setup
- `CopyLastIndexSetupTrace()` returns an owned value snapshot of the latest
  operation, empty before the first operation and exactly ten entries afterward
- Each trace entry has `Operation`, `SourceSite`, `Offset`, `Width`, `ScalarBits`
  and `SameRootOwner`. Reference entries have no invented native pointer value

`CurrentIndexAt0c`, `ReadKnownDword` and `CopyCurrentRange` immediately reflect the
updated values. Existing EF8 and 1240 owner views remain bound to the same root.
All actual Character, attribute, tree, list, vector, queue, EF8 map/node, and 14d8
backing instances are retained. The 14d8 backing's 64 identity pairs are untouched.
The constructor's 714 initialization facts, generated plan, all child histories,
and pre-reset snapshot remain byte-for-byte or value-for-value unchanged.

Within the existing bounded `[0,0x1a30)` representation, index setup makes the
previously unwritten four bytes at `+0x14d8` known. The unknown count changes from
1353 to 1349 after the first call. This is a bounded observation count, not a native
sizeof claim. Every other unassigned byte preserves its knownness and value.

## Explicit NEW managed policies

- A typed managed self reference replaces a native address; it grants no identity
  or permission
- The caller serializes operations, reads, and disposal per root. Independent
  roots can operate independently. No source thread-safety or store atomicity is claimed
- Disposal rejects index writes before touching current state or the latest trace
- A NEW checked `long` operation ordinal is only diagnostic. Overflow is rejected
  before state changes and does not advance identity, generation, time, or authority
- The root keeps only the latest ten trace entries. The caller can retain returned
  owned snapshots without any unbounded per-root mutation log
- Any necessary trace and dictionary capacity reservation occurs before the first
  source-mapped write and before replacing the prior trace. Real CLR out-of-memory
  is not injected or claimed to reproduce native behavior
- The latest trace remains readable after disposal; live owner/current reads reject
  disposal. Constructor history remains historical and independently readable

No public arbitrary byte writer, freshness token, callback success stub, native
execution, worlddb dependency, socket, login, scheduler or pool binding is added.

## Reviewed shared change and pinned inputs

Published root baseline: `5a56344837bc1ee79d8ea3c805a48bef86c5e4b1`.
The only edit to an existing source file is one `partial` modifier in
`server/GS/NpcFreshConstruction/Recovered_NpcFreshConstruction.cs`:

- Before SHA256: `fb32df0b08a1fb9747cf831c74b49cd3f3d46dcab9a62250c3ade731eb9909cd`
- After SHA256: `99d41b35a4f5c738a30e43e2fa9b8fa88c442e37cac063b5e1ec4dcc57b169f5`

The new sibling file contains the complete operation and bounded trace. No project,
generated constructor plan, existing public factory body, friend access, source
dependency or old assertion is changed. `source-manifest.json` pins 56 dependency,
project and regression inputs; `unchanged-regressions.json` retains all eleven
previous public-regression hashes and adds four old root/owner-suite source/project inputs plus the original owner-suite evidence.

## Reproduce

From an integrated repository, with the existing .NET8 SDK, Python3 and objdump:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT="$PWD"
python tools/gs_npc_index_setup/verify_elf.py
python tests/GsFoundation.NpcIndexSetup/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
dotnet build tests/GsFoundation.NpcIndexSetup/GsFoundation.NpcIndexSetup.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/npc-index-setup/bin/tests/Release/net8.0/GsFoundation.NpcIndexSetup.Tests.dll
```

For standalone staging, set `GS_DEPENDENCY_ROOT` to the published checkout, run
`python tools/gs_npc_index_setup/prepare_dependencies.py --dependency-root "$GS_DEPENDENCY_ROOT"`,
and add this build property:
`-p:GsFoundationDependenciesRoot="$PWD/runtime/gs-foundation/npc-index-setup/dependencies/server/GS"`.
The preparation tool verifies inputs, copies them only under staging `runtime`,
and overlays the two reviewed root files there. It never writes back to target.

Repeat the build/execution with Debug. The new tests live outside `server` and
all bin/obj output remains under repository-root `runtime`. No Main or generated
build source is added to the server's recursive source glob.

The static checker uses whole-body byte hashes, objdump decoding and bounded
symbolic argument/address/write-set analysis. It never runs or emulates original
GS instructions. Read-only verification is default; `--write` is solely an explicit
evidence regeneration option. See `evidence/validation.txt` for final results and
`FILES.sha256` for the frozen integration whitelist.
