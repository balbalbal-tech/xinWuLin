# Lesson snapshot identity: controlled client regression

Baseline: `3ba99fcbe3bffa57d0e7e9507e18118b3a0ec4eb`. Fresh verification completed 2026-11-12 08:37:47 UTC.

## Change and scope

One production file changes: `client/Business/BusinessMain.MobileCombatLesson.cs`. Rendering now deduplicates only when both its visible signature and the last rendered inner `Lesson` reference are unchanged; Close clears that reference. The inner object is used rather than the newly allocated snapshot wrapper, so stable per-frame ticks do not recreate the view.

This preserves all existing NPC/scope/creation/death/token guards and the strict captured-Lesson reference check in Learn/Supply callbacks. It adds no query, retry, cancellation or optimistic resource change.

The issue established here is a controlled protocol consistency case: real Receive accepts a new Changed snapshot with equal visible fields and owner revisions; if only an omitted field such as `Combat.ServerTimeMs` changes, a signature-only cache can leave an enabled view bound to the previous Lesson object, whose callback safely rejects submission. The fix refreshes that view without weakening the callback gate.

## Actual tests

Four sequential direct offline compiler/runtime commands exited 0. Complete output was compared to the exact CHECK label sequence and PASS line for each run:

- 24 existing pending-reopen assertions passed against the new whole controller.
- 10 new snapshot-identity assertions passed: valid supply offer, unchanged-reference tick stability, real Receive replacing the object at equal revisions, old callback rejection before redraw, equal text/signature with a rebound view after redraw, old callback rejection afterward, stable new-reference ticks, exactly one explicit real Supply, repeat/pending/no optimistic Gas, and Close plus late reply without restoring old view/callbacks.

The published fixture sources remain unchanged. Historical19/20 suites were not rerun in this window. New source bindings regenerate the reused production excerpts and bind the current whole controller independently, without rewriting historical source-manifest evidence.

Actual duration: 4.347 seconds. Peak sampled process-tree RSS: 167,649,280 bytes. Counted run output: 8,124,133 bytes. Combined command stdout/stderr: 2,382 bytes. Input identities matched before/after; all child processes closed and the singleton lock was released. No retry was performed. These are sampled watchdog measurements, not known hard cgroup memory/disk quotas.

The adjacent logs are actual fresh stage output. `RESULT.json` records source/plan/guard/receipt/output digests.

## Reachability correction and exclusions

Daxumi expiry really publishes equal-revision Changed state through the server's source-loop completion path. However its demonstrated cast/window scope is map8, while teacher24849 is on map25 and the window is scope-bound. This does not prove expiry occurs concurrently with the teacher page. The previously suggested live Daxumi-at-teacher scenario is withdrawn; no natural map25 trigger or live-game reproduction is claimed.

Connection, transport SendControl, NPC/scope facts, deadline bookkeeping, sibling observers and Godot/UI objects remain doubles. Packet framing/JSON and the selected production methods are real. No full Main, Host, Store, TCP, native Godot, real Daxumi clock, physical layout or in-game acceptance is covered.
