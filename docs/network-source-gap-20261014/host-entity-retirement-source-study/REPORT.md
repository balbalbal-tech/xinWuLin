# Host83 retirement: bounded source review

## Result

No new production wrapper is justified by the current fixed-Creature83 path. Its recipient-selection and exact-ticket writer fences already exist. The missing larger capability is a source-qualified ordinary observer create/remove lifecycle, which cannot be implemented honestly from the presently unknown full82 data. Do not broaden entity limits or emit owner83 as a substitute for map transition.

After checking the existing common-writer regression, no additional83-only test scope is justified either. The current path already has producer-specific recipient tests and shared actor-bound writer-fence coverage.

## Current Host scope and triggers

Inspected frozen player-host-backing-candidate/source, publication133 manifesta36bc7b883aa46f404920f40e8589f31f33f63dd720616047176f88a7e8b99e0. This review does not execute it. Relevant files are pinned separately.

BusinessServer.MobileBootstrap.cs392–400 is the actual83 producer: RetireMobileBootstrapObject acquires _gate, returns if options absent or global _mobileStaticRetired already true, marks that global flag, then visits peers. Only MobileAuthority(peer) plus MobileWorld.CreatureKnown recipients receive83 for the configured fixed CreatureSpawnId/type10; their known bit is cleared. It does not send83 for the player's own Hero. Every selected observer may see the same fixed NPC, including the selected player as an observer of that NPC; that is distinct from deleting its Hero.

There is no per-distance ordinary-AOI exit, arbitrary player disappearance, object respawn or cross-world producer here. PublishMobileSample366–381 sends the restricted fixedCreature82 only when the global retired flag is false and the recipient does not already know it. Retirement permanently suppresses later sample recreation for this Host lifetime. Consequently current code does not create a same-GUID new Creature generation after this retirement.

RetireMobileSelection325–334 revokes the Player lease, retires runtime, removes the sample subject, detaches the receiver, then clears peer.MobileWorld. It deliberately does not remove the shared Creature from other observers. BusinessServer.Unselect531–548 invokes that retirement and revokes actor-publication authority before clearing selected identity. Its callers cover disconnect/finally278, authentication replacement483/490, reselection505–506, Logout329 and CharacterLeave339. The current mobile Host has no server-directed map-transfer implementation; do not label Unselect as the universal map-change primitive.

Existing MobileBootstrapHost tests54–70 already establish: two receivers know the same fixedCreature but not each other's Players; one receiver leaving leaves the other's Creature intact and emits no removal to that observer; explicit fixture retirement removes only the named Creature; later sampling does not recreate it. Thus a new wrapper duplicating those semantics adds no capability.

## Enqueue and write-time fences already present

The83 fixture producer executes synchronously under _gate and checks current MobileAuthority/current selection. SendMobile383–388 forwards through Peer.Enqueue rather than bypassing the real outbox.

BusinessServer.cs682–704 checks close/recovery/travel/profile state and, under _sendGate, captures an exact selection stamp and ticket for actor-bound packets.83 is not in the connection-only whitelist625–626, so it is actor-bound. WriteLoop714–741 rechecks the stamp, exact ticket, revocation and expiry at the synchronized write-start boundary. RevokeQuest283PublicationAuthority619–623 changes that same stamp under the same send gate. Already-started network writes cannot be recalled; not-yet-started old-selection83 is fenced.

MobilePlayerBinding84–102 separately validates Host/Peer/selection identity, selection epoch, character generation, link slot, runtime and native Player lifetime;122–130 offers an existing lease-bound packet enqueue API for future qualified producers. The explicit fixture83 does not call this API, whereas its metric82 sample path374–377 does. That difference alone does not prove a current exploit or missing fence: fixture83 captures no delayed old lease/event, uses the host gate, and goes through the existing selection/ticket writer boundary. Future asynchronous source events must capture an exact lifetime at creation and use the existing lease API; resolving a delayed event by current numeric link/GUID would be unsafe.

The existing writer stamp is selection authority, not an arbitrary per-object creation generation. This distinction matters when a future source-qualified same-selection respawn becomes supported. It is not a reason to invent that unsupported producer now.

## Original GS comparison

Only static existing instruction evidence was read. ELF identity is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf; source studies retain complete-function ranges and byte pins.

-4ca324 valid-location+notify branch constructs PC0x29 at4ca3a6, calls AOI64844a at4ca3dd, then object unlink6cf0d2 at4ca41f. The notify0 branch skips more than emission; do not replace the whole function with an unconditional remove.
-Player release wrapper4ca520 detaches its receiver before final4ca7df→4ca324 in the already-pinned release study. Owner exclusion there follows that lifecycle ordering, not a universal remove-packet rule.
-Successful cross-world6406da constructs old-AOI0x29 and calls64844a at640c21 before committed location writes640c41 and before receiver detach640e48/new attach640e7e. The owner can still be linked at the old AOI point.
-64844a current/neighbor traversal and6d1478 qualification do not provide a per-observer known set.6d1502–6d152b admits normal nonnegative-link/nonflag4 recipients OR the subject itself, so self may be eligible; budgets/filtering mean this is not a promise that every recipient receives a packet.

PC0x29 is a nine-byte builder with only opcode+32-bit ID initialized in the checked path. It is not byte-equivalent to mobile83. Current fixed-Creature observers, source PC self-inclusive intents and ordinary player observers are different scopes. No new PC→mobile producer mapping is licensed by their shared concept of removal.

## Fixed jian2Code83 consumer hazard

Fixed28a9d045635b830e32b03ef55364de13c1c4f6d8 GameSessionHandler971–975 reads GUID and calls AppGame.DeleteGameObject. AppGame940–950 resolves, unregisters, unloads and destroys the object. GetLocatableController1347–1361 uses the object dictionary, then explicitly falls back to Hero.Controller for a matching Hero GUID. An owner83 can therefore destroy Hero; it is not an interchangeable43/44 transition signal.

The packet has no creation generation. After a same-GUID82 recreation, an indistinguishable delayed83 addresses the current object. Local Entry/CreationIdentity protects asynchronous view completion but cannot classify such already-serialized wire bytes. The current Host's one-shot fixedCreature retirement does not produce this recreate sequence; future support requires source-qualified object generation and ordered outbox materialization, not an invented wire epoch.

## Existing common-channel regression is sufficient for this question

MobileBootstrapHost/Program.cs77–97 already holds an actual binary Hero82 at BeforeOutboundWriteForTest, resumes the same exact ticket on a different connection, revokes it through real Logout, releases the blocked frame and verifies it cannot start. Lines54–70 independently exercise fixture-specific83 recipient behavior and no-recreation policy.

82 and83 both take the same actorBound selection-stamp/exact-ticket path: neither belongs to ConnectionOnlyReply; the writer treats the payload as opaque bytes and has no83-specific branch after admission. MobilePlayerBacking/Program.cs86–97 additionally tests old sender leases after leave, same-Peer reselection and numeric-link reuse by a different Peer; this is lease/admission evidence, not falsely described as a queued83 runtime test.

No83-specific delayed producer, source-GUID reuse or respawn race was found in the synchronous one-shot fixture. Therefore do not mechanically duplicate the existing writer test for the83 opcode or add a new wrapper. This conclusion is limited to the inspected current path; it does not assert that every hypothetical future observer generation is covered. The ordinary observer/full82 mapping remains unsupported and requires real source evidence before new implementation.

No SDK, original-GS execution/emulation, Git operation or frozen candidate edit was performed. No claim is made that full ordinary AOI leave, cross-world producer or all82 fields have been recovered.
