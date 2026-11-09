# Consume negotiated NPC candidates through the coordinator

## Production slice

Coordinator.SelectAsync and Root.SelectAsync forward an explicit optional npcIdentity, default null, into the existing negotiated handoff. The coordinator/root expose only the handoff's owner-issued immutable candidate snapshot. A source choice requires both the exact snapshot and the exact contained row reference, current character/connection/map/epoch scope and no pending action; copying equal records cannot authorize a choice.

BeginNpcGuideAsync uses the existing guide lifetime, rather than creating another adapter or receiver. Its validity predicate is rechecked inside the original transition lock and after waits before any new dialogue-close/Begin side effect. Presentation invalidation and external owner loss while queued return false without sending. The existing GuideSession still supplies the one Tasks adapter. The ordinary readonly mode remains the default.

Root.OpenNpcGuideAsync reuses the established root opening/generation/in-tree checks and exact same view/lifetime. This root change is a thin source-reviewed forwarder in this batch: it has not been rebuilt or run as a native target here. The unrelated unvalidated scene-only IsRetired accessor is excluded from the staged root snapshot. No Actor/model/camera pick, login UI, ordinary Main integration, second reader or automatic action is added. An external entity parameter is not claimed as NPC clicking.

## Actual independent console coverage

All modes create an isolated synthetic account/save, progress real task1207/manual level and movement to1267's publisher, dispose old gameplay/directory, and use actual Host.Open/Serve/TLS/lobby selection. The real NPC source is negotiated, then the production coordinator consumes it.

- enabled: exact actual publisher and shared lifetime Tasks; copied row/source rejected without extra responses or retiring the legitimate owner; true candidate reaches original four source pages; explicit close and task display remain usable; disposal invalidates the choice.
- queued-invalid: while the real lifetime transition is held, a candidate Begin is queued and then its presentation or external owner becomes invalid before the lock is released. Both return false with no additional server task replies. Presentation-only invalidation leaves the legitimate scope alive; owner retirement invalidates it.
- legacy: explicit false/null options match declared defaults, expose neither candidate nor guide capability, and keep the original readonly task display operational.

The queuing fixture invokes the existing presentation predicate to arrange timing; it does not replace the TLS exchange or server transaction with a fake. This slice validates actual NPC contact Begin (which may create Genesis), not Accept/rewards again. It does not validate root native execution or Actor picking. Fixed map/epoch fencing remains, not automatic cross-map migration.

Original guard120s/1024MiB group/768MiB process, runtime.lock and2.25GiB startup gate are unchanged. Previous source/log evidence remains. No synthetic runtime secret, certificate, store or binary is committed. The resource-stopped login scene is not compiled, repackaged or run.

## Results

- enabled: PASS TOTAL 29 REAL_NPC_CANDIDATE_SELECTION enabled, exit0, 40.15s, group734916KiB/process543800KiB, guard None.
- queued-invalid: PASS TOTAL 29 REAL_NPC_CANDIDATE_SELECTION queued-invalid, exit0, 31.61s, group744060KiB/process574336KiB, guard None.
- legacy: PASS TOTAL 23 REAL_NPC_CANDIDATE_SELECTION legacy, exit0, 31.11s, group741944KiB/process571952KiB, guard None.

All72 actual console Compile inputs match before/after hashes, and prepare exactly reproduces executed Program. Root files are separately recorded as static review only. Counts include repeated setup, not81 unique features.

## Null-input hardening after review

A defensive early null snapshot/row rejection was added to the coordinator so invalid internal input cannot reach a lower-level dereference and retire a legitimate legacy owner. The old coordinator source and72-source manifest are retained. Only this guard changed; non-null identity/queue logic did not. Legacy-r2 verifies null selection returns false, preserves the owner and completes an actual readonly request:24 checks, exit0,33.62s, group750516KiB/process570224KiB, no guard failure. Final-null-guard-manifest records all72 final compiled inputs before/after. Earlier29/29/23 runs are explicitly the pre-null-guard version, not repeated final-code claims. Root remains static-only in this batch.
