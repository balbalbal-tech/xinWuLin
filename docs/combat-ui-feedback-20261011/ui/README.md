# Feedback UI component: actual R4 acceptance

The original retained Godot controls passed **359 assertions**, with **11 real pointer Downs and one cast intent**. This component uses a synthetic saved skill model and gate. It does not start a Host or load an authenticated gameplay world.

- Seven physical/content viewport combinations each checked nine original HUD receivers: 1280×800, 1280×720, 1024×768, 1920×1080; 1280×800 with 1440×900 and 1024×640 content; then the 1440×900 content case after binding. All receivers were at least 40 physical pixels, inside the safe area, in one non-overlapping row.
- The skill-list and selected-detail/chooser panels had zero offending visible-content nodes. Each excluded only the same inert, empty, disabled original close receiver. The predicate requires Ignore pointer, None focus, no text/icon and all six empty styles; it excludes only that receiver's own rectangle. Children, enabled controls, actual art and text retain the original four-canvas-pixel safe-area gate. Fourteen native predicate positive/negative checks passed.
- Original controls opened the modal, selected GS24, chose level 1 and bound a HUD slot. With the current sword incompatible with the blade requirement, a real explanation click displayed actionable Chinese current/required-weapon text and sent zero cast intents. Notice and feedback labels had safe nonzero rectangles, nontransparent text and at least 12 physical-pixel font size.
- A ready original sender sent one intent; a pending second physical press did not resend or navigate. Modal input did not leak to the world, and retired callbacks could not cast or rebind.
- This stage exited zero, with zero hard diagnostics and natural child release. The independent review performed 47 evidence checks; those checks are not added to 359.

The earlier failures remain recorded: R2 stopped after 173 passing assertions at a stretched physical hit-area gate; explicit viewport-screen composition and per-collider physical fitting corrected that issue. R3 stopped after 253 at panel bounds because an inert empty receiver was classified as visible content; R4 adds bounded diagnostics and the narrowly tested predicate. The 40-pixel hit-area and 12-pixel text gates were not lowered.

A separate R3-producer real-Host run passed 281 assertions using the same production code: wrong-weapon explanation, target first selection, second-click approach with Saved stop and one compatible cast, a different-target original HUD cast, and normal return/logout. Its GS78 results were one Damage50 and one Miss0. That evidence is separate from this R4 component producer and count.

No screenshot was captured and no pixels were approved. This report does not establish the surrounding 22-stage integration result, complete skill coverage or original animation/effect parity.

Entry: `res://QA/CombatUiFeedbackProbe.tscn`. Output: `COMBAT_UI_FEEDBACK_OUTPUT`. Optional future renderer capture: `COMBAT_UI_FEEDBACK_CAPTURE=1`; enabling the flag is not evidence that capture or pixel review occurred. See RESULT.json for exact source/producer identities and viewport cases.
