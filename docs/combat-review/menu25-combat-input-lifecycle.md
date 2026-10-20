# Menu25: retire stale local combat gestures

## Grounded defect

`BusinessMain` previously had no focus-loss notification handler. Both mobile practice and menu25 root-blade input store a press until release, then store a release until the physics pass. Losing window/application focus in either interval did not retire this intent. Returning and releasing on the already-selected target could invoke the same-target basic attack adapter. The adapters correctly authorize at most one request, but the initiating gesture was no longer current.

A second interval exists when a modal/text field becomes active without an input event. The physics adapters discarded a queued release while blocked but did not cancel a held press. Once the UI closed, the old press could still complete. Opening K and closing it before a physics pass also needed an immediate cancellation boundary.

## Change

- Track application and window focus independently. A focus-in for one does not override focus-out for the other.
- Focus loss immediately retires unsent practice, root-blade, corpse-pick and target-cycle gestures. It preserves the selected target, selected skill, confirmed resources/cooldowns and server-owned accepted work.
- Practice/root-blade readiness rejects input while unfocused; practice keyboard shortcuts do too.
- Physics selection passes retire held and released gestures whenever the existing readiness gate is unavailable, including modal/text/map/life conditions already in that gate.
- K opening/closing cancels the associated world gesture immediately, before any subsequent physics pass.
- No cast, movement stop, autoattack, retry, auto-approach, protocol change, server rule or accepted-root cancellation is added.

## Verification and limits

Run `dotnet run --project tests/MobileCombatInputLifecycle/MobileCombatInputLifecycle.csproj`.

The standalone probe links the production lifecycle leaf unchanged and passes 15 checks: focus-out, both cross-order focus-in combinations, fresh input recovery, unrelated notifications, ready-frame preservation, modal/text/owner interruption and recovery, root life gate, and retention of selected/accepted state. It deliberately substitutes readiness and pre-existing cancellation methods; it is a routing regression, not real Godot mouse delivery or server acceptance evidence. Integration wiring is inspected separately and full client compilation is performed by the parent integration lane.

Real desktop focus-loss while holding a pointer and before a physics tick still requires a future GUI acceptance run. Existing owner/scope/creation/death checks remain the map/target authority; this change does not replace them. No original binary or remote environment was used.

## Original-versus-NEW behavior

This is a defensive NEW-client local intent lifetime rule, not a claim that the original client had this exact notification handling. Explicit fresh actions remain required. All authoritative admission and outcomes remain in the existing Networking/server paths.
