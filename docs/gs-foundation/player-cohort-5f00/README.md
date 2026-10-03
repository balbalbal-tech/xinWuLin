# Player +5f00 / +5f28 / +5f48 / +5f70 owned prerequisite cohort

This slice supplies four consecutive actual owned member states with per-byte source knownness, exact existing-factory reuse, three proved fresh cleanups, and an explicitly NEW disposal-only policy where the original destructor is unproved. It does not construct a Player root or pool, change Player capacity, initialize gameplay/task/inventory defaults, or treat the user's separate NPC limit2000 change as a Player limit change.

Authority: static ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original GS/native/Lua execution; no worlddb or worlddb-derived data. All normal call graphs, instruction bytes, sparse effects, read preconditions and cleanup/reset distinctions are independently reproduced by `tools/gs_player_cohort_5f00/verify_elf.py`. Nearby symbol names and member spacing are not used to guess enclosing types or native sizeof.

## Constructor closures

| Actual Player call / offset | Entry | Local functions | Calls / stores / reads | Known / unknown in represented extent |
|---|---|---:|---:|---:|
| 4d9170 / +5f00 | 4ffd78 | 6 | 5 / 4 / 0 | 32 / 0 in0x20 |
| 4d9182 / +5f28 | 4f247e | 2 | 1 / 4 / 1 | 17 / 11 in0x1c |
| 4d9194 / +5f48 | 4f24a4 | 2 | 1 / 6 / 0 | 32 / 0 in0x20 |
| 4d91a6 / +5f70 | 4b9cfa | 2 | 2 / 8 / 0 | 48 / 0 in0x30 |

Represented extents are highest proved writes, not sizeof. All positive offsets beyond them remain unknown. There are no reached native allocation, release, import or world/global calls in these default constructors.

### +5f00: leading null and owned empty three-pointer member

`4ffd88` first stores root+0=null. `4ffd9a -> 506286` constructs the child at +8 through `5065a4 -> 506b10 -> 506e1e -> 506f9c`. The inspected last leaf has no object effects. `506b2c/37/43` write null QWORDs at child0,+8,+10 in order. Managed code holds an actual typed three-pointer child; the source specialization/name and native allocator are not inferred. Its `VectorView` name describes the observed empty-range behavior, not an original exported type name.

Fresh cleanup `4f3512 -> 4f4152` at +8 closes eleven functions, ten calls, five proved reads and zero stores. It passes null begin/end through the inspected empty-range destruction chain `4f66a0`, `4f66ae`, `4f9dec`, `4fcf5a`; computes (null−null)>>2 in `4f6622`; skips the nonnull release branch in `4f9db8`; and finishes the allocator-destruction chain `4f6608 -> 4f9d9e -> 4fcf2e`. All effects of the reached leaf functions are inspected, not assumed successful no-ops. Nonfresh states are rejected before NEW release. General vector contents/allocation/erase/free remain unimplemented.

### +5f28: fresh-null reset, original destructor unproved

`4f248e` stores null at +10. `4f249d -> 53a1a0` reads that same known null at `53a1b0`, then the branch at `53a1b7` goes directly to `53a228`. It writes BYTE +8=0 (`53a22c`), DWORD +0=0 (`53a234`), DWORD +18=0 (`53a23e`). Known bytes are [0,4), byte8, and [10,1c) (hex); [4,8) and [9,10) remain unknown.

The nonnull branch begins at `53a1b9`; first unproved associated-object field read is `53a1c1` at object+178. Global lookup call `53a1ec -> 4bb42e` and subsequent effects remain unimplemented. The managed `Recovered_FreshNullResetAt53a1a0` explicitly requires known null before mutating fields. Tests seed nondefault field values and verify the three actual reset writes; a nonnull pointer rejects atomically without pretending a ready/authorized Player identity.

There is **no corresponding +5f28 destructor call in the audited Player-constructor unwind inventory**. That bounded absence does not prove a trivial destructor or global absence of one. `sourceDestructorRecovered=false`; `freshCleanup=null`; the proved fresh reset is separately named `freshNullReset`. The C# cleanup-write query returns null (unproved), not an empty successful source-cleanup list. Dispose performs only NEW owned-representation drop, records `NewDropOnlyNativeDestructorUnproved`, and does not invoke or rename the reset as destruction. This remaining source boundary is intentional, not a fake destructor callback.

### +5f48: exact existing KIndexNode constructor, current symbolic vptr cleanup

`4f24a4` first calls the exact KNode base constructor `4b9cc6`, then installs the KIndexNode vtable address point and zeros DWORDs +18/+1c. The unchanged `Recovered_FreshIndexNode.Recovered_ConstructKIndexNodeAt4f24a4()` owns the source constructor state. Its source function hashes are independently matched to the published CharacterConstruction proof. No shared factory is edited.

GOT1e8a8e8 resolves `_ZTV5KNode` at1c20bc0, address point1c20bd0; GOT1e8bc60 resolves `_ZTV10KIndexNode` at1c20de0, address point1c20df0. These symbol-backed source identities justify the original KIndexNode/KNode names. They are symbolic metadata, not native process pointers or CLR layout.

Fresh cleanup `4f3530` actually writes the owned symbolic current vptr state to KIndexNode, then calls `4b9c6a`, which writes KNode. Both literal-zero delete flags skip the native delete branch. Two functions, one call, two stores, no object reads. The shared constructor snapshot remains private; current vptr state is owned by this wrapper and mutated during cleanup. Source scalar/link fields are observed from the actual reused instance. Retained views cannot access a disposed owner.

