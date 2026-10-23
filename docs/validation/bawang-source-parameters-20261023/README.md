# GS107 L1 source parameter consumer

The existing GS107 consumer now uses `SourceDamageLifeParameters` from the exact six-record configuration already returned by `BawangSourceConfig.Read`. No new configuration truth, skill, level, state/vertigo execution, child236 dispatch, permission, registry, source identity or gameplay rule is added.

`BawangSource` retains the complete validated configuration rather than discarding it after a boolean lazy check. Both lazies use the standard thread-safe, exception-caching constructor. Parameter initialization depends on the complete existing source validation succeeding first. The original byte pins, complete `SequenceEqual` source record guard, `CanonicalRules`, source table checks, caps, probability check, sample order and RNG statements are unchanged.

## Reproduce code-level checks

Use .NET SDK 8.0.426 and the project's source-built Lua bridge for its bounded original-Lua configuration reader. Build Release with:

```
dotnet build tests/BawangSourceParameters/BawangSourceParameters.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false
```

Then execute `Jianxia2.BusinessHost.Tests.dll` in that project's Release output, with the previously verified Lua bridge library directory on the platform's library search path. No original GS binary, actor allocation, world, listener, Godot or game is started.

The test builds a pure managed snapshot of the actual source glove, exercises 4,644 complete production traces and hashes their complete serialized contents. Its checked-in hash was first produced by a separately built, unchanged Host DLL (SHA256 `fdf99bb6e1ce41c94f3992906b2331a94c4fc027428a3d46b5e7f17734ad1db6`), not the changed implementation. That DLL was built from 33c856e plus seven namespace/helper compilation fixes, none touching these skill files. Both skill baselines are byte-identical at the candidate's pinned 64f41442 source.

For independent replay against an existing original Host output directory, build this test with `-p:BaselineOnly=true -p:HostSnapshot=<original-Host-output>`; the optional reference copies original output resources and does not build the new Host. The new-only parameter assertions are excluded in that mode. Additional tests compare 75 checked signed/overflow/truncation pairs with an independently written old formula `checked(180 * attack) / 100`, plus 75 probability boundary checks. The random-consumption oracles independently advance the two original LCGs and check hit/miss draw counts. This is code-level validation, not gameplay acceptance.
