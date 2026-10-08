# Live ordinary GS35 → canonical novice rabbit (integration candidate)

Status: final server TCP and unchanged-regression acceptance passed on host
`6f334c1b820a30794dc697abe8b1cb7ce94459dd672ecfe6bc6bc787cf5c8647`.
Corrected native UI/visual acceptance passed 98 checks on client
`fc4f789a3b6ad0b6c85e4d4a27cfa0e738022fbd212113bd847ab3e64c545658`.
The same client passed 346 rabbit component and 630 old Luohan/practice rendered
checks plus 68 parser checks. Foundation tests retain their isolated scope; no
original-runtime equivalence is claimed.

## Scope and versioning

The existing ordinary male1 lesson owns the same finite gas10, GS35L1 and practice
actor. Actual novice279 admission owns the original ten HP50 rabbits (local1–10,
generation1, exactly five frozen tail cards). No refill, reset, respawn, new skill,
faction, general enemy or PvP permission is introduced. Unknown/unsupported old
profiles and female presentations are not automatically promoted. Loaded promoted
owners require both ordinary combat and the existing explicitly enabled novice
story sources. Existing QA owners and unpromoted practice-only owners retain
legacy scheduling until they explicitly enter the new mode.

A first typed rabbit cast deliberately promotes novice v1 to v2 as part of that
same accepted root admission. The immutable v1 player/actor/active prefix, hashes,
lesson, original279 admission, promotion descriptor and promotion player revision
are saved. This consumes the existing root gas debit exactly once. An admission
save failure retains the one accepted debit in memory and executes no impact.
A cold restart reads only durable state and stages cancellation of old ordinary
pending casts before the host begins serving; it preserves accepted gas.

V1 fixed10/700ms hit receipts remain unchanged and use the original validator.
V2 basic hits apply min(10, canonical currentHP), using that same separate700ms
basic clock. Source root and child deadlines remain accepted+400 and+900ms,
including separately committed overdue stages. These are declared NEW timing and
practice-input combat stats; they are not native rabbit attribute recovery.

## Canonical ownership and source composition

`StoredRabbit` remains the only owner of rabbit HP, death, tail card and pickup
identity. Its live combat facet contains only revision/fetter status. The existing
`StoredActiveSkillOwner.Target` remains practice authority. The engine uses a
transient accessor that writes no second HP repository.

Every source stage is prepared in a private complete OnlineState clone. The
mixed adapter evaluates actual LuohanSource/LuohanSubSelection arithmetic, records
both RNG traces and typed cast/slot/ImpactId, updates canonical HP/death/capped+2EXP,
and emits engine events in that same proposal. The immutable result is completely
validated, persisted and atomically replaced before publication. It never calls
legacy AttackRabbit or a reward callback after a separate active save.

Root/child impacts each increment player, actor, active-owner and target facet
exactly+1. Basic increments player/actor/facet+1 and leaves active revision alone.
Cast admission increments player/actor/active+1 and leaves target facet alone.
Cancellation increments active/world only. Fetter expiry changes active/facet
only: no HP/reward/player mutation, so movement can continue after completed casts.
Each successful damage transaction hands the exact+1 player revision to the
existing stopped movement session; it never batches two impacts into one+2 handoff.

The private publication tail preserves OnlineState, Gameplay, player, actor,
economy and unrelated-owner identities. It preallocates the changed active owner,
world, player hunting graph and notice set. After durable replacement there are
only reference/scalar assignments; no external callback, allocation, arithmetic
or source operation is invoked in that tail. Retained caller copies cannot mutate
the sealed proposal. Current session/object identity and global dirty fences are
rechecked at both replacement boundaries.

Before-replace failure leaves HP, EXP, drops, RNG, slots, events and facets at their
canonical old values. Source impacts retain the exact proposal. A definitely
pre-replace rejected basic-only proposal is discarded and its issuance capability
retired, so rejection can never become a later background hit. Old-session cancellation can
supersede a retained source proposal from its canonical before-state. Durable-but-unpublished
failure latches the store/service, so no producer can overwrite the durable result
with stale memory. No in-process replay or reroll clears that latch; cold validation
owns recovery. These guarantees are not claims about OS power loss or directory
fsync; the inherited writer uses file Flush(true) and atomic replacement.

## Host and interleaving

Only the authenticated selected peer can admit a typed target. Its movement
session, position revision, owner generation, original279 admission and current
facet revision must match; actual canonical position/range1.5 and original
navigation segment must pass. Runtime context epochs/session objects never come
from a packet and are not stored as credentials.

