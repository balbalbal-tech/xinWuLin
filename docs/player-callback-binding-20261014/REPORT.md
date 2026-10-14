# Isolated callback member lifecycle and NEW fixed-cohort queue binding

Source study: player-callback-binding-study/REPORT.md, SHA256 0fdcc5efb2736071ac86292adde119082de2ccf67a682ab5117b422a43d3567f. Original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Retained narrow disassembly pins the actual callsites and operations. Only managed code runs in validation.

## Exact member operations

The small source methods use M, which the recovered Player callsites form as P+47120. InitializeAt51eba8 writes DWORD M+40008=0 at51ebb4, then QWORD M+40010=null at51ebc2. It does not clear the large member. StoreOwnerAt51ed0e writes the supplied owner at51ed22, including null, without changing the timer. BindAt51ebd0 calls that setter first, then4d4a8a freshly reads global accepted frame and writes M+40008 at51ec08. A failing frame provider leaves the owner prefix committed and the prior timer intact. No wall clock, rate division or rollback is introduced.

The Player constructor calls Initialize at4d9236. The allocation/reset path calls Bind(M,P) at4daf8a, followed by checker reset4dafa4. These are distinct reached events; this module does not run full Player constructor/reset, automatically issue checker reset, or equate selection/login with construction. The caller supplies the owner rather than the implementation assuming it is always P.

No inspected evidence proves Unselect/disconnect clears M owner. No such operation is added. The old counter-only lifecycle's constructor/cleanup stores are independent: the integration tests deliberately show they do not change M or queues.

## NEW fixed-cohort queue ownership

New_PlayerCallbackQueueLifetime projects explicit queue-construction events onto actual recovered IntrusiveLists objects: one shared global+130a38 dual-sentinel list, and per Player a local+5f70 dual-sentinel list plus a persistent +5fa0 node. Source global constructor4bf2f8 and Player constructor4d91a6/4d91b8 provide the ordering evidence. Only the node's shared KNode base topology is projected, not complete KIndexNode bytes, payload/index, vtable ABI or Player allocation.

The map is sealed once for a fixed cohort. It reuses the previous callback module's injective address/object map. Callbacks share exact node/list objects; two Players enqueue into one global list and a node keeps its identity through migration to its local list. Rebinding M does not reconstruct, detach or drain queues. Missing global construction, zero identities, duplicates and post-seal registration are explicit NEW errors.

NEW conservative opaque-address reservations are Player [P,P+87320) and global [G,G+130a68). They cover this finite profile's used offsets and reject overlap, including different base addresses whose members would alias, and checked arithmetic overflow. These are not source sizeof claims, native allocation validation, real pool membership or arbitrary native pointer safety. Adjacency is permitted. Internal layout offsets remain distinct. External memory is a separate mandatory interface; these guards do not authorize inventing raw storage values.

The existing fresh-only PlayerCohort5f00 private list with maximumNodes0 is not reused as an active queue. Public IntrusiveLists constructors/operations supply the supported reciprocal, non-sentinel, bounded topology domain. Global destructor evidence only shows sentinel vptr cleanup, not pending-save drain or database completion; this module deliberately has no such destructor/disposal claim.

## Scope and remaining integration gates

No Host references, default startup wiring, HP85 output, database consumer, socket lifecycle, timer scheduling or inferred Player visit permission. The old callback and lifetime modules are reused unchanged. Mandatory raw memory/pool/diagnostic/earlier-Player boundaries remain explicit; unknown providers refuse or throw. External caller serialization/non-reentry is required, not supplied by synchronization.

The tests initialize M/queues, run the existing callback wrappers with real list objects, and then show the existing Player lifetime still returns Unavailable when its earlier segment provider is unavailable. Future real visit composition must also carry the Region-sampled visit timestamp and previously resolved NPC consistently; this batch does not modify that API or claim a full real Player tick.

## Tests

Thirty-eight isolated tests cover exact store ordering, zero/null initialization, arbitrary/null owner setter, owner-before-fresh-frame bind, repeated explicit reset, exceptions and committed prefix, unchanged counter, stable sealing, distinct per-Player topology and shared global queue, actual callback enqueue/migration, rebind without drain, lack of inferred Player permission, duplicate/overlap/overflow/zero failures and valid adjacent extents.

Three compiled mutations swap constructor stores, move frame-read before owner-store, and remove range overlap checking. Final Debug/Release runs execute after restoration. Commands/logs/source hashes/PE-PDB closure are retained with TEST_EVIDENCE. This is source-contract managed validation, not original GS execution or live Host certification.
