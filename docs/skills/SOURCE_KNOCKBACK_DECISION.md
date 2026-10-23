# Original GS knockback decision boundaries

This is an isolated, pure source model. No Host, NPC, skill, listener, player movement,
terrain or world integration references it. It grants no skill capability. GS52 and
GS56 remain unsupported; their complete knockback effects cannot be omitted.

## Three separate calls, not one transaction

1. `InspectImmunity` mirrors the named original KnockBack handler's positive-value
   gate and attribute252 immunity test. Non-positive values consume no RNG. Every
   positive value consumes one original uint32 LCG update and modulo100 draw,
   including immunity0 and100. Immunity is clamped to0..100; equality does not
   suppress the event request. A returned event10 request is NOT queue acceptance.
   The original earlier attribute298 lookup and native object accesses are not modeled.
2. `SelectMovement` observes a current-state9 snapshot at callback entry. It returns
   only a raw step parameter and sign-extended low direction byte. The original
   greater-than-quarter test precedes greater-than-half: the latter's15 branch is
   shadowed for positive values. The source sequence is preserved, not repaired.
   Raw field15c is not assigned an unproven gameplay name. State replacement is an
   explicit caller boundary, not something the model can detect or authorize.
3. `SelectTerminal` uses a new AFTER-movement snapshot. It selects an original
   callee identifier only, never executes it. If counter>=limit, flag-query5 with
   raw15c!=5 chooses5ba0e0; flag-query5 with raw15c==5 keeps state. Without that flag,
   current-event11 chooses5ba460, otherwise5b6276. This is not a universal death,
   despawn or cancellation policy. Actual side effects of those callees are outside
   the model. Do not reuse the pre-movement snapshot for this decision.

The C# supplied-state guards are explicit integration boundaries, not proof of a
live authoritative NPC. No runtime consumer exists. Original eventValue12f8 and
finishLimit18ac are separate arguments, although event10 initialization sets them
from the same input. Signed input/shift behavior is retained, including synthetic
negative counters; this does not authorize malformed live events.

## Counter, event and movement evidence

The outer path increments18b0 before pumping queued events. The pump copies24 bytes
from the selected queue entry into current-event12f0, then dispatches its initializer.
Event10's initializer resets18b0 to0, stores the event value in18ac and selects state9.
Thus a new event may run its first callback with0 even after the outer increment.
Neither pure selector increments time, decrements time, owns a queue or performs
replacement. Another original skill path can decrement18b0; it is not a state9 rule.

The original state9 callback ignores the movement helper's return value, then reads
its termination conditions after the call. A blocked move therefore must not be
invented as an immediate termination in this model. No monotonic clock or fixed
milliseconds conversion is claimed. GS52's Z9 is a raw counter input, not9 metres.

The downstream5bc02c helper checks attributes/flags and a valid region; clamps its
positive step parameter to31; has a state9/5 facing update; reads original sine and
cosine tables using64 direction bins; calls the subworld geometry query through
5ea652 and accepts only original return codes0/4 at that stage. It then mutates
fixed-point positions, normalizes cells/regions and performs synchronization.
Those effects, exact terrain semantics, actual table values and world-scale
conversion are intentionally NOT reimplemented here. No path calls SourceOwnerMotion.

## GS52 and source mapping boundary

Pinned GS revision5988037fa7f800370581c30c23d3b12a37655a9c defines52 as primary plus
SubSkill202;202 has Next203. All have Type1/WeaponLimit256/UseAR0.52/202 use missile6;
203 uses missile51.52 Lua contains DAMAGE life and knockback, while STATE/IMME are
empty; empty STATE does not remove the knockback operation.52 L1 cost_mana is115,
life X85, knockback Z9; child routes are not enabled by this model. The original
missile6/51 profiles have not been independently recovered in this audit, and the
existing finite stationary allocations cannot be assumed compatible.

The original DAMAGE name table resolves damage_knockback to index7. The constructor
also registers the named KnockBack handler. The intermediate magic-index-to-special-
attribute dispatch relation is not yet proven by this bounded audit. Accordingly,
this model is explicitly scoped to the named handler and state9 selectors, not a
verified full DAMAGE executor.

Existing generated client metadata associates52 with11059. That is a display-only
name/family association from a client export, not proof of a historical GS/worlddb
foreign key. No new worlddb mapping, visual fallback or timing has been invented.

## Validation scope

Checked Release pure BCL project, zero warnings/errors,249632 actual assertions.
Independent test expressions use unsigned signed-order remapping, floor division
and ulong modulo arithmetic rather than production helper calls as their oracle.
Boundary tests cover all100 draw residues,0/100 immunity, no-draw non-positive values,
low-byte sign extension, state replacement, exact duration equality, distinct post-
movement state, and the positive-value shadowed15 branch. This does not execute the
original ELF, any original Lua, native movement, a queue, a server or a game.

An initial test-only unsigned-conversion overflow under checked compilation was
retained in local failure logs and corrected explicitly in the independent oracle.
The successful final sources were rebuilt after the raw-field parameter was renamed
to avoid asserting an unproven meaning. No original binary fragments, Lua or tables
are included; proof contains only source pins, selected range hashes and semantics.
