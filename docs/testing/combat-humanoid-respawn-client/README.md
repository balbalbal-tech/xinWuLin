# Forty-entity humanoid field: client generations and respawn display

## Delivered client behavior

The shared v4 deployment is `new-combat-test-gs105-humanoid-field-v4`, with exactly
40 entities: the original four animals and 36 instances of original Wulai model
10019. IDs are105001 through105040. Source keys and template/model bindings are
checked per entity. Older absent-deployment five-entity snapshots and the earlier
seven-entity deployment retain their existing rules and are not implicitly upgraded.

Only a v4 snapshot may contain independent monster generations. A server-authorized
respawn replaces the changed target's Actor and Label, retires that target's old
feedback, restores its original idle animation and clears the stale selection.
The other39 Actor/Animator/Skeleton/Label instances, root and feedback adapter remain.
An old-generation Saved cast reply cannot animate or damage the replacement.

Replacement actors are initialized hidden directly below their final root; they
are not reparented after ActorView initialization. This preserves the loader's mesh
and material registrations. Real source resources are cached while mutable actor
instances remain separate. Unchanged labels are not repeatedly assigned/shaped.
Steady state is40 actors, with at most one replacement staged for a local respawn
(or another40 for an explicit complete reset). This is a bounded allocation and
identity design, not a measured frame-rate guarantee.

Only the exact v4 zero-damage Respawn system event may represent0-to-max HP, with
zero skill/level and unchanged playerHP/mana. It does not create a skill animation,
Hurt/Death reaction or floating number. The server supplies authoritative full
snapshots and generations; this client has no local respawn timer. The10-second
delay is the explicitly NEW server policy, not an original GS mechanic claim.
The v4 wire tail is at most8 events. Source/server persistence is supplied by the
separate shared+server field-respawn change, including Shared SHA4290bf5b below.

## Actual verification on2026-10-12

A fresh Client+Shared build, pure build, pure56 and headless native637 all completed
naturally with exit0. Final release was14:31:36.982354 UTC. The actual runtime held
40 actors and completed70 local deaths/respawns while keeping the other39 instances
unchanged. A weighted original10019 upper-arm bone changed during death animation;
replacement actors retained nonzero source mesh registrations and returned to idle.
Old selections and receipts were rejected. One synthetic cycle deliberately omitted
the retained Respawn event to verify that generation changes still drive cleanup.

The fixture uses synthetic canonical snapshots and generic skill78 against entity
105004. Real Godot nodes, original models/animation, strict receipt handling and
AdventureView reconciliation ran. It does not establish server time, real TCP,
rendered pixels, skill-specific FX/audio, audibility or the user's equipment skin
geometry. In particular, the newly investigated clothing deformation and human39
sound repair are separate changes. The observed70-cycle elapsed time is not an FPS
benchmark. Pure56, native637, separate server100 and TCP19 are distinct results.

See EXECUTION.json for immutable execution/source identities and the two unchanged
ordered test contracts. This package includes three production files and five
fixture/project files; it contains no raw game save, credentials, compiled binary,
local environment path or private network trace.
