# Identity registry node storage prerequisite

## Completed component

This module owns real managed storage for the successful, fixed-count normal node
construction at `0x4d8482`, its pair-copy operation, mapped-value scalar store, and
normal node release at `0x4d6d7e`. It is a finite prerequisite of the actual
identity-to-index registry. No dictionary, fake lookup result or published registry
entry is substituted for the outstanding tree operations.

Each constructed node owns a 40-byte backing array. Only bytes `[0x20,0x28)` are
source-known: an unsigned 32-bit key and the mapped int32 bits. The first 32 bytes
remain unknown. In particular, managed zero allocation does not establish source
color, parent, left/right links or padding. No native pointer number is fabricated.

The production module is independent .NET8/BCL code in namespace
`Jianxia2.Server.GS.Actors`, project
`server/GS/IdentityRegistryNodes/GsFoundation.IdentityRegistryNodes.csproj`.
It does not change the published NPC root, its partials, any shared tree primitive,
counter, startup coordinator, pool or scheduler.

## Exact normal construction and copy

`0x4d8482` follows these source operations:

1. `0x4d849c -> 0x4d86a4 -> 0x4d870c` requests exactly one node. Its count is checked
   unsigned against `0x0666666666666666`, then `(count*4+count)*8` is requested at
   `0x4d875a -> 0x1355000`. For the proved count-one caller, this is exactly 40 bytes
2. The destination payload is the allocated node plus `0x20`
3. The allocator wrapper `0x4d7dba` and its normal callees are closed; their bodies
   write no owner or node data
4. `0x4d86c8` calls the placement helper `0x45d136` with size 8 and the supplied
   destination. The helper returns that destination without allocating
5. For the nonnull successful owned destination, `0x4d86fc` copies one QWORD from
   the input payload to node `+0x20`. No preceding node bytes are initialized
6. The temporary allocator destructor `0x4d7df6 -> 0x4d85e8` is actually a no-write
   body. The normal root returns at `0x4d8506`

The original exception/unwind blocks are fingerprinted, but they are not treated as
executed normal calls or reproduced by the managed failure policy. The general
arbitrary-count allocator is not exposed; this component closes the actual count-one
node constructor. There is no invented success for the native allocator's hooks,
thread cache or statistics.

The same owned, still-unlinked node also supports the complete nonnull-destination
pair copy at `0x4d86c8`. Pair inputs and outputs are immutable values. Constructor
history retains the original pair after a later copy changes the current pair.
Caller serialization is required; native instruction atomicity is not asserted.

## Mapped value is a separate layer

The source iterator dereference adds `0x20` at `0x4d58fb`; the mapped-value pointer
adds four more bytes at `0x4d4d34`. The caller at `0x4caaf3` then stores one DWORD.
`Recovered_StoreMappedValueAt4caaf3(int)` implements only that primitive at node
`+0x24`, preserving key, unknown bytes and the same actual node instance.

This primitive does not assert that the prior tree lookup/insertion has occurred.
The eventual registry must maintain source order. At the registry layer an existing
key can reuse the same node; the caller still overwrites its mapped index. Therefore
“same node retained” does not mean “old mapped value permanently wins.” No such
registry-level collision policy is implemented or claimed in this node slice.

## Normal node release and NEW owner cleanup

The complete normal local destruction path is:

- `0x4d6da7 -> 0x4d7dba`: obtain the temporary allocator representation
- `0x4d6db6 -> 0x4d7e1a -> 0x4d7e10`: pair destructor, proved no writes/calls
- `0x4d6de3 -> 0x4d7df6 -> 0x4d85e8`: temporary allocator destructor, proved no writes
- `0x4d6df6 -> 0x4d7e38 -> 0x4d85f2 -> 0x13543c0`: native delete[] boundary

The native allocation/release boundaries are replaced by explicitly NEW managed
ownership, as approved for this rebuild. Release drops the node's actual backing
reference and live-list membership; later current reads and writes reject use after
release. No native code, hook, original destructor or exception unwinder is executed.
Immutable constructor/release history remains inspectable. This is not secure erase
or an assertion about when CLR heap memory is reclaimed.

Arena disposal releases remaining unlinked nodes in reverse allocation order as a
NEW owner-cleanup policy. It is **not** the source tree clear algorithm. The latter,
at `0x4d5b7e`, separately recurses over the right subtree, saves left, releases current,
then iterates left; tree composition and that traversal remain for the next slice.

## Bounded ownership API

- `Recovered_IdentityNodeArena(limits)` requires explicit NEW budgets
- `Recovered_CreateNodeAt4d8482(pair)` returns either an actual owned node or a
  `NewFailure` with no published node. The result is a readonly record struct
