# Original pursuit, escape, anchor and disengage boundaries

Static only. Independent review checked original PT_LOAD bytes/asm hashes and narrow stated boundaries, not exhaustive strategy/heartbeat/callee semantics. No new algorithm/runtime score or production changes. Existing arithmetic and reset helpers are referenced rather than copied.

---
# Escape and area-anchor requests are different original strategy behaviours

Static original ELF only; no original execution/emulation or production changes. Reuse the already recovered registry binding-map and ActiveAttack2Core rather than treating all AI as one strategy. No additional pure runtime is needed for this narrow source reference.

## Escape registry9

Original KEscapeAI constructor 566A70 uses vtable address point 1C217B0, member30 token69/adjust0 => virtual offset68 => E0A4C2. The existing original registry map proves slot9 binding; evidence.json independently captures actual constructor and vtable bytes.

E0A4C2 rejects null self/other. It reads other position before self position through 5FFC8A. Each destination coordinate is wrapped DWORD `2*self-other`; if this signed coordinate is greater than self, add200, otherwise subtract200 (including equality). It calls 5ACA52 with command2, computed XY, self+70, remaining operands0; then returns1 regardless of the request's return. There is no anchor-field read in this function. These native coordinate values are not metres and the request is not proof of accepted navigation or arrival. Escape9 is therefore not evidence of return-to-spawn.

The shared tick and real held member image remain dependencies: this package does not execute a mutable member-pointer interpreter, install registry9, or claim every caller reaches its request.

## Area-active registry10

KAreaActiveAttackAI constructor822904 uses address point1C22F90 and member30 token61/adjust0 => virtual offset60 => E0A2DE.

E0A2DE reads self and target positions then calls original506118. It compares the returned signed distance to self+F10. Only `distance > F10` enters the anchor-request branch. This is self-to-target distance, NOT self-to-anchor distance.

That branch calls 5ACA52 command2 with current self+98/+9C and self+70, remaining operands0. It does not inspect the queue result; it returns the initial local0, unlike the final successful attack-request branch's local1. The meaning and initialization provenance of +98/+9C remain to be established before calling this “birth/spawn”. No target clearing or healing writes appear in this branch. Subsequent common tick/follow behaviour is outside this narrow reading and must not be assumed suppressed by a return value0.

The other branch performs original weighted selection/current-skill/actor-target range work and may request command3; its full skill effects are not recovered here.

## Loss of target is not a universal home command

Reuse published ActiveAttack2Core: its fixed-strategy ClearTarget clears EFC/F00, sets F24=1 and clearsF5C, then returns. A later targetless tick may invoke IdleWander around current Position with native width512. Its timed escape switch9 is distinct from the area-anchor member above. These existing bounded specializations do not establish a rule for every mutable strategy or prototype.

## Adaptation boundary

A future NEW leash/return-home policy may deliberately use the configured source spawn and server navigation, but should be documented as NEW unless the actual source prototype's strategy and original anchor initialization chain are proved. Do not import 200/512/18 into Unity world units or wall-clock seconds, assume return heals HP, or claim every target loss returns home. No AI balance or current default retaliation is modified by these files.

## Common-tick continuation (additional original slice)

At E09503 the shared tick calls actual member30. Its zero return takes E0955D, checks and dispatches memberC0 at E095D8 rather than immediately stopping. The captured Area constructor explicitly sets C0=E1/adjust0, whose actual vtable slotE0 is E0B4D0. Therefore the anchor-request branch can be followed by the approach/escape member within the same tick. This proves control continuation, not which queued move will execute or arrive. Full common-tick admission and mutable strategy identity remain prerequisites; do not claim unconditional dual successful moves.

---
# Anchor coordinate provenance: a creation record and a later reset

Static original ELF only, not a complete spawn/respawn recovery. This narrows the unknown +98/+9C input to the separately captured area-strategy command2 branch.

4CA85E..4CA9F5 receives an input record in RDX. It reads record+40/+44 before calling 4B306A, then supplies the captured values to 4CB242 with final register argument16. If that call returns null, it logs and returns null. If nonnull, it freshly reads record+40/+44 and writes them to the returned object's+98/+9C, stores the incoming final integer into+A0, and copies record+20 string to+AC. The caller therefore supplies both creation coordinates and the later anchor fields, but the reads are separate: no immutable-record guarantee is invented. The full creation callee, record parser and caller admission remain required. No source population row is equated with this raw record without a mapping proof.

The slice5BF93D..5BFA11 (within fullFDE5BF1E6..5BFCB6) shows a later conditional reset. It passes actor+AC/current+A0 through current subworld's6DC41E; only nonzero proceeds to6DC642 with two output locals. Only returned value != -1 writes those locals to actor+98/+9C, then returned value is written to+A0. Earlier full-function eligibility and callee semantics remain unproved here. We do not label the output a random spawn, teleporter or healing operation.

Thus these fields can be changed by an observed lifecycle path. It is not justified to call them universally immutable original birth coordinates. A NEW return-to-source-spawn feature should bind its own authenticated spawn/generation/world, not import these offsets or assume their precise original lifetime.

---
# Disengage flag is a gated maintenance transition, not a home-arrival event

Static original ELF slices only. This closes one previously explicitly unknown caller of the already recovered child1240 full-reset5E2022. It does not recover the complete heartbeat's entry conditions, scheduler cadence, healing policy or navigation.

The known fixed-strategy target-clear sets actorF24=1 andF5C=0. In a separate maintenance function5AFB1A, the captured outer branch at5B0782 requires actor14D0 !=0 before the following section. Flags1448&4000 can take additional recovery work before the F24 branch; this is not a claim that every live NPC reaches it.

At5B0931, onlyF24==1 increments F5C with native wrapped DWORD+1, writes it, and freshly reads it. It compares for exact equality to freshly read global126F84 doubled with DWORD wrap. A skipped equality is not converted to >=. If unequal it bypasses to5B0BB0. This is an invocation counter under unknown outer cadence, not a wall-clock duration.

On equality it first clearsF5C. It reads attribute5; only if zero does it read attribute6. Either nonzero setsF24=0 and bypasses. Both zero call5E2022 on actor+1240 then setF24=2. The previously captured exact reset zeros all three index/score/frame arrays AND the modifier array plus scalar fields; therefore this delayed maintenance route differs from invalid-entry retirement which clears only index and score. No target direction or anchor position is read in this transition.

The F24==2 branch computes an increment based on attribute1/config126F80 with the captured >200000 arithmetic split, then applies it to attribute2 through60ABE0 and caps under a further comparison. This file preserves the original span rather than asserting a universally reachable heal or mapping units. There is no home-arrival predicate in the captured branch. The attribute mutation helper, all earlier heartbeat gates and actual invocation rate are required before implementing a runtime equivalent.

Adaptation: do not equate target loss with immediate full HP, a guaranteed return command, or an unconditional timer. A NEW ordinary leash/home recovery rule must state its own intentional differences and preserve current server-owned life/HP/receipt authority. No current gameplay is changed here.
