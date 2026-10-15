# Active local path pause from current aura13

2026-10-15. Follow-on to the dynamic self aura13 overlay. No buff, combat, physics, visual effect or new server producer.

## Original behavior is pause, not route termination

Pinned jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8:

- HeroController.Update72–82 invokes base.Update; UnitController.Update75–83 invokes Unit.UpdateTurnAndMove for an active locally owned path while alive and outside net animation.
- Unit.UpdateTurnAndMove831–848 checks IsOutOfMove first and returns0 immediately. It does not call PathMoveComponent.UpdateTurn/UpdateMove, clear the route or invoke finish callbacks. Therefore the path retains its target/progress during the restriction, and resumes when a later frame reads the cleared aura.
- IsOutOfMove961–964 reads raw property13 with mask117512160 every call. This applies to86 despite that update having no notification.
- UnitController95–100 and Unit.UpdateTurnAndMoveState744–790 still derive ordinary running state from the retained path's IsMoving/IsTurning. Root does not universally force stand or set path moving=false. Other aura-specific animations in PlayerController.myOnAttrDataChanged2495–2564 are separate combat/presentation behavior, not a generic path-stop instruction.
- PlayerController.Update1553–1555 also zeros joystick displacement using SetMoveDis(...,enterState:false). MovementComponent526–588 changes its displacement/send-state; it does not clear Unit.PathMoveComponent. Its52/53 joystick network path is not a reason to manufacture a49 in this47 path profile.
- HeroController.Start registers path callbacks at59–68; its OnFinishedMove near294 sends49 only when the path completes/stops. Unit's aura early return reaches no such callback. AutoWay.StopAutoWay4Control150–153 explicitly stops a route; no aura early-return call goes through it.

AutoWay.SyncMove4AutoWay187–197 still sees the retained moving path and can send periodic48 during a source pause. This is not termination or a49 trigger. The existing finite local profile has no newly restored periodic48 producer in this patch; that pre-existing difference is not silently expanded here.

## Minimal runtime change

The facade's existing current-state movement permission helper is reused for both frame advance methods. AdvanceRepeated returns without advancing or draining packets when disallowed. AdvanceOnePath gives the actual Godot caller an equivalent guarded entrypoint; BusinessMain now calls it instead of invoking OnePath.Advance directly.

The current active operation, target, one-shot usage, and motion's moving/animation tag are preserved. No49, replacement47 or artificial ACK is sent. Silent86 and notified84 have identical frame-position permission. On removal, the next frame continues the same target. No restricted-frame elapsed time is stored: BusinessMain still updates its motion timestamp each frame, and repeated state already consumes capped per-frame deltas. Explicit user stop remains permitted while rooted, and removal cannot revive an explicitly stopped route.

Server64 relocation, server49/stop-smoothing consumers and map/connection retirement are not routed through this frame gate. Unit's independent net stop-smoothing branch is not incorrectly frozen by the aura check. Direct low-level movement state methods remain model primitives; the production input/frame owner is the facade.

This patch restores the local finite path position pause. It does not claim original aura-specific animation/FSM effect recovery or live server production of aura packets. Network rootY and existing projection offsets remain unchanged.

## Verification scope

Tests compile production facade and state dependencies and drive actual82/84/86 decoding. They exercise both movement profiles and both update forms: progress before root, frozen position across large frame deltas, same active route/moving tag, no writer/barrier mutation, immediate unroot continuation without catch-up, unchanged packet ordering, explicit stop under root and no post-stop revival. They also retain the previous dynamic-aura/ownership/profile-domain regression assertions.

BusinessMain's changed call site is source inspected; full Godot build and visual integration belong to the coordinated integration run. Console fixture does not claim an actual network/server/Unity/Godot run.

Validation outcome: production console compile0 warnings/0 errors;121 assertions PASS, final driver35194 exit0. Initial test incorrectly bounded one-path resume by continuous speed*0.1; the established one-path model uses18Hz discrete steps with fractional remainder. The corrected assertion compares exact position to an uninterrupted control consuming the same two normal frames. It passes and proves rooted-frame time did not accumulate without changing that existing model. No production change was needed for the fixture correction.

Integration dependency: Client preimage is the frozen dynamic-aura postimage Git blob30cd4d3e574c980d4ee372b122e33a8a27bf263b. At20:12 official main still read0454e73 (localmove), so dynamic-aura must publish first; do not overwrite main directly with this dependent batch before its predecessor. BusinessMain official preimage2ee16628628739b10d76bb05b0d48930bf0e53e1 matched. Exact hashes are in the publication manifest.
