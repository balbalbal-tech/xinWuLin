# Equipment source templates, configuration257 increment 2

## Change
Eleven existing weapon templates now obtain construction inputs from original GS weapon.txt rather than duplicate handwritten numeric tuples. Configuration maps Unity identity to GS genre/detail/particular and the existing preview ordinal. The build-time generator reads exact pinned GBK bytes, verifies SHA256, rejects duplicate JSON keys, duplicate source identities, duplicate Unity/GS/ordinal mappings, unknown rows and unsupported numeric fields, and emits a read-only table. The shipping source weapon.txt is unchanged (SHA256 6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e).

The nine existing preview entries retain ordinals 0..8. Ordinary blade 1001 and staff 1010 have null preview ordinals and remain rejected by MobileWeaponInstancePolicy.Resolve. The dagger uses GS durability 50, not Unity presentation durability 70. Ordinary blade/staff and the prior glove path consume the same generated registry. Root extension historical fixed-definition validation remains intact.

Pair endpoints are packed unchanged, not converted from inclusive to exclusive ranges. Empty input yields zero; a single value has maximum zero, and reversed endpoints remain accepted as in the existing source parser and rebuild algorithm. Both endpoints must be 0..29700, matching the existing RebuildOrdinaryWeapon safe capability domain; unsupported values fail generation with pair_runtime_capability rather than emitting a template that fails later. Original RNG, quality boundary, clamping and attack reconstruction code are unchanged.

## Safety and limits
Every registry lookup requires the consuming policy's expected original-source SHA. A newly generated table from changed bytes cannot silently masquerade as the old source receipt. The original source and old save contracts are immutable for this increment. Intentionally replacing source versions requires an explicit migration/version decision; changing a config hash is not enough to reinterpret existing saves.

This is build-time configuration, not hot reload. Generated static data is intentional. No inventory grant, instance ID, fixed inventory index, owner validation, eligibility, persistence schema, receipt, attack transaction or feature admission change is included. Adding a mapping does not create a producer or authorize a new gameplay capability. Tests below exercise template consumers and equivalence, not full save/reload, world combat or rendered Godot behavior.

## Fresh verification
- Python generator: 10 tests pass, covering stale/hash checks, malformed mappings, duplicate identity/ordinal/keys, actual GBK decoding rejection, endpoint encoding and runtime domain boundaries.
- Pure C# comparison: 268 checks pass against frozen pre-refactor formal256 templates. Eleven definitions, four seeds and five times including the quality boundary produce identical reconstructed results.
- Actual full BusinessHost project reference: build 0 warnings/0 errors; 284 checks pass, including actual preview Resolve, ordinary blade/staff/glove getters, old RootExtension contract, unknown IDs, wrong source SHA and ordinary-only preview refusal.
- Isolated temporary source mutation: original blade row98 physical20;40 becomes21;40, source hash and generated table updated; 268 checks pass without editing handwritten consumer/test source. This synthetic source is not shipped. The pure probe uses its new expected hash; shipping Host consumers remain bound to the old hash and would reject that source version.

Regenerate: python scripts/generate_weapon_source_templates.py
Check: python scripts/generate_weapon_source_templates.py --check
Tests: python tests/EquipmentSourceTemplates/test_generator.py
Compile/run tests/EquipmentSourceTemplates and tests/EquipmentSourceTemplatesHost with .NET8.
