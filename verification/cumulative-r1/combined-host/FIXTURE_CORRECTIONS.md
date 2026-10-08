# Combined host regression: retained failures and final result

Final result: the existing run-r3 completed with exit 0, 74 assertions and all three scenarios passing. Its report confirms privateFixturesRemoved=true. The final build-r4 succeeded with zero warnings and zero errors. This closeout only reads and hashes the completed work; it does not rerun or rebuild it.

## Retained failure 1: test epoch and excessive frozen-clock polling

run-r1.log records starter_host_test_peer_closed while waiting for the ordinary source2024 timer after recovering the active-skill checkpoint. The test reused the skill fixture's Unix-epoch-zero clock. OrdinaryGrowthLua.Fire requires utcSeconds > 1, so the callback at relative 1000ms could not be admitted. Repeated polling then exhausted BusinessServer's 60-request window because the server rate limiter uses the same frozen test TimeProvider.

The fixture now starts at fixed UTC 2026-10-07T00:00:00Z, and all 400/1000/1400ms scenario steps stay relative to that epoch. Its wait helper uses at most 24 queries with 150ms wall-time spacing and reports the last public Saved/Code/pending status on timeout. It never advances test time to bypass the save gate. build-r2 added bounded diagnostics; build-r3 also includes the fixed test epoch and was used for run-r2. No separate runtime run used build-r2.

## Retained failure 2: incorrect fresh-character cash expectation

run-r2.log records FAIL whole awards none; ordinary HP/cash remain frozen. The test incorrectly copied the separate full-quest journey's final cash850 expectation. This combined fixture creates a fresh ordinary character and funds only 100 EXP. AdventureInitialPolicy declares fresh cash0. The final assertion therefore checks cash0, HP100 and unchanged maximum HP; the isolated skill actor remains EXP0/potential0. build-r4 and run-r3 include this correction.

## Final coverage and boundaries

- Active save failure protects an ordinary pending2024 timer, and ordinary timer-save failure protects pending whole-cast effects and new cast admission
- Both future-work reservations are included in shared ProtectedBytes; a real move cannot spend the ordinary timer's final reserved revision
- Actual pending and completed cold host restart/relogin, durable replay, exact retained RNG streams, one gas debit, one child-selection group, one ordinary cost/potential award and one terminal timer
- Actual logout defers the offline ordinary callback and cancels the default whole-cast profile; production scheduling cancels a dead skill owner without later slot draws
- Story, city, training, town, ordinary growth and whole-Luohan QA are enabled in one real TCP host/store, with separate ordinary and mature QA actors

All fixes are in tests/CumulativeGameplayHost. No production source was modified by this test worker. The 100 EXP is explicitly test funded, and PrepareWholeQa is an isolated mature profile. No normal EXP acquisition, original skill ownership acquisition, original GS execution, or full original skill completion is claimed. The clock is test time, not a wall-clock performance measurement. Cleartext credentials/tokens and private save snapshots are absent from retained evidence; only self-created temporary fixtures were removed.
