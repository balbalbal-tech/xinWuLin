# Mobile shortcut unavailable feedback

## Confirmed gap and bounded interaction

Previously a supported learned skill that was not in the current castable set had a disabled HUD button, and the number-key handler returned silently. The existing tooltip already contained current business feedback, including missing-target guidance and the server-derived Daxumi window text, but these operations did not surface it. The K panel also omitted the current general business status.

The existing six learned/profile-bounded controls now accept feedback clicks while remaining visually dimmed when not castable. Mouse and number keys use one handler: the existing castable set permits a cast intent; otherwise the exact current skill tooltip is shown once for that user operation with no cast event. Unsupported, unlearned, unknown-book, invalid-slot, text-focus and modal paths remain inert. Key repeat filtering and owner/creation callback fences are retained.

The K panel reuses the existing current business status. Its status text refresh performs no notification or cast. No new distance measurement, cooldown estimate, combo-window calculation or interpretation of a server error code is added. Missing reason text is explicitly unknown. An asynchronous server rejection continues to use the existing BusinessMain notification path; this batch does not change its consumer or attempt to keep rejected skills actionable.

Grey visual state and cast admission remain separate from a feedback click. No Host, packet, skill rule, damage, persistence or capability is changed. The existing actual cast handler still rechecks current target and skill admission.

## Validation

Based on locally validated `mobile-fuhu-mp-feedback`, integrated after map-guide and Remote46 changes. On 2026-10-17 the exclusive SDK window completed naturally with no production or fixture correction:

- Pure model build: 0 warnings / 0 errors, exit 0.
- Pure model run: eight checks passed, exit 0. The fixture links the actual shortcut book and action projection. It verifies unknown/unlearned/invalid slots, one feedback outcome per blocked intent with no cast outcome, unchanged combo/server reason text, unknown fallback, permitted cast outcome, swapped mapping and disconnect reset.
- Full Godot .NET client build: 0 warnings / 0 errors, exit 0, elapsed 1:39.27.
- All eight candidate files and 903 recorded source/project inputs were checked before compilation and again unchanged afterward. The pure model has four explicit source/project inputs.

The mouse and number-key labels in the pure test denote equivalent calls to the shared projection; this was not an injected Godot input or a live server test. Real click/key interaction, notice readability and rendered UI acceptance remain open. No GS reverse engineering is involved. Git and Library external transfer remain paused.
