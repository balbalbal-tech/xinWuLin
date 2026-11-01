# Four native destinations across a failed window and lawful continuation

Evidence only; zero product changes. These windows are separate and retain their original outcomes.

- **Original FAIL:** 40 checks / 14.62 seconds. One actual guide Travel completed, map 71 → 29, ending at epoch 18 / HP 100. The fixed 45 genuine wheel inputs did not make the next map-107 button visible; the original visibility assertion correctly failed before clicking it. Maps 107/22/33 were not visited in this window.
- **Independent continuation PASS:** normal selector reconnect from the complete map-29 terminal, then actual guide routes 29 → 107 → 22 → 33. Main passed 72 checks in 20.856 seconds, ending map 33 / epoch 22 / life 2 / HP 100, level 1 / earned 70 / spent 0. No Attack, Revive, inventory or quest action was issued.

The QA continuation reads actual scrollbar/target geometry and hover ownership and sends ordinary wheel events; it never assigns scrollbar values or bypasses the clipped-visibility assertion. Measured movement was 32.5 pixels per wheel. After 45 steps, 49 pixels remained; `ceil(49 / 32.5) + 2` allowed at most four extra steps (49 total). The target became visible after 47 actual wheels in 0.960 seconds and was then clicked normally. The scrolling bound stayed five seconds and the whole Main bound stayed 85 seconds. Wrong hover, no progress or retired controls fail closed. This is a measured QA-input correction, not a product scrolling fix. The earlier intermediate draft was not run.

Independent Store audits verify the first complete source prefix through 189 and terminal 192, then the continuation's exact prefix through 192 and terminal 197. Changes are normal resumes and the corresponding one/three Travels; existing life, XP, inventory and prior map states remain preserved.

Seven original safe files are unchanged, including measured actual wheel observations. This adds map admission/resource/roster and scoped readonly-ledger evidence for 29/107/22/33 across two windows; it does not convert the original FAIL into a pass or establish combat/quest coverage. The 31-map API matrix is a separate evidence layer, and retained populations are not original GS spawn totals. No private character values, credentials, raw saves or raw protocol payloads are bundled. Headless execution is not renderer/pixel acceptance; renderer/default-on remain HOLD.
