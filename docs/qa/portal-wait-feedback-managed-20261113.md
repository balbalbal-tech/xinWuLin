# Portal waiting Feedback: managed follow-up, 2026-11-13

This is a tests/QA-only follow-up based on published commit `6ae76befa3d4807ceff794771c4fd93108691db0`. Production Feedback remains SHA-256 `b8ac1c1f6f5eaadee871f5f7221cd9920f835a91cea18c71a26ed4826b5a250c`. The earlier [recovery note](portal-wait-feedback-recovery-20261113.md) preserves the source-only checkpoint before this test.

## New actual result

At 2026-11-13 05:21:32–05:21:35 UTC, complete baseline `5d6a98a2…` and candidate `b8ac1c1f…` Feedback files were independently compiled and run with the same Program, .NET SDK 8.0.428 and runtime 8.0.34. All four stages exited 0; compiler stdout/stderr and managed stderr were empty. The runner reported 2.346 seconds and all four process groups closed. This elapsed value is the runner's receipt snapshot, not an independently timed final-write measurement.

Each run produced 197 rows: 96 Read, 97 ReadGroup (including a retired enumeration guard), and four CanCancelIntent. The actual output comparison found exactly 44 changed text cells using only the two intended replacements. Other text, colors, row counts and confirmation/cancellation values were equal. Current=false/empty precede sent; pending selected and other entrances retain false CanConfirm. Inputs and original records were independently rehashed and the comparison independently repeated.

Complete source inputs, the unchanged Program, exact logs, path-neutral run summary, comparator and offline recipe are in [PortalWaitFeedbackManagedChecks](../../tests/PortalWaitFeedbackManagedChecks/README.md). No compiled binaries or SDK are included. The portable generator only prints or prepares commands and starts no processes. The preserved actual result came from the original isolated runner, not this generator.

## What this does not prove

This verifies the BCL Feedback helper, not Godot/Carrier/Main, UI glyphs/layout or picking, movement, socket delivery, server ACK or an end-to-end map scenario. Longer labels may change text-derived click geometry. No raw PE/PDB decode or separately observed loaded MVID is claimed. The prior lost native/fullClient logs remain unavailable and are not reconstructed.

At the production publication check, GitHub reported no status/check/workflow results. Absence of CI is not a green CI result. This follow-up package and any later publication have their own review and publication state.
