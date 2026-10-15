# Native queued walk type-5 boundary

Static evidence only, original GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. ELF was never executed. No production files changed and no SDK build needed.

## Classification producer

The current mobile finite profile explicitly writes NPC+15C=1 in New_MobileUnpublishedInitialization.cs, beside +138=0x200 and +13C=PlayerIndex. The source fresh initializer 5A99F9 writes +15C=0. Native AddPlayer path 4CB2F2 allocates a Player through g_GlobalVariable+12A9E0 (4CB325 ->4D52D2), handles allocation/NPC failure, invokes 5FFC3E with 0x200/1, then explicitly writes NPC+15C=5 at4CB491. A second direct literal5 writer is51FEF7. These are classification producers, not Action140 changes. The literal-write scan is a direct-site scan, not an alias proof. Player owner/flag presence alone does not authorize changing the finite profile's classification to5.

## Exact command operand

5ACA52 retains r8d at[rbp-48], forwards it unchanged to5ACCE2, and writes it to FIFO command+0C at5ACC63. 5ACCE2 retains r8d at[rbp-78]. After the skill/A8/1448 guards, a second NPC+15C read bypasses this tail unless5. At5AD3B1 the tail reads [rbp-78], zero-extends AX toECX, rejects negative signed NPC+74, indexes g_SubWorldSet's array with NPC+74*0xC70, and compares the unsigned low16 command operand with the full DWORD World+10 (5AD3D5). The World field is not truncated to16.

Direct ordinary internal walk producer566DF7 passes NPC+70 as r8d (566DC2/566DEC). Other direct callers include5673A7/59BCEB/5A2A30. Producer5B68C4 passes (attribute result <<16)+sourceNPC+70 (5B6872..81), consistent with the independent highWORD speed operand. The native network producer is separately closed below; these internal NPC+70 producers must not be substituted for that packet path.

## Three distinct World values

World+8 is the array slot. Normal loader6DA5A6 accepts map ID in edx, stores the same value in World+C at6DA5DB and World+10 at6DA5EB. These values coincide on this loader path only.

Dynamic loader6E7C5A allocates a dynamic key, calls6DAD9C with its original map argument at6E7D51..5A; 6DADF7 stores that argument into World+10. On success6E7D82/88 writes World+C=allocatedKey+0x10000. Thus World+C is a distinct dynamic-world identifier while World+10 retains the base/template map argument. A session WorldId or slot cannot replace the guard field generally. This also refines prior documentation loosely calling World+C simply map ID.

## Current input gap and smallest honest next step

The mobile47 codec has SpeedEpoch, Position, Direction, Target, KeepDistance, PathIndex and points. It has no native packed map/speed operand. NewMobileMetricHeartbeat constructs raw FIFO(kind, tokenLow, tokenHigh, 0, METR, 1); +0C is explicitly0 and checked as0 when validating/popping. The current supported mobile root classification is1, so native type5 map-tail is not entered. Enabling type5 would require more than changing one constant.

No production widening is justified by this study. The next minimal prerequisite is a real loaded-world owner projection that separately preserves array slot, World+C identity and World+10 template map from the actual load path, followed by an explicit mobile-to-native conversion policy for the absent queued command lowWORD value (the native PC network source is now closed below). A scoped ordinary static-map adapter could eventually use the verified6DA5A6 equality, but that is not evidence for dynamic maps, not a complete native Player initializer, and not an original mobile47 wire field. Keep current type5 rejection until those inputs and Player-profile producers are bound together; never use the queue token or silently manufacture a packet operand.

Evidence: player-type-producer.asm; direct-15c-writers.asm; admission-and-tail.asm; world-load.asm; alternate-world-loader.asm; internal-walk-producer.asm; packed-walk-producer.asm; command-callers.asm. Some snippets intentionally start/end inside larger functions; only specified instruction ranges are conclusions. Existing source snapshot references are queued-walk-catalog-next/source, plus world-slot-allocation-next/overlay/docs/world-slot-allocation/NOTE.md. Catalog batch remains frozen/published separately.


## Follow-on: registered PC network source closed

Constructor663124 loads GOT1E897E0 at66314A, stores member-function entry this+230 at663151, and zero adjustment this+238 at66315C. ELF relocation names C2S_NpcCommandSync at663BD4. Therefore PC opcode0x23 selects this handler. Dispatcher663A7A checks opcode bounds and other gates, indexes opcode*16, and invokes the selected member pointer at663BC8. Its generic dispatch has virtual/nonvirtual member handling; this registered target is the direct, even-address member pointer663BD4 with adjustment0. There is no intervening movement virtual callback on this selected edge.

