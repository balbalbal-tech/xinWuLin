# Independent idle and maintenance source-oracle tests

Status: authored, **not compiled or executed with SDK**. Parent owns the exclusive SDK gate. Static verification passed: eight contract/evidence pins and 71 exact ELF ranges, read only as bytes. No original GS execution, loading into a process, or emulation. No Git or Library operations.

## Deliverables

- `../GsIdleContinuation/Program.cs`: isolated finite idle API and allocation-only prepared-effect tests.
- `../GsHeartbeatMaintenance/Program.cs`: isolated finite maintenance API and allocation-only revalidation tests.
- `source-contract-pins.json`, `verify_sources.py`: independent pinned contract and exact raw-byte provenance checks.

Expectations are literal source-derived fixtures, not outputs harvested from candidate code. Integer wrapping examples were also evaluated by an independent Python integer calculation (not GS or candidate execution). Candidate source was read to bind types and trace vocabulary, never used as the behavioral oracle.

## Coverage

Idle: counter179/180/181 boundaries, negative source increment, 182/364 callback visits, signed16 threshold50 versus51 and q100, low32 multiply-before-truncation, zero-only delta1, full signed MP and positive-HP finite restriction, saturating addition then separate max assignment, gate-skipped inputs and clamps, A117/118 known nonzero allowed, A188/189 unsupported, every reached missing input rejected, decay0/49/50/51/11999 and12000/12050/negative rejection, reset-last, snapshot copy, stale owner/root/value, replay after mutation, omitted/reordered/forged effects. Unsupported preflight plans carry no effects.

Maintenance: literal cadence8/9/18/36/54/108/180/360/540/10800, mandatory zero writes and HP gates, 54-frame zero drain read, slot11 add and separate cap, saturated slot11, known nonzero template14d0 and unknown rejection, counter2→1→0→-1→-2 and INT_MIN→INT_MAX, real flags clear at counter0, word reset, current R18/nonzero/wrapped divisors including runtime0 and wrapping-to0 rejection, each required zero attribute individually unknown/nonzero, actual two-sentinel list and self-header tree invariants (all three independently), lifetime/revision/provenance, bad ring/vector, bounded resources, target slots, current real player resolution and both6008/6010 reads, immutable result, current-frame/revision/root and stale data revalidation, malformed/reordered effects and missing read trace.

Both candidates expose **logical60abe0 writer invocation effects**. Saturation's internal wrapped temporary scalar store and correction are not separately asserted in these logical traces: the source evidence retains them and no intervening observer/call exists in the admitted subset. Add-before-cap remains two distinct logical writes, including unchanged values. These tests do not claim every native store or every instruction has a one-to-one trace record.

## Build after parent gate

Each test project links its candidate `.cs` files into the test assembly, so internal malformed-effect constructors are tested without changing implementation visibility. It references the neutral `WalkDispatch` project for shared types. Do not simultaneously add a project reference to the same candidate module: that would duplicate types.

Set `SourceRoot` to the parent-designated fresh validation root, and `IdleSourceRoot` / `MaintenanceSourceRoot` to candidate or merged overlay root. All expected files are included via those properties. No SDK command has been issued by this worker.

## Boundaries still separate

The fixture attributes and pointer/lifetime objects are synthetic known-state observations, not actual producer or live-owner evidence. This suite does not prove template/player initialization, selected template zero effects, active global-rate setter integration, accepted-frame admission, shared actor serialization/persistence/network emission, action1 stopping without recursive idle, command1 reset-then-idle, 1228 coexistence, outer-tail authorization, real player/map linkage, or full-heartbeat readiness. Those require the separate same-owner integration tests. Pure maintenance preparation is intentionally not an execution ticket or replay ledger; replay is rejected here after relevant state/revision/frame changes, not by inventing one-time ticket behavior.

`capture_input_bindings.py` captures concrete file paths and hashes for the test sources, direct-compiled candidate sources, and transitive shared module sources/projects. Parent should run it against its exact designated validation roots before its gated build and retain the resulting `InputBindings.json` with logs. The current top-level InputBindings records the static candidates and neutral dependencies actually read for this authored suite; it is explicitly not a compilation record. Ordinary project defaults are repository-relative. This direct-source harness does not validate production candidate project wiring.
