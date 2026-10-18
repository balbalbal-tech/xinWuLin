# Mobile NPC option drag arbitration

Status: locally validated on 2026-10-18. Original-node baseline29 and fixed93 both exited naturally with 0. Final Godot C# build succeeded with 0 warnings/errors. Publication is handled separately by the integrator/writer.

## Exact omission and source boundary

The original `NpcMainWindow.prefab` export has a 1012 × 69 trigger/click collider on each 70-unit option row. Its serialized `UIDragScrollView` points at the option grid's original vertical `UIScrollView`. Original `UIDragScrollView.cs` forwards press, drag and wheel to that view. The current Godot adapter places real `Button` children with `MouseFilter.Stop` above `SourceScrollRegion`; only the region itself previously handled left-drag. This leaves almost the whole row unable to start list dragging. The original-node baseline reproduced the offset omission and an unintended option callback in all four cases. This is not a claim about an old screenshot or every historical unresponsive click.

Pinned source: original jian2Code commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`; exported `LegacyNpcMainWindow.json` blob `9550dd1c76cc4d0591f76573b683da878bab234c`, preserving original source commit `10997606fbcb870f23762487239e6a5fa9f7db72`. Exact source and resource hashes are in the author-side `RESOURCE_PROOF.json`.

## Narrow implementation

Only `MobileNpcOptionsScroll` and `MobileStarter261OptionsScroll` explicitly bind the new `SourceScrollRegion.ButtonDrag` partial. Ordinary NPC panels, other source lists and map input are unchanged. It forwards row gestures into the existing clamped scroll offset, without a replacement frame/scrollbar, synthetic clicks or gameplay requests.

A NEW six-screen-pixel displacement threshold distinguishes a click from a drag. Both horizontal and vertical displacement suppress a click after reaching the threshold; only vertical displacement scrolls. Positions come from the actual row/region canvas transforms and viewport screen transform. A transform change during an active gesture cancels it. Short clicks retain the original native button path. Closing/replacing the panel cancels the old gesture. Disabled rows may scroll, but the helper never changes `Disabled`, pending state, callback token, sequence or network admission.

The cancellation uses Godot 4.6.3 `Control.NotificationScrollBegin`, which clears the native BaseButton press attempt. Actual release still reaches the native button to clear press/focus bookkeeping. This relies on the shipped 4.6.3 engine, where `gui_input` signals are dispatched before BaseButton's native input handler. See [Control implementation](https://raw.githubusercontent.com/godotengine/godot/4.6.3-stable/scene/gui/control.cpp) and [BaseButton implementation](https://raw.githubusercontent.com/godotengine/godot/4.6.3-stable/scene/gui/base_button.cpp).

## Finite validation procedure

1. Apply only the new QA scene/script to unchanged base production. Build Godot C# once and run `QA/MobileNpcOptionDragProbe.tscn` with `NPC_OPTION_DRAG_MODE=baseline`.
2. Apply the three production leaves. Incremental Godot C# build, then the same actual-node scene with `NPC_OPTION_DRAG_MODE=fixed`.
3. In each stage instantiate the original JSON, actual source fonts/atlases and both production mobile option lists. Dispatch real `Viewport.PushInput` pointer events at 1440×900 and 960×600. Fixed checks cover short/subthreshold clicks, scaled drag/no callback, horizontal drag/no callback, disabled rows, panel replacement, scale change and preserved wheel behavior.

Synthetic confirmed menu receipts are presentation inputs; this test does not perform RPCs, mutate tasks, show rendered pixels or verify historical user screenshots. The serialized dynamic background `NPCduihua_bg02_f7a14d2dce.png` is not currently consumed by `SourcePrefabView`; its exact 335508-byte original blob was restored separately and is not required for the tested hit regions. The original row JSON, two actually consumed atlases, exact UTM85 font (same official blob as already recovered UTM66), and SimHei font paths are verified existing prerequisites, not new asset payloads.

## Actual results

- Baseline Godot C# first build: natural exit 0, 0 warnings/errors; 88.86 seconds.
- Actual original-node baseline: natural exit 0, 29 checks. Both normal NPC and Starter261 lists at 1440×900 and 960×600 showed offset 0 and exactly one option callback for a 12-screen-pixel drag. Short clicks and subthreshold clicks worked.
- First fixed build: natural exit 1, three CS1503 errors at the same notification call shape. The actual Godot binding exposes `NotificationScrollBegin` as `long`, while `Notification` accepts `int`. The only repair was an explicit checked conversion at three call sites. This failed build is retained; no fixed node run was attempted with it.
- Second fixed Godot build: natural exit 0, 0 warnings/errors; 92.00 seconds.
- Actual fixed-node run: natural exit 0, 93 checks. The same 12-screen-pixel gesture produced local offsets 16 at 1440×900 and 24 at 960×600, with zero callbacks in all four cases. Short/subthreshold clicks, horizontal-drag suppression, disabled-row admission, panel replacement, gesture-time scale changes, original wheel handling and modal close passed.

The baseline input inventory had 1314 broad Client/Shared source/resource files plus 21 external input/source pins. The final fixed inventory had 1315 plus 22, including the explicit type-fix receipt. Both were captured before their respective builds; the final complete inventory was rehashed unchanged after execution. These inventories cover the four actual project definitions and runtime panel resources, but are not claimed as compiler-minimum traces.

Five build/run logs and their natural exit files are retained under `integration/validation/mobile-npc-option-drag-*`; the exact hashes and the two measured result JSON files are pinned in the author-side final validation receipt. The original candidate, baseline inputs, failed fixed build and typed repair receipt remain intact. No Host/TCP test or rendered-pixel assertion was added.
