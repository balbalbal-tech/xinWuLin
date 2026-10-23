# Client compile compatibility after source reader mode

Exact client compile closure at commit `433e64e069e2ddf7c25506e4864ae9505e3d04c4`, root tree `5079dee39c16449186c48dcd55781c77a4e3173b`. No source overlay. Relative to the prior default-loadout-r2 client build, the only changed production inputs are `shared/SourceNativeSpawnDescriptor.cs` and `shared/SourceWorld/SourceWorldPlan.cs`, which contain the explicit reader marker/mode identity additions. Client source and compile resources otherwise match that prior build.

.NET SDK 8.0.426, Godot.NET.Sdk 4.6.3, net8.0. From an isolated source root with the project-declared NuGet dependencies:

```sh
dotnet build client/Jianxia2.Client.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false
```

Actual result: zero warnings, zero errors, elapsed 1:52.25. Verified 1455 source/project/resource inputs, including 1097 client C# files. After build, all input hashes remained unchanged. A PE metadata reader independently compared all seven embedded resources with their exact input bytes, without loading or executing the target assembly; all also match the previous client r2 resources.

This verifies compilation compatibility only. No Godot/editor, probe, game, listener, or deployment was started. It does not claim whole-repository or gameplay acceptance. Later unrelated server-only or document changes do not require a client rebuild unless they alter this compilation closure.
