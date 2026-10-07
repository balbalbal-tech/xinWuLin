# City tutorial module tests

City module88 assertions and the original StarterStory99 regression assertions
passed on2026-10-07. Exact source/binary evidence is retained under results/.
The program uses the actual BusinessStore commit helper and source catalogs with
generated isolated test actors. It relocates fixture actors to real validated
contact anchors directly; it does not test network movement or Godot.

Reproduce while holding the coordinated compiler lease:

```
dotnet build tests/CityTour/CityTour.Tests.csproj
dotnet run --no-build --project tests/CityTour/CityTour.Tests.csproj -- REPOSITORY_ROOT REPORT_JSON
```

Run existing StarterStory regressions alongside this program. The output report
explicitly labels the scope as module-only. The host/shared integration is applied; the client owner applied the client
changes. This module suite remains independent of rendered/transport acceptance.
