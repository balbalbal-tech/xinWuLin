# Fuhu46 mobile stage publication

Independent `CombatFuhuTiming` is default off and requires the existing Practice
and Fuhu capabilities. Auth and Resume return `CombatFuhuTimingAccepted` only
when both server configuration and the peer request permit it. Old Fuhu peers
keep their existing195-only presentation; other skills are unchanged.

The live consumer uses the source/codec module in `SOURCE.md`. Following actual
successful188 (whose final field is Error0), it emits193 with633ms. The existing
NEW633ms damage settlement still checks current target creation, range, caster
position, movement serial, scope and player lease. After a successful durable
impact commit and actual damage apply, it publishes194 with0ms,195 with433ms,
176, then the terminal Changed state, in that order. Channel0 adds no extra
wait. The Fuhu mobile table has no Channel sound and no Go animation;194 is
silent and195 does not restart the Chant animation.

This restores the mobile stage/presentation contract. It does not turn the
separate GS BurstTime19 into a millisecond clock, change the recovered damage
formula, or claim the original native cast scheduler has been restored. The
existing NEW movement-cancels-pending policy remains. An authoritative empty
pending cast in Changed stops a not-yet-cast Chant. This is a NEW cancellation
notification adapter; no original197 scheduler is claimed. Scope retirement
also drops held presentation ownership. No held timing is replayed on cold load.

`tests/MobilePracticeFuhuTiming` is the bounded real-TCP consumer: original261
progression, real learning35/46, actual west-map targets,193 immediately,632ms
still pending,633ms194/195/176, original MP8 and damage, a real47 cancellation,
and a cold old-cap peer retaining195-only presentation. It uses the production
Host and production client receiver with an explicitly controlled TimeProvider;
network traffic is real, while clock advancement is a test control.

## Validation

Verified2026-10-17 with production Host and Networking: all three builds had
zero warnings/errors (1:50.02,17.59s,13.55s); the final fresh TCP run completed
83 checks and natural exit0. It observed193 before damage, no194/195/176 at632ms,
exact194→195→176 at633ms, MP100→92, source damage144 and natural death, real47
cancellation without damage, and a cold old-cap cast receiving only195/176.

The first TCP run exposed a missing Host outbound allowlist connection:193 was
silently filtered after the real root and mana commit. Two existing Host files
were corrected so193/194 require the negotiated timing capability and a Ready
scope. The second run passed the timing/cancellation chain but its cold-target
fixture read the registry before asynchronous82 arrived. Only that fixture was
changed to wait for the actual third target creation. Both failed logs and fresh
saves are retained; no target, RNG or timing rule was altered to make the test
pass. The third run completed the same finite chain.

Client focused checks and Godot production compilation are recorded separately
in the client document. This Host result does not claim an original-model
rendered visual replay or full native GS cast-clock recovery.
