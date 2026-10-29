# Pure readonly item directory checks

From the repository root with .NET8:

```powershell
dotnet restore tests/ConfiguredMobileItemDirectory.Tests/ConfiguredMobileItemDirectory.Tests.csproj --configfile tests/ConfiguredMobileItemDirectory.Tests/NuGet.Config
dotnet run --project tests/ConfiguredMobileItemDirectory.Tests/ConfiguredMobileItemDirectory.Tests.csproj -c Release --no-restore
```

No package dependencies; the test references only the independent component. No Shared/Host/Client project registration occurs. The full25 source and this repository-relative two-project layout passed44 checks (4.653s,0 warnings/errors). Prior partial-metadata44 is a separate preserved result. No inventory is created or filled.