- Node `CurrentPair`, `CopyCurrentPairBytes()` and `CopySourceByteObservations()`
  return current values or owned copies. The 40-byte observation array has exactly
  32 null/unknown entries and eight known bytes
- `Recovered_CopyPairAt4d86c8(pair)` updates the two-field payload only
- `Recovered_StoreMappedValueAt4caaf3(value)` updates the mapped DWORD only
- `Recovered_ReleaseNodeAt4d6d7e(node)` / node `Dispose()` perform normal local
  destruction semantics with NEW ownership guards and managed release
- The arena's live list is bounded by its logical-byte budget. No released-node
  history list or unbounded per-operation trace is retained by the owner

Limits cap live logical bytes at 163840, cumulative logical bytes at 40000000, and
admitted allocation attempts at 1000000. These are explicit NEW safety limits,
not recovered GS configuration defaults. Each successful source-shaped request is
40 logical bytes; cumulative, peak and live accounting are separate and exclude
CLR objects, list links, arrays' overhead and runtime caches.

Once the request cap is reached, later calls are rejected before admission and do
not increase `AttemptedRequests`. Other budget and deterministic failures consume
an admitted attempt, publish no node and leave prior owned nodes valid. Deterministic
failure is before physical allocation. Real CLR OOM is caught before publication;
it is not injected by tests or claimed to match native unwind/accounting. The return
result is a value type, so producing the success result after linking/accounting does
not allocate a reference object. Both build configurations inspect emitted IL after
the existing-link `AddLast` call and recursively check the remaining local value-type
members: no required reference/array allocation, boxing or opaque indirect call.
This is a bounded managed publication guarantee, not immunity from process termination
or a claim about every internal CLR/JIT resource failure.

Wrong-owner release, repeated release, use after release, invalid limits and owner
use after disposal are NEW guards. A nullable failure never masquerades as a linked
node or registry success. Constructing two same-key pre-link nodes creates two real
independent storage objects; neither is implicitly inserted anywhere.

## Next registry boundary, now concrete

The local unsigned lower-bound chain is:
`0x4d58ac -> 0x4d65dc -> 0x4d6b28`. It starts with root at header `+0x10` and candidate
at header `+8`. If `nodeKey < searchKey` (unsigned comparator `0x45d3a8`), it follows
node `+0x18` (right). Otherwise it remembers the node and follows `+0x10` (left).
At null it returns the candidate/end sentinel. Its local dependencies have been
decoded and fingerprinted; no synthetic default-empty registry API is introduced.

Actual insertion allocates a node through `0x4d797a -> 0x4d8482`, then at `0x4d799c`
calls PLT `0x44c058`. GOT `0x1e8eed0` names the unresolved import
`_ZSt29_Rb_tree_insert_and_rebalancebPSt18_Rb_tree_node_baseS0_RS_` (GLIBCXX_3.4).
The body is not supplied in this ELF. Only after that return does `0x4d79b1` increment
the header's QWORD count at `+0x28`.

The next independently backed-up slice may use the approved explicit NEW owned
managed red-black-tree standard-semantics adaptation. It must actually link/rebalance
nodes, preserve unsigned key ordering, reuse the same node for an existing key,
keep caller mapped-value writes separate, and test order/balance/failure invariants.
That adaptation will not claim original libstdc++ body, ABI, shape or exception
equivalence. The current component implements none of that tree publication work.

## Reproduce and evidence

Published root dependency baseline: `d9023b30cfdbc9108a45176a3befd49d8fd23ed6`.
`source-manifest.json` pins 47 dependencies used by the actual same-root composition
test. Production node code itself depends only on BCL. No shared source changes.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT="$PWD"
python tools/gs_identity_registry_nodes/verify_elf.py
python tests/GsFoundation.IdentityRegistryNodes/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
dotnet build tests/GsFoundation.IdentityRegistryNodes/GsFoundation.IdentityRegistryNodes.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/identity-registry-nodes/bin/tests/Release/net8.0/GsFoundation.IdentityRegistryNodes.Tests.dll
```

For isolated staging, set `GS_DEPENDENCY_ROOT` to target, run
`python tools/gs_identity_registry_nodes/prepare_dependencies.py --dependency-root "$GS_DEPENDENCY_ROOT"`,
then add `-p:GsFoundationDependenciesRoot="$PWD/runtime/gs-foundation/identity-registry-nodes/dependencies/server/GS"`
to the build command. Repeat with Debug. All generated output is under root runtime;
tests are outside the server's recursive source glob. Target stays read-only.

Static verification fingerprints 31 bodies, decodes all instructions, expands the
selected successful normal call paths, checks no-write leaves and key/size/copy
witnesses, and verifies the actual unresolved rebalance import. No original GS,
native allocator/library, Lua, emulator, worlddb, live credentials or network runs.
See `evidence/validation.txt` and `FILES.sha256` for the frozen checkpoint.
