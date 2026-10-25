# CombatTest configuration entry: reject silent duplicate replacement

## Observed defect, not a general serializer assumption

A configuration-only probe against the existing Host called the real `CombatTestCombatRules.Load` on temporary files. These inputs were accepted and silently used the last occurrence:

- `HitPercent:10` followed by `HitPercent:90` ->90.
- Nested `Retaliation.MinimumDamage:99` followed by1 ->1.
- Nested `TargetRange.Maximum:1` followed by12 ->12.
- `TargetRange:{Maximum:1}` followed by `TargetRange:null` ->restriction removed.

The existing `BusinessStore.Json` already has `UnmappedMemberHandling.Disallow` and case-sensitive property matching. A misspelled field throws `JsonException`; an explicitly missing path throws `FileNotFoundException`. Those are not silent fallback gaps and are unchanged.

## Small fail-closed change

Only `CombatTestCombatRules.Load` changes. It keeps `File.ReadAllText` and the same serializer options, deserializes into an unpublished local object, checks the same text for duplicate decoded JSON property names recursively, then validates/returns it. No duplicate-bearing object is returned or applied. The new error is `InvalidDataException("combat_test_rules_duplicate_property")`.

The uniqueness set uses `StringComparer.Ordinal`, consistent with existing case-sensitive matching. Escaped spellings such as `HitPercent` and `\u0048itPercent` are the same decoded property and are rejected; same-value duplicates are rejected too. A lower-case typo is still an unknown field, not a new alias. Deserialization happens before the duplicate walk so existing syntax/shape/unknown-field exception types are preserved. This is a pure configuration object with no side-effectful property setters.

Omitted path still chooses defaults. Missing/empty explicit paths do not choose defaults. Valid empty `{}`, optional null nested policies, old rules files, and valid Retaliation/TargetRange overrides retain identical complete JSON and SHA256. The change does not alter serialization of saves, rule domains, arithmetic, actor/skill capability, AI, or any gameplay callsite. Existing epochs/saves remain subject to their unchanged hash checks. Direct JSON deserialization elsewhere is not globally modified; the guard is at the actual configured-file entry point.

## Other inspected entrances already guarded

No changes were made to these:

- `NewCombatTestMonsterFieldPolicy`: embedded bounded4096-byte input, exact SHA256, exact field set/count and ordinal duplicate check. It is not a user-path fallback loader.
- `SourceWorldStartup.LoadCore`: bounded mandatory file reads, recursive uniqueness before strict deserialization (`UnmappedMemberHandling.Disallow`), no missing-input fallback. Its `File.Exists` branch is in contract **output** export, not the input loader.
- `SourcePopulationCatalog.Load`: required reference, mandatory bounded manifest read, configured SHA256, recursive uniqueness across manifest/shards/fragments. Its source configuration remains pinned.

These are static reader observations, not claims that a world startup was executed.

## Focused verification

The integrity tool compiles the actual changed rules class against a frozen Host. Thirty-seven configuration-only checks compare old and new Load: eight concrete duplicate cases (including identical values, escaped names, and object-to-null replacement), complete default/valid-file JSON/hash parity, existing typo/case/shape/numeric/syntax failure types, and missing/empty path failures. The initial probe is separately retained in the packet. No user save, battle, actor, RNG, Lua, GS, world startup or deployment is executed.

All existing rule members, validators and arithmetic outside the Load/private uniqueness section remain byte-identical by static comparison. Parent-owned actual Host/preflight integration remains separate from this component result.
