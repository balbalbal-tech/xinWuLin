# NEW ordinary multi-retaliator scheduling

Temporary reconstructed gameplay, not recovered GS multi-aggro AI or original balance.
Each legitimately hit eligible living monster keeps its own generation, player-life,
attack deadline and bounded route. Hitting B no longer discards A. Same-generation
repeat hits do not reset that monster's attack cooldown. Existing source eligibility,
attack geometry, damage, owner authority, fresh-save and respawn rules are unchanged.

There is no fixed two-monster, map or prototype admission list. The smoke test selects
two nearby real source rows only to keep the minimum integration scenario reproducible.
The runtime admits the existing catalog's eligible monsters. Performance budgets are:

- One movement scheduling batch per 200 ms, no catch-up, at most 16 entries in
  earliest-due order. Entries not serviced keep their old deadline and get priority
  over already serviced entries. Large active crowds can therefore move more slowly.
- At most 16 due attack candidates checked per Host pass, in least-recently-checked
  order. Out-of-range candidates also consume their turn so they cannot starve others.
  Each monster retains its own existing 1-second damage cooldown.
- A movement batch commits at most 16 pose rows atomically under one Store root and
  emits one multi-row delta with one base/new pose revision. There is no sequence of
  sibling deltas reusing the same base.
- Each damage commit reads fresh root, player and target state. Lethal damage stops
  subsequent candidates and clears every route. A commit exception faults this
  combat session rather than retrying an uncertain strike. Runtime reentry is refused.
- Connection, map, epoch, combat-instance or player-life mismatch retires the runtime
  collection. These runtime caches are not loaded from old saves.

Navigation remains the existing NEW radius-zero point-agent detour: max 0.4 m per
step, source-circle leash 12 m, max 64 corners / 48 m route and per-entry 1-second
replan spacing. It is not original GS radius/height/dynamic-obstacle recovery.
Starting inside 1.2 m behind a wall can stop closer than 1.2 m at first visible contact.

The test drives actual TCP Host, real catalog navigation and legitimate attacks with
cooldown. It requires both targets moving, a same-revision two-row delta accepted by
the actual `NewOrdinaryMonsterPoseClientState`, both attack-source IDs in actual
player damage messages, a valid four-strike HP100-to-zero chain and no later durable
mutation for seven movement intervals. It does not run the Windows renderer/Main.

Run from a repository with required map assets installed:

```
dotnet run --project tests/OrdinaryMultiRetaliatorWireSmoke -- <repository-root> <fresh-absent-save-directory> <maps-directory>
```

Verified: real two-target wire 16 checks, moving-sibling owner-death wire 16 checks,
and both-moving reconnect wire 14 checks. All three portable wrappers build with
0 warnings/errors. Damage Previous/HP/revision chain is checked explicitly; this
is not a run of the actual client life reducer. Per-entity generation replacement
while a sibling remains active and large-crowd performance are not claimed.
See `docs/qa/ordinary-multi-retaliator-20261030.json` for evidence and retained fixture failures.
