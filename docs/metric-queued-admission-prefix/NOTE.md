# Actual mobile walk/stand input: queued-command rejection prefix

## Production connection

The existing mobile47/49 parser and exact Registry handle call QueueMetric. It previously went directly from NEW epoch/navigation checks to allocating a typed token and writing the real five-slot FIFO. QueueMetric now reads the actual authority-held NPC through NewTryReadScalar while holding its existing FIFO/shared authority gate:

1. GS5aca7c..5aca8d reads NPC+1448; bit100000 returns before validation, owner lookup, FIFO reservation or suffix.
2. GS5acab1 calls5acce2. Its first test rejects action5 except command9; its second rejects action6. This finite mobile adapter admits only command1/2, so both5/6 reject at5acd27.

Reads preserve this order. Unknown1448 or140 is an explicit NEW refusal, not implicit zero. The first bit refusal does not read action140. No token, metadata, queue mutation, current/saved command, or source suffix occurs on these refusals. Existing Registry refusal/freeze and Host close policies remain unchanged.

This is a source-backed rejection PREFIX, not a completed native admission. A normal result continues the existing explicitly NEW metric1/2 path. The remaining5acce2 checks (including Player state, attribute masks and skill lookups), later5aca52 Player flags40000, action7 handling, optional callbacks, successful-queue flags80000 clear,5cdf62 and source-frame18e4 stamp have NOT been executed or claimed. No original callback is replaced by success. Unknown fields in the implemented prefix refuse; unavailable later native predicates remain the documented boundary of the NEW metric profile.

Mobile47/49 field layouts remain those of fixed jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8: vectors are mobile float values,49 has IsKeepServerMoving. Reported position/facing are not imported as native coordinate authority. Existing mapping47→kind2,49(false)→kind1 remains explicitly NEW, not same-number PC routing. No sender, opcode, input type, timer or gameplay feature was added.

## Evidence and test scope

Retained instruction-contiguous excerpts are from GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The test mutates the actual held WalkState through test-only reflection, so production reads the same live root backing. No debug writer/API is added. Cases cover actual blocked1448 with unknown action (order), unknown1448, unknown action, action5 and6 for both walk/stand; each requires unchanged FIFO/version/token/C/S. Actual initialized normal walk and stop still enqueue and complete real accepted-core heartbeats, using the companion-stop production path.

## Attribute-producer investigation boundary

No new86/87 sender was invented merely because consumers exist. Actual remote HP sampling already runs at6ce986→64a1ae→6d1478; original PC25 is a ratio and self checker PC34 is distinct. The self checker tail remains blocked before52f74e: with current flags and task825=0, Prefix4dc252 requires task826 SetSaveVal with needSync1, whose7e64e8 native PC50 send has no proved generic mobile task mapping. Mobile80 is mail and84..87 object properties. No NoOp sender, task-state alteration or periodic bypass was used.

## Final validation

Driver11751 natural exit0, Debug0 warnings/0 errors,54 actual root/FIFO checks passed. The normal cases include actual accepted core frames and real source heartbeat walk/stop completion, preserving the earlier companion-stop integration. Initial53313 had one test-only missing using directive; all production compiled. Its log is retained under results/initial.

This change is based on published companion-stop-prefix a6c51ebcd4b96717fbabd64da086c8d22bb73cae. NewMobileMetricHeartbeat preimage SHA-2567f36e604c5a363c4469817348da783ef0cf1c31399ebe78e498ff165dcb3b540, including all three source-stop calls. Only QueueMetric's two-line prefix call is added to that file.
