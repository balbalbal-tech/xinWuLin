# Store23 pickup receipt lifecycle checks

This project exercises the explicit schema23 Store module through real Store/Core
APIs. It does not start a Host or game, change the default profile, negotiate a
public protocol, migrate saves, or demonstrate player UI integration.

The fixture creates two new isolated roots, makes at most16 real attacks, and
dispatches one pickup. It deliberately ignores the pickup return, then reconciles
the actual receipt. It tests NotObserved keeping an unresolved write locked,
monotonic historical confirmation, explicit retirement, same-life death, warm
dead-map Resume and Revive in the same still-open Store, owner retirement, and
cold history-only rejection of the previous in-memory attempt.

`HistoricalConfirmation` is historical proof, not current authority or permission
to update a new session. Flight acceptance rechecks the actual Store scope under
its gate. A retired unresolved flight is not proof that the write was rejected.
No automatic retry or timeout unlock is implemented. Fault-latched Store/cold owner
recovery and delayed transport delivery through a real Host remain outside scope.

## Run from a repository checkout

Use .NET8 on Linux. Normal project/MSBuild execution has not been validated in this
batch; the accepted validation used a full separate-assembly direct-csc build with
the actual project source/resource/dependency semantics. The following commands are
the portable project entry and require no private launcher or external test guard:

```sh
dotnet build tests/OrdinaryGroundPickupObservation/OrdinaryGroundStore23.ReceiptChecks.csproj -c Release
dotnet run --no-build -c Release --project tests/OrdinaryGroundPickupObservation/OrdinaryGroundStore23.ReceiptChecks.csproj -- --new-private-roots /absolute/exact-input-checkout /absolute/absent-private-parent
```

Replace both absolute paths. The output parent itself must not exist, while its
containing directory must exist. Keep input/output disjoint and free of symlinks
or reparse points. Never target real saves. Existing files/directories and repeated
use of a previous output are rejected. Failed output is preserved, not removed.

The project reuses `../OrdinaryGroundStore23/ReplayPaths.cs` and the embedded
`../OrdinaryGroundStore23/Inputs.v1.json`; it does not replace the existing replay
project. All37 input files must match that manifest's exact bytes and SHA256,
including all29 native navigation inputs and the four source inputs normalized
by the real production guide loader.
Checkout filters or Windows line-ending conversion can make strict checks reject
otherwise readable files. Do not assume every default checkout has matching bytes.

Source-backed policy/registry/guide/catalog loading and all input checks occur
before output creation. JSON event/result lines are emitted to stdout. Exit0 means
the full fixture passed;64/65 identify argument/path rejection, and1 reports another
failure. Unexpected exception types, budget errors or I/O faults fail the fixture.

## Bounds and limitations

The portable BudgetGate observes60s elapsed time,256KiB business files,16MiB logical
output and22/2 primary/foreign commits. These are not kernel disk/process limits,
an ACK write barrier, race-proof filesystem admission, or a guarantee against a
burst. A separate process supervisor is appropriate for controlled validation.

Temporary deterministic map3/prototype1184 -> one arrowhead31827 behavior is unchanged
and is not a recovered original drop table. This fixture grants no training1009.
No capacity stress, unlimited play, actual I/O fault injection, concurrent network
delivery, cold owner Bind/Resume, Windows runtime or full Host/UI behavior is proven.
The real new-life negative also has the required preceding new map epoch; it is not
an isolated single-field life test. See the accompanying lifecycle QA for this batch.
