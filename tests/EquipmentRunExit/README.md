# Equipment guarded-run exit propagation

Historical MultiPartBagEpoch/Expiry evidence runners record child exit134 but
return shell0. Their recorded failures were read correctly by humans, but an
automated caller must not treat that shell status as success. Historical scripts
and logs remain unchanged.

Current entry:

    python tests/EquipmentRunExit/runner.py --record /ABS/FRESH_STAGE/disk.json -- python /ABS/FRESH_STAGE/run.py

The existing stage runner still owns the shared runtime.lock, unchanged
run_bounded.py, memory/time/output budgets and disk thresholds. This adapter
adds no budget parameters, alternate build, retry, cleanup or guard replacement.
Use the existing approved guarded runner, not a raw build command. Stage setup
must arrange its output at the exact fresh record path. A preexisting record is
rejected without running the command, preventing stale-success reuse. Do not
remove prior evidence to satisfy this check; prepare a new approved run location.

Direct nonzero subprocess exit wins. A shell0 with a recorded child failure
returns that failure. Negative signal codes become128+signal. A recorded disk
stop remains nonzero even when a terminated child exits0. Missing/malformed
records, impossible exit ranges, stale records and launch errors fail closed125.
This prevents exit256 wrapping into shell0. This is result propagation, not an
independent verifier of guard execution or a sandbox for arbitrary commands.

Run: python -B tests/EquipmentRunExit/test_runner.py

19 lightweight subprocess tests pass. They exercise actual process exits0/7 and
SIGTERM, synthetic disk/preflight stop records, swallowed134, missing/malformed
results, stale success and invalid ranges. Disk-stop tests inject only the
already-decided stop result; they do not fill disk, trigger resource limits or
claim to retest guard enforcement. No dotnet/Godot/Host/scene ran. Test temporary
records use isolated TemporaryDirectory and are cleaned by the fixture. Total
source/results are below256KiB. Future equipment guarded invocations should use
this entry so shell-based callers cannot silently accept a recorded failure.
