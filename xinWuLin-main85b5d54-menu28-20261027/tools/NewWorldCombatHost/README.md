# NEW map1 combat and source quest1202 integration

This is an isolated opt-in profile, not a replacement for the existing 31-map readonly or quest1201 profile. No original GS code/packet identity is reused. No old saves are imported, reset or migrated.

## NEW rules and source boundaries
- Only client map1/runtime1000001 is currently admitted; the server advertises only map1 and no travel links in this mode. Existing modes remain unchanged.
- Exactly 210 pinned creature_spawn rows with Monster role and prototype1087 participate. The map3 staticobject portal201 also has prototype1087 and is never a combat target.
- Server-only HP100, damage25, native XZ range1.5, 750ms cooldown, 30s respawn for source-enabled respawning monsters. No original balance, AI, retaliation or player-damage claim.
- Movement is authoritative. An attack stops pending walking and reads trusted current pose. Respawn commits are checked while stationary (deferred until the current path finishes); no offline respawn credit is granted after process restart.
- Core is the only damage/death/respawn producer. Source population TryMarkDead/Tick are not invoked. Initial/reopened actor roster generation and alive state are projected from the same committed core state as health replication.
- Genuine quest1201 must be accepted, its source dialogue delivery acknowledged, and submitted for70XP in this same aggregate. No seeded prerequisite.
- Source1202 requires3 committed source1087 deaths after activation, then current source NPC13420 interaction and a one-use30s Submit authorization. NEW fixed200XP is an explicit interpretation of source reward chance0, not a recovered original probability mechanism. Derived total experience is70+200; there is no second writable XP counter.

## Authority and storage
The authenticated Host serializes create/restore/attack/tick and its journal callback under one monitor. Core mutation, trusted world position fence, kill progress and death consumption are one aggregate CAS; health/death responses are not emitted before exact durable acknowledgement. Restore explicitly commits Resume, preserving HP, life generation, cooldown, instance and death ledger. Uncertain persistence latches failure and requires reopen; no guessed success.

63017–63021 are NEW typed requests/results. Requests include target identity and current fences only; unknown damage/HP/killed properties are rejected by strict JSON decoding and close the malformed connection. The client never supplies accepted HP or kills. Initial seven health pages follow authenticated Join and full roster acknowledgement. Accepted attack sends Result, seven health pages, readonly quest Progress and State. Rejected attack sends Result and State, without predicted HP. A Progress event does not open UI or grant a capability.

## Local verification
`build/prepare_server.py` prepares additive isolated projects from the frozen1201 inputs; `build/prepare_client.py` physically stages client sources/assets and the latest combat/UI overlays. Builds must run Shared before Host. Shared core/aggregate builds use `/tmp/new-world-combat-build.lock` to prevent concurrent artifact writes.

`build/tests` uses actual Host session and real filesystem aggregate, a controlled monotonic clock and trusted test poses; it is not an engine test. `build/run_tcp.py` owns only bounded loopback19172 fresh/reopened runs; root alone owns engine/9007. Source/PDB and final resource manifests are produced after client freeze.
