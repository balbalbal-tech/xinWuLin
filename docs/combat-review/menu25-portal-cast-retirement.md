# Pending root retirement at portal publication

## Gap

The existing portal proposal persisted only the destination map/position. Generic selection retirement deleted the in-memory Tumo session while its last durable receipt remained pending. Until a replacement scope became ready and its normal tick cancelled that receipt, the departed root could continue blocking NPC replacement. Disconnect during destination loading prolonged that window. Explicit socket departure already has an independent retirement path; this change does not replace it.

## Change

PrepareMobilePortal now stages cancellation of the exact last pending receipt in the same cloned proposal before changing map binding. It publishes the resulting cast ledger alongside destination/player/metric revisions. The server's existing selection/lease/whole-save fence additionally pins the captured cast ledger, session, lease, sequence, target creation and root world epoch. Cold-loaded pending receipts with no live cast are cancelled, never resumed or rebound to a target.

Abandoning or rejecting the proposal leaves the live source map and receipt unchanged. Once the existing atomic save is authoritative, its snapshot includes the cancelled root even if subsequent runtime publication fails. No nested store transaction or extra damage, refund, packet, timer, AI, cooldown change, or source-formula change is added. The cancellation timestamp cannot precede already committed lifecycle timestamps if wall time moved backwards.

## Regression and limits

MobilePortalCastRetirement takes local synthetic/copied test-save JSON paths as command-line inputs. Fixtures are not bundled or written; it operates on deserialized state and an uninitialized store, without starting a server, socket, original GS executable or disk writer. It tests abandoned preparation, exact retained receipt fields, combined revisions, publication/proposal equality, deserialized terminal status and subsequent-transfer idempotence. This is a store proposal/publication regression, not live portal transport, durable filesystem fault injection, owner-race integration or original-client acceptance. The host gate/fingerprint/cast-identity fence is inspected in production source, not race-injected by this probe.
