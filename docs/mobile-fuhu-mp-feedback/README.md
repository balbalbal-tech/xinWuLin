# Fuhu MP feedback

## Confirmed gap

The existing mobile cast gate requires current server-received MP of at least 8 for skill 46. The HUD previously combined all six skills into one generic reason: another usable skill could yield an invitation to cast while Fuhu itself was disabled. The generic MP/cost line did not explicitly identify insufficiency, and the shortcut panel showed only learned level and slot.

This bounded change adds the explicit Fuhu MP condition to its HUD tooltip, learned row, row tooltip and selected-skill detail. Unknown/invalid MP is displayed as unsynchronized, actual zero remains a known insufficient value, and a value at or above the requirement states only that the MP condition is satisfied. It does not promise a cast or predict the post-cast MP balance. Other skill rows do not receive this Fuhu-specific message.

The existing `>=8` admission predicate is extracted unchanged into `MobileFuhuMpRequirement`, shared by the existing gate and the pure presentation projection. The server-received `Presentation.CurrentMp` is passed without a default. No Host, damage, packet, cooldown, target, weapon, learned/profile, or persistence rule is changed. Prior generic Fuhu text on every skill tooltip is replaced with this skill-specific feedback.

Current cooldown display and refusal notices retain their existing consumers. This batch does not claim that every equipment qualification is projected into the six-skill HUD. Equipment inspection remains its separate current-owner flow.

## Lifecycle and validation

Feedback is cleared with the existing HUD owner reset. Any MP change refreshes an open skill list; stale choices are closed during that refresh. Skill ownership and dispatch remain governed by the previously verified shortcut book and cast gates.

Based on locally validated `mobile-combat-shortcuts` and integrated after the remote-tail-effect batch. On 2026-10-17 the exclusive SDK window completed naturally with no production or fixture corrections:

- Pure model build: 0 warnings / 0 errors, exit 0.
- Pure model run: all eight checks passed, exit 0. Actual production requirement/projection are linked. Checks cover null, invalid, known zero, one below threshold, exact threshold, large known value, equivalence with the prior `>=8` predicate and distinct fresh observations.
- Full Godot .NET client build: 0 warnings / 0 errors, exit 0, elapsed 1:32.85.
- All nine candidate files and 896 recorded source/project inputs were verified before compilation and rechecked unchanged afterward. The pure model has three explicit inputs.

This proves the feedback projection and full C# integration compile. It does not claim real mouse/keyboard interaction, live server casting or rendered UI acceptance. No GS reverse engineering is involved. Git publication and Library transfer remain paused.
