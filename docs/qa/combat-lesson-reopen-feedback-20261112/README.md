# Combat lesson pending-reopen feedback: focused validation

Baseline: `db9bd250c3fba091bfbc7527fa54d654e7fd182e`. Fresh cloud run completed 2026-11-12 08:17:02 UTC; this is new evidence, not a reconstruction of lost workspace artifacts.

## Change

A normal lesson reopen blocked by an existing combat request now shows waiting guidance. A correlated reply ending that pending request changes the guidance to “close and reopen to refresh”, without claiming that the mutation was accepted. A timeout warning does not cancel pending and therefore does not change waiting guidance. Closing resets only the local notice/view; a later explicit reopen begins the existing State-then-Open flow.

Only three production paths change:

- `client/Networking/MobileBootstrap/MobileBootstrapClient.CombatPractice.cs`: read-only pending getter.
- `client/Business/MobileCombatLessonReopenFeedback.cs`: pure message selection.
- `client/Business/BusinessMain.MobileCombatLesson.cs`: blocked-reopen notice tracking/rendering.

Submit/Receive and request correlation, identity/death/entry/token guards, and Learn/Supply callbacks remain unchanged. No automatic retry, query or Learn is added. No optimistic skill ownership is introduced.

## Actual results

All six direct offline compiler/test commands exited 0. Each run’s complete CHECK label sequence and final PASS line was compared exactly, not merely counted. Fresh results:

- Historical lifecycle fixture: 19 checks passed.
- Historical NPC identity fixture: 20 checks passed.
- New pending-reopen fixture: 24 checks passed, compiling the whole candidate controller/helper, with 23 exact production excerpts and four whole-file source bindings.

The untouched 19/20 fixtures use historical controller excerpts and do not prove the new controller. The new 24 checks cover accepted/rejected late replies, three repeated early close/reopen cycles, request identity preservation, waiting/neutral refresh text, stale/current callback refusal, warning-state retention, unrelated-reply rejection, real correlated completion, no automatic query/Learn, explicit State-only reopen and fresh NPC creation identity requiring one explicit Learn. The rejected-reply case holds every old render-signature field unchanged, so the added notice itself must trigger a refresh.

Actual guard duration was 6.668 seconds. Peak sampled process-tree RSS was 168,714,240 bytes, counted run output 12,193,295 bytes, and combined command stdout/stderr 3,813 bytes. All baseline/tool/candidate input identities matched before and after. No child survived and the singleton lock was released. The limits were sampled watchdog bounds, not a known hard cgroup memory/disk quota.

`RESULT.json` records source/plan/guard/receipt and stage-output digests. The three adjacent run logs are the actual fresh stage output. No compiler or runtime retry was performed.

## Limits

Warnings/clock state, NPC identities/scope, connection/transport, deadline bookkeeping and Godot/UI objects are doubles. Packet framing/JSON and the selected production methods are real. This does not exercise a real warning timer, NPC source-object dispatcher, full Main build, Host, Store, TCP, native Godot, physical layout or the live game. User in-game acceptance is still separate. The historical source-hash checker remains bound to the immutable historical baseline; the new fixture has its own candidate source bindings.
