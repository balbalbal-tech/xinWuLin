# Historical click-life investigation: preserved failed and positive windows

Evidence only; no product source changes. These seven original safe records document the earlier click-life investigation, not acceptance of a later fix.

- Window 01 failed in QA compilation before engine execution.
- Window 02 emitted one attack, produced no target Damage commit, and ended with player HP 0. The first result code was not captured and cannot be reconstructed. Its cause is not established, and retirement coverage was not reached.
- A later read-only diagnostic window reached 25 actual Main headless checks in 42.948 seconds: four Committed results, dead-target selection retirement, 30.005 seconds with zero attack frames, no automatic reacquisition after target respawn, and an explicit new-generation click. Its fifth attack was committed in Store (generation 2 HP 100 → 75), but Main had not consumed that fifth result before termination. It was not retried.

The later positive window does not erase or uniquely explain window 02. It used different probe timing and an idle old-Host respawn window, not the subsequently corrected moving-respawn scenario. Player HP in the positive window ended at 50.

The separate moving-respawn server change was published at `67edf9484a2d0706eab3293718bdc4f0fc71fd56`; the bounded client pose re-observation change and two controlled Main delivery-order tests were published at `c8a7f3e1a9d2c9189a39dde651793bca6bde867b`. Neither provides the missing historical result code or proves window 02 had a unique cause. These historical records remain unchanged.

No raw saves, credentials, character identifiers or raw transport payloads are bundled. Headless input/node/state evidence is not renderer/pixel acceptance; renderer/default-on remain HOLD.
