# GS actor-command raw five-slot FIFO

## Implemented result

An independent .NET 8 module under `server/GS/ActorCommands` implements the **local raw storage behavior** of the fixed ring embedded at native `NPC+0x144c`:

- Exactly five slots, six int32 words per slot
- Full returns a distinct local-storage result, without expansion or overwrite
- Peek observes the logical head; Pop returns a copy, clears only the old head's kind word, advances modulo5 and decrements count
- Clear resets count/head only and preserves physical slot residue
- Pending snapshots exclude inactive residue; physical inspection snapshots explicitly include it

StoredLocally / successful Peek / successful Pop mean only those storage operations. **None means admission, authentication, command execution, an updated NPC or a sent response.** There is no handler binding, raw packet adapter, tick integration, callback, actor creation, socket, native/Lua execution, worlddb input, or GS skill/movement implementation.

The [session gate](../session-routing/README.md), [transport callback blocker](../transport-callback-contract/README.md) and [actor heartbeat limits](../actor-heartbeat/README.md) remain in effect. This slice does not turn raw envelopes or supplied integers into authorized commands.

## Source and original names

Pinned GS ELF: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. It is read as data only.

Original dynamic symbols prove the two packet handler names:

- `KProtocolProcess::C2S_NpcCommandSync(int, unsigned char*, int)` at `0x663bd4`, size307
- `KProtocolProcess::C2S_NpcImmedCommandSync(int, unsigned char*, int)` at `0x663d08`, size198

The queue, admission and consumption helpers do not have exact dynamic method-name symbols. No `KNpc::...` or guessed queue class is fabricated. The managed names all start with `Recovered_`, in namespace `Jianxia2.Server.GS.Actors`. The existing heartbeat module is not modified or referenced.

Compact primary evidence is in [actor-command-contract.json](evidence/actor-command-contract.json). The verifier checks eleven bounded function hashes, 42 reviewed code spans, 22 direct calls, the two exact symbols and the two existing application-length entries. It does not repeat the 71-opcode directory.

## Exact native queue mapping

| Original helper | Observed behavior |
|---|---|
| `0x5da9e8` | Constructor-like helper calls `0x5dab2a`; no whole-slot initialization is observed here |
| `0x5daa0c` | Signed byte count at queue+0x78 greater than4 returns null. Otherwise tail=`(signed head + signed count)%5`, count increments, returns `queue + tail*24` |
| `0x5daa8e` | Signed count<=0 returns null; otherwise returns `queue + head*24`, without consuming |
| `0x5daacc` | On signed count>0, clears the head slot's first DWORD only, advances head, then decrements count |
| `0x5dab2a` | Writes count+0x78=0 and head+0x79=0, no slot writes |
| `0x5dab44` | Increments head byte, reduces modulo5 |
| `0x5d6eda` | Returns sign-extended count byte |

Observed slot offsets are `0,4,8,0xc,0x10,0x14`. Five times24 is0x78, immediately followed by the two cursor bytes. This is not a claim about the total aligned size or full C++ declaration of the embedded object.

For correctly initialized native state, count is0..5 and head0..4. The native signed-byte routines do not reliably reject all corrupt negative counts/heads. They can derive invalid pointers outside that domain. The managed API does not import or emulate those unsafe states.

### Original-order trace

Starting empty with head0:

1. Store A,B,C,D,E into physical slots0,1,2,3,4; count5
2. A sixth store fails, leaving all five unchanged
3. Pop A then B: kind words in slots0/1 become0, their operands remain; head2/count3
4. Store F then G: tail arithmetic chooses slots0 then1
5. Logical order is C,D,E,F,G, not physical order F,G,C,D,E
6. Drain all five: head remains2/count0. Empty Peek/Pop do not reset head
7. Clear explicitly sets head0/count0 but leaves every physical slot word untouched

The tests independently express the original signed multiply-high modulo arithmetic (`0x66666667` for allocation and signed-byte `0x67` for head advancement) for every valid cursor combination, then compare the implementation with a list/physical-slot oracle. FIFO is proved for **storage and removal order**, not business execution order.

## Managed API and NEW safety policies

