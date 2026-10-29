# Readonly inventory retired-request tests

From a complete repository with .NET 8 SDK:

```powershell
dotnet run --project tests/ConfiguredInventoryRosterDrain.Tests/ConfiguredInventoryRosterDrain.Tests.csproj -c Release
```

No packages; uses the real Shared project and links the production retired-scope helper. Expected: `checks: 36`. Three contexts test valid retired scope and wrong character, connection, map, epoch, revision, missing-before and invalid next-transition boundaries. This is a pure helper test, not actual Host transfer/revive or inventory gameplay.

The exact Program/helper passed both the isolated actual-Shared DLL test and the full repository-relative project-reference build/run: 36 PASS, 0 warnings/errors. The complete source/resource tree is required; no workspace-specific DLL paths are embedded in this project.
