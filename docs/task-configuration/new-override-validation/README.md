# NEW task override loading: explicit failures instead of silent omission

## Actual defect and correction

The configurable/full GsTaskSourceCatalog path previously used File.Exists for optional `task-content-overrides.json`. A directory or inaccessible path could be treated as absence and silently retain baseline task content. The ordinary pinned starter profile already rejects an override path; this patch changes only the full NEW-content loader.

Optional loading now uses File.GetAttributes. Only FileNotFoundException/DirectoryNotFoundException mean absent. Directory, reparse point, access failure and other IO failure produce explicit `task_configuration_path_not_file`, `task_configuration_reparse_point`, `task_configuration_access` and `task_configuration_io` diagnostics. Once observed, disappearance/read failure is an IO error, not fallback. The existing bounded reader and size errors remain. No claim is made of race-proof hostile-filesystem sandboxing.

The old full loader did not have an override reparse-point guard. This patch deliberately introduces a plain-file requirement for this server-owned NEW configuration; it does not alter original resource readers or pretend this is original GS behavior. Root/table/row/cell and required schema/classification types are checked explicitly before JSON access. Invalid values are not coerced. Existing duplicate-property, unknown-property/table, row/cell limits and malformed-JSON rejection remain.

## Default and valid-content compatibility

No override retains identical identity, original/effective rows, admissions/diagnostics, definitions, reserves and action/condition configuration. A valid NEW override retains the same order, values, identity and outputs as before. Missing references and an unknown Item remain whole-task denied; original Tables stay original while EffectiveTables reflects the override. No source-only row becomes executable merely by being present or parsed.

This adds no task, reward, item capability, default initializer, live migration, save change or original GS/Lua semantics. Only NEW authoring/path failure behavior changes; usable override semantics do not.

## Focused validation

`component-result.json` records five old/new parity snapshots and sixteen failing cases: directory, symbolic link, unreadable file, inaccessible parent, long-path IO, root/required-property/table/row/cell shape errors, duplicate/unknown property and malformed JSON. Fixture permission changes affect only freshly created private check directories and are restored in finally blocks. No service, accept/finish, reward grant, user save, gameplay, Lua or old GS execution occurs.

Component build: zero warnings/errors against frozen Host `fbf27212be12f29c05149147c6398da7bfbeed087336f680cb17d427f08f2fc9`. The component compiles the changed catalog plus three unchanged source-row helpers against stable Host dependencies. Actual integrated Host build is parent work.

```sh
dotnet build tools/new-task-override-validation/NewTaskOverrideValidation.csproj -c Release -p:BaselineHostDirectory=/absolute/pre-change/host/output
dotnet tools/new-task-override-validation/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source/root /absolute/private/fixture/parent
```

The source directory defaults to the repository StarterStory directory; isolated component users may pass `-p:TaskSourceDirectory=...`. Baseline identity is checked, assembly search prioritizes explicit HintPaths, and generated bin/obj/fixtures are not publication inputs.
