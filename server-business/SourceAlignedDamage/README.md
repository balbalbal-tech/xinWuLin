# Source-aligned damage: independent finite calculation

Policy ID: `NEW-source-aligned-known-unarmed-type0-v1`.

This module is **not active gameplay**. It does not change All31Combat, the current schema-14 25/27 training rule, an existing character, or a save file. The core has no actor lookup, network, file access, persistence, global random state, or dependency on the business host. Its accepted result means that arithmetic resolved, not that an authority check or durable transaction succeeded.

## What is recovered and what is NEW

The finite operation order follows the already-recovered C# arithmetic at xinWuLin commit `17502e0e9a427ba7d72a082b7e2845aa47b6d9c1`:

- `server-business/Online/Training/TrainingArithmetic.cs`: hit-rate rounding, probability LCG, Type0/X100 settlement, caller corrections, defense, the selected initial 7-by-7 series table, critical chance/bonus, destiny and HP clipping.
- `server/GS/EquipmentAttackSource/Recovered_EquipmentAttackSource.cs`: mode-0 actor attack sample, exclusive maximum for an unequal pair, no external draw for an equal pair and no override draws when the pair sum is zero.
- `server-business/Online/ActiveSkills/BasicAttackSource.cs`: the already-recovered finite ordering of hit, attack sample, two zero-probability overrides, certain factor and critical draws.

The tests compile the first two existing source files as separate test-only references and compare every intermediate stage and RNG draw. Their SHA-256 hashes are in `tests/source-pins.json`. These are recovered C# references, not a new execution or independent verification of the original GS binary. The selected initial series table does not prove the original live table has no writers.

The admitted branch must be explicitly declared: ordinary nonproxy, Type0, X100, mode0, **known empty weapon slot**, no both-0x200/both-kind5 branch, no attack overrides, nonidentity adjustment, mixed damage, random-series override, reflection, shields, sharing, extra modifiers, lethal protection or callbacks. Skills and equipped/raw-weapon sampling are outside this version. The enum declaration is a caller contract, not proof of those conditions.

NEW integration choices are the typed immutable request/result, policy ID, per-field provenance, admission bounds, checked rejection of unrepresentable int32 stages, rejection of unknown inputs, and side-effect-free results. They are not original GS behavior. Attack, hit, dodge and fixed defense are bounded to 0..1,000,000; percent defense and penetration to 0..100; hit coefficients to 1..10,000; series indices to 0..6; target HP must be positive. Additional source-stage constraints remain checked. These conservative bounds do not claim all original actors fit this domain.

All 27 numeric inputs must have an explicit value and evidence label, including zeros. Unknown does not become zero. `NewTemporary` and `TestFixture` remain visible in the output. A label such as `ServerSnapshot` is supplied by a caller and is **not authentication**. A future server adapter must own and verify the source, character/target identity, revision and eligibility before using a result.

The probability seed and separate nonnegative external attack draw are caller-owned. The component computes probability draws deterministically from that seed. It does not obtain external entropy, call system Random/native rand, or own a global or persistent RNG stream. Miss consumes one probability draw. An admitted positive-pair hit consumes five probability draws, including P0/P100 draws; a zero-pair hit consumes three. Unequal attack pairs consume one external draw; equal pairs consume none. Equal attack endpoints can legitimately produce repeated damage. Making numbers vary is not a correctness goal.

Rejection exposes no HP result or RNG advancement. The caller must not commit a rejected result or advance its owned state. Even an accepted hit/miss is only a proposal until an atomic owner-side commit succeeds. Repeating a request with the same inputs is deterministic.

## Why the current game still shows 25

The current All31 policy explicitly uses base damage 25 when unarmed and 27 for its separately registered training weapon 1009. It clips at the target's remaining HP. Merely owning an inventory item does not prove that this training equipment domain has registered it as equipped. Original attack/defense inputs are not present in that domain's current snapshot. This module does not guess them or silently replace the old rule.

## Integration and save boundary

Before activation, implement and review an authoritative input adapter supplying effective attack endpoints, hit/dodge and coefficients, defense/penetration, series, critical, destiny, caller corrections, target HP and the explicit eligible branch. Template values alone are not current actor attributes. Weapon construction seed/time/durability, route/class growth and skill effects need their own verified producers; none are inferred here.

Use a new, explicit gameplay profile and storage namespace if a future NEW profile is activated. Do not rewrite schema-14 hashes, folds, old character data, training equipment, receipts or RNG state, and do not automatically migrate/reset a character. Keep the old profile selectable with its original rule. A temporary value must be named and documented as NEW, not promoted to original data.

The owner-side transaction must bind character/target identities, scene, equipment revision, input/profile revisions, before/after probability state, external draw consumption, full calculation trace, HP/death state and idempotency in the same CAS/durable commit. Existing damage-only wire contracts cannot silently become miss outcomes; version the protocol explicitly. Missing or stale provenance must reject the new path or retain the separately selected old policy. No persistence implementation or live integration is included here.

## Run focused tests

From repository root, with the repository's .NET 8 toolchain:

```
dotnet build server-business/SourceAlignedDamage/tests/Tests.csproj
dotnet server-business/SourceAlignedDamage/tests/bin/Debug/net8.0/Tests.dll "$PWD" /tmp/source-aligned-damage-result.json
```

Tests cover explicit source pins, equal/unequal endpoints, miss, defense/series/critical/destiny/caller stages, HP clipping, every missing numeric field, provenance, bounds and overflow, plus a deterministic fixture matrix. Test data is synthetic and is not evidence of live character stats. The report records the loaded core/test DLL hashes and MVIDs. This suite does not build the whole client/host or validate original GS, real equipment, saves, permissions, networking or device behavior.
