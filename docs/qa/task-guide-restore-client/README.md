# Explicit selected-client v7 restore

Production parent03148f4343d2f3fa359d6d3172f1ded4d8ee3f04 is explicitly merged with
inventory's fixed430fd1a5f7a8b6f0ad0be8f0b72ddf1eaa2ad54a through031736b8522c6b3e511cb7264de60c9d4f334d21.
Only NewRebindGuideSelectedClient changes after that merge; the shared Lifetime,
original View, Store, map entry and default startup are not edited.

The client explicitly pins v7, exposes RestoreBoundAsync(expectedReplyId), and
uses the existing single-reader serial gate. The expected display/reply identity
is tested inside the gate before sequence allocation or writing. A queued stale
intent is definitely unsent and leaves the client usable. Restore is never called
by Open, Ready, rejection, reconnect or a retry path. Restored must have a different
root hash and exactly one revision advance. The codec already forbids reward
receipts, pages or task snapshots on Restored. Cached pages are cleared after the
explicit recovery request. Unknown results/transport failure retire the client;
there is no inferred rollback, automatic resend or guessed XP.

The new test uses real Directory cold open and same-TLS MapJournal ownership after
actual1207/manual-level/original1267 Active preparation. The only client reader
owns Ready, rejected stale CAS, Cancel/queued-intent protection, Restore, Visit,
Submit and the actual650 reward receipt. It then closes a pending restore when the
selection retires and cold-verifies unchanged single-reward history. A separate
original dialogue/controller regression exercises all three source task chains.

These are actual source component builds, not full Host/Client compilation. The
86 formal DLL hashes are checked against the earlier dependency manifest. No
production login-prefix or normal network movement is added, no restore UI button
is enabled, and the original schema14 protected flow is not rerun.

## Validation log

The new real-client restore fixture passed64 checks in41.87 seconds,0 warnings/
errors, peak RSS558692KiB and bounded_failure=null. The original runtime.lock and
120s/1024MiB aggregate/768MiB process guard were unchanged. More than22GiB was free.

The first original-dialogue regression invocation omitted its required third maps
argument. Its actual-source build passed, then the fixture exited at catalog setup
with IndexOutOfRangeException before opening a gameplay root or running a task.
The5.02-second failure is retained in dialogue-regression.log and is not a guard
failure. The corrected invocation uses the actual client/assets/maps directory
and a new isolated fresh root; no production source or guard was changed for it.

The corrected original-dialogue regression passed259 checks in44.61 seconds,
0 warnings/errors, peak RSS570920KiB and bounded_failure=null. It retains the
original4/2/1-page ACK and explicit acceptance behavior, queued stale-page defense,
all three actual650 receipts and full cold history on the v7 client. Combined
verified checks:323. This is a controller/client TLS regression, not a rerun of
Godot mouse rendering. No binaries, save roots or generated TLS private keys are
included in the commit.
