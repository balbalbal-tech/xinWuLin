# NEW Damo172 control pause experiment

Policy: NEW-damo172-root28732-pause20-accepted-core-v1.

This is not reconstructed original stun behavior. Source172 has state_vertigo15,
but original units, scheduler and state packet semantics remain unknown. Neither
15 seconds nor any original stun visual/packet is asserted or emitted. No source
asset, player input, passive28/camp, HP arithmetic, seed or original protocol is
changed.

Only an already committed source31 ordinal2 hit, with definition followup172/L1,
positive actual damage and surviving original map8 UID28732, can start a window.
The existing root enemy combat capability and exact known target/lease admission
must hold. First-impact damage, misses, zero damage, lethal172, other NPCs and
other followups never create a window. No pending skill creates control early.

The NEW window lasts20 accepted Core frames, inclusive start and exclusive end.
It neither stacks nor refreshes while active, including another player's hit.
It freezes only this exact NPC life's root retaliation/chase and coordinated
return-home route. It does not lock players or alter other NPCs. Existing route
stops use the verified movement adapter and existing walk/stop packets, not a
new or guessed original control-state packet. Return-home owns its own route;
its dispatcher consults the shared pause query after exact-life validation.
The synchronous PauseRootEnemyReturnHome hook stops any existing return route
at pause application, before the next Core movement step, retaining its deadline.

Root counters have no pending asynchronous windup: each resolves synchronously.
The pause returns before counter preparation/commit, with no RNG consumption
or attack queued. Lifetime, maximum attempts and last-counter elapsed time do
not reset. On expiration the ordinary interval gate allows at most one due
counter per call, then updates last elapsed; no missed attacks are replayed or
caught up. Chase must plan again normally if its old route was stopped.

Window and owner are process-local, not durable and not replayed on cold start.
Exact NPC entry + creation, peer + selection + lease and current live visibility
are checked on every query. Map exit explicitly retires the owner's window;
death, respawn, invalid lease, retired target and expiration retire at the next
query/Core completion. Old creation retirement cannot clear a replacement.
Pause is not a second motion owner. New engagement cancels an exact-life return
route through lane2's idempotent CancelRootEnemyReturnHome hook.

## Validation limits

Verified tiny probe: PASS21 with .NET SDK8.0.415.

The linked-source tiny probe tests eligibility, inclusive/exclusive timing,
nonrefreshing behavior, exact identity, stale retirement and negative time.
Its dispatcher model checks suspended calls and one resumed counter without
catch-up; that model is not host or TCP execution. Host compile and actual
server/route/counter integration must be validated in the parent's serial build.
No original binary, blocked GS segment, client stun visual or player-control
behavior is used or claimed.
