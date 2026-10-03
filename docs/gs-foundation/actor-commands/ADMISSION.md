# Queued versus immediate command boundary

This is a read-only supplement to the implemented raw FIFO. Every gameplay/actor/attribute/skill function below remains **unsupported as runtime behavior**. No call is replaced by true, a default actor, a default attribute or a fabricated move/skill.

## Packet mappings and required lengths

Both original handlers resolve the supplied player reference through the player registry, then read Player+0x178 and resolve the NPC registry. Null player/NPC skips. They do not create either object or replace the upstream session/entity/arbiter gates.

Queued opcode0x23 at `0x663bd4`:

| Six-word queue value | Packet input |
|---|---|
| Word0 / +0x00 | Zero-extended byte at packet+5, command kind |
| Word1 / +0x04 | int32 packet+6 |
| Word2 / +0x08 | int32 packet+0xa |
| Word3 / +0x0c | int32 packet+0xe; kind2 masks this to low16 |
| Word4 / +0x10 | Kind3 reads int32 packet+0x12, otherwise0; a later opaque admission branch can override it |
| Word5 / +0x14 | Kind3 reads int32 packet+0x16, otherwise0 |

The handler rejects kind0x1a after reading the kind byte. It does **not** revalidate received length. In the player/NPC-present path, reading kind needs at least6 bytes, ordinary nonrejected operands need18, and kind3 needs26. The generic variable application-frame validator alone does not impose those minima. A future bounded packet adapter would need separately marked NEW short-input checks. This slice has no such adapter and consumes no raw packet.

Immediate opcode0x24 at `0x663d08` is fixed18 bytes by the existing application table. It reads the same kind byte and three int32 operands at+6/+0xa/+0xe, sign-extends each operand to64-bit call arguments, and calls `0x5ab1b0` directly with additional zero arguments. It does not enter the queued admission/allocator chain. It is not simply “enqueue then immediately dequeue”.

## `0x5aca52`: upper queued admission and effects

The source sequence, without guessed field names:

1. `NPC+0x1448 & 0x100000` nonzero → exit
2. Call `0x5acce2` with kind plus four operands; zero → exit
3. Read associated player reference from NPC+0x13c using `0x4b9f08`; if that player exists and its mask0x40000 is set, kinds other than8/9 exit
4. Kind2 while raw state NPC+0x140==7 may resolve a skill-like object through `0x5d74f8`, query virtual properties and conditionally replace word4 with NPC+0x1300. Those semantics are not implemented
5. Kind8 or9 calls cursor Clear `0x5dab2a` at `0x5acbe2` **after preceding admission checks**, not inside queue storage
6. Kind2 with opaque state query `0x4d4906(...,0x17)` nonzero calls `0x5bb940` before reserving a slot
7. Reserve at NPC+0x144c using `0x5daa0c`; full/null → exit without the six writes or later bookkeeping
8. Store the six complete DWORDs at `0x5acc3f..0x5acc77`
9. If raw classification helper `0x4b9eee` is nonzero (NPC+0x138 mask0x200), clear NPC+0x1448 bit0x80000
10. Call opaque `0x5cdf62`, then store global logical frame at NPC+0x18e4. Getter `0x4d4a8a` directly reads g_GlobalVariable+0x1c

This function has no recovered source-level boolean success contract; its caller ignores its result. A full queue also does not mean that earlier opaque calls had no effects. The managed storage method only promises no **local queue** mutation on Full, not rollback of this whole native sequence.

## `0x5acce2`: first-level validation map, not a pure predicate implementation

The exact initial order is important:

- Raw state+0x140==5 rejects unless kind9; state6 rejects even kind9
- Then kinds8/9 return1 immediately, before the remaining checks
- If helper0x5d0566 is nonzero, a kind in `{14,15,17,26,28}` (mask0x1402c000 within unsigned0..28) rejects; it can first perform an opaque player notification
- Under the raw NPC classification bit, an existing associated player with mask0x1000 rejects
- Attribute selector0xa8 shifted arithmetically right6 equal to2 rejects all except kinds0x12,5,0xb,0xa
- Attribute selector0xc1 bit8 set rejects all except kinds0x12,0x18,0x19,5,0xb,0xa
- Shifted selector0xa8 equal to1 or3 rejects
- Opaque state query0x14 nonzero rejects unless kind0x15
- Opaque state query0x17 nonzero returns1 only for kind2 or0x17, otherwise0; this occurs before the later per-kind checks
- Kinds6/7 require raw state0 and a nonpositive queue count; the maintained valid queue domain makes that count exactly0

Later kind3 checks depend on current/proposed skill-category queries, attribute/mask combinations, target lookup, NPC template properties and a position helper. A category0x32 path can make notification/statistics calls and then reject. Kind2 checks raw actor-kind/state, skill categories, attributes and a world relation. Other branches eventually return1 after preceding gates. Numeric kinds/categories/masks are left raw; no game action names or default returned values are invented.

In particular, this routine can invoke notifications and other opaque effects. A naïve pure `IsCommandAllowed` replacement would omit source behavior and short-circuit order. Only the storage queue is implemented in this slice.

## Immediate entry has different checks and side-effect timing

The bounded prefix of `0x5ab1b0`:

1. NPC+0x1448 mask0x4000000 rejects (different from queued entry mask0x100000)
2. Opaque query0x14 rejects when nonzero
3. Raw state5/6 normally rejects; only kind0xd with a nonzero additional flag can pass that branch. The inspected client immediate handler supplies that flag as0
4. It writes the logical-frame stamp to NPC+0x18e4 and calls `0x5cdf62` **before** the later command switch/business work
5. The rest of the immediate operation dispatches by command kind and invokes unrestored behavior

No immediate executor is implemented. This prefix is enough to show that immediate and queued routes do not share one interchangeable bool-admission wrapper or identical mutation timing.

## Consumption is not execution

At consumer `0x5af3cc`, `0x5af3e6` peeks queue head. Opaque `0x5ae9ee` runs before removal. If it permits progress, the source copies24 bytes into NPC+0x12f0, pops at `0x5af456`, copies working state again, then calls `0x5ae43e` at `0x5af494`. That second predicate can reject **after Pop**.

Further rewriting and skill queries can occur before eventual command delivery through `0x64935a` at `0x5afa98` or `0x5afb01`. These are observed call boundaries, not a recovered game executor. No guarantee of execution, retransmission, one-command-per-frame behavior or rollback follows from a removed queue entry. The already recovered heartbeat entry continues to stop before these unrestored effects.
