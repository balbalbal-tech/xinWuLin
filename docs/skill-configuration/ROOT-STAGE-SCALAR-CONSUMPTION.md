# Root-stage scalar consumption from pinned level records

Four already-supported root providers (35, 36, 38, 39), at level 1 only, now bind `BurstRaw`, `PersistRaw`, `NextWaitRaw` and `MissileCount` from their actual deployed source-level records rather than returning only duplicated literal values. One shared `SourceLevelScalarParameters` compiler recognizes their existing three-base/one-missile record shape. `ConfiguredRootStageScalars` obtains those records through the existing source-identity-checked `RuntimeSkillCostSource.ReadConfiguredLevel`, caches each root independently, and returns a record populated from parsed values.

The old row values remain a mandatory equivalence guard, not mutable defaults. A source/profile change that disagrees fails closed; there is no arbitrary hot reload or expansion of playable levels. Missing or mismatched deployed sources now fail when one of these root rows is first queried. Normal production already deploys these exact source inputs. This dependency is intentional and must not be replaced by a silent literal fallback.

| Source / level | BurstRaw | PersistRaw | NextWaitRaw | MissileCount |
|---|---:|---:|---:|---:|
| 35 / 1 | 12 | 2 | 9 | 1 |
| 36 / 1 | 8 | 2 | 6 | 1 |
| 38 / 1 | 13 | 1 | 10 | 2 |
| 39 / 1 | 8 | 2 | 6 | 2 |

## Scope and provenance

The existing `config/runtime-skill-costs.json` identifies each script and helper by path, size and SHA-256 at GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`. Production additionally verifies master-table/source-row identity and the original helper's constrained literal grammar. No Lua is executed. This patch does not change source pins or resources.

Only parameter data is compiled. Other categories remain under their existing consumers; ignoring them here is not permission to ignore companion effects during execution. Source raw units are never reinterpreted as milliseconds. Missile wait, use-range, costs, damage, state, ownership, scheduling, RNG calls, saved row values, receipt/policy identities and all admission gates remain unchanged. Child stages, Luohan levels 2–7 and all other skill providers bypass the new binding. Existing error guards execute before the binding.

## Verification

The standalone `tools/root-stage-scalar-integrity` project links the real production scalar compiler and literal reader directly, without signature stubs or Host references. It verifies source sizes/hashes, reads the actual four Lua inputs as data, checks all 16 scalar values and rejects 28 malformed/extra/missing/reordered/noncanonical cases. It does not draw RNG, resolve casts or start Host.

```sh
dotnet run --project tools/root-stage-scalar-integrity/RootStageScalarIntegrity.csproj -c Release -- <repository-root>
```

The standalone compile passed with zero warnings/errors. Cumulative Host integration compilation is coordinated separately; this bounded pass is not a claim of gameplay testing.
