# Owned identity-to-index registry

This standalone .NET8 module implements an actual bounded uint32-key tree with owned
40-byte node storage, current int32 values, unsigned lower-bound lookup, stable node
identity, insertion and normal cleanup. It is usable with explicit observations from
the same held NPC's `CurrentIdentityAt08` and `CurrentIndexAt0c`; it changes no root,
identity counter, pool membership, template, heartbeat, startup or authentication state.

Namespace: `Jianxia2.Server.GS.Actors`
Project: `server/GS/IdentityRegistry/GsFoundation.IdentityRegistry.csproj`
Production dependency: the published `IdentityRegistryNodes` project, unchanged.
Published dependency baseline: `fca61dc9694000e5a00328071b362426d9217fdd`.
The prior node baseline was `7211755de709346df99f14115cbbebd1faf22fa8`.
The same-root test also uses the explicitly frozen compact-root overlay with whitelist
SHA256 `911c0bc9c37e898bc590df6130ebf0822965883bff2ad25b3950ff1afbb68cde`.
Its five root files are independently hash-verified and now published in the baseline
above. Both audit and NEW compact root factories exercise the real current assembly.
No existing/shared source file is edited by this slice. The test overlay is a dependency,
not a shared change submitted by this module.

## Source boundary and adaptation

The local GS operator[] path is `4d4c58 -> 4d58ac -> 4d65dc -> 4d6b28`.
The key comparator `45d3a8` reads two DWORDs and uses unsigned `setb`; its saved
functor argument is not read. Lower-bound begins with root `header+10h` and candidate
`header+8`. For `nodeKey < requestedKey` it follows right `node+18h`. Otherwise it
saves that node and follows left `node+10h`. Null ends the loop and returns the saved
candidate, including the same end sentinel if no key is greater than or equal.

Operator[] compares the returned candidate to end, then compares requested key to
candidate key. An exact match returns the same node's mapped slot without allocating
or modifying its value. For an absent key, `4d4cef` initializes the local mapped
value to zero; `4d5902` makes the pair and `4d592e -> 4d6656` performs hinted insertion.
The equal-key branch of the general hinted helper also returns the original hint
node (`4d6aed -> 4d6b01`). That does not make mapped values permanently first-wins:
caller `4caaf3` subsequently writes the index through the returned mapped-value slot.

Actual insertion calls node allocation at `4d797a -> 4d8482`, followed by the import
at `4d799c -> 44c058`, then increments the QWORD count at `4d79b1` (`header+28h`).
The import is `_ZSt29_Rb_tree_insert_and_rebalancebPSt18_Rb_tree_node_baseS0_RS_`.
Hint operations also cross unresolved `_Rb_tree_decrement` and `_Rb_tree_increment`
imports. Their bodies are absent from the supplied ELF.

The explicitly **NEW managed red-black-tree standard-semantics adaptation** replaces
these hint/predecessor/successor/rebalance internals with a real canonical insertion,
rotations and recoloring. It is not a dictionary or an empty callback. It preserves
the proved ordering, uniqueness, stable entry identity, initial zero value and count
publication order. It does **not** claim the native library's exact tree shape, ABI,
color encoding, allocator hooks or exception behavior. Source hint control flow is
fingerprinted and documented; the managed API does not pretend it executed that
native import. Node colors and parent/child relations are typed managed current
state, explicitly NEW. No numeric native pointer values are synthesized.

## Fresh header

`4d4e8a -> 4d5b4a -> 4d6cc4` has a closed normal constructor path. The allocator
wrapper `4d7d5e -> 4d85b2` performs no external writes. The root first writes:

- `+8` DWORD zero
- `+10h`, `+18h`, `+20h` QWORD null
- `+28h` QWORD zero

Then `4d7d78` repeats the zero at `+8` and null at `+10h`, followed by storing the
same actual sentinel address `this+8` at `+18h` and `+20h`. Nine stores total.
Within the represented 48-byte prefix, only `[0,8)` and `[12,16)` remain unwritten.
This is a bounded prefix, not an inferred native `sizeof` or a fabricated comparator
initialization. Constructor history is immutable. Current header root/extrema/count
change as actual managed nodes are linked; header color remains its initialized zero
under the NEW adapter. Source pointer fields are represented as typed identities.

## API and ownership

- `Recovered_ConstructAt4d4e8a(limits)` creates an empty held registry with explicit
  NEW logical budgets, and one stable `EndSentinel`
- `Recovered_LowerBoundAt4d65dc(uint)` returns an actual `Entry` or that sentinel
- `Recovered_GetOrInsertAt4d4c58(uint)` returns a readonly value result containing
  the actual entry, whether newly inserted, or a `NewFailure` without an entry
- `Recovered_StoreMappedValueAt4caaf3(entry, int)` applies only the mapped DWORD write
- `New_MapObservedIdentityToIndex(uint, int)` explicitly composes operator[] and that
  caller store; all uint32 identities, including zero, and all int32 values are allowed
