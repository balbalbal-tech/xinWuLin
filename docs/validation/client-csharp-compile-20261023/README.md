# Client C# compilation verification

The real client project compiled in Release with .NET SDK 8.0.426 and its declared Godot.NET.Sdk 4.6.3. Result: exit 0, zero warnings, zero errors.

Run from a checkout of `c86aae8e7ac40c958b2f6034785472f1a9915113` with the specified .NET SDK available:

```sh
dotnet build client/Jianxia2.Client.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false
```

Only the project's original dependencies were restored from official nuget.org. No project edits, stub substitutions, warning suppression, or TLS bypass were used. `RESULT.json` records source tree identities, package hashes, and boundaries; `build.log` replaces the disposable checkout prefix with `<repository>` without changing build messages.

The later main commit `2994266b4240d8d82c6112c2d0eb40dff9d30313` adds two test-only batches. The provider comparison lists only `tests/` and `docs/validation/` changes, and the entire `client`, `shared`, and `config` Git trees are identical to the built commit. This preserves the client compilation source scope; it is not a claim that the build was rerun at that later commit.

This was compilation only. Godot/editor/game, GUI, maps/models/textures, networking, server startup, and deployment were not tested. The large map-texture tree could not be enumerated through the provider, and no asset-validity claim is made.
