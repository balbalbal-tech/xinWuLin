# Current keyboard slot rejection feedback

Independent base a9599bf2. On a logical main-row 1–9 key already owned by the current legacy CombatTest HUD, an unsuccessful dispatch can call the existing ShowCombatTestHudReason only if the same HUD epoch/source/slot and book epoch remain current and the current binding Gate actually refuses. Successful event dispatch does not add any notice or overwrite approach/queued/result records. Mouse paths remain silent on stale/disabled senders. No new interpretations of server errors or automatic retries.

The shared dispatch bool means the existing event delegate was actually invoked, not that a server accepted or hit anything. No subscriber returns false before TryCast and therefore does not strand its one-shot pending latch. Real subscribers, Gate and the existing controller chain remain unchanged. No second cast. The number layout exclusions remain logical Keycode main-row only, not physical/keypad keys.

No range-HUD code/wording from the separately blocked batch is included. No charge-count implementation or original cooldown-equivalence claim. No network, permission, cost or default flag changes.

Controlled verification runs real input method, extracted actual current/dispatch bodies and real SkillBook with fake Godot input/visibility facades. ShowReason is a recording facade here; its existing production implementation is unchanged and full HUD compiled against official GodotSharp 4.6.3. Includes success/no-overwrite, pending/known Gate rejection, silent mouse, missing subscriber/no pending latch, and invalid owner/hidden/focus/epoch silence. API artifact not executed; full client, native keys and live server untested.

Portable `python qa/combat-slot-rejection-v1/run.py SDK_ROOT GODOTSHARP_DLL` reuses committed combat-slot-hotkeys-v1 UiFacade and combat-skill-record-v1 Global/SharedDtos. Runner syntax checked only; recorded local frozen-input execution is in VERIFICATION.json.
