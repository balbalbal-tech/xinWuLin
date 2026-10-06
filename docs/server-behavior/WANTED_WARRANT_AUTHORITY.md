# Source warrant travel authority

This is a NEW bounded server authority around the pinned `tongjiling.lua` item
script. It is source-supported VIP teleport, not free walking, terrain collision,
original GS networking or a general GS/Unity coordinate transform.

## Enablement and trusted observations

Enable with `--wanted-warrant-data .../WarrantSources` alongside the existing
`--wanted-lifecycle-data`. The native library must export warrant API version1.
Source pins and the capability are checked on startup. A save containing warrant
state requires this explicit feature configuration; no tail is executed by an
alternate mode. Existing saves without a warrant observation remain Unknown.

While the server is stopped, `--import-wanted-warrant-vip FILE` accepts a version1
`TrustedWantedWarrantVipImport`, using the existing exclusive save lease. Every
observation must name an existing character/generation and lifecycle profile
identity, observation version/revision, exact signed-int32 task1300 and1301,
provenance, UTC observation timestamp and clock policy
`new-utc-unix-seconds-int32-v1`. Only an idle lifecycle before acceptance is
supported; this first slice refuses an existing warrant state overwrite. It
cannot import an item, assignment, map entry, clock, menu or result.

The provider policy is explicitly NEW: independent `GetUtcNow()` reads converted
to checked UTC Unix seconds. Calendar display offsets do not alter expiration.
The source reads task1300 although only task1301 affects its VIP comparison.
Missing observations are not implicit zero. Informational source branches that
never need VIP facts still run. Ordinary lifecycle task allowlists are unchanged.

## Authenticated input and ordering

New opcodes1970–1975 are State, Use, Choose, Close, Reply and Changed. Strict JSON
rejects duplicates, unknown fields and malformed required numbers. Use supplies
the actual positive inventory Key plus profile/lifecycle/actor/warrant fences.
Only a placed GDP(2,0,338), quantity1 instance qualifies. Choose supplies opaque
session/option identity; no client map, callback, VIP, task or clock is accepted.

The two-minute session binds the owner/generations, item index, lifecycle and
actor revisions, VIP observation revision, source selection and region identity.
Refresh, close, disconnect and stale context retire menus. The source menu itself
determines whether a travel option exists. Opening the item does not require the
officer's location or authorization. Choice adds a NEW live eligibility guard,
known FightState/no-party/living-player restriction and held world admission.

Under the shared server gate, earlier deaths, saved arrivals and due timeouts are
resolved before new warrant actions. Due timeout wins at equality; that scheduler
policy is distinct from the isolated source's negative-time-only test. A source
travel call runs `NewWorld(base+3)` then `SetFightState(1)` exactly. The native
fixed dispatcher never evaluates callback text. A failed world call throws and
prevents the later Fight1 call.

## Real world effects and durability

The admitted production primitive uses `NpcLearningService.MoveWorld` and its
actual member sets. It does not call the friend-test position seam. Destination
membership capacity, event/actor revisions and snapshot growth are reserved
before source execution; the held destination is checked again at NewWorld.
Same-map travel with the matching live entity changes coordinates/fight state,
but creates no arrival. Same-map without that entity rejects with
`same_map_without_encounter`. No fake exit/reentry or direct spawn is generated.

Each owner has an independent bounded warrant receipt. Lifecycle CreateKiller,
death and turn-in journal replacement cannot erase its replay fence. One accepted
operation advances the warrant revision exactly once. Receipt phases are
Reserved, NewWorldPending, NewWorldApplied, FightPending, FightApplied, Finished
and Interrupted. The no-operation display phase is Idle. A source menu is
consumed before the durable reservation. Repeated accepted input returns the
receipt/current state without executing source again; rotated older input is
stale even with a new network request ID.

NewWorldPending is saved before mutation. The map-entry receipt is prepared from
the current actor revision immediately before the real move; mutation, applied
flag and exact receipt then share one snapshot. FightPending and FightApplied
bound the separate real FightState mutation. Setting an already-one state still
records the source call but does not invent an actor revision transition.
Failures preserve the actual in-memory/durable prefix. A failed checkpoint
blocks dependent mutations until that same state can be persisted. Recovery does
not replay Lua or synthesize a missing Fight1.

After the Lua stack unwinds, the existing lifecycle scheduler consumes a genuine
saved map entry. A saved NewWorld prefix is an arrival even when Fight1 failed.
The server first sends the correlated warrant result with current actor and
lifecycle snapshots, then its arrival notifications. This preserves both the
operation's actual outcome and the later encounter state. Changed packets have
empty request IDs, no dialogue and do not enter another request's replay cache.
Events are local to one receipt and clients deduplicate by warrant revision plus
sequence. A travel success never asserts that encounter creation succeeded;
clients query the production combat state for an actual entity.

On startup every pending receipt becomes Interrupted while its applied flags and
actual saved actor/map entry remain authoritative. Only the existing arrival and
timeout scheduler continues. This makes no guarantee beyond the store's existing
snapshot replacement behavior.

## Bounds and validation

The warrant section is capped at512KiB and1000 owners. Admission reserves32KiB for
the bounded receipt/invocation and64KiB of the8MiB shared snapshot. It continues to
count every existing lifecycle and combat/death reserve, including the same
owner's future terminal work. Pending warrant operations hold their own64KiB
snapshot reserve against other admissions; stopped imports also preserve their
32KiB section reserve. Serialized retirement deltas are counted when rotating a
receipt. Eight receipt events,2048 characters per text and4096 total text are the
upper bounds. At most128 ephemeral menus are held.

The dedicated `tests/WantedWarrant` suite exercises trusted-import atomicity,
Unknown observations, exact source observations/effects, real membership,
movement receipt revision, six checkpoint boundaries, replay, expiry and exact
snapshot admission boundary. Its first run passed79 assertions; subsequent
integration, restart and TCP/Godot evidence belongs to the dedicated host/client
reports and must be read separately. No original GS process is executed.
