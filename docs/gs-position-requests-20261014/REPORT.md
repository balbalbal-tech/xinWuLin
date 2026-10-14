# PC Sync_Require and QueryPlayerPos: bounded registration closure

2026-10-14. Static file-byte analysis only. No old GS execution, loading or emulation; no Git or SDK; no implementation edits.

Source: `/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf`
SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
`EVIDENCE.json` pins each small function, FDE boundary, file offset and extracted byte hash; full-function ASM was checked byte-for-byte against the ELF. Constructor registration is represented by two instruction-aligned slices. Total selected code is under 5 KB. Existing large disassembly was searched solely for navigation, not regenerated.

## Result

The previously unresolved Sync_Require path now has a concrete registered class and both virtual targets: key 1 → NVNHall; per-owner listener → NVNSyncListener, whose receive callback is empty; hall receive callback → f443c8, an eight-entry NVN room/hall operation dispatcher. This is useful positive evidence for narrowing that suspected position-report input. It does not establish a historical client-position correction policy.

The other named position candidate, C2S_QueryPlayerPos, is a target-player-name query. Its local-success branch replies with service-authoritative map/X/Y using PC opcode 8Bh. It does not read a client P/D report, compare owner drift, or relocate the owner. Script names `CanQueryTargetPlayerPos`, `QueryTargetPlayerPos`, and `\\script\\global\\auto_move.lua` provide direct semantic corroboration.

No client/server discrepancy threshold, report cadence, refusal correction, or mobile49/mobile64 producer has been established. Keep those unknown. Do not substitute the PC8Bh target-query reply for a mobile owner correction.

## 1. Fixed registration → outer dispatch

- Constructor663124 loads GOT1e8a568 at663969, stores it at this+660h, and zeros this+668h. Relocation names `KProtocolProcess::C2S_Sync_Require(int,unsigned char*,int)` at66be72. Therefore opcode66h is this entry (16-byte member-function-pointer entries).
- Likewise663840 loads GOT1e8c068 and stores at this+5f0h, zero adjustment at+5f8h. Relocation names C2S_QueryPlayerPos66b948. Therefore opcode5Fh is this entry.
- Dispatcher663a7a checks non-null packet and opcode20h..73h, indexes opcode×16 at663b0b, skips null handler, and has an additional call10c8250 gate before invoking the member pointer at663bc8. The gate's business meaning is not asserted here. Both selected handlers are direct member pointers with zero adjustment. No claim of complete upstream length/state validation is made.

## 2. Sync registry and listener identity

-66be72 resolves player via4d4f3c using the connection-supplied player index. Packet DWORD+6 goes to c3aa1c, which looks up `SyncSysManager::syncs` (GOT1e8ac30).
- Registry insertion c3a95a writes map[key]=object atc3a983. Searching pre-existing complete static disassembly for direct calls, with each E8 rechecked against source bytes, found one: f44ed4.
- f44e6c looks up key1. If absent, it allocates39a68h bytes, calls f43d44, and inserts key1→object atf44ed4. f43d67 loads GOT1e8b920; relocation identifies vtable NVNHall1c26440. Constructor sets vptr to1c26450 (Itanium header+10h).
- A concrete listener population path is f440e2: f4413e constructs a 18h-byte NVNSyncListener with player and type1, thenf4415d calls c3a894(hall,listener,-1). f4af02 gets player identity from4b9eca, base constructorf4ad86 stores it at listener+0c, and derived constructor installs vptr1c26410 through GOT1e8e498 (relocation names NVNSyncListener).
- c3a894 inserts listener into hall+18 collection throughc3ad38. c3a90c callsc3aee6, which iterates that collection and compares listener+0c against the lookup argument.66bee5 supplies the same player identity via4b9eca. Thus the selected listener is constrained to resolved-player identity, not an arbitrary ID read from packet payload.

Coverage qualification: one observed direct registry insertion site is not proof against indirect calls, alias writes, or later dynamically introduced classes. Only the concrete key1 state above is closed.