- `Entry.CurrentPair` reads its real private owned storage; `ReadManagedLinks()` gives
  a readonly snapshot of parent/children and NEW managed color for inspection
- Entries have no public constructor, key setter, raw-storage handle or disposal
  entry point. A caller cannot mutate a linked key or release backing behind the tree
- `ReadCurrentHeader()` is current state; `ConstructorHeaderHistory` and the nine
  `CopyConstructorStores()` facts are historical. Returned arrays are owned copies
- `LastOperation` holds only the latest bounded milestone value, not an accumulating
  event log or a claim to trace every original instruction. Source PCs identify the
  correlated operations, not an assertion that native imports ran

The 40-byte storage is the unchanged published node implementation. Only its pair
bytes `[20h,28h)` have directly recovered byte values. The first 32 native bytes stay
unknown as source observations; NEW managed links/colors are exposed separately.
There is no claim that CLR zeros equal original native link/padding contents.

Caller serialization is required. This module provides no concurrent writer protocol,
network identity validation, registry-to-pool lookup or stale-actor authorization.
Observing an identity and an index remains the caller's responsibility. A collision
reuses the entry, and an explicit later mapped write replaces the prior value. No
ownership of the referenced NPC is transferred, and no NPC is disposed by this map.
Individual erase, reset/reuse of a disposed tree, native iterator arithmetic and
complete global registry startup remain outside this API.

## Allocation and failure ordering

The same explicit NEW limits as the node arena apply: live bytes at most 163840,
cumulative bytes at most 40000000, attempts at most 1000000. A successful logical
node request is 40 bytes. At most 4096 distinct nodes can be live; duplicates require
no request. Count is represented as ulong but stays in this bounded managed domain.
Cumulative, peak and live logical request accounting remain separate. Wrapper objects,
sentinel, preallocated bounded release-history array, CLR array headers, metadata,
JIT caches and other managed overhead are **not** native/logical-byte accounting.

An entry wrapper is allocated before its private owned node request. Its OOM is
reported before requesting storage. Arena budget or deterministic failed requests
publish neither a tree entry nor a count change. Prior nodes, values, relations and
count remain valid. A failed lookup/insertion never triggers the convenience mapped
store. Accepted attempt accounting is the node adapter's explicit NEW policy.
Real CLR OOM is not injected in these tests or equated to native unwind.

After node creation, insertion/rebalance, the count update, milestones and value-type
result require no additional reference allocation or external callback. Both build
configurations inspect emitted IL for the balance and publication tail and verify
count storage follows actual rebalance. Preconditions and bounded invariants ensure
those operations use owned, live nodes. The result is a readonly record struct;
there is no post-publication allocated result object and no catch hiding a published
entry. Process termination, stack exhaustion under corrupted/reflection-mutated
state or arbitrary CLR/JIT resource failures are not claimed recoverable semantics.

## Normal cleanup

Original `4d4ebe` gets the root and calls `4d5b7e`, then reaches the no-write
allocator destructor chain `4d4ea4 -> 4d5b64 -> 4d6d50` on the normal path.
The tree cleanup recurses right, saves left, calls actual node destruction
`4d6d7e` for current, then iterates left. The adapter follows that order on its
actual tree. The bounded balanced tree limits recursion depth. Each owned backing
is released by the frozen node arena. The preallocated release order snapshot is
bounded by maximum nodes and contains source keys, not native pointer numbers.

Final empty arena disposal and owner disposed guards are NEW bookkeeping. No native
allocator, hook or unwinder runs. Current entry/header operations, repeated disposal
and wrong-owner mapped writes reject explicitly. Historical constructor observations,
accounting and release order remain readable. Releasing backing references is not
secure erasure and makes no claim about the instant CLR garbage collection occurs.

## Verification and reproduction

The manifest pins 50 read-only dependencies, plus the two unchanged node-regression
test-file hashes. The static verifier fingerprints 38
whole function bodies, checks every instruction's decoded bytes/coverage, symbolically
traces the finite normal constructor address/write set, verifies unsigned lookup and
operator[] duplicate/value conditions, normal cleanup order and exact unresolved
PLT/GOT imports. Its constructor analysis is static symbolic address/value tracking;
it never executes original code, an emulator, native allocator, library or Lua.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT="$PWD"
python tools/gs_identity_registry/verify_elf.py
python tests/GsFoundation.IdentityRegistry/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
dotnet build tests/GsFoundation.IdentityRegistry/GsFoundation.IdentityRegistry.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/identity-registry/bin/tests/Release/net8.0/GsFoundation.IdentityRegistry.Tests.dll
```

For isolated staging, set `GS_DEPENDENCY_ROOT` to target and run
`python tools/gs_identity_registry/prepare_dependencies.py --dependency-root "$GS_DEPENDENCY_ROOT"`.
Add `-p:GsFoundationDependenciesRoot="$PWD/runtime/gs-foundation/identity-registry/dependencies/server/GS"`
to the build. Repeat Debug. All generated output belongs under root runtime, outside
source glob paths. No target write, worlddb, original GS/native/Lua execution,
credential access, socket or scheduler operation is involved.
