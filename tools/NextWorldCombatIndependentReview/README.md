# Independent next-quest / NEW monster-combat review

## Source comparison completed

`audit_original_sources.py` verifies the original fixed worlddb bytes and schema through the pinned existing binary decoder, then performs independent comparisons rather than trusting the derived preparation matrices. This is independent comparison logic, not a second independently implemented binary parser.

- 132 checks passed: 844 quests; exactly 28 explicitly targeted single-Talk candidates; complete source rows and publisher/verifier/condition identities; omitted historical candidate 686; quest 400's condition on blocked map 42 despite role NPCs on admitted map 36.
- Exact 1201/1202/1203 rows, dialogue groups and Chinese strings were compared against original tables.
- All 210 creature_spawn rows for prototype 1087 were checked, together with the staticobject_spawn 201 / prototype 1087 / map 3 Portal collision.
- `audit_registry.py` adds 213 checks against the NEW combat registry, including exact source placement, respawn flag, both hash domains and exclusion of that Portal.

## Hash-domain clarification

The existing runtime `Entity.SourceRecordSha256` is SHA256 of the **original binary serialized creature_spawn row slice**. It is not a canonical JSON hash, nor a hash of a projected/composite entity.

The 1202 source-preparation field named `rawSourceRowSha256` is SHA256 of **canonical JSON of the decoded row**. Both are useful but are not interchangeable. Its README's parenthetical “组合来源” explanation was inaccurate; this clarification preserves rather than rewrites the frozen historical package.

`source-identity-hash-matrix.json` lists the exact two hashes and runtime identity for every one of the 210 targets. For example, spawn 13155:

- Binary row / runtime identity: `2700aeb9e11b0801c4293682b0d178b4cc90c8da7a583dd427d9c7c3ef4b1da6`.
- Canonical decoded JSON: `6814495bb59c0412457e849c724fa3b634335340a1294aff81d8af6160bd610b`.

## Authority review boundary

The existing fail-closed 1202 gate does not implement combat. A new combat core must create HP transitions itself from authenticated target-only attack intent, not trust a client death report, animation, map unload or `PopulationSession.TryMarkDead`.

Opaque in-process death receipts are not durable proof by themselves. Future quest consumption must bind a unique core/life/owner identity and atomically persist receipt consumption with progress before claiming restart-safe task credit or rewards.

Actual engine, Windows, combat wire integration, quest1202 progress, and original game balance are not verified by these source checks. The final executable core review below is a separate in-process contract check.

## Final executable core review

56 independent executable checks pass against exact current sources:

- WorldCombatCore.cs: `c9ae911530d750e7be90b0a87f93857908874d6056ea635e260bcc12ade5c805`.
- Contracts.cs: `7041d0f859f844982fdb4c6a3def5a5ab66251b1e72ad644394d336a851a9bc0`.
- VerifiedMonsterRegistry.cs: `54f58b23ce73487a78e66775b06009bdae415523a3060bbe55e5ffd4f79b83c5`.

Coverage includes unbound/null/foreign owner, source/role/table/hash/map/position/generation fences, exact range/cooldown boundaries, stale sequence/revision, geometry refusal/exception/reentrancy, rejected/unknown/bad persistence acknowledgements, single HP zero-crossing, forged receipt with identical fields, respawn generation, disposal, and server-observed timestamp hashing. Invalid UTF-16 IDs are refused before genesis and valid Chinese/emoji text round-trips.

Two issues were corrected before final freeze:

1. Missing null owner/handle guards could make ReferenceEquals(null,null) authorize an unbound context. The implementation was fixed before the first filesystem snapshot was copied. A deliberately generated guard-removal mutation fails the exact regression; it is not mislabeled as an original production binary.
2. The earlier copied snapshot allowed an unpaired UTF-16 surrogate identity to reach lossy JSON serialization. `identity-probe-tests.json` preserves the 52-pass/1-fail evidence. Final scalar validation closes it.

The initial disposal test itself incorrectly asked for a snapshot after disposal while constructing its request. That harness issue was corrected to construct the request first; no implementation change was needed.

Tests use an explicit fake journal and fake geometry. Passing acknowledgements prove the core's ordering/fencing contract, not actual disk persistence or native hit geometry. `OwnsDeath` is provenance validation, not an exactly-once quest-consumption operation. It intentionally does not award XP. Combat/quest atomic persistence, restart handling, Host wiring, actual attack presentation, and quest1202 remain separate integration requirements.

Run the portable core checks and sensitivity mutation with:

```
python run_core_tests.py --dotnet /path/to/dotnet
```

This builds and runs the fixed snapshot, removes only its two null checks in a generated build-artifacts mutation, verifies exactly one expected failing test, and restores/reruns the fixed build. It never changes production core sources or starts a listener/engine. `audit_original_sources.py` additionally requires the retained original workspace inputs; the published audit results preserve that comparison.