Complete handler663BD4..663D06 resolves Player via supplied Player index using4D4F3C, then NPC via Player+178 using4BB42E. It rejects command0x1A. Packet BYTE+5 is kind, DWORD+6/+A are first two operands. It reads DWORD packet+0E at663C62; kind2 specifically masks it with0xFFFF at663CAB and retains that value at[rbp-1C]. At663CD0->663CF0 this value becomes r8d, and663CF8 directly calls5ACA52. For kind2, r9d and the sixth FIFO operand are zero; packet+12/+16 are read only for kind3. The queued prefix forwards r8d unmodified to admission and stores it as command+0C. Thus on the registered PC network kind2 path the map operand is packet+0E lowWORD, with highWORD forcibly zero. It is NOT filled from current NPC+70 in this handler. Actor resolution does not overwrite the operand.

Existing pinned ingress-stage evidence places this after outer4536E0 ->48645E ->486894 ->674FC0 ->64863A ->663A7A. This follow-on directly verifies constructor registration, dispatcher and entire selected command handler; it reuses that separately recorded upstream chain rather than claiming a new full socket/length/security audit. The mapped NPC may be controlled through Player+178; no arbitrary mobile GUID supplies it.

Added evidence: native-network-command.asm, network-registration.asm, network-registration-reloc.txt, network-dispatch.asm. Compare prior gs-owner-correction-publication/overlay/docs/gs-owner-corrections-20261014/REPORT.md, already independently recording this path.

Consequence: absence of a mobile47 map operand is not proof that a NEW conversion policy is impossible, but copying currentNPC+70 would be a deliberate adaptation of an internal-command producer, not the original PC network rule. No production change is justified as source-equivalent on this evidence alone. Native type5 initialization and actual World+10 remain additional independent prerequisites.

## Follow-on: client-visible classification audit and minimal correction

The direct nearby +15C/compare5 candidate scan is retained in direct-kind5-readers.asm. It is navigation evidence only: some nearby compares consume another helper's return, so candidates are not automatically classified as kind tests. It is not a whole-program alias/callgraph proof.

The full NPC network builder6495A0 directly serializes low byte NPC+15C at6498C9/CF. Its known kind-dependent extensions shown in that builder test13/7, not Player5. The original mobile client has separate Hero/Player create bodies; BusinessServer.MobileBootstrap builds HeroCreateBody explicitly. Changing the managed NPC kind or forcing PC enum5 into mobile object types is not justified.

For the currently enabled ordinary movement notifications, source dispatch5AF9E6 calls4B9EEE to inspect +138&0x200,5AF9FF resolves Player via5FFB94, and5AFA17..30 suppresses when Player+5B20 equals source UID. The non-suppressed path5AFA98 calls64935A; the non-Player path5AFB01 also calls64935A. There is no +15C dependency on this source notification split. Source sample64A1AE likewise uses Player flag for its death/action qualification; its +15C budget distinction at64A606 is type6 (1024 versus100), not1 versus5. Region migration distinguishes4 versus primary-list types. Thus the existing kind1+Player-flag profile does not alone explain lost ordinary movement broadcasts.

A small real semantic mismatch was found in the adapter entry VisitPlayerCommandReceivers: it required SourceTypeAt15C==1 to qualify a Player notification. This was a NEW narrow profile assumption, not the native Player predicate. The paired correction in player-notification-flags-next keeps profile kinds unchanged and instead requires the actual event-snapshot held Flags138&0x200. Existing actual Player resolution and5B20 suppression in WalkDispatcher remain unchanged. CaptureMetricCore already constructs the callback snapshot at established-event source point before the action callback; it now includes a direct known DWORD held-root +138 observation. Host passes that existing snapshot value to the receiver entry. The entry never invokes subject.ReadState or CaptureMetric, avoiding busy-authority reentry and stale visit-start caching. This is a correction of classification at the notification adapter, not type5 walk support or a complete native Player initialization.

Three production preimages were retrieved through the connector and compared byte-for-byte against fixed xinWuLin7a8a7fe47a62cf6932e4a52803794c4362eedf8c. The independent scratch build contains those complete preimages plus this minimal diff. Focused results and final manifest are in the code batch, not inferred from static analysis.
