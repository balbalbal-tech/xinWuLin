# NEW CombatTest monster retaliation tuning

This change closes a real configuration gap in the existing test runtime, not an original AI restoration. Four previously repeated retaliation formulas now use one pure `CombatTestCombatRules.RetaliationDamage` implementation. Existing live/replay branches, monster-alive and `MonsterRetaliates` gates, damage events, RNG, clocks, ownership and durable publication are unchanged.

## Existing configuration entry point

Use the existing `--combat-test-rules <path>` option. An optional `Retaliation` object has two integer fields:

- `MinimumDamage`: 1..100, default1.
- `LevelMultiplier`: 0..10, default1.

Both are NEW test tuning, not original source columns or defaults. The formula is:

`min(currentPlayerHp, max(MinimumDamage, (PhysicalMin + PhysicalMax) / 2 + templateLevel * LevelMultiplier - equipmentOuterDefense))`

The attack inputs remain original attack **bonuses**, not proof of a native attack-stat evaluator. Division remains signed Int32 truncation; addition, multiplication and subtraction remain checked Int32. Monster source admission bounds each attack bonus at0..1,000,000 and level at1..200 (`CombatTestMapCatalog.Parse`). Equipment defense is still constructed from the admitted item set using checked sums (`EquippedStats` / `HistoricalEquipment`). The new maximum multiplier produces at most1,002,000 before subtracting nonnegative defense for admitted monster inputs. Any out-of-domain overflow still throws rather than wrapping or saturating. This does not broaden actor or item admission.

Example configuration (other existing fields retain their defaults):

```json
{
  "Retaliation": {
    "MinimumDamage": 4,
    "LevelMultiplier": 3
  }
}
```

This example changes test damage and is **not activated by this packet**. Omit `Retaliation` (or set it null) to retain legacy behavior. `MonsterRetaliates=false` remains the existing way to disable retaliation.

## Save/replay compatibility

The nullable property uses `JsonIgnoreCondition.WhenWritingNull`. When omitted, complete serialized rules bytes and their SHA256 remain identical, including existing nondefault values for other rules. Legacy arithmetic, floors, HP cap and checked overflow behavior remain unchanged.

A nonnull object is serialized and therefore enters the existing `rules.Sha256`. Even an explicitly supplied `{}` has the default arithmetic but a different configuration identity; omit it for old saves. Nondefault tuning must not be switched into an existing combat epoch/history: the existing `combat_test_rules_changed`, header and replay checks still reject rule mismatch. No migration, rewriting or silent reinterpretation of old saves is introduced. All record clones/JSON roundtrips retain a supplied object. `Load` continues to call `Validate`, which now validates the nested policy. Existing JSON options reject unknown nested properties and invalid integer shapes.

## Consumers

All four sites now call the same rules method:

- `CombatTestCombatService.cs`: existing single-impact live resolution.
- `CombatTestCombatService.Ledger.cs`: historical single-impact replay.
- `CombatTestCombatService.Area.cs`: existing area path (also reused by replay).
- `CombatTestCombatService.SourcePrimary.cs`: existing admitted source-primary path (also reused by replay).

No other statements in these four files change. The static inverse-diff proof verifies this against the recorded preimages. Natural AI, scheduling, source HP/level initialization, stationary defaults, respawn units and NPC701 adapters are untouched.

## Focused validation

`tools/combat-test-retaliation-integrity` compiles the actual rules plus all six existing service partials against a frozen Host dependency. It runs only pure configuration/serialization/arithmetic checks, never a combat service or RNG. Twenty-nine checks cover default full JSON/hash parity against the old Host, unrelated legacy overrides, old/new roundtrips, record copying, the existing file-load path, admitted arithmetic boundaries, tuning floors/caps, zero/max multipliers, invalid range/JSON rejection and checked overflow parity. There is no battle, Lua, old GS, listener, endurance or GPU execution. Parent-owned actual Host compilation and versioned integration checks remain separate.
