# Storage and starter-story durable-handoff failures

These two changes treat an `IOException` or `UnauthorizedAccessException` after handing a detached proposal to the commit delegate as an unknown outcome, even when the live publication callback has not run. They set the existing service fault flag rather than assuming that the old in-memory snapshot is still authoritative. Pre-handoff failures keep their existing classification.

`CommitStarterStory` writes the proposal before publishing it. Replacement or subsequent cleanup can throw before publication. The change neither reports success nor guesses whether replacement occurred. It does not clear receipts, request identities/nonces, the old live root or the existing disk file, and does not automatically retry the operation.

In the actual `BusinessServer` wiring, both services' `Faulted` values feed `UnpublishedStateSignaled`, the sticky recovery mode, and `HasUnpublishedDurableSnapshot`. The latter is checked by `BusinessStore.Write` before another write. Packet, tick, detach and shutdown boundaries observe recovery mode. Recovery requires a fresh host to load and validate the authoritative saved state; reconnecting to the same faulted host is not recovery. This claim depends on that host wiring, not on an independently constructed Store with no such delegate.

## Verification status

Source review completed for the paired changes, including commit order, fault propagation and the writer guard. Storage source SHA-256: `eae69b98e8fa5ee5f9551944880eb94fc7fe1d3ce52d1aa43f1213022e02d271`. Starter-story source SHA-256: `34339680e4071ecd18f805a03f47e068ccbaf234627a8d9f7868a6f302fd705c`.

One Online type compilation completed on 2026-11-15 at 12:28:47.311819 UTC plus 35.510919 seconds: compiler and runner exit 0, no timeout, no warnings or errors, two existing CS9236 informational diagnostics, empty stderr and no remaining process-group members. All 1,245 pinned inputs remained unchanged; the graph contained 989 C# sources. Input-manifest SHA-256: `57565297cfe9d619ab759bb9f68217cf1593c87b46bde5d9bdf2b1761137b1f2`. Output SHA-256: `84d70973eec82d212fbc9ee602d1b1f0cf32b91d01d66d9ce3de5d08009594e5`. The output was not executed. The graph retained the unchanged BasicWeapon catalog source; no source-resource gate change is included. No real Store, filesystem-failure injection, Host, client, Lua or native application was executed for this review. No resource-hash policy change is included. The packet schema, successful commit path, publication callback, rewards, item rules and history identities are unchanged.
