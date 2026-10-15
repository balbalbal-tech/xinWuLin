# Mobile network-phase deadline

NEW local UX policy, reusing the current monotonic120000ms client limit. Successful selection reply waits for44; valid43 waits for next44; exact local geometry completion/sent45 waits for42. Each real transition starts its own wait. Valid44 clears the previous wait before entering Loading, valid42 clears it before InMap. Scope retirement, disconnect, leave and failed selection retire it. Wrong-owner/wrong-phase packets retain existing rejection and cannot renew the wait.

Asset Loading is excluded from this helper: the existing Business scene timer still owns its bounded loading/hero readiness protection. There is no second asset-loading countdown, no packet retry, no GS/frame/ACK claim, and no server timing change. An expired wait closes only this facade through its existing Fail path.

Production is a single successor MobileBootstrapClient.cs after the control-response watchdog (which itself follows217). The multi-map author received this exact stable source as their base; do not publish the later map changes ahead of this successor.

Validation: recovered isolated Debug build, zero warnings/errors; real loopback peer614 checks PASS, simulated monotonic time, actual matched Pongs, all three missing-packet waits, no duplicate Loading timeout,42 completion, helper retirement/reset. Driver26321 exited0; build/test/driver exit markers are0. Initial9166 monitoring was interrupted and its partial log is not counted as PASS; recovery used fresh artifacts/TMP/home without changing sources. No engine or broad regression was run.
