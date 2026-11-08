# Kill reconciliation across reconnect, submission and cold history

Dependency: task-deferred-kill-store-review-20261108 ate329c589d.

29 actual Store/Core assertions passed in an entirely new isolated schema12
career2 fixture, using the canonical six-task source deployment. The scenario
is derived from the existing OrdinaryGuide1206ReadingStoreSmoke reconnect
portion, with explicit duplicate-submit and cold receipt/history assertions.
Old source tests and production code are unchanged.

Verified sequence:
1. Actual source1204 Accept/Talk/Submit produces70 experience.1206 cannot bypass
   its1205 prerequisite.
2. A real Core runtime-pose death before1205 acceptance earns no credit. Accept
   captures the exact prior-root death floor.
3. One post-accept death is reconciled once. Respawn advances the same entity to
   generation2, and two further real deaths remain pending, without invented
   quest progress. The life API makes the owner dead; reconciliation is rejected
   and preserves the dead root.
4. A cold Store reopen retains the floor and one credited death. Dead Attach is
   rejected. Actual revival plus a new connection's attachment reconciles exactly
   two pending deaths:3 total, distinct evidence including both generations of
   one entity; the pre-accept death remains excluded.
5. Source1205 Submit awards200, bringing total experience to270. Preparing a
   second Submit is rejected without root change; repeated reconciliation is
   also stable.
6. Final cold opening retains completion and the two unique70/200 reward
   receipts. VerifyHistoryBytes succeeds on the actual persisted history.

## Boundaries and execution

Permissive contact/geometry adapters and manually advanced fixture clocks are
explicit. Movement and life transitions use trusted test APIs. This is actual
Store/Core persistence, not NPC proximity, dialogue UI, network reconnect,
Creator, Godot Main, original GS parity or power-loss durability evidence.
No old failed root was reused, and the protected career3 TCP case was not run.

Test-only compilation against86 matching formal Host DLLs:0 warnings/errors,
3.26s, peak group330348KiB. Store/Core run:6.77s, peak121092KiB, exit0.
Both used the existing120s/1024MiB-total/768MiB-process guard in a coordinated
window; no protection failure or retry. Host and Client were not rebuilt.
Production dependency/source identities and exact checks are recorded alongside.
