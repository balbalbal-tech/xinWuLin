# Mobile equipment inspection keyboard access

The existing read-only test-attribute entry, refresh action and close action now use `FocusMode.All`. They retain their original callbacks and owner, panel epoch, revision, busy, text-focus, waiting and reentry checks. No equipment mutation control is enabled or changed; no new network request or automatic refresh is added.

Baseline: `fd565cb52c926a388e45db8056653a6bcf654d1d`, inspection source blob `2bd195e7af22c166c24caf681ce0320aa4c7ecc8`.

`python3 tests/MobileEquipmentInspectionKeyboard/check.py` verifies the exact three source changes and unchanged remainder. This is not an input-event simulation. `SourceDepthButton` only overrides pointer hit-testing; actual Tab navigation and Enter/Space activation still require native UI acceptance. The complete modified partial and exact `SourceDepthButton` class compiled against the real GodotSharp 4.6.3 API and .NET 8 reference assemblies with narrow outer business/SourcePrefab facades. The final direct-csc `/noconfig` pass exited 0 with no diagnostics. No output DLL or engine was executed; this is not a full client build.

Manual acceptance: enter the enabled test-attribute entry with Tab; activate it; tab between refresh and close; confirm refresh stays disabled while waiting, and close/reopen or equipment rebuild cannot revive old callbacks. Verify no equip, level-up or other mutation action became focusable through this change.
