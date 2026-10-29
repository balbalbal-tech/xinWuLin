# Source inventory item projection41

Only three actual C# inputs: Program, production UI projection helper, and the shared source-directory component. No Godot or fake protocol classes. The directory must be present in `components/ConfiguredMobileItemDirectory`.

Run from repository root with .NET8:
```
dotnet run --project tests/ConfiguredInventoryItemProjection/Projection.csproj -c Release -p:ImportDirectoryBuildProps=false -p:ImportDirectoryBuildTargets=false -p:ImportDirectoryPackagesProps=false
```
Expected terminal `RESULT 41 PASS;` and all41 fixed checks. The standalone wrapper was actually compiled then its output DLL executed in a private isolated repository-relative layout (3.248s). No item is granted by this test or the name projection.
