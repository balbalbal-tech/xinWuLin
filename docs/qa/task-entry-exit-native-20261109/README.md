# Native readonly task entry retirement

## Defect and fix

The actual retained form retires stale facts during a pending read. Its Close cannot then dismiss the adapter's Waiting snapshot. Previously entry exit relied only on Close, so a late response restored Current after the entry left the tree. The exact267c4c258 entry, renamed only for the isolated comparison, reproduces this behavior under real Godot.

The entry now owns only its display registration, weak-keyed by adapter with a weak value reference. Latest Bind explicitly replaces the old presentation without changing the connection/session owner. The previous entry unsubscribes and retires its form without Dismiss; this also prevents obsolete Escape handling. On exit only the latest registered entry may dismiss its exact current snapshot. Old/repeated exits cannot remove a newer registration. No fallback to earlier entries is implied, and a removed entry remains single-bind as before. This is scene-thread UI code, not a new thread-synchronization contract.

The form's new internal RetirePresentation method only uses its existing Retire path, including unresolved-outcome bookkeeping. It sends no request and does not dismiss another display. No connection cancellation/disposal, save writes, task authority, Main registration or adapter Pending behavior changes.

## Verification

Real Godot4.6.3 Mono headless, real retained TaskForm/assets, actual entry/adapter and a controlled delayed read source.21 assertions passed: exact old/fixed comparison, enabled original Inspect control, stale form retirement, RemoveChild and QueueFree, late read settlement without resurrection, legitimate reopen, shared adapter ownership transfer, obsolete Escape, Bind-before-Ready, repeated exit and an already-exited prior owner. This is native control/lifecycle verification with a test source, NOT a TLS regression or full Client/scene acceptance. No new Store root is created.

Initial20-check success retained with its three source snapshots, first manifest and logs. Review found the hidden old form could still react to Escape, so the final version retires instead of merely hiding, and adds the21st check. Final build0 warnings/errors; guard exit0,6.02s, no bounded failure, peak404692/352936KiB. The first run6.53s remains recorded, not overwritten.

Reused successful rebind-task-lifetime-native-stage-04 assets/build outputs. Prior Probe/project/manifest/project.godot are preserved as .saved files under before-entry-exit-20261109; original native/server logs remained hash-identical. All compiled sources and existing assets/assembly inputs verified again after final run. Existing DLL provenance is not independently re-audited. Original runtime.lock,120s/1024MiB group/768MiB process guard and2.25GiB preparation gate unchanged. A busy lock attempt returned before running or mutating the stage, then execution proceeded once free. Starting shared free2800201728B; final shared free2794340352B; allocation stayed within coordinated8MiB scale, old evidence was not deleted.

Preparation: python tests/RebindTaskExitNative/prepare.py STAGE requires the old successful native/TLS logs and a fresh snapshot name. Then run the unchanged bounded guard around bash tests/RebindTaskExitNative/run.sh REPO STAGE OUTPUT under the shared lock. It deliberately does not launch the old TLS server or overwrite its logs.
