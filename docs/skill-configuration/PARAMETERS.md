# Generic source parameter and level-configuration reader

`SourceSkillConfiguration.Current.Coverage.Parameters` is constructed during the real embedded configuration load. This is a data reader, not a new skill handler and not runtime admission. The existing six Type1-primary L1 families and five source-primary visual IDs are unchanged.

## Available queries

- `Require(sourceSkillId)` returns one source-bound row, its maximum level, original source line/hash, and all 61 raw cells.
- `Field(columnIndex)` preserves unnamed columns 59 and 60. `Field(exactName)` uses original case-sensitive column names, including the original `Missle` spelling. It refuses unnamed lookup rather than conflating the two blank headers.
- `Group(exactGroup)` exposes the existing source configuration groups: identity, conditions, effects, scripts, relations, relationParameters and missilePresentation. These labels do not interpret native flags or timing units.
- `DefaultAttributes` exposes all four original attribute/value pairs by slot without coercing blanks to zero or interpreting an effect formula.
- `Scripts` exposes both LvlSetScript and LevelUpScript, including empty values. `ReferencesToScript(exactRawPath)` returns reverse references for exact nonempty strings. It does not normalize, open, resolve, or execute paths, and does not assert script-file availability.
- `AtLevel(level)` checks the declared maximum and returns only an existing exact-level cost record. Nonpositive or above-maximum levels are invalid; a missing maximum is unknown. Missing costs remain null/unsupported, not free. No interpolation, nearest-level selection, clamping or invented formula is applied.

The cost view preserves amount, resource, mechanism and complete original record provenance. `ExistingBoundedCostRecord` means only that the pinned configuration contains that exact record. It does not authorize spending, execution, ownership, learning or rendering. Generic script evaluation, target execution and effect execution explicitly return Unsupported; `GrantsRuntimeAdmission` is always false. These statuses describe this reader's capabilities, not the total set of existing specialized executors.

## Coverage and source evidence

The index contains 2,895 rows, 176,595 raw fields, 11,580 attribute slots, 2,854 nonempty script references and 2,936 empty script cells. There are 2,439 distinct exact nonempty script paths and 26 existing bounded cost records. No script bodies or additional cost levels were imported in this batch.

The original authority remains `balbalbal-tech/gs` commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `settings/skill/skills.txt`, blob `965d2b04a914b5aa486dfa7ddb920beb4487b56d`, SHA256 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`. A fresh fixed-commit read was checked against all 61 column headers, all 2,895 row hashes and every raw cell. The connector returned UTF-8 text; its GB18030 re-encoding matched both original blob and SHA256 exactly before comparison. Existing compressed configuration bytes and pins are unchanged.

## Verification scope

Build `tools/skill-configuration/SkillConfiguration.csproj`, then invoke `--verify-embedded`. This compiles the exact source reader and calls the real embedded consumer. Added assertions check every field, attribute slot, forward/reverse script reference, exact-level record, missing-cost behavior and unsupported execution statuses. Six independently re-pinned malformed schema cases reject mismatched maximum, script binding, cost coverage, column name, cost provenance and negative cost amount.

The actual unchanged `shared/Jianxia2.Shared.csproj` was evaluated with MSBuild Compile item inspection: its default SDK glob includes the new SourceSkills reader. The isolated configuration tool build passed with zero warnings/errors. A full Shared/Host/client build, gameplay tests, listeners, GUI, original GS execution and user-computer work were not performed. Configuration coverage is not execution-semantic completion.
