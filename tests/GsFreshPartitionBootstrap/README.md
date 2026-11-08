# Unadmitted fresh GS partition: staged integration contract

## Implemented here

Independent `GsFreshPartitionBootstrap` compiles against actual original source binding. It authenticates original `gtask_head.lua` (56,090 bytes, SHA256 pinned) and both full 266/267 source reward contracts. Layout comes from head lines20–38: active2968–2977 and three auxiliary blocks through3007, completion words3008–3047. Explicit NEW fresh policy initializes these80 words plus starter counters3359/3378 to zero. This is neither an imported actor nor a claim about native constructor state.

The immutable bootstrap is bound to a proposed character's canonical64hex ID, positive generation, future root-policy hash and source identity. Canonical encoding has exactly one accepted state per binding: revision0, earnedXP0, all82 words zero, execution disabled. Decoder rejects any progress/receipt/unknown or duplicate field, missing field, noncanonical bytes, wrong owner/generation/profile/source, or payload over8192 bytes. Caller-supplied policy/owner is only a candidate binding, not ownership authority. There is no allocator, file writer, Store registration, live profile number, packet, lease or task mutation API.

This is NOT a complete task variable domain or a general save codec. Further original prerequisite analysis may require additional variables and a separately versioned partition. The current decoder intentionally cannot read an accepted or completed task. It must not be placed on an existing save's load path.

## Joint authority boundaries and next stages

NPC owns all shared Store edits. Equipment owns independent binding/client work. Current schema14/15/16 and their manifests remain unchanged. Do not allocate a new schema number until the complete fresh profile contract is agreed.

1. Source/contact closure: NPC verifies native global task hook and return/fallback behavior. Exact source spawn/map/script binding, authenticated selected character, live MapJournal ownership, distance/visibility, life/epoch and one-shot contact purpose must be checked under the server gate. Existing `StarterStoryFixedContactProof.Contact` admits only261–263; it cannot authorize266/267. No first-of-15 name candidate selection.
2. New-profile genesis: a separately pinned fresh-only profile adds GS namespace beside GenericRoot, ReviewedGuides1267 and MultiEquipment. Only new independent directories, no migration or receipt import. Owner generation, source layout, task policy, equipment policy, XP policy and startup identity must all be pinned. Initial root creation includes this partition; schema16 cannot adopt it in place.
3. Real prerequisite chain:261–265 must become reachable through their verified giver/recipient and original acceptance/finish rules. Completion3016 bits16/17 for264/265 must come from authoritative committed history, not supplied flags. Missing state is unknown, not known-incomplete. No seeding or skipping the chain to test a reward.
4. Acceptance transaction: derive authenticated contact, original condition, active-slot allocation, 3free-cell/50weight reserve and Tv3359 Add1 from the same expected root. Stage task/aux state and journal once under lease/CAS. No pendant or20XP at acceptance. Original counter3378 and other conditions must be handled according to their actual source stages, not guessed by this bootstrap.
5. Finish transaction: recheck contact, accepted task, prerequisite/finish predicates and reserve; one proposal clears active/aux, sets completion bit, appends exactly originalitem254 plus20XP, creates one source-bound64hex/generation1 instance in a free bag cell, and appends replay receipt. Preserve both existing quest namespaces, all unrelated equipment and level-spend receipts. The total-XP equation must add this namespace's earnedXP exactly once. No separate Adventure `long` instance receipt or OnlineState commit may be used as cross-root authorization.
6. Durable fault/replay tests: before publish failure keeps old root; uncertain/after-publish result cold-reopens current authoritative root; identical operation returns same result; changed operation/source/owner/root rejects. Include inventory full, room/weight reserve, changed contact, prior completion, item/XP half bundle, receipt tampering and cold reopening. Existing `StarterPendantRewardContract` validates only item/XP candidate deltas and cannot replace these checks.
7. Only then expose a distinct opt-in session/Join/protocol capability and real UI. Default and old saves stay unchanged. Original item arguments5–11 and stat callbacks remain unsupported until an explicit policy proves/defines their handling. The pendant is not a Unity1269 reward or free claim.

## Verification

Run real component with existing lock and unchanged120s/1024MiB group/768MiB process guard:
`dotnet run --project tests/GsFreshPartitionBootstrap/Test.csproj -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$PWD"`

No full Host/Client, Godot, live save, task transition or grant is executed. Native global-task hook remains blocked per NPC audit e615fa45 and ongoing ELF work: `event_npc_talk` returning local0 does not prove `global_task/npc_talk.lua` invocation or its1/nil fallback. Unknown old history must never be zero-filled. Dependencies: reward contract3d0a791d, source bindingeb039c5c, original source5988037fa7.
