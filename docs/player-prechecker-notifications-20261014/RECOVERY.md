# Pre-checker native notification bodies and finite binding

## Scope and source

This candidate recovers the complete `64f77a` (100 bytes) and `64926e` (126 bytes)
bodies. It adds a thin NEW binding to the already frozen three-segment runner;
the runner, task setter/storage, queue, leaves, runtime helpers, Lifetime and
checker dependencies are unchanged. The two bodies close four previously
mandatory notification call sites, while the actual native sender remains a
mandatory synchronous external boundary. Three other direct business functions,
three separate date functions and the remaining Lifetime boundaries are still
mandatory. There is no Host, real transport, database fill or mobile adapter.

The source study REPORT SHA256 is
`3ce6fd3cffad9eb03ac1dae2b11bc00cb94a8ae4e5746fd82eddcc1a146dc359` and its PINS SHA256
is `185f8b516c81e63c3f2cf0e384cc4901d7c02f952b38f793b0910a73914294e9`.
Seven complete windows total1,054 ELF bytes: the two full FDE functions, four
caller windows and the already proved raw24 producer prefix. `SOURCE_PINS.json`
and the retained study verify exact instruction continuity and original ELF
bytes. Original GS is never executed.

## Exact body behavior

`Notify64f77a(sourceThis, capturedLink, subtype, capturedValue)` initializes six
packed bytes: native opcode32, subtype low8, then raw32 value little-endian. It
reads no Player, time or frame. The captured link is passed as its raw signed32
representation, including negative values. The body does not use sourceThis.

`Status64926e(sourceThis, player)` initializes thirteen packed bytes: native opcode8d,
then raw32 fields P+6838, P+683c and P+6840, read once each in that order and written
little-endian. These are raw Player fields before the task member; no business
names, shared task-slot aliases, units or full initialization are invented.

Both bodies construct the payload before probing
`Read64(Read64(global GOT)+0x130b20)`. An observed first sender zero is a source
normal return. Missing storage throws and is never converted into zero. If the
first pointer is nonzero, a second fresh global GOT and sender pointer determine
the invocation target. The second pointer is not checked for zero by the body.
It is passed to the mandatory native sender interface, whose implementation must
reject an unavailable target rather than silently succeed or skip it.

Status reads its final P+2fc recipient only after the second sender has been
captured, including when that captured sender is zero. Thus an unknown recipient
fails before an attempted Invoke0. There is no negative-link or Player-null guard.
On a first-zero skip the recipient is not read, but all payload fields already
have been read. Later field changes cannot rebuild already captured bytes.

All transmitted bytes are initialized; there is no extra padding, length prefix,
queue, retry, return-permission bool, exception suppression or rollback. Packet
spans are borrowed only for the synchronous call. Checked opaque-address formation
is an explicit NEW managed safety limit; truncation and raw payload values are
not checked/saturated.

## Shared composition and preserved callers

`New_PlayerPreCheckerNotificationComposition` requires the same concrete
`New_PlayerSegmentMemory` used by the finite task/config binding and exposes it
as `Memory`. It internally constructs the real frozen segment runner and a private
`IExternal_PlayerSegmentCalls` adapter. The adapter routes its two notification
methods through the recovered bodies and forwards the remaining three business
functions to an explicit mandatory provider. The same existing
`IExternal_PlayerTaskNativeSender` instance is used by task0x50 and these PC32/8d
calls; no second sender framework is introduced. The existing callback-memory and
native-sender interfaces are reused unchanged.

The frozen runner still performs its original fresh GF GOT+2950 argument reads,
even though each new body's this argument is unused. It keeps all four call sites
and their source ordering:

- Daily32 subtype22/value0 returns before latch clear and global counter increment.
  A normal first-zero skip allows those following stores. A sender exception stops
  before them and preserves the existing latch/counter prefix.
- Periodic32 subtype46 uses the caller-captured raw global24 value, after the
  original frame gate and raw→link→GF preparation. It does not resample or convert
  a clock. A failing send stops before the local queue consumer.
- Date8d is called after both actual task setters and their synchronous effects.
  It reads then-current Player fields rather than fabricating zeros from a task
  reset. Normal setter0 remains ignored by the caller.
- Periodic8d follows the actual captured Taska25+5 direct P+683c store, even after
  setter0 or callback mutation of the task slot. Both date and periodic paths may
  execute in one visit and produce independently sampled packets. They are not
  merged or deduplicated. Reached native task0x50 sends precede these later8d calls.

The binding does not change saved P/T/NPC context, date's localtime→buffer clear→
day/month/year→snprintf→atoi chain, queue effects, outer Lifetime gates, counter
retirement or fresh checker resolution. Synthetic tests reach the genuine checker
slot8 through its real drain; no success-only checker replacement is provided.

## Protocol boundary

These are native-PC payloads only. The retained bounded comparison pins eleven
mobile files and shows no proved mapping for these two native messages. Mobile
PONG uses signed64 milliseconds, whereas global24 is a sampled epoch-seconds low32
value; a cast or multiplication cannot supply the missing high bits or correct
protocol semantics. Mobile numeric0x32 and0x8d also name different client-to-server
operations. This candidate neither remaps opcodes nor claims mobile delivery.
The actual native sender/session identity and recipient lifetime remain external.

## Validation and evidence closure

The harness uses a strict per-byte-known fixture and the real frozen components.
It covers complete payloads, upper subtype-bit truncation, independent raw32 lanes,
ordered field reads before first-zero skip, fresh second global/sender identity,
second-zero invocation and late-recipient failure, negative links, captured payload
stability, unused this without losing caller GF reads, all four real call sites,
paired status sampling, task0x50-before8d ordering and committed-prefix exceptions.
Synthetic initialized bytes, lists and explicit empty mission observations are
fixture inputs, never claims about live production state.

Final Debug and Release each pass63 named cases with zero failures, warnings or
build errors. All24 directed compiled semantic mutations fail their specified
assertion. The actual44 DLL/PDB bindings and161 unique document checksums match;
52 explicit final inputs remain unchanged, and46 existing dependency files match
official main3599f769c48213f330d23ccea0ca237a9d0b8bf2 bytes and Git blobs. Both
build servers report successful shutdown. One case checks256 values in each of
four raw32 byte lanes; another checks32 independent bit positions across all three
status fields. Neither is a claim to enumerate all2^32 values or live scenarios.

Final Debug/Release results, compiled semantic mutations, source/project inputs,
actual retained DLL/PDB identities, portable PDB document checksums and fixed-main
readback records are retained alongside this report. Subtype/raw-byte loops are
arithmetic/layout coverage within named tests, not independent live scenarios.
`FROZEN_INPUTS_UNCHANGED.json` proves the prior63/102/78/80/150 overlays remain
unchanged. Publication and independent review remain separate from author sealing.
