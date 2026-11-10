# Clear recorded-task navigation stop feedback

The ordinary journal navigation previously combined an expired deadline, changed identity/life/map scope and unconfirmed timing into one message. The client now reports the observed reason while keeping the exact original stopping behavior. Every message explains that only local continuation stopped, already sent movement or portal processing is not withdrawn, and there is no automatic retry.

## Two production files

- `NewRecordedTaskNavigationIntent.cs` retains the public bool Tick(current) signature and forwards to an overload with an out StopReason. The reason is returned only for feedback, not stored as task or movement authority.
- `New_ConfiguredWorldMain.TaskNavigation.cs` uses that reason for deadline, clock or scope feedback. Missing lifecycle ownership takes the scope-change message. The existing cancellation remains before feedback.

Predicate priority is unchanged: invalid/backward timing, then the exact 60000ms deadline, then stable owner/map/epoch/revision checks. The old short-circuit order, one Cancel on a stopping Tick, no Cancel for an already inactive Tick, no deadline extension and all navigation/task admissions are retained. No server, protocol, connection, save or default-entry behavior is changed. This is NEW diagnostic feedback, not original-client rule restoration.

## First-run result

normal-01 passed 139 actual Intent checks: all 38 current Talk1207JournalNavigation regression checks and 101 added stop-reason/compatibility assertions. The original canonical career3 verifier, accepted/submit admission, fresh reads, cross-map handoff, changed facts and deadline cases remain intact.

New cases cover start time, 59999/60000/60001ms, backward timing, nine distinct owner/scope changes, an allowed newer world revision, deadline versus simultaneous foreign owner, backward timing versus simultaneous foreign owner, exact cancellation-generation increments and no repeated cancellation after stopping. The runtime reflection check retains the old bool CLR signature; each case compares old bool and new out-reason results. Non-finite-time handling remains unchanged in source but was not manufactured with an invalid TimeProvider fixture.

Build: zero warnings/errors. Exit 0, 4.01 seconds, peak group 317540 KiB/process 199576 KiB, no resource stop. Final target allocation 4444160 B under 16 MiB; original 120 second/1024 MiB group/768 MiB process guard and 2.25 GiB preflight/2.125 GiB stop thresholds retained. The existing runtime lock was reacquired and released after the run. All 14 fixed input hashes matched afterward.

## Exact verification boundary

This target compiles three explicit files: actual current Intent, actual current JournalClientState and the test Program. It references fixed Shared 61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf with its pinned PDB, and reads four canonical configuration inputs. The output Shared copy matches that SHA; all three compiled source document hashes match the produced portable PDB.

Main's caller and Chinese feedback are source-audited and pinned, not compiled or executed by this target. No Host, TCP, Godot Main, UI message rendering or full default gameplay run is claimed. The independent JournalPhase and reward-reason results are not expanded by this test.

The manifest, raw log, guard/disk result, exact build/runner text, source snapshots and PDB source verification are retained here. PE/PDB binaries and configurations remain local inputs, excluded from this text package. Reproduction requires the pinned dependencies and an independent resource window; no old stopped target was reused.
