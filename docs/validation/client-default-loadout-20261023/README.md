# Default loadout r2 full-client C# validation

Actual source base: `16335f1703b208623727451e43a07ac4acc53d90`, with all 27 candidate files from manifest SHA256 `f11abeda2a1ced189d0e1fc0c9a09e43124c30c5a8edc51fe120602275979926`. Only two candidate files belong to the client compilation: `client/QA/BusinessMain.CombatTestItemsBoundaryProbe.cs` and `client/QA/CombatTestSkillBatchManifest.cs`. All candidate hashes and both client baseline Git blobs were verified before overlay. This does not claim a subsequent published commit was separately rebuilt.

The prepared source snapshot was pinned to `040814a7aee35b538ccad0860a207e13345f29d2`. Provider tree identities at the actual base confirm the client, shared and config trees are unchanged: client `58a9d8d267b8e21f59a2f56e65033cf5983930f2`, shared `69d20b3713275c5671ff0df863de3ebfefa18dc5`, config `b7eba9fada67fee4f0f3c637469e4c035a5f7543`. The independent build directory contains 1,455 verified source/resource inputs, including 1,097 client C# files. Post-build source drift is zero. No giant texture tree or original game assets were fetched for compilation.

## Build

Use .NET SDK 8.0.426 and the unchanged project SDK `Godot.NET.Sdk/4.6.3`:

```
dotnet build client/Jianxia2.Client.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false
```

Only the existing project's official NuGet dependencies were restored from nuget.org. The build succeeded with zero warnings and errors in 2:00.66. The earlier c86 client validation record remains unchanged.

## Resource checks

The compiled client pins and Host catalog loader pin match the same exact catalog bytes. The batch index identity matches its file and its catalog size/hash entry. Searching active client source found zero references to the replaced catalog hash. `RESOURCE_IDENTITIES.json` records these checks; the catalog is a Host-side resource, not an extra embedded client resource.

The seven resources declared by the client project were read directly from the produced DLL's PE metadata/resource section using `PEReader`, without loading or executing the target assembly. Every embedded byte sequence equals the corresponding project input. Names, byte counts and SHA256 values are in `EMBEDDED_RESOURCES.json`. This check did not run Godot, the editor, QA probes, a game, listeners or native actors. Compilation and resource identity checks are not gameplay acceptance.
