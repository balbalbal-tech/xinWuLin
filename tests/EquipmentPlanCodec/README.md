# Candidate multi-slot snapshot codec

Format NEW-equipment-location-candidate, version1. This isolated codec is not a
FreshCombatQuestStore file schema, network DTO, migration, signature or ownership
proof. It never opens/writes a file and does not alter live/current training saves.
It serializes the candidate instance/location model, not production grant receipts
or source bindings; those still require a future authoritative versioned envelope.

Full64-character opaque identities, generations, native positions, owner/revision,
bag capacity and explicit bag/worn discriminators survive exact round trips.
Position0 can be a bag cell or worn hat slot without ambiguity. Canonical ordinal
instance ordering and UTF8 encoding give a deterministic SHA256 content digest.
That digest detects byte/state change but is not an authentication signature.

The reader admits only its exact canonical output, version and bounded shape:
maximum1MiB/8192instances/depth8/owner128 UTF16 units; malformed Unicode/control
owner strings, unknown/duplicate fields, noncanonical order/spelling/whitespace,
duplicate IDs/locations and invalid planner state reject. No best-effort coercion
or implicit migration. Encoder and decoder reuse the immutable planner validation.

85 checks passed including source-ID collision resistance to low-bit truncation,
Chinese owner text, worn0/bag0 distinction, canonical digest, insertion ordering,
round-trip atomic swap, corruption/extra/duplicate properties, unsupported version,
invalid geometry/identities, byte budget and64 revision/capacity combinations.
Entire new production codec compiled with the actual planner, no stub dependencies.
Unchanged conservative guard120s/group1024/process768MiB, exit0,
bounded_failure=null,3.01s; peak group310004/process162204KiB.

Parent91bebe9c3b545793f7c17e3be2e26ed1ba56ca9d. No full Host/Client/Godot/TCP.
Next acceptance: source-bound ownership/receipt envelope, real Store CAS and
atomic publish/recovery, version negotiation, then authenticated protocol/UI.