Movement cancellation is staged before a route is admitted. Logout first revokes
host selection; replacement always cancels the previous session's pending work.
Every opted owner is excluded from the legacy scheduler. Retained proposals are
retried before ordinary checkpoints, prioritizing their owner; unrelated logout
cannot starve a held global transaction. Deferred legacy logout is retained until
its source can checkpoint. An intent held before sealing is retried too.

Practice and rabbit casts share one owner's finite gas/sequence/cooldown and
its two independent probability and child-selection RNG streams. Replay uses separate typed target HP streams while validating the exact
source stages across that owner's complete history. Basic is rejected during any pending whole cast. Existing
pickup, bag capacity and279 turn-in stay explicit original operations. Pickup
creates the real singleton tail;279 consumes five proven pickups and awards the
existing300EXP. The frozen deck, source7003 omission and existing storage policy
remain in force. V2 replay composes actual quest/growth/craft/storage/headgear
provenance rather than freezing unrelated inventory and quest progress forever.

## Minimal client contract

Existing opcodes2140–2144 remain. ActiveSkillCastRequest adds optional RabbitTarget
(null omitted from old intent fingerprints). OwnedRabbitTargetRef contains:
PolicyId=`new-owned-gs35-novice-rabbit-v1`, Kind=`owned-novice-rabbit`, CharacterId,
CharacterGeneration, Admission279Revision, LocalId, TargetGeneration, GsMap100 and
ClientMap10025. Existing TargetId equals LocalId; TargetRevision is the facet fence.

ActiveSkillState.Target remains practice; RabbitTargets projects the ten canonical
rabbits including dead ones. Mutation admission may be denied while the existing
promoted target history remains readable. Active events carry their optional typed
reference and exact PlayerRevision. Numerical Damage is the sole HP change; Hurt
is a cue for that same result. A durable live Death is published before hunting/
world reconciliation. State/history never replay a hit, effect, kill or reward.

NoviceHunting wire PolicyId remains the original novice story identity. The
separate DamagePolicyId=`new-novice279-canonical-damage-v2`, CombatPromotionRevision
and Admission279Revision identify the promoted HP0–50 domain. Unpromoted HP remains
legacy multiples10. Render ID910000+LocalId is presentation only; original model
monster_10025 is borrowed from the existing rabbit actor, never a GS NPC numeric
identity or a replacement practice actor. Removing a skill view does not free it.

NEW temporary input policy: first living-rabbit click selects, a later independent
click on that selected rabbit requests basic attack, original GS35 slot casts, and
dead-rabbit click retains pickup. A skill selection/click never also sends a basic.

## Basic command rejection and uncertain replacement

The existing hunting protocol has no accepted-but-unsaved success state. A known
pre-replace basic failure returns Accepted=false, Saved=false and
`rabbit_save_failed`. It leaves the canonical before-image and durable file
unchanged, retires that exact basic proposal, and releases only its hold. Replaying
the same request remains rejected; a fresh request may try again. This discard
cannot apply to source impacts, lifecycle proposals, changed canonical state or
any attempted file replacement.

The writer records replacement-attempt immediately before File.Move. Any exception
from that point is conservatively latched as requiring cold recovery, whether or
not the new bytes became durable. Other producers cannot checkpoint over it.

Only this uncertain basic outcome may include null-omitted `Recovery` in a
NoviceHunting Attack reply: Version2, PolicyId
`new-novice279-basic-recovery-v2`, the exact typed owned target and original
ExpectedPlayerRevision. The reply has Accepted=true, Saved=false, State=null and
`rabbit_commit_recovery_required`. It makes no HP, EXP or loot assertion. Cached
replay preserves that outcome only for the current authenticated owner/session.
The client matches its pending attack, closes the connection to fence all further
mutations, and explains that server recovery and a fresh login are required to
verify the result. It never automatically retries or plays a hit/death effect.

## Acceptance evidence scope

The TCP harness uses real authenticated loopback sockets, production framing,
server admission, the actual background scheduler and production client parsers.
It advances an injected monotonic/UTC test clock to exercise deadlines; those
runs do not establish native wall-clock animation timing or rendered fidelity.
The full journey earns accounts, characters, quests, the lesson and positions
through the protocol. Targeted final probes reuse a hash-verified successful
pre-cast fixture and explicitly do not repeat that acquisition journey.

Full-bag capacity rejection is separate from acquisition: a validated temporary
64-slot inert inventory is injected only for the negative request and never
persisted. The finite current craft allowance can produce at most50 items, so the
suite does not pretend that those capacity-test items were earned. Malformed
slot-duplication rejection is a different case. Private fixture credentials and
account-bearing saves are excluded from review/publication artifacts.
