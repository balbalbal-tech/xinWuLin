# Parent actual-Host starter reward verification

The integrated Host `1170b9848a4c5ad7c6b0897e80db56e0b7bf0b36e604c8c5f17060c3a38659f9` passed the configuration-only descriptor check. The check project compiles only Program.cs, references the actual integrated Host with explicit HintPath-first assembly search, and verifies the loaded Host's SHA256 before reading configuration. No shadow catalog source is compiled.

The pre-change Host `454e5e7e92e8c429a5ad455cb06c3dd85646031263e955dc251e784d076e209c` is loaded in a separate AssemblyLoadContext from the existing stable thin dependency directory (not copied again). Both catalogs use the pinned ordinary original profile. Serialized task261/262/263 static definitions agree. Descriptor fields equal original weapon line988; descriptor constructors are private, properties have no setters, and all four With* copies preserve the same descriptor reference and existing three definition references.

Build: zero warnings/errors. See actual-host-result.json. Scope is catalog/configuration construction only: no service calls, grants, mutable gameplay, Lua, or original GS execution. The original five-file component manifest and its earlier pending-integration statement remain frozen historical evidence; this supplement establishes the actual-Host result.

The catalog query call graph gains only pure descriptor parsing plus frozen field-domain checks. Historical `entrypoint-audit.v1` and other older hash reports remain snapshots and are not rewritten. Parent joint preflight/passive proof is separate; this check does not claim broad gameplay coverage.

## Reproduce

```sh
dotnet build actual-host-check/ActualHostCheck.csproj -c Release -p:ActualHostDirectory=/absolute/path/to/actual/Host/output
dotnet actual-host-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source/root /absolute/pre-change/Host/output 1170b9848a4c5ad7c6b0897e80db56e0b7bf0b36e604c8c5f17060c3a38659f9
```

The stable baseline directory must contain its actual dependency DLLs; the project copies only the actual Host's DLL dependencies and SourceItems resources needed by existing catalog initialization into its private output. Assembly identity checks prevent confusing baseline and integrated Host.
