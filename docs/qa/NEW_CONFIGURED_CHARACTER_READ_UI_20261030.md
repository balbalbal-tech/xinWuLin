# Original character panel: confirmed read-only projection

## Existing gap and source identity

The default configured-world route already has original `LegacyMainWindow`, but its `$AttributeBtn` is disabled. The unrelated older `GameUi` route maps that control to the inventory, not a configured-world character view. Do not confuse the character selector/creator with an in-world attribute window.

Use the existing `LegacyRoleBagForm.json` (`66f8085426932bd22d2d2027963a49eeefc1eda2`), specifically `$RoleAttributeForm?`, original artwork, original tab and original close control. All 19 UI inputs (the HUD/form JSONs, atlases and fonts) were byte-checked against Git blobs at `ff8e5df0cc2e0532917d6a4703a1d9063bb6ff54`. They are unchanged, not republished as new art. The standalone character pane is translated from the left side to center; the content is explicitly a NEW plain-text read-only adapter, not recovered original attribute semantics.

## Data and limits

- Level is `manualLevel.DisplayState.DerivedLevel`, **not** creation seed level, a local counter or an inferred growth formula.
- Earned, spent and available experience remain distinct accepted ledger fields. No original level-progress bar or automatic-upgrade percentage is inferred.
- HP/max HP use `CurrentOrdinaryPlayerLifeDisplay` for default ordinary play; optional Field health uses its existing roster/owner/world admission. If no accepted health is available, no health row appears.
- The configured-world Join reply has no authoritative character name. The local request's `新侠客` is **not** a confirmed name: no name is displayed. MP, equipment, combat power, five-element and other unknown source sample attributes are hidden, not zero-filled.
- Opening the panel adds no read/write/upgrade/equipment protocol or server operation. The already-admitted snapshots remain the only input. Existing background state reads/cancellation behavior is not replaced.

## Ownership and input

The presentation carries the exact transport reference, local and receive generations, accepted character/server generation, map and epoch. Current scope loss, reconnection, travel, death/unavailable admission or focus loss retires the visible panel. Refresh does not reopen a closed panel, even for a late same-owner snapshot. An explicit open is required.

The original HUD attribute entry cancels click-attack/NPC-approach/unsent move/portal intentions and uses the existing close-other-panels path. An already accepted server movement may finish; closing the character pane does not resume prior intentions. Actual Main keyboard/pointer handling, basic-attack, NPC-approach, manual-upgrade and guide gates recognize the character foreground. No ordinary-pose or chase algorithm is changed.

The panel is pointer-transparent outside its authored controls, so the separate explicit reconnect/quit header remains reachable. Unhandled world input is consumed while it is open; original close/Escape and focus loss release the view.

## Validation

**50 focused engine checks passed**, native exit 0 / 1.75 seconds / 498,676 KiB peak RSS. The actual full Client compiled in the 96.15-second candidate build; its aggregate stopped only on a harness nullable diagnostic. After correcting that test, the final complete project-graph build passed **0 warnings / 0 errors** in 3.76 seconds. The focused engine harness references the **actual full client project**, not fake UI/Main types. Its subclass suppresses only automatic connection/startup/teardown; it invokes the product Main early-input/modal gates. Snapshot fixtures are synthetic already-admitted data, not evidence of a live TCP/server session. Headless geometry/pointer checks are not Windows/GPU or whole-world visual acceptance.

## Integration

This batch is independent of the frozen pending-dialogue batch. Existing-source narrow changes are based on the frozen ordinary-pose/client overlay. Apply **after** that overlay; do not replace Main with older remote content and drop `TickOrdinaryPose`/`RuntimeAttackPose`. Root owns all Git writes. No original GS/APK was executed, no skill or item action was added.
