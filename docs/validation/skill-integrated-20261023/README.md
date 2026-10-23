# Integrated source parameter validation

Actual build base: `1b0a05474ef9d769818a9c8d9a771f233af3fd21` plus the two GS107 production files from frozen manifest `892391be3a462c64cf78fbfef3e2bf79063e96244e0d5ee732347ae45d433657`. The published commit `040814a7aee35b538ccad0860a207e13345f29d2` has that exact parent and those exact production blobs; its other changes are tests and validation documentation. This establishes production source equivalence, not a different unrecorded build.

The actual Host restore graph contains 71 projects. The inspected Host, selected tools and tests closure contains 76 projects and 1,526 source/resource inputs. All were checked against Git blob identities, with only the two declared overlay files; missing inputs and post-build source drift were both zero. This is not a full repository checkout or asset verification.

## Commands

With .NET SDK 8.0.426, run `dotnet build <project> -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false` for:

- `server-business/Online/Jianxia2.BusinessHost.csproj`
- `tests/MonsterSourceParameters/MonsterSourceParameters.csproj`
- `tests/BawangSourceParameters/BawangSourceParameters.csproj`
- `tests/Type1ProfileConfiguration/Type1ProfileConfiguration.csproj`
- `tests/Type1ConfiguredSources/Type1ConfiguredSources.csproj`
- `tests/WuyingRootArithmetic/WuyingRootArithmetic.csproj`
- `tools/source-join-policy-authoring/SourceJoinPolicyAuthoring.csproj`

Execute `Jianxia2.BusinessHost.Tests.dll` in each selected test's `bin/Release/net8.0` output. The pure Lua source-reader tests use the previously source-built official Lua 5.5.1 project bridge on the library search path, bridge SHA256 `b85d8e2898743fb2125ca3919f85660ac37c26c10040e96f7afb9263217d1426`. Do not start the Host or authoring CLI for these regression results.

All seven builds passed with zero warnings and errors. The five pure regressions passed 24,451 checks. GS2336/2337 and GS107 complete production trace hashes still match the separately executed unchanged Host golden baselines recorded in their respective validation reports. No listeners, native actors, world/game, Godot or original GS executable were started. This is code-level validation, not gameplay acceptance.
