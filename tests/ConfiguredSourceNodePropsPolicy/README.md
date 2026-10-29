# Original source-node props policy tests

Run `dotnet run --project tests/ConfiguredSourceNodePropsPolicy/SourceProps.csproj` from this repository with .NET 8. All production source/data/model paths are repository-relative.

The Program and production source were tested as 113 checks in the bounded author fixture. This repository-relative project packaging has not separately been rebuilt. It tests source classification and original JSON socket metadata only, not Godot model ownership. Full Client and native evidence are reported separately. No map/spawn enable list is used.
