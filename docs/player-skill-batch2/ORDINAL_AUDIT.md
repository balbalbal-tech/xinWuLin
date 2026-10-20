# Catalog20 ordinal-consumer audit

## Reproduced integration bug and repair

The first real standard-health TCP matrix completed a three-segment GS42 cast and two separately cancelled casts, then sent the existing explicit K Gas supply request2962. It was rejected by2963 with `blade_gas_supply_history`, not a stale-request error. The supplied owner revision13 and Gas revision4/current1 were consistent with committed casts. The cold history checker still counted only `RootImpact` and `FollowupImpact`, omitting the new journal's committed segments.

`MobileBladeGasSupplyStorePolicy.ConsumeAfter` now uses `MobileBladeRootCombatPolicy.Impacts(c).Count` in the same exact expected-owner-revision formula. No validation is bypassed, and no journal entry is added, rewritten or combined. Gas amount/revision, terminal status, accepted ordering, supply sequence and before/after receipt comparisons remain required. Original zero/one/two-impact casts retain their previous counts. This is a required second-batch compatibility repair, not a new refill mechanic.

The accounting-only regression uses explicitly synthetic projections and tests new prefixes0/1/2/3 alongside an old single-impact cast, repeated read-only validation, subsequent supply, inflated/under-counted revisions, altered Gas history and pending-cast rejection. It does not pretend those projections are accepted source combat traces. The full journal arithmetic contract and real ordinary TCP supply/cold-read matrix are separate tests.

## Production consumers reviewed

The audit searched production references to `RootImpact`, `FollowupImpact`, two-ordinal guards, cast sums and owner revision reconstruction, excluding generated build output.

| Consumer | Catalog20 handling |
| --- | --- |
| Whole-save entry | `BusinessStore.Validate` calls the ordinary root validator on every validated proposal and cold load, before publication. Neither equipment nor reconnect gets a validation bypass. |
| Cast/world/history admission | Exact stored definition lookup is separate from current display lookup. Optional batch2 activation is checked alongside the unchanged catalog19 marker. |
| Damage/random history | `MobileBladeRootCombatPolicy.Validate` iterates `Impacts(c)`, independently replays each ordinal and both RNG streams, then reconstructs the exact owner/cast revisions from all impacts, admissions, terminals, ordinary missile events and supplies. |
| Gas history | Fixed to use the same impact abstraction. Historical refund or automatic supply is not performed. |
| Enemy retaliation cause | `ImpactAt` and `FirstPositiveBefore` select the first real positive impact even when it is ordinal3. A later positive segment cannot spuriously create another first-hit retaliation cause. |
| Portal/scope retirement | End time includes all journal impact timestamps; actual pending retirement remains a saved terminal, never deferred catch-up. |
| Host scheduler | Current target-life and owner fences apply per due ordinal. Each tick commits at most one additional ordinal. First/second lethal completion and explicit cancellation prevent later segments. |
| Owner client/observer | Shared exact-definition checks allow three only for GS42v2. Witness/176 pairing consumes strictly the next ordinal. Completion permits full3 or early lethal1/2. |
| Equipment and snapshots | Actual item identity and accepted physical/magic snapshot checks remain; these validators do not reconstruct impact counts using the old two slots. |
| Growth/passive | Existing independent growth domains remain separate. The passive once-grant and per-cast passive snapshot are revalidated without assigning new growth from a journal. |

Remaining old slot references are intentional: legacy named two-stage followups; ordinary one-missile attack collision/retirement; explicit forbidden-shape checks; and storage compatibility fields. `ExpectedImpactCount` preserves old1/2 semantics except for the exact new GS42v2 identity. Old regression fixtures that specifically describe old abilities remain unchanged rather than being silently converted into three-hit tests.

The reconstructed Host and existing modern Lua bridge are used for execution. No original GS binary or successor is executed.
