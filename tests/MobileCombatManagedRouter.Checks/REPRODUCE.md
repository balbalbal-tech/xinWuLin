# Optional portable recipe, not executed

Requires the .NET8.0.428 SDK, installed net8.0 reference pack8.0.34 and Microsoft.NETCore.App runtime8.0.34. No NuGet package, Godot or Client assembly reference is used. Copy this entire test folder to a fresh, isolated writable directory before running; keep the sources unchanged. Use the selected SDK's full dotnet path as `$DOTNET`. The commands below are illustrative shell commands and have **not** been restored, built or run.

```sh
set -eu
python3 -B validate.py
"$DOTNET" restore MobileCombatManagedRouter.Checks.csproj --configfile NuGet.Config --disable-parallel -p:ImportDirectoryBuildProps=false -p:ImportDirectoryBuildTargets=false
"$DOTNET" build MobileCombatManagedRouter.Checks.csproj --no-restore -m:1 -p:UseSharedCompilation=false -p:ImportDirectoryBuildProps=false -p:ImportDirectoryBuildTargets=false -o out
"$DOTNET" out/SixSkillManagedRouter.Checks.dll > run.log
python3 -B validate.py --run-log run.log
```

Stop on any nonzero exit or warning; do not run an older binary after a failed build. Use an empty package cache and private HOME/TMP/XDG/dotnet/NuGet directories under the fresh output when reproducing in automation. This recipe is not a substitute for the separately reviewed resource, ownership and cleanup supervisor. It intentionally does not reproduce a runtime permission or claim that MSBuild outputs are byte-identical to direct csc. A log match alone also does not establish compiler exit, process cleanup or full-client identity. Record those independently for any future result.
