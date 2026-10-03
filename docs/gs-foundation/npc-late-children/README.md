# Late NPC prerequisites: completed +1928 and explicit +14d8 boundary

This checkpoint provides one executable finite child: the normal fresh constructor `0xcc1df8` at NPC+0x1928. It also records an exact direct-call/code inventory for the preceding +0x14d8 child and the subsequent root zero-store/reset transition. The latter remain unapplied; there is no full NPC or pool-ready facade.

## Completed +1928 normal closure

The original constructor performs two loops in sequence:

1. At `0xcc1e21`, call `0xcc893e` on offsets +0x10, +0x40 and +0x70
2. After all three constructions, at `0xcc1eaa`, call `0xcc89d6` on those same offsets in the same ascending order

The first loop starts a 64-bit counter from 2, subtracts 1, and stops at all-ones (-1). The second starts a 32-bit counter from 0 and continues while signed counter<=2. The static checker derives the two true/true/true/false loop outcomes from the actual instructions and width rules; it does not merely assume three calls from the apparent array shape.

The complete fresh closure contains 15 function entries, 45 expanded call occurrences, 11 branch decisions, three object reads and 39 ordered object writes. No external function, allocator, callback, global/TLS read, native library, Lua or unknown business operation is reached on this path. No exact original function/type symbol names these entries; address-qualified names are retained.

### Fresh header state and representation reuse

`cc893e → cc8f0c → cc96c6` constructs one 48-byte represented tree-shaped header. The allocator-shaped wrapper `cca780 → ccb376` ends in a complete decoded no-op body. The constructor writes marker DWORD +8=0, root +10=null, left +18=null, right +20=null and count +28=0. Its helper `cca79a` repeats marker/root and assigns both end links to its own embedded +8 sentinel.

All nine writes, including temporary null links, widths, order and self-relative identities, independently match the already-published immutable fresh tree representation. The managed component reuses `Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe()` as a representation factory, as the attribute component already does for matched variants. **That managed factory name is not a claim that the original +1928 code called 4f3ebe.** The source call history records only the actual cc893e/cc89d6 entries and exact source store sites.

No shared factory/file changes are made. Every header and sentinel is independently created for this component, without constructing an unrelated attribute or borrowing its children.

### Fresh clears retain the same instances

`cc89d6 → cc8fbc` reads the root via `cc8faa`. The three reads at `cc8fb6` are tied by write provenance to the actual constructor's null store at `cca7b1`. The empty erase helper `cc8f40` therefore skips its entire nonempty recursive/destruction body. The remaining code writes left=self, root=null, right=self and count=0.

These are real same-value writes in the source history. They occur only after all three constructions, in ascending +10/+40/+70 order. The held immutable headers retain the same three identities and distinct sentinels. No replacement empty objects or public arbitrary-state clear API is introduced. Constructor and clear complete before publication, without an external mutation window.

### Unknown bytes and bounds

`Recovered_NpcChild1928` represents `[0,0xa0)` only, not a native sizeof. The first **16 bytes are entirely unknown**; no owner, ID, count or pointer field is inferred zero. Three typed headers occupy `[0x10,0x40)`, `[0x40,0x70)` and `[0x70,0xa0)`.

Each header has 12 unwritten bytes: relative `[0,8)` and `[0xc,0x10)`. Together with the untouched first 16, **52 bytes** remain unknown in this bounded prefix. Observation arrays are owned copies. Typed self references never become fabricated native pointer numbers.

All decoded reads and writes stay inside this child; its earlier siblings are untouched by this local closure. NPC+[0x19c8,0x1a28), beyond the represented child and before the later root store, is not silently filled or claimed restored.

## +14d8: exact inventory, still a separate prerequisite

At root site `0x5a9054`, `NPC+0x14d8` is passed to `0x6b2a58`. The normal root directly constructs six members:

- +0x238 → 4a27ac, a header writing pointer/count fields to zero
- +0x248 → 4f3ebe
- +0x278 → 69ba7c
- +0x2a8 → 6bb7b2
- +0x2e0 → 4f5000
- +0x310 → 6bb84a

