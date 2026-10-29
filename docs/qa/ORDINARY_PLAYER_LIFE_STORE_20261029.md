# Ordinary persistent Player Life — Store acceptance, 2026-10-29

**Actual pure Store: 50 / 50, 8.873 seconds.** Both builds: zero warnings/errors. All child process groups ended, both locks released, cleanup errors empty. This is not yet Host/TCP/client acceptance or a claim that monster retaliation is wired.

## Product

`CombatQuestSnapshot.PlayerLife` is durable in the existing content-addressed aggregate, not a sidecar. Ordinary fresh profile `NEW-all31-ordinary-player-life-fresh-v1`, schema **10**. Fresh state is life 1, health revision 1, HP/maxHP 100, no death nonce. **100 HP is a temporary NEW rule, not the recovered original attribute formula.** Missing life state in schema 10 is rejected; opening another profile does not migrate or initialize health. Existing Field/Generic factory branches remain separate.

Server-only `DamageOrdinaryPlayer` requires the current authenticated lease, exact root, life and health revision. Fatal damage creates a nonce bound to the previous root. Join/reopen cannot heal. Ordinary death blocks movement/task/level commits and monster-damage mutation even if the combat core's cached alive bit is stale.

Revival uses two durable phases: a real same-map new-epoch map entry while still dead, then exact-root `ReviveOrdinaryPlayer`. The latter cannot set position; it requires that actual owned entry and preserves every other root partition. A crash between phases leaves the player dead. Revival increments life and health revision and clears the nonce.

## Actual acceptance

- Fresh health, nonfatal and fatal damage, root/revision replay and foreign retired owner rejection.
- Movement preserves health; dead movement/damage denied; dead cold reopen unchanged.
- Real map entry while dead, stale-core-alive attack rejected by the Store, wrong nonce/position setter/revive replay denied.
- Revival and cold reopen preserve XP, inventory and map state.
- Five rehashed adversarial copies rejected: missing life, revision reuse for free revival, revived-position rewrite, removal of an older map partition, reordering of old combat transaction IDs. Last two derive from actual map1 → map2 → death → dead Resume commits, not invented positive saves.
- Before/after publication faults for both fatal damage and revival: exact `QuestStoreFaultedException`, fault latch/no retry, then cold reopen at the only valid old/new boundary. No partial rewards or inventory changes.
- Existing fresh ordinary factory remains a separate explicit null-life profile, without migration.

Actual Store DLL SHA-256: `d3e8e398edd9a1866209fae4d069538e1cdfafa9f7a9b95c84d1c7a2d6b1c454`.
Author postreview: 247 runtime files and 39 input pins; seven valid save histories independently rehashed including commit pointers, aggregate hashes and referenced map payloads. Intentionally corrupted copies were rejected by the actual Store and are excluded from valid-history summaries.

## Preserved failed attempt and limits

The first actual run passed 30 checks, then the fault fixture failed to catch `QuestStoreFaultedException` (an `IOException` subtype). The product correctly raised the deliberate publication fault. A new fixture changed only the two deliberate fault expectations to catch the exact exception type; ordinary rejection checks and all assertions remained. The failed generation was preserved.

Geometry here is controlled, not a native-map proof. This does not recover original player HP math, test Windows crash durability, authorize client damage setters, or prove live monster counterattack. The Host owns entry selection, connection fencing, action/capability retirement and subsequent default two-BAT integration. The repo-relative test wrapper is provided for reproducibility but was not separately rebuilt after packaging; its two fixture sources are unchanged from the actual run.
