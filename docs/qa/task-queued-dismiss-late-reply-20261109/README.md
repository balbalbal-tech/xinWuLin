# Queued task panel dismissal while an Inspect reply is pending

This local validation extends the read-only bridge at `8a178394a`. It changes only the existing real TLS component test, not production code, Main wiring or a mutation API. The parent handoff commit `67299a885` was separately approved and published; the three later local feature commits and this validation are not assumed approved by that narrower publication confirmation.

The added case reopens the original adapter through the same borrowed read source, requests an explicit refresh, and dismisses its waiting display before the sole server route processes the request. The late reply must settle the original request without recreating the dismissed panel. A later explicit reopen must succeed using the same source and owner, with exactly the next shared request sequence. Root bytes and empty task owner bindings must remain unchanged; owner disposal must retire the reopened display. These checks supplement, rather than replace, the existing 32 TLS cases.

The existing `task-queued-inspect-stage-03-20261108` is reused under the shared recovery lock. Source/project/manifest snapshots are retained before each prepare. No assets or old saves are copied, deleted or reused. The unchanged bounded runner limits remain 120 seconds, 1024 MiB group and 768 MiB per process, with the existing 2 GiB + 256 MiB preparation reserve.

The first attempt stopped at compilation after 8.79 seconds with CS0136: the new test pattern variable `current` conflicted with an existing enclosing fixture variable. No test or fresh save root ran, and no guard limit was hit. It was renamed `reopenedCurrent`, without changing assertions, production code or guard limits. The original failed run remains in `runtime.log` and `runtime.log.result.json`.

Final validation is pending. This document does not claim native UI, production Main/Host integration, or full client acceptance.