## 3. Two virtual receive stages

C2S_Sync_Require66be72 forwards subtype=DWORD(packet+0a), data=packet+0e, and the original input length argument (not visibly reduced by0e in this handler).

1.66bf33 calls listener vptr+18h. NVNSyncListener address-point1c26410 gives slot at1c26428 = f44f52. This whole function only saves arguments and returns. It does not consume coordinates, mutate movement or send a response.
2.66bf63 calls system vptr+28h with resolved player, subtype, payload, length. NVNHall address-point1c26450 gives slot1c26478 = f443c8.

f443c8 checks unsigned subtype<=7 and indexes relative table1578868:

| Subtype | Branch | Direct observed behavior |
|---|---|---|
|0|f4485e|return|
|1|f44436|membership gate; reads task0d7bh into payload+40h; callsf43f36; indexes embedded NVNRoom by payload DWORD0; joins viaf430a0; marks task0d7dh; references string jiaochang_chuangjian|
|2|f44543|passes player/payload to f44888|
|3|f44565|finds player's room index, requires room+bc==1, finds member, callsf43894(room,player,1)|
|4|f445f3|callsf44c0a(hall,player)|
|5|f4460e|callsf441d2(hall,player)|
|6|f44629|finds room, gathers up to20 hall entries with zero room assignment, passes list to f44868|
|7|f44751|payload DWORD0 indexes 3Ch-stride room records; player membership/role checks; resolves selected player through4d4f3c then callsf44c0a|

These are directly observed structural descriptions, not invented business names or a complete audit of every descendant. No direct position getter, XY delta comparison, relocation primitive or movement-command builder occurs in f443c8 itself. Descendant semantics beyond shown room/membership structures are not all closed. The room's own vptr+28h isf4aee8, but rooms are not the object inserted into global key1 at the proved insertion site; do not swap these virtual targets.

NVNSyncListener's separate vptr+10h callbackf44ee8 sends sync data via652420 to listener.player+2fc; that builder uses PC99h and a generic sync record. This send callback is distinct from the empty receive callback. It does not establish a position endpoint or a successful relocation.

## 4. Target-player location query and response

C2S_QueryPlayerPos66b948 resolves requester's player. It gates on6240be(player+871e0), which requires an attached player/NPC and invokes CanQueryTargetPlayerPos from auto_move.lua, including a test of NPC+1110. Without the script source, do not rename this field or claim its full permission rules.

On acceptance, packet+1 is passed as target string to62416a. The nonempty path invokes QueryTargetPlayerPos, then4ce632(global+28,targetString). On local target found it resolves NPC via4e3452, reads NPC+70 map value, and calls5ffc8a for authoritative X/Y.62426f→6242a2→6516c4 sends to requester's player.link+2fc.

Builder6516c4:
- byte0=8Bh
- name at+1, bounded copy32 bytes and explicit NUL at+20h
- DWORD+21h=map, DWORD+25h=X, DWORD+29h=Y
- length2Dh (45), destination=requester's link, global transport callback
- rejects negative link, null target name, or missing transport callback; no transport-result validation

Empty target supplies map/X/Y=-1 to response path. Target absent from local lookup calls651630 instead; that cross-component branch is not closed here and must not be described as a confirmed failed query or delivered position. Null target-NPC returns without reply in the inspected function. A send attempt is not delivery confirmation.

## Reconstruction consequences and stopping boundary

- No evidence justifies turning repeated/mobile position reports into trusted authority, granting PC immediate14 equivalence, or synthesizing mobile49/64 on refusal.
- Treat8Bh as a target query response only if a separate adapter requirement exists; it is not an ordinary movement correction packet.
- Sync_Require is no longer wholly opaque: key1 and both virtual callbacks are closed. Other keys/dynamic writes and all NVN descendants remain bounded gaps, so global absence of position correction is not claimed.
- This study intentionally stops at strong registration/dispatch/handler and response-builder evidence; no speculative correction implementation was made.
