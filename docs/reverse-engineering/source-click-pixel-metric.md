# Source mouse threshold: pixel metric and exact boundary correction

Source pin: `10997606fbcb870f23762487239e6a5fa9f7db72`.

## What the source actually says

`Assets/Scripts/Assembly-CSharp/Character/HeroController.cs:123–153` records `Input.mousePosition` on mouse-down, sets `m_clickMoved` only when a held-button frame has `delta.sqrMagnitude > 16*16`, and calls `MouseClick` on release if that flag is false. Therefore held-motion distances 15 and exactly 16 are clicks, 17 is a drag, and an excursion followed by returning to the press point remains a drag. The release branch has no fresh distance check.

The source Hero branch uses `GetMouseButton(0)`, meaning left-button input only. The existing Godot adapter also accepts right-button gestures as a retained legacy/demo migration extension; that compatibility behavior is not attributed to the original Hero input. This narrow patch does not remove it.

The earlier recovery summary and exact-16 test were wrong. This change corrects them rather than claiming that source required strict release distance `<16`. In particular, a release at a different location without any observed held-motion excursion is not rejected by a new distance rule: the source does not provide that rule.

Unity documents `Input.mousePosition` as pixel coordinates across its screen/window, from `(0,0)` to `(Screen.width,Screen.height)`: [Unity 2020.3 Input.mousePosition](https://docs.unity3d.com/2020.3/Documentation/ScriptReference/Input-mousePosition.html). This is not the source UI's 1440×900 design coordinate space.

Godot documents mouse `Position` in `_Input`/`_UnhandledInput` as coordinates of the containing viewport: [Godot 4.6 InputEventMouse](https://docs.godotengine.org/en/4.6/classes/class_inputeventmouse.html#class-inputeventmouse-property-position). Its `GetScreenTransform()` maps those coordinates to the containing window-manager screen coordinates: [Godot 4.6 Viewport](https://docs.godotengine.org/en/4.6/classes/class_viewport.html#class-viewport-method-get-screen-transform). The term screen pixels here follows these APIs; hardware pixel density/HiDPI behavior is not independently measured by this slice.

For the reported 1180×737 window with 1440×900 logical viewport, X/Y scale is approximately .819444/.818889. Applying the old threshold directly to logical positions meant a 16-logical-unit limit of approximately 13.11 screen pixels, wrongly rejecting a real 15-pixel motion.

## Narrow adapter

`SourceClickGesture.Observe(InputEvent, Transform2D)` and `Begin(InputEventMouseButton, Transform2D)` accept the viewport-to-screen transform. Production Main passes `GetViewport().GetScreenTransform()` to both. Identity overloads remain for unscaled fixtures.

Only the transform's basis is applied to motion displacement. Its desktop translation is ignored so relocating the window does not create a mouse excursion. A basis change during the gesture cancels it, preventing a resize/re-scale from manufacturing a click. UI rectangles, event positions for GUI hit-testing, and world picking remain in their existing logical viewport coordinates.

Held motion records drag if screen distance exceeds 16, with 0.001 screen pixel numerical tolerance. That tolerance is explicit: inverse float32 stretch produced measured round-trip errors up to about 0.000061 pixel at the exact boundary in the tested window. It prevents treating exact 16 as 16.000061; it does not affect 15/16/17 pixel behavior. Motion at 16.01 pixels is tested as a drag. Invalid/nonfinite transforms or positions cancel or prevent clicks.

On release the adapter consumes the prior drag flag once and does not introduce a new release-distance check. Unlike Unity's per-frame `GetMouseButton` polling, the Godot adapter observes dispatched mouse motion events; it cannot reconstruct an excursion never delivered by the platform. Focus loss, UI interception and map transitions still cancel via the established calling code.

## Verification and limits

`tests/SourceClickGesture` directly compiles the production `SourceClickGesture.cs` into a .NET executable against the installed GodotSharp math types. It invokes the same primitive handlers used by the actual event wrappers, without constructing native engine input objects or starting Godot.

248 assertions pass across identity, 1180/1440 × 737/900 scale, 2× scale, non-uniform scale and rotated basis, with varied screen origins, X/Y motion, 15/16/17 boundary, out-and-back drag retention, release-once behavior, motion/release resize cancellation, desktop translation, nonfinite motion, explicit cancellation and 16.01 pixel rejection.

The existing SourceRenderingProbe now expects exact 16 to click and 17 to drag, and passes its viewport screen transform. The corrected fixture has 21 checks. It was updated but not rerun in this slice because the parent owns the active real GUI testing window. The historical 20-check report is not a pass for these changed expectations. End-to-end real-window input, live GUI interception and final full-client build are separate parent-run gates.
