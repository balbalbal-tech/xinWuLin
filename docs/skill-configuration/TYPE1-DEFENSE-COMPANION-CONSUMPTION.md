# Existing Type1 defense companion: source-backed parameter consumption

The existing `Type1PrimaryKernel` Daxumi branch already executed the known `damage_attack_enemy_def_add` companion, before its primary damage probability draw. However, its probability and Z coefficient were hardcoded as 100 and 2 even though `SourceType1PrimaryParameters` validated the exact companion record from pinned source bytes.

This change retains that exact-vector witness and exposes the companion's Z and PA/PB/PC/PD/PX values from the same lazy, source-verified snapshot as the primary damage parameters. The existing kernel branch now consumes those values through the existing probability and defense-percent scalar functions. It is actual parameter consumption, not an additional catalog or new skill handler.

## Source evidence

- Original GS commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.
- Source skill 41, level 1, display 11075; table line 41 SHA-256 `ef29edaf57c987294f371069fd587d9fb6727513512a7426de4f1155c009aac2`.
- `script/skill/少林武僧/大须弥掌.lua`: Git blob `e704f776a6055a9051dee0aea5fdba6390b9457f`, SHA-256 `231591b8ebd6cde87892da169e00f15a26aebb38f2108a27e9aa8471e3131054`.
- Damage record index 2: `damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100`.
- Existing parameter resource: `server-business/Online/ActiveSkills/Resources/type1-primary-parameters.v1.json` (unchanged).

## Preserved boundaries

Only the already-admitted six-family Type1 primary kernel is affected, and only its existing Daxumi companion branch. The exact vector, index and category remain mandatory. Five other registered primary sources cannot request this companion. No source files, resources, execution registration, admission, owners, targets, levels, costs, clocks, receipts or policy identities change. Source arithmetic remains in the existing implementations. The call order and number of RNG calls are unchanged; this change neither executes Lua nor adds original-rule claims.

The original pinned values still produce probability 100 and positive Z=2, so this is behavior-preserving for the admitted domain, not configurable admission or arbitrary hot reload.

## Bounded validation

`tools/type1-defense-parameter-integrity` reads the actual deployed pinned source and checks extracted values, lazy snapshot identity, rejection for all five non-companion registered sources, five malformed/changed record cases, and 49 scalar comparisons against the old literal Z=2 expression. It never resolves a cast, draws RNG, mutates an owner, starts Host, or executes GS/Lua. Run from a normal repository build environment:

```sh
dotnet run --project tools/type1-defense-parameter-integrity/Type1DefenseParameterIntegrity.csproj -c Release
```

Compile and source-parameter integrity do not establish gameplay correctness or full runtime readiness.
