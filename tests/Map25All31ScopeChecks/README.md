# Exact All31 scope helper: 43 synthetic checks

This fixture preserves all 7 C# source files byte-for-byte from the actual managed run. Three are complete production-source snapshots: Catalog, Registry and Contracts, equal to main0aa7c4ac595858434a01b0e5e39ab063f5f8dd8e. ExactAll31ScopeHelper.cs is an explicit test-only WorldSave shell containing the proposed helper, not the complete production WorldSave or Entry. The helper candidate has not thereby been published as production.

CASES.json is the original43-name plan (its PLANNED_NOT_RUN field remains historical). ACTUAL-CHECKS.log is the actual successful run log; verify.py checks all 43 ordered unique names and the exact final PASS line. SOURCE-IDENTITY.json hashes the executed sources and exact prebuilt Shared used in that run. Test navigation and map configuration are synthetic memory-only inputs, including 168/170. The tests cover set completeness, each missing ID, extra/replacement IDs, restriction behavior and population diagnostic handling. populationSha is diagnostic, not an authorization gate.

## Portable reproduction recipe, not yet executed

Prerequisites: .NET SDK 8.0.428, runtime 8.0.34, Python 3 and an existing compatible Jianxia2.Shared.dll. To reproduce the recorded dependency identity, its bytes must match SOURCE-IDENTITY.json. This package does not ship Shared binaries, restore map assets, or build Host/Shared. If only a different Shared is available, do not claim it reproduces the recorded proof; build and verify the required dependency separately.

From this directory, with SHARED set to an existing DLL path:

```
python3 verify.py --shared "$SHARED" --repo-root ../..
dotnet build Map25All31ScopeChecks.csproj -c Release -p:SharedBinaryPath="$SHARED"
dotnet exec --runtimeconfig bin/Release/net8.0/Map25All31PreflightChecks.runtimeconfig.json bin/Release/net8.0/Map25All31PreflightChecks.dll > observed.log
python3 verify.py --log observed.log
```

Run each command separately and stop on a nonzero exit. These commands are a reproduction recipe, not permission to consume a reserved execution window. The csproj is new packaging and was statically checked only; it has not been built. It disables implicit compile items and generated assembly/framework attributes, compiles only the exact 7 source files, and references a supplied prebuilt Shared. SDK targets may still differ from the historical direct-csc build. Historical private source/InputIdentity resources and local PDB paths are intentionally not copied into this portable project, so a new PE is not expected to match the historical binary hash. Source equivalence is exact; build-output equivalence is not claimed.

For a source-only package check without Shared or runtime: `python3 verify.py`. Repository comparison is optional and checks current files against the three complete snapshots. A later production change should cause that comparison to fail until reviewed, not silently rewrite the historical sources.

See ../../docs/qa/map25-all31-synthetic 43-20261112.md for the original failed compile-window distinction and actual accepted run scope.
