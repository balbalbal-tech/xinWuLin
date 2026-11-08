# Named career3 normal factory and TCP task regression

This is a separate schema14 test, not a parameter retry of the old schema12
factory. It calls the actual NewOrdinaryCharacterWorldRootFactory with canonical
six-task startup, creates a new synthetic named career3 in a fresh directory,
and checks normal map25 genesis with no tasks, XP, equipment or grants. It opens
that root through the same factory and negotiates the real training profile.

The normal TCP client travels to map1, completes source1207 dialogue/reward70,
accepts1208, performs real cooldown-bound attacks for three source1087 deaths,
and submits reward200 exactly once. The existing source routes, normal revive,
invalid sibling requests and duplicate-submit checks are retained. After Host
and session disposal, two factory Open calls verify persisted completion,
source-bound deaths, unique receipts and unchanged second-open root/revision.

Arguments: repository, nonexistent fresh test-root directory, maps directory.
Only run against isolated test data. Never a user's save. The synthetic name is
fixed test data, not a recovered player or an inferred identity. The test is not
ordinary Creator UI, Godot Main, whole-client or power-loss coverage.

Build requires VerifiedHostAssemblyDirectory. Verify matching Host source/config
and DLL hashes first; the csproj compiles test source only and has no Host project
reference. Use the unchanged run_bounded.py guard:120s build,180s runtime,
1024MiB total/768MiB process. Coordinate a single runtime window. Stop on a guard
failure rather than increasing limits or rerouting the same test.

Current recorded outcome: corrected test-only build passes; the single bounded
run reaches39 assertions and then times out after attack12. It has NOT completed
1208 submission or ColdVerify. See docs/qa/task-career3-normal-factory. Do not
use this test as a green acceptance gate or automatically rerun the stopped case.

A subsequent read-only diagnosis proved attack12 was a committed Miss with
zero damage and HP25, not a fixed25 hit. AttackWaitEvidence now validates the
matching complete health/pose frames and SourceDamageOutcome. The isolated
AttackWaitEvidenceReview checks this predicate without running this TCP test.
The historical timeout remains; the corrected TCP path has NOT been rerun.