It then zero-fills +34/512 bytes, +14/32 bytes and +4/16 bytes. At `6b2b33`, it calls `f60fc2(this+238,64)`. On that helper's allocation branch, the size calculation sign-extends the positive entry count and shifts by three: **64×8=512 bytes** requested at `f61006 → 1354b00` (`malloc` / `__libc_malloc`, defined in the ELF).

This is a conditional allocation request, not proof that every invocation reaches malloc. The helper first compares its existing size and has a reset path; the complete preservation/freshness conditions of every preceding +14d8 child still need their own closure. The inventory intentionally marks the +14d8 transitive closure, complete owned footprint and cross-sibling preservation as unproved.

The native malloc prefix visibly reads allocator bookkeeping/global/TLS state. No runtime values or hook identities are read, no original allocator is executed, and no unknown hook is replaced with successful no-op behavior. The existing approved NEW owned-memory adaptation can be used in a later separately verified implementation once the complete local contract is proved.

The root **ignores f60fc2's return value** and continues with calls `4f3a26(+248)`, `69bb14(+278)`, `6bb8d2(+2a8)`, then writes DWORD +2d8=0. The source null-allocation branch at f6101f must remain distinguishable from success and from any NEW failure-before-publication policy. This checkpoint does not fake successful allocation or apply these pending operations.

### Reuse review of the index algorithm

The same original f60fc2 is already documented in Connections and ActorPool: eight-byte entries contain two int32 values initialized to their own index. The 64 here is an entry count, not automatically a claim of 64 usable nonzero indices.

Neither existing high-level API is substituted. `Recovered_LinkPool.Init` adds capacity+1 entries, connection records, clocks and NEW handles; the segmented actor pool adds block/materialization semantics. A future neutral fresh 64-entry backing component can reuse the exact initializer facts while preserving its own size, state, allocation/failure ordering and later proven raw-index rules.

## Root transition remains after both children

Exact root order:

1. `5a9054 → 6b2a58(NPC+14d8)`
2. `5a9066 → cc1df8(NPC+1928)`
3. At `5a906f`, write QWORD NPC+1a28=0
4. `5a9081 → 5a998c(NPC)`

The reset begins with `5a99a6 → 606ee2(NPC+1c0)`, then `5a99b2 → 5ffada(NPC)`. Attribute cleanup precedes Character reset. No owner-reset helper is inferred from a similar shape or guessed offset.

The root QWORD store and reset are inventory entries only. They are not applied by this component, commuted ahead of +14d8, or used as a completion token. The remaining reset branches/callbacks still require proof before any full NPC composition can claim readiness.

## Verification and reproduction

Debug and Release each pass **8 scenarios / 204,214 assertions**, with zero build warnings/errors. Static checks pass **20/20**. The unchanged CharacterConstruction regression passes **12/395,186**. The module has exactly one production C# compile item.

The tests compare all 39 managed source-history stores to the independently decoded report; verify both loop counts, actual source entries, first-16 knownness, same-instance ascending clears, three distinct sentinel identities, owned outputs, bounded writes and repeated construction. Negative static tests alter instruction bytes/operands, remove callees, change either loop limit, or invalidate the null-root fact. Unknown-byte preservation is checked across 256 byte observation patterns. The +14d8/root inventory is checked against seven exact code spans and direct-call/argument/store anchors.

Static checks perform bounded symbolic address/constant/write-set analysis. They do not execute the original binary or emulate native side effects. No worlddb, network, player save, credential, deployment global or Lua is used.

From an integrated repository root (.NET 8):

```sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_ELF=/path/to/approved/SO2GameSvrD.decoder-verified.elf
dotnet build tests/GsFoundation.NpcLateChildren/GsFoundation.NpcLateChildren.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1 --verbosity quiet
dotnet runtime/gs-foundation/npc-late-children/bin/tests/Release/net8.0/GsFoundation.NpcLateChildren.Tests.dll
python3 tools/gs_npc_late_children/verify_elf.py
python3 tests/GsFoundation.NpcLateChildren/test_elf_verifier.py
```

Isolated staging uses `-p:GsFoundationDependenciesRoot="$PUBLISHED_REPO/server/GS"` and `GS_DEPENDENCY_ROOT="$PUBLISHED_REPO"`. Outputs stay under `runtime`. The unchanged CharacterConstruction tests provide the reused representation regression. Source dependency hashes are listed in the manifest; no existing source/test file is modified.
