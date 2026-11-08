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
