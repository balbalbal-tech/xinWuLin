# Ordinary moving respawn: scoped scheduling correction

This release changes three server source files only. The ordinary combat core exposes a read-only due hint; the concrete ordinary session forwards it. Under the existing Host lock, an idle owner retains existing behavior, while a moving ordinary owner saves its real current position and invokes the existing authoritative Tick only when a respawn is due. The durable MapJournal position fence remains intact. No movement route is cleared. Field/MapScoped/legacy scheduling is not broadened.

The source respawn flag, 30,000 ms delay, 25 damage, 100 monster HP, death/reward rules, persistent schema, and inactive/offline-paused logical clock are unchanged. The hint neither commits nor advances the clock watermark. Closed/faulted/reentrant states, wrong epochs, invalid clocks, and exhausted batch budgets fail closed. Warning defaults remain off.

## Preserved reproduction and fresh verification

- Original Host `42f8f9c1…`: four committed hits killed source entity 100013634; 115 Move requests and 676 position changes continued for 34.041 observed seconds without respawn. Legal Stop then caused generation +1 / HP 100. Its `passed: true` means the defect was reproduced, **not** that gameplay passed.
- Fixed product Host: full build 159.81 s, zero warnings/errors. Four committed hits, then 99 Move requests / 590 observed position changes: respawn occurred during continued movement without Stop, generation 1 → 2 and HP 100. Six further position changes occurred without a new Move.
- 30.008 s is the socket client's observation interval, not an exact server threshold. The durable death-to-respawn logical-time difference is 30,022 ms. The preserved `earlyRespawn: true` field means **before Stop**, never earlier than the original 30-second rule.
- Independent Store audit verified the separate original/fixed copied-save prefixes and complete chains. In the fixed branch, death commit 46 is followed by due-position commit 47 and respawn commit 48 at the same position; final position commit 49 advances the accepted route. No intervening per-frame root commits occurred. This is durable-write and wire evidence, not instrumentation of every internal Save call or path queue.
- Player HP ended at 50, not 100. The fixed run records two actual damage proofs from target 634, each 25. Source identities and other 163 target states were unchanged; no new reward or upgrade was granted.
- 149 pure assertions exercise the production core with an isolated fake clock/journal and explicit invalid-state reflection, including 100 repeated read-only due queries. They cover controlled 29,999/30,000 ms boundaries, non-respawning source 673, wounded live target remaining at 75 HP, restore clock floor, and rejection/budget guards. They are not 149 independent gameplay scenarios.

## Evidence limits

The original nine evidence files are preserved byte-for-byte. `source-provenance.json` includes the earlier `SOURCE_REVIEW_PASS_RUNTIME_PENDING` snapshot; the later actual build/socket/Store results are separate records, not a rewrite of that review. No instrumented diagnostic Host was run.

This is an actual product Host socket regression for one source target, not all-31-map runtime coverage or Main click/controller acceptance. The separate original Main click-02 failure is not converted into a pass by this package; later diagnostic windows require their own evidence. No client product source changes are included. Renderer/GPU acceptance and default-on remain HOLD. Private credentials, character values, raw saves, and raw transport logs are excluded.
