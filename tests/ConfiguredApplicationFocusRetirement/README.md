# Configured application-focus routing fixture

First guarded run passed32 routing checks; no OS or complete Main scene was tested. Production input is the entire actual `client/Business/New_ConfiguredWorldMain.SourceMotion.cs` partial, source-linked directly. Its only change adds application focus-out to the existing three-cancellation branch.

`Adapters.cs` provides fake Godot Node/input/Viewport, fake presentation/DTO shapes and other Main-partial fields. `CancelClickAttack`, `CancelNpcApproach` and `CancelAll31Motion` are local-state spies, not real owner implementations. The actual production `_Notification` and `CancelSourceMotion` methods execute. Selected-target/accepted-request objects and send counters are sentinels: they do not verify server reconciliation or real Godot lifetime behavior.

The fake Node constants come via `extern alias GodotApi` from the real installed Godot4.6.3 Release GodotSharp.dll with `Private=false`; constants are not hand-copied numeric guesses. The DLL and its XML documentation are SHA-pinned in input-pins.json. Documentation supports desktop/mobile application deactivation and says desktop window defocus also occurs when leaving an application. The change is defensive notification coverage, not a reproduced desktop bug.

Planned cases: application-only, WM focus-out, close, unrelated notification, duplicate application event and WM then application, each optional source-motion setting. No copied/reimplemented notification predicate is used. Actual first-run count:32.

Run only in the coordinated exclusive shared lock using owner_run.py. Hard target2MiB, original120s/group1024MiB/process768MiB, disk preflight2415919104B and stop2281701376B. No full Main scene, OS event delivery, real TCP/server ledger or frozen target is exercised. Static real cancellation/reconciliation call sites are documented in `docs/combat-review/configured-application-focus-retirement.md` and are not called by these spies.

Actual3.01s, group296236KiB/process151312KiB,364544B, exit0/no guard failure. See first.log.txt, first.log.result.json, first.disk.json and post-input-pins.json. All input hashes unchanged; shared lock reacquired/released after completion.