### +5f70: exact existing dual KNode sentinels

The unchanged `Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(0)` owns two actual KNode sentinels. Exact published constructor bytes are checked independently. Head.next points to tail, tail.previous to head; outward links are null. The zero node budget is an explicit NEW safety policy for this constructor-only slice, not a source field or Player-capacity change. Mutation-capable raw list/node references are not exposed.

Fresh cleanup `4be8c0` calls `4b9c6a` at tail+18, then head+0, executing two symbolic KNode vptr writes. It has two reached functions, two calls, two stores and no object reads. Links are not cleared by the source. Managed disposal drops ownership afterward. Nonfresh links/counts reject before any cohort member is released.

## NEW ownership, failure and scope

Four independent address-qualified factories are also usable through `New_OwnedPlayer5f00Cohort.New_ConstructConsecutivePrerequisites()`. The NEW owner constructs in original order and releases completed owned members in reverse order: +5f70, +5f48, +5f28 (NEW-only), +5f00. This ordering does not invent a native +5f28 destructor invocation. Borrowed member handles reject independent Dispose; the owner preflights all proved fresh conditions before mutating/releasing any child. Standalone member factories have their own idempotent lifetime.

Managed objects/arrays are NEW backing, with explicit publication and failure policy. No partial root/member is returned. Tests cover12 boundary stages across the four constructors, repeated16 times. +5f00 exposes the root-null-before-child ordering; +5f28 checks each field's incremental knownness; reused existing factories are bounded complete-child boundaries. A thrown existing-factory allocation publishes no child to this owner; its internal CLR failure behavior is not rebranded native EH equivalence. Only returned/complete owned children receive the proved fresh cleanup on NEW failure; previous complete members are released in reverse order. Native unwind dispatch and exception/global effects remain unproved.

Source knowledge comes from actual held fields and typed instances. CLR null defaults do not make fields known before a proved store. +5f28 pointer/field knownness flags and sparse observations preserve that distinction. Symbolic vptr/self-reference observations never manufacture raw pointer bytes. Source histories are bounded defensive copies. No 0x92e90 root byte array, mass Player block or gameplay data is allocated.

Both previously available helper positions (+5f48 and +5f70) are now placed and owned in this cohort. Only +5f00/+5f28 reduce the prior unresolved-initial-constructor count:41→39. One later preproved dual-list position +6028 remains uncomposed. The previous23 later local call-site phases and100 direct Player root stores are still not composed. In particular, later `4d9836 -> 53a1a0` and `4d9a04 -> 4ffdd0` are not declared closed just because a fresh local path is available; their complete Player-phase preconditions/other effects remain separate. Next initial constructor is `4d91b8 -> 4f3598`, Player+5fa0.

## Validation and reproduction

From the delivery root, select an authorized official .NET8 environment and original ELF:

```sh
source "$GAME_DEV_ENV"
export ELF=/path/to/SO2GameSvrD.decoder-verified.elf
python -B tools/gs_player_cohort_5f00/verify_elf.py --elf "$ELF"
python -B tools/gs_player_cohort_5f00/test_static_contract.py --elf "$ELF"
"$DOTNET" build tests/GsFoundation.PlayerCohort5f00/GsFoundation.PlayerCohort5f00.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/player-cohort-5f00/bin/tests/Release/net8.0/GsFoundation.PlayerCohort5f00.Tests.dll
"$DOTNET" build tests/GsFoundation.CharacterConstruction/GsFoundation.CharacterConstruction.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/character-construction/bin/tests/Release/net8.0/GsFoundation.CharacterConstruction.Tests.dll
"$DOTNET" build tests/GsFoundation.IntrusiveLists/GsFoundation.IntrusiveLists.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/intrusive-lists/bin/tests/Release/net8.0/GsFoundation.IntrusiveLists.Tests.dll runtime/intrusive-regression
python -B tools/gs_player_cohort_5f00/check_whitelist.py --published-root /path/to/published/target
python -B tools/gs_player_cohort_5f00/test_compiled_mutants.py --output runtime/mutants-new
python -B tools/gs_player_cohort_5f00/prepare_isolated_validation.py --published-root /path/to/published/target --output runtime/isolated-new
```

Release serial `-m:1`, default project references are tested. Bare parallel support is not claimed; prior parent checks observed unexplained Restore exit1 with zero warning/error. Full-server integration is a separate parent verification. Existing CharacterConstruction/IntrusiveLists code and their regression tests are unchanged. All internal new helper/type names use Player5f00-specific prefixes. Build outputs are outside source globs; fresh snapshot/mutant destinations must not exist, and scripts never delete them.

The strict whitelist pins all new files and exact unchanged dependency old/new hashes. It rejects extra files in this slice's four source/test/tool/doc scopes. Integration reports belong outside those scopes. Source ELF remains an external input. Validation includes all-byte held-state/unknownness, exact source mapping and prior-factory equality, distinct fresh reset, atomic owner/global rejection, truthful unknown destructor handling, actual derived/base and sentinel vptr rewrites, defensive snapshots, ownership/lifetime guards,12 construction-failure boundaries, static negatives, compiled behavioral mutants, unchanged old C# regressions, and a new whitelist-only snapshot.
