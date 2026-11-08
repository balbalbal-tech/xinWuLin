# Multi-part equipment phase 3: immutable location plans

This independent candidate component has no production call site, Store writes,
protocol or UI integration. It is not a persistence migration. It models already
owned singleton equipment instances with ID/generation, owner/revision, immutable
ownership and explicit Bag(cell)/Worn(nativePosition) locations. A worn position
of zero is valid and distinct from bag or missing. The planner deliberately does
not grant source admission, verify actor level/body, calculate combat stats or
claim caller-created model records are authenticated ownership.

Equip requires exact owner/revision, source identity/generation/cell and expected
occupied target ID (0 explicitly means empty target instance, NOT native slot).
An occupied target atomically returns to the source bag cell, including full bags.
Unequip requires an empty explicit bag cell. All proposals retain the exact same
immutable instance dictionary, increment revision once and validate unique bag
cells/slots, legal locations and complete ownership/location correspondence.
Failures throw before returning a proposal and cannot mutate the old state.

336 checks pass over seven native positions including0 and capacities1/2/64:
full-bag swaps, inverse swaps, empty-slot equip/unequip, owner/revision/generation,
stale target/source, duplicates, missing location, wrong slot, revision overflow.
Entire production component compiled directly, no fake host. Original guard:
180s/group2048/process1536 MiB; exit0/bounded_failure=null,3.26s,
peak group305344/process164112 KiB. No full Host/Client/Godot started.

Parent: 9a0f94aeb2a87bb30459f3c415c4c6ad98f66ae1. Source slot mapping and source
row parsing remain separate components: a future authoritative admission boundary
must join them, bind immutable source identity and independently validate all
qualifications before invoking/adopting these plans. Future Store adapter must
recheck owner/CAS, atomically persist locations+receipt, preserve existing grants,
and prove fault/reconnect/replay boundaries. None of that is claimed here.

## Phase 6: real opaque instance identities

The candidate model now uses canonical 64-character lowercase hex instance IDs,
matching the real training instance policy, rather than long IDs. Empty target is
nullable; native position0 is still a valid hat slot. No substring, numeric parse,
hash reduction, case folding or integer sentinel is used. Only ordinal/default
string dictionary comparers are accepted. Distinct IDs with identical low64 bits
remain distinct owners and exchange locations without losing either instance.
The previous phase3 API in this document is historical; there is no saved model
migration because this candidate still has no production call site.

TrainingEquipmentSourceBinding.ToCandidateInstance projects the actual validated
full ID/generation and source-native position. It does not manufacture a bag cell,
Store revision or authority lease. Qualification checks and plan tests were
updated together to use the same exact identity type. Parent:
b45b80ecef819f7638a8df20fdc9bc3699b48656.

Final coordinated regression: planner347 checks (3.01s, peak group300744/process
156988KiB); qualification158 (3.51s,296096/158408KiB); real binding194 (3.26s,
334744/187872KiB). All three ran sequentially with the unchanged180s/group2048/
process1536MiB guard and exited0 with bounded_failure=null. Binding tests also
carry16 actual policy-created identities through isolated equip/unequip plans;
the fixture bag location is illustrative, not read from or written to a live Store.
No full Host/Client build, engine, native UI or durable transaction was run.
