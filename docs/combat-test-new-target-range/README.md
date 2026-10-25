# NEW CombatTest main-target range limits

The existing live and replay paths previously duplicated `Math.Clamp(skill.UseRange * rules.SourceRangeScale, .5, 12)`. The scale was already configurable, but its lower/upper clamp was hardcoded. Both paths now consume `rules.TargetRangeLimit(skill.UseRange)`. This affects only their existing main-target range predicate, not target discovery, population counts, secondary area radius, movement, LOS, clocks or respawn.

## Configuration and units

The existing `--combat-test-rules <path>` accepts an optional `TargetRange` object:

```json
{
  "TargetRange": {
    "Minimum": 0.25,
    "Maximum": 6
  }
}
```

The example is not enabled by this packet. Values are in the **current projected-map XZ coordinate units**, not established metres or recovered original GS units. `SourceRangeScale` remains the existing separate factor; it is not rewrapped or reinterpreted. The scalar multiplication remains `int UseRange * double SourceRangeScale` before `Math.Clamp`.

- Default: omit `TargetRange` / use null; minimum0.5 and maximum12 remain unchanged.
- `Minimum` must be finite and in[0.1,0.5].
- `Maximum` must be finite, at least `Minimum`, and at most12.
- These constraints ensure the new clamp result never exceeds the old one. Increasing the minimum above0.5 would widen low-range skills and is deliberately rejected.

The pure getter does not admit a skill or substitute for existing caller checks. `Executable` still requires positive source `UseRange`; it is unchanged. The finite validated scale and Int32 source range cannot overflow double. No integer pre-multiplication or new rounding is introduced.

## Live/replay and save compatibility

Only the clamp expression changes at `CombatTestCombatService.Cast` and `CombatTestCombatService.ValidateLedger`. Navigation/LOS gates, their order, live `combat_test_out_of_range`, and replay validation remain unchanged. The closed distance boundary remains live rejection `distance > limit` versus replay acceptance `distance <= limit`. `AdventureNavigation.Distance` retains its original float-subtraction before double products/sqrt; no distance helper is rewritten.

The nullable property uses `JsonIgnoreCondition.WhenWritingNull`. Omission preserves complete old rules JSON and SHA256, including already supplied `Retaliation` or nondefault `SourceRangeScale`. A nonnull policy is part of the existing rules hash and is retained by record copying, file load and JSON roundtrip. Even explicit `{}` changes configuration identity despite default arithmetic; omit the object for historical save compatibility. Existing active-epoch/history rule mismatches still fail closed. No save migration or historical replay reinterpretation is performed.

This is NEW test policy, not natural AI, original range semantics, current-actor reconstruction or expanded skill admission. Existing area6/cap3 contract, respawn delay policy, source populations and NPC701 remain unchanged.

## Focused evidence

The thin integrity tool compiles the actual changed rules/live/replay files together with all other CombatTestCombatService partials against a frozen Host. Checks are pure configuration/serialization/clamp arithmetic: old default and existing retaliation JSON/hash byte parity; default double-bit parity at scale and Int32 boundaries; tuning floor/interior/ceiling; narrowing and equality bounds; nonfinite/out-of-domain rejection; copy/roundtrip/file load; and unchanged closed comparison semantics.

The two callsite files each differ by exactly one expression replacement, proven by inverse diff against manifest preimages. No combat service, RNG, navigation execution, Lua, GS, user save, listener, deployment or broad test is run. Parent real-Host build and versioned integration remain separate.
