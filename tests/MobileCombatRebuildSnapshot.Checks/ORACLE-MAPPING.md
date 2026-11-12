# Oracle map and negative baseline

The expected functional behavior is from the source's existing exact-reference callback guard and the neighboring `BusinessMain.MobileCombatLesson.cs` cache lifecycle, not a new server rule.

| Scenario | Source executed by planned fixture | Controlled premise | Observable |
| --- | --- | --- | --- |
| Initial and stable render | Open, Close, Render, Process, Generation and corpse-current methods | Eligible supplied current corpse/query reply | Render arguments; stable token; zero submissions |
| Same-signature new lesson | Process and Render, then captured callbacks | Distinct value-equal lesson record | New render/token; old rejects; current submits once |
| Swap before next render | Captured callback; subsequent Process/Render | Current lesson replaced before next process call | No submission while stale; current action after render |
| Same lesson, changed state/error | Process/Render and callbacks | Same lesson object, different snapshot state/error | New render and state arguments; Ready-only controlled eligibility |
| Null then nonnull | Process/Render and callbacks | Supplied Loading/null then Ready/non-null | Null cache; disabled arguments; no stale submission; later current action |
| Close/new owner | Close/Open/Process/Render and callbacks | Explicit owner replacement and fresh supplied reply | Cleared fields; old owner unchanged; only new owner's trace submits |
| Repeated click | Captured callback before/after Process | Controlled submit changes state to Loading/pending | One submission; retained/new loading callback rejects |
| Invalidation | Actual corpse-current method and callback guards | Controlled creation/death/lesson-generation/owner change | Retained callback rejects; invalid corpse processing closes |

All target checks in the changed-generation lesson case are preserved in source. This case rejects due to changed lesson identity and does not claim independent coverage of every deeper generation-guard branch. The new-owner case similarly verifies fail-closed composition without proving live network-owner admission.

Baseline mode invokes the identical original complete production partial. It asserts the old same-signature render does not refresh and the stale callback refuses submission. Candidate mode requires a refresh and a usable current callback. No Python reimplementation is used as a C# execution oracle. Neither mode has run.
