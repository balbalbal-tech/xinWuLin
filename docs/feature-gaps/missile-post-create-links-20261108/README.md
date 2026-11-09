# Post-create notification and caster associations

Source gs5988037fa7f800370581c30c23d3b12a37655a9c. SOURCE_PINS.json verifies four complete FDEs/1509bytes against the original pinned ELF, FDE bounds and PT_LOAD mappings. Existing64ae3e evidence is reused. No original execution, no Host integration, no frozen implementation edits.

## Creation order and the phase-zero notification skip

6a4a92's template20==1 tail calls64ae3e(slot2C), then if the previously captured associated player is nonnull64b370(player,slot28), then6b5190(caster+14D8,live slot2C). This happens after e23b26 wrote slot8C=0. These are sequential distinct calls, not a single world-registration transaction.

64ae3e first rejects index<=0, resolves the current stride120 pool storage, and reads8C. It only continues for phases1,2,3. Therefore with the same unchanged slot just reset to zero, this immediate creation call exits before skill lookup or packet production. This is conditional on the actual same slot state, not permission to skip all future64ae3e calls.

For accepted phases it additionally requires slot30's skill pointer. The original body constructs a21byte message beginning2B and phase lowbyte, uses current level/skill ID, association lookup658fa2, position conversion5d7ab4 and slot50. It traverses the current and eight neighboring regions and filters recipients before calling global130B20. Those recipient/range dependencies are not closed here. There is no region membership insertion or8C write in64ae3e; its name must not be interpreted as activation.

## 64b370: four-byte player message, not object registration

Input is captured player plus an integer supplied by caller as slot28 (written earlier from skill74). First4e3452 must return an NPC; player2FC must be nonnegative and global130B20 send callback nonnull.

Construct exactly four bytes:
- byte0=76h
- bytes1..2=lowWORD(input integer)
- byte3=lowBYTE(695b54(manager,4b9eca(resolvedNPC),input integer))

Then re-read send callback and player2FC and invoke callback(connection,packet,4). No sending result is checked. 695b54 is a live dependency; don't substitute a constant or interpret byte3 as success without its body. Do not describe this packet as successful transport or client display merely because the callback was invoked.

## 6b5190: skill-ID keyed caster-side container

Caller supplies caster+14D8. The function gets pool storage, selects stride120 index, captures slot30. Null skill returns. Otherwise skill vslot10(selector0) supplies a key;4f50d2(this+2E0,&key) obtains a nested container, then4f5058(container,&input index) modifies it. This does not write world-region membership and does not send a packet.

The exact key is this virtual query's result, not the template number or current NPC index. The nested insertion's duplicate semantics and ownership/release requirements remain explicit callees until separately verified. No implicit 'unique set' or 'append always succeeds' assumption is included.

## 6b5524: additional mapped key linkage for type1C

6a4a92 separately checks nonnull slot30 and vslot10(selector4)==1C, resolves slot4C NPC, then invokes6b5524(resolvedNPC+14D8,live slot2C). This branch is not restricted to template20==1.

6b5524 rejects negative index only (zero is not rejected), selects the slot and invokes slot30's vslot10(selector0), without its own null check. It calls5d739c(manager,key); only a positive result continues.623eee constructs a pair of that result and index, then6bbac0(this+310,&pair) inserts it. Do not confuse this mapped key with the2E0 container's raw selector0 key. Mapping, duplicate handling and reciprocal cleanup still require their actual sources.

## Integration consequence

World membership/activity were committed earlier in6954a6. The post-create tail combines a phase-gated broadcast, a separate player message and two different caster association structures. None is a substitute for actual missile update/collision. To connect a live finite owner safely, both association teardown and actual phase producers must be known. Resource-cost branches, damage, death and experience remain separate dependencies, not inferred from these notification calls.
