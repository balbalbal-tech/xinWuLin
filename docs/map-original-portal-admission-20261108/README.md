# Retained Quanzhou portal selection and server admission component

This independent regression uses the existing packed population and real navigation for client maps 25 (泉州) and 8 (泉州府西), not invented portal coordinates or the NEW guide network. The actual population catalog decodes and validates the retained records. The projection into NewConfiguredPortal is the same expression as formal Host startup; guides are explicitly disabled.

It compiles the current WorldMapCatalog/WindowState, server world catalog, population catalog and Travel sources against the established Shared dependency. It resolves each available retained row through the actual current-map selection state, then passes its exact key/epoch to actual Travel.Prepare at that entry's source position. ValidateCommit checks the proposal. Arrival coordinates remain those of the source record and must lie on real target navigation. Stale epoch/revision, wrong current map, foreign Travel ownership, reused proposal after arrival and closed client selection are rejected. No availability rule is relaxed for a failing source entry.

The position at a portal is a test precondition, not a claim that a client walked there. This is not a live network, authenticated Host, player save, atomic store commit, original server eligibility restoration or actual player map transition. The earlier native View tests cover UI callbacks separately; this test does not claim a single native-UI-to-TCP run. The original source portal namespace is kept distinct from NEW runtime map IDs. No production code/data is changed and 518 remains disabled.

Reproduce tests/WorldMapOriginalTravel/run.sh <report.json> under the existing exclusive runtime.lock and unchanged guard. Source data remains in the authorized cloud checkout; report.json pins the exact packed population/navigation inputs used without duplicating the full population. No player accounts or saves are read or written.

## Result

Both retained original entries are available under the existing reconstruction navigation policy: map8/spawn234/prototype1117 → map25/arrival163, and map25/spawn283/prototype1165 → map8/arrival115. Exact source/destination coordinates are recorded in report.json; neither is a NEW guide. The actual navigation-backed map spawn positions are outside these entrances' contact radius and are rejected until contact is satisfied. A mismatched spawn cannot reuse a valid portal key.

Final regression passed **33 checks**, 0 warnings/errors, 4.02 seconds under the original guard (60s / 2048 MiB aggregate / 1024 MiB process), no trigger. Peak aggregate RSS 344,488 KiB. Initial 27-check pass was extended with contact/identity negative cases before publication. No production behavior was changed, no move or persistent commit was executed, and no new map was opened.
