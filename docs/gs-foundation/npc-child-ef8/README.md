# NPC +0xef8: complete header prerequisites and a real allocation boundary

This checkpoint implements the complete normal local-state initialization at **0x59280a** and **0x592c7c**. These are actual prerequisites inside the next NPC child constructor, `0x58af20`, called with `NPC + 0xef8` at `0x5a8fe8`.

The full child constructor is **not yet implemented**. Its first logically empty temporary still requires real native allocation before copying into the held child. Copy and normal temporary destruction remain explicit work; they are not replaced by empty-success stubs.

## Complete executable part

Namespace: `Jianxia2.Server.GS.Actors`

Project: `server/GS/NpcChildEf8/GsFoundation.NpcChildEf8.csproj`

Factories:

- `Recovered_Ef8HeaderPrerequisite.Recovered_ConstructAt59280a()`
- `Recovered_Ef8HeaderPrerequisite.Recovered_ConstructAt592c7c()`

Both factories are no-argument, fresh-only operations. They return an owned finite prefix with two distinct embedded-record representations. There is no general reset, copy, destructor, allocator, disposal-success method, completed temporary or NPC-readiness token.

The complete eight-function normal closure is:

- `59280a → 593454 → 593c30`, then `59346e` at relative `+0x10` and `+0x30`
- `592c7c → 593768 → 593d60`, then `593782` at relative `+0x10` and `+0x30`

The two base leaves are actual decoded no-ops. Each root then writes QWORD `+0 = 0` and QWORD `+8 = 0`, followed by four QWORD writes at `+0/+8/+0x10/+0x18` of the first record, then the same four writes in the second record. Thus each root has **ten ordered QWORD writes covering exactly `[0, 0x50)`**.

There are no source-unwritten bytes within that represented 80-byte prefix. This is a bounded write footprint, **not a native sizeof claim**. No bytes outside the prefix are represented or defaulted. Raw offset-based QWORD names are used because exact original function/type names for these eight entries are absent. Nearby objdump symbol labels are not adopted as names.

The CLR objects for the two embedded records are NEW representation choices. Their separate managed allocations do not imply that the original program allocated those embedded records separately. Both records and all copied byte/call/write observations are owned. Managed allocation failure leaves the new header unpublished; native ABI unwinding is not simulated.

## What the actual outer constructor does

The normal path of `0x58af20` has this exact order:

1. `58af3f → 591cae`: construct a temporary at stack `rbp-0xb0`
2. `58af5f → 591d5c`: copy from that temporary to held child `+0xc0`
3. `58af92 → 591cc8`: destroy the temporary on the normal path
4. `58af9e → 591d82`: construct a second temporary at stack `rbp-0x60`
5. `58afbb → 591e30`: copy from it to held child `+0x110`
6. `58afe2 → 591d9c`: destroy the second temporary on the normal path
7. Write held-child QWORD `+0xa8 = 0`, then `+0xb0 = 0`

The root's other destructor calls belong to separately skipped exception/unwind branches. The two normal temporary destructors above are mandatory; they cannot be ignored merely because the source sequence is logically empty.

The completed first header helper is called by `591f88` before its allocating setup `5928a0(this, 0)`. The second header helper is similarly called by `592282` before `592d12(this, 0)`. Completing a header does not complete either temporary, and no held-child state is published by this module.

## First concrete allocation boundary

The first mandatory allocation chain is:

`58af20 → 591cae → 591f88 → 5928a0 → 5934b2 → 593c3a → 1355000`

Address `0x1355000` has exact exported symbol `_Znam`, size 217 bytes: `operator new[](unsigned long)`. Its first instructions already read allocator-global state and branch. The global contents were not read, and its behavior has not been substituted with a presumed standard allocator or no-op.

Even with the temporary's original element count zero, decoded arithmetic gives:

- The first variant passes element width 12 to `0x591bf9`
- That helper returns `512 / 12 = 42` elements per node for this input
- `5928a0` computes `0 / 42 + 1 = 1` node slot
- It chooses `max(8, 1 + 2) = 8` pointer-map entries using `0x4acc5c`
- `593c3a` checks the maximum count, shifts the count by three, and requests **64 bytes** from `operator new[]`

The setup also contains subsequent node allocation and iterator setup. Those paths, copy routines, and temporary deallocation are outside this finite checkpoint. The exported allocator name alone does not prove its body, callback behavior, failure path, preservation properties or compatibility with a replacement representation.

In particular, this module has not allocated a pointer map. Its source-proved zero header must not be used to assume that future allocated map entries are zero. Unwritten entries and node contents must remain unknown until their real source writes are established in the next allocation/lifetime audit.

## Preservation scope

For the two completed helper functions, static address-flow analysis proves:

- All object writes lie inside their own `[this, this + 0x50)` prefix
- There are no original object reads, global reads, indirect calls or external calls on their normal paths
- Every normal callee is closed down to the exact four-QWORD or no-op body
- Neither helper reads or alters neighboring bytes

Their normal caller uses stack temporaries, as shown in the root's argument setup. This is a concrete local prerequisite with no hidden access to prior NPC state. It is **not proof that the complete child preserves `[NPC+0x1c0, NPC+0xef8)` or the already constructed base**: later allocations, copies and normal temporary destructors must still be audited. The attribute reset must not be silently moved ahead of this child.

The managed tests include an explicitly test-only placement oracle over observed and unknown surrounding bytes. That demonstrates the proven helper footprint; production does not take or mutate a whole NPC byte array, and the test is not a claim of whole-child execution.

## Verification

The verifier pins the source ELF to SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, independently re-decodes all eight function paths with GNU objdump, verifies byte/operand/PC/call consistency and saved-register restoration, and derives the exact ordered write set by static local-address analysis.

Twelve compact code spans preserve the real outer call ordering and first allocation boundary. Only code and symbol metadata are examined; no allocator global contents or deployment/player data are read. The evidence identifies a concrete unresolved prerequisite rather than treating all standard-library-looking code as closed.

From the integrated repository root, with .NET 8 and Python 3/GNU binutils:

```sh
export GS_ELF=/path/to/approved/SO2GameSvrD.decoder-verified.elf
export DOTNET_GCHeapHardLimit=0x20000000
export DOTNET_PROCESSOR_COUNT=2
python3 tools/gs_npc_child_ef8/verify_elf.py --elf "$GS_ELF"
python3 tests/GsFoundation.NpcChildEf8/test_elf_verifier.py
dotnet build tests/GsFoundation.NpcChildEf8/GsFoundation.NpcChildEf8.Tests.csproj -c Release -p:UseSharedCompilation=false -m:1 --verbosity quiet
dotnet runtime/gs-foundation/npc-child-ef8/bin/tests/Release/net8.0/GsFoundation.NpcChildEf8.Tests.dll
```

For isolated staging, `GS_NETWORK_VERIFIER` may point to the read-only published ELF reader. All build/test outputs are under root `runtime`. The module is independently compiled and has no dependency on the Godot protocol, existing runtime, actor pool, or other actor components.

Final validation: Debug and Release **10/10 scenarios, 517,596 assertions each**; static **18/18 tests**. See [source manifest](evidence/source-manifest.json) and [validation log](evidence/validation.txt). No original GS/native/Lua execution, worlddb-derived authority, network binding, default scheduler change, identity allocation, or readiness grant is involved.
