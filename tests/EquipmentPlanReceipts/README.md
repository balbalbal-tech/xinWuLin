# Candidate equipment operation receipts and replay

This independent consistency component is not wired to FreshCombatQuestStore or
any protocol. It does not authorize equipment, validate live leases, attest initial
ownership, issue items or write files. The initial snapshot must eventually come
from an authoritative source-bound aggregate, not a client or this record format.
Hashes are not authentication signatures; someone who controls both genesis and
all receipts can construct a consistent but unauthenticated history.

A receipt binds version1, unique canonical32-hex operation ID, action, owner,
expected revision, full instance ID/generation, source/target cell, expected target
instance, and canonical before/after SHA256. Replay captures at most4096 receipts,
then re-executes the actual immutable location planner rather than trusting stored
output locations. Every receipt must match the prior digest and recomputed next
digest; duplicate IDs, stale versions/generations, reordered operations, extra
unequip target fields and malformed actions reject. Only the fully replayed result
is returned. The immutable ownership dictionary is preserved by every operation.
Source eligibility remains a separate admission gate; replay proves location
consistency, not permission to wear the original item.

Tests cover six positions including hat0, two-step Equip→Unequip, unchanged
ownership/genesis, empty history, forged before/after digests, foreign owner,
stale revision/generation/target, unowned source, unknown action, reordered and
duplicate operations, extraneous fields, oversized history, and failure atomicity.
Parent7d74e625e5e6a81128b321e19f408ac448fe971c. Existing saves and frozen candidates
are untouched. This is an integration prerequisite, not multi-part gameplay.

Validation:108 checks pass. Entire new production component plus actual planner
and codec compiled directly, no stubs. Original guard120s/group1024/process768MiB,
exit0,bounded_failure=null,3.01s; peak group314128/process164492KiB. The test ran
only after both map windows released and before NPC's next TCP window. No Host,
Client, Godot, native Lua or durable-file execution in this component test.
