# Explicit v7 client restoration

The real selected TLS client is the only reply reader from Ready through restore,
original landmark visit and actual NPC Submit. It explicitly pins v7 and exposes
RestoreBoundAsync(expectedReplyId), never auto-restoring from Open/Ready/Rejected.
The captured intent is rechecked after the serial semaphore and before sequence
allocation or frame write. Restored must advance exactly one root revision with a
different hash; it is not a reward. Unknown or retired transport closes without retry.

This fixture uses the actual service test's original1207/manual levels/navigation
and Active persistence, actual Directory cold reopen and new MapJournal. It tests
stale root CAS, a restore queued behind Cancel (definite unsent rejection), one
successful explicit restore, duplicate rejection, original visit/650 receipt/cold
history and retirement of a pending request. No second stream reader is installed.
It does not introduce a restore button, production movement or wire-login prefix.
Run with verified HostAssemblyDirectory and repo/new-root args, under the unchanged
runtime.lock and120s/1024MiB/768MiB guard. A separate original dialogue regression
verifies the existing three-task client/controller flow on the new protocol.
