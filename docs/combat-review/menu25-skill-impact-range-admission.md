# Menu25 skill impact range admission

## Defect and change

The host already admits and revalidates non-ordinary root impacts within the NEW 1.2m horizontal radius and a strict height difference below1. A selected live target can move outside that range during a chant/channel. Previously the scheduler checked only current/live identity, published195, and then failed the commit revalidation with `blade_root_impact_stale_owner`. The timer exception path closed the peer with `InternalException` instead of terminating the held action normally.

Before publishing195, the scheduler now checks the held current target and that same existing range for non-ordinary combat roots. A range loss follows the existing cancelled root terminal path: StageEnd, one SpellStop, observer end, and current state publication. Followup impacts use the same guard. Committed resource costs and cooldowns are not refunded, and no damage is manufactured. Commit-time validation retains the same geometry as a defensive check.

Ordinary attacks are explicitly excluded from the new pre195 guard; their existing selected-target source-cell collision and missile retirement remain authoritative. Stale, dead, unknown and same-UID replacement targets are still rejected by the existing creation-identity guard before any range evaluation. Camp28 passive targets plus original28732, HP1440, protocol version2, respawn bookkeeping, damage formulae and source cast timings are unchanged.

This is a correction to the NEW bounded host scheduling behavior, not a claim about recovered original GS cancellation semantics or range formulas. The existing1.2 range and strict height test are preserved exactly, including float input rounding at the boundary.

## Verification and limits

- Focused project: tests/MobileRootSkillImpactAdmission.
- Build succeeded with zero warnings/errors under .NET8.0.415.
- 13 checks passed: just-inside/outside range, radial bounds, moved-away target, strict height, nonfinite positions, ordinary bypass, and source wiring for pre195 order, followup, stale/dead identity guards, commit parity and existing terminal path.
- The executable tests use the production range policy plus source-wiring assertions. They do not establish a live host/network cancellation trace. Full host compilation is delegated to the serialized integration build.
- No original server binary or blocked successor was read or executed.