`Recovered_RawNpcCommand` is an immutable six-int32 value. Offset-based property names avoid guessing coordinate, target, skill or movement semantics.

`Recovered_RawNpcCommandQueue` provides:

- `Recovered_StoreRaw(value)` → StoredLocally or Full
- `Recovered_TryPeekRaw(out value)` → whether a valid pending head was copied
- `Recovered_TryPopRaw(out value)` → whether a pending value was removed, **not whether it executed**
- `Recovered_ClearCursors()` → explicit cursor reset
- `Recovered_CopyPendingRaw()` → owned array, logical FIFO order only
- `Recovered_CopyPhysicalSlotsForInspection()` → owned diagnostic array, including stale inactive slots
- Read-only Count and RawHeadIndex

The adaptations are explicit:

1. **NEW CLR initialization:** fresh managed slots start at zero. The native constructor-like helper proves cursor reset, not zeroing of all slot words
2. **NEW complete-value commit:** the source allocator increments count and returns a writable pointer before six stores occur. The managed method copies the whole value before incrementing count and exposes no reservation/pointer. This is a single-owner operation, not a claim of hardware or cross-thread atomicity
3. **NEW private validated cursors:** public operations require count0..5/head0..4; corrupted states throw before mutation. Even Clear rejects corrupt managed cursors. No raw-state import exists. Tests inject corruption through reflection only
4. **NEW ownership:** records return by value and array snapshots are independent copies. No mutable span, backing array, live slot reference or iterator over mutable storage escapes
5. **NEW caller serialization:** the module is not thread-safe; callers must serialize operations. It does not infer native thread guarantees or install a scheduler

All int32 patterns and arbitrary kinds can be stored as opaque data. In particular, kinds8/9 do **not** automatically clear this queue; that behavior belongs to a separately gated upper admission function. Kind0 is not an empty sentinel when count>0. A stale kind0 slot is not a pending command when count=0. Packet handler rejection of kind0x1a is not silently merged into storage behavior.

Physical inspection deliberately exposes stored residual operands so the native Pop/Clear semantics can be tested. Such residue never appears through empty Peek/Pop or the pending snapshot. A new complete-value store overwrites all six words in the reused slot. Consumers must not feed the inspection array to an executor.

## Upper admission and consumption remain unsupported

Detailed bounded findings: [ADMISSION.md](ADMISSION.md).

The most important consumption order at `0x5af3cc` is:

1. Peek head
2. Call opaque predicate `0x5ae9ee`; false leaves the head queued
3. Copy its24 bytes into active NPC fields starting at `+0x12f0`
4. **Pop the queue**
5. Call opaque predicate `0x5ae43e`; it can still fail after that Pop
6. Additional skill/actor rewriting, validation and later delivery remain outside this module

Thus a successful Pop cannot be an Executed flag or a commitment to execute. Automatically wiring the local queue into the current tick would skip unknown side effects and gates. This slice does not do so.

## Reproduction and isolation

From repository root, using the existing official .NET 8 SDK and Python3:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Only needed in isolated staging without the already merged ELF reader:
# export GS_NETWORK_VERIFIER=/path/to/repository/tools/gs_network/verify_elf.py
python tools/gs_actor_commands/verify_elf.py
python tests/GsFoundation.ActorCommands/test_elf_verifier.py
DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 \
  dotnet run --project tests/GsFoundation.ActorCommands/GsFoundation.ActorCommands.Tests.csproj \
  -p:UseSharedCompilation=false -m:1
```

SDK bin/obj paths are set before SDK imports under root `runtime/gs-foundation/actor-commands`. Tests and their top-level Main are outside server/**. The independent library has only BCL dependencies and no static runtime binding. The parent server project, prior modules and frozen gameplay work are unchanged.

The final source was checked in Debug and Release. Tests cover capacity/full, native wrap order, cursor-only Clear, repeated empty Pop, kind-only clearing, Cartesian int32 boundaries for every field, owned snapshots, inactive-data exclusion, corrupt cursor guards and100,000 random operations against an independent model. Exact run counts are in [validation.txt](evidence/validation.txt). These are self-written local tests plus static integrity tests, not execution of the GS binary or an authenticated network/actor integration test.
