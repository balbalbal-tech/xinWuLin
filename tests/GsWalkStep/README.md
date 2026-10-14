# Independent finite GS walk-step tests

This console suite uses literal independently source-derived expectations. It invokes the actual WalkDispatcher to obtain a matching action-step boundary, then tests the real finite WalkStep planner with the existing MovementProbe and MovementOccupancy kernels. It does not execute/load/emulate the original GS and does not apply a plan to a live actor or claim playable integration.

## Reproduce (Linux, macOS, Windows)

Place this directory at `tests/GsWalkStep` in the same repository containing `server/GS/WalkStep` and its normal sibling modules. From repository root, using Python 3 and .NET SDK 8:

```
python tests/GsWalkStep/verify_evidence.py
python tests/GsWalkStep/verify_fixtures.py
dotnet restore tests/GsWalkStep/GsWalkStep.Tests.csproj --configfile tests/GsWalkStep/NuGet.Config
dotnet run --project tests/GsWalkStep/GsWalkStep.Tests.csproj --no-restore -c Debug
dotnet run --project tests/GsWalkStep/GsWalkStep.Tests.csproj --no-restore -c Release
```

The local NuGet.Config clears all feeds; there are no test-framework package dependencies. Use `python3` or `py -3` in place of `python` where appropriate. Repository-relative default project references are portable; `GsWalkStepProject` is only an optional external staging override, not necessary for reproduction.

Default evidence verification is self-contained and read-only. Optional full original ELF verification:

```
python tests/GsWalkStep/verify_evidence.py --elf /path/to/original/GS.elf
```

Only reads and hashes original ELF bytes, checks PT_LOAD offsets and finite pinned ranges. Never executes or emulates it. ASM header paths were normalized to `GS.elf`; original ASM hashes remain recorded. Evidence pins lock the normalized complete evidence set.

## Coverage and limits

- All 128 table DWORDs, all 2,049 q values for three dx signs, source tie behavior and finite float32/sqrt/truncation arithmetic boundaries
- Speeds 0/1/30/31/32/33/65535, unsigned operand high16 selection, negative-speed refusal
- Strict near threshold, fractional current-position arithmetic shift, exact context preservation and source stop/callback pair
- Speed32 =31+1, with first displacement/occupancy/trigger effects retained when second call near-stops; no snap and no second idle callback
- Actual query-before-remove self-cell exception, ordered occupancy reads/writes, saturation, both axes and probe>= versus commit>32768
- Exact source-order trace and representative whole-root/intermediate-root equality
- Commit-cell trigger0 reset versus equal-cache no-write; unknown/nonzero trigger and unimplemented callbacks remain explicit unsupported
- Missing identity, pool, knowledge, occupancy ownership, base-origin match, stale evidence version, obstacle and nonlocal refusal
- Actual dispatcher backlog changes C while preserving S; near command notification precedes action planning; rejected frame cannot authorize action
- Fixture digest/schema/membership pins and tamper-negative tests, source evidence opcode/hash/raw-ASM checks

The source255 resolver outcome is pinned as static evidence only: this same-region planner intentionally refuses nonlocal probes before neighbor lookup, so its public API cannot reach a genuine source255. The public API does not expose arbitrary step<=0 leaf calls; speed0 tests the source action's zero-substep path. Whole-plan unsupported refusal is explicitly NEW shadow planning safety, not native rollback. Revision checks here establish plan preconditions only; there is no apply/stale-apply test because no live apply adapter exists in this slice.

`author_fixtures.py` is a review-time authoring aid containing independent literal values. Tests never regenerate fixtures or capture expected candidate output. Changes to expected values require reviewing source evidence and updating the independently frozen digest in both runners.
