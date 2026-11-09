# Explicit queued guide acceptance

## Production scope and authoritative contract

`AcceptDialogueAsync(expected, quest, stop)` is an explicit internal transport capability on the existing queued owner, not an automatic UI action. It supports the three existing protocol Accept operations, but only after this owner's latest successful Begin for that exact quest and successful ordered acknowledgement of every returned page. An ACK must be for the next private page index; repeated/skipped pages are rejected before sending. The successful ACK reply must preserve the observed root. Copied/stale observations, another quest, partial ACKs, and simultaneous duplicate acceptance are refused without sending.

Acceptance consumes the local page/quest capability before sending. Success, rejection, failed delivery, timeout, invalid reply or OutcomeUnknown does not restore it or retry. Inspect, Movement.Read, Begin, Cancel and connection retirement reset the whole page/ACK state. This is prevention of duplicate submissions, **not** a general idempotent retry/recovery mechanism: there is no new durable client operation ID or automatic outcome recovery. After an uncertain result the caller must reconnect and inspect actual authority through an appropriate later workflow.

The server remains unchanged. `QuestEngine.Confirm` checks and consumes its exact contact evidence and refuses already-accepted quests. `CombinedGuideRootJournal.CombinedGuideSession.Commit` appends the transaction at `old.StoreRevision + 1` and performs one aggregate commit. Therefore the client only accepts Applied at exactly one greater root revision with a changed hash. OutcomeUnknown retires the owner and retains its explicit non-definitive exception. Malformed Applied evidence also retires the owner rather than pretending the transaction did not happen.

Begin and Accept can persist real quest state. They do not grant acceptance authority from a readonly snapshot, skip NPC/level/quest prerequisites, or grant rewards. No Submit/Visit/Restore or default UI wiring was added. No user's real account/save is touched by these tests.

## Three independent real-transaction cases

All cases use the unchanged successful console queued-stage03, with fresh isolated synthetic identity/save roots. The fixture performs actual task1207 progression, level3 upgrade, authoritative movement to1267's publisher, real TLS credential authentication, real selection, one queued receiver and the original server guide transaction. No fake exchange or source-state injection substitutes for that business flow. The previous interrupted native client-scene target is not compiled, repackaged or run here.

- **normal: 52 checks.** Real Begin→four exact ordered ACKs→Accept creates exactly one Active1267 transaction and increments the actual root once. Experience, equipment and reward list remain unchanged. Premature acceptance, skipped/repeated ACK, wrong quest, copied/old snapshot, concurrent double call and repeated acceptance after success are locally unsent. Actual Inspect reports Active; committed bytes do not change after local replay attempts.
- **unknown: 50 checks.** After the server has genuinely committed the same acceptance, a test-only TLS response mutation replaces its Applied evidence with OutcomeUnknown. The actual durable Active state is checked separately. The client reports uncertainty, retires, and refuses a repeated call without changing that committed state.
- **bad-applied: 50 checks.** After the same real commit, the negative-only mutator substitutes the pre-commit revision/hash in an Applied reply. The client rejects that evidence and retires, while the server's committed state remains present and is not repeated.

Counts include repeated fixture setup; these are not 152 distinct behaviors. Positive acceptance of1268/1269 and end-to-end UI acceptance are not claimed. Server journal fault injection, automatic reconciliation and cold restart recovery are also outside this slice. Synthetic TLS certificate pinning in this established console fixture is not a change to the unfinished production scene's trust policy.

## Guard, artifacts and reproduction

Each case independently uses the same original 120s /1024MiB group /768MiB process guard, shared runtime.lock and2.25GiB preflight. No test failed or required a resource exception in this slice:

- normal:38.13s, group756856/process569144KiB.
- unknown:31.11s, group737796/process572296KiB.
- bad-applied:30.85s, group725860/process561696KiB.

`manifest.json` records66 explicit Compile inputs before/after; it does not enumerate all transitive ProjectReference or prebuilt Host assembly sources. Previous Program/project/manifest were preserved in `before-queued-accept-20261109`. New isolated runtime roots total approximately1.5MB, within the approved4MiB estimated increment; old evidence and saves remain untouched.

One-time `tests/RebindQueuedAccept/prepare.py STAGE` prepares the successful console stage. For each case, set `ACCEPT_CASE` to normal, unknown or bad-applied and run the unchanged `tests/RebindQueuedHandoff/run.sh STAGE FRESH_ROOT` under the original guard/lock. Never reuse a populated fresh root or overwrite old logs.

Publish scope is only the two queued transport production files plus this test/evidence directory. The resource-stopped scene/config/tscn, root IsRetired accessor and all scene failure evidence stay uncommitted. No real credential, certificate/private key, DLL or synthetic saved directory is included in the commit.
