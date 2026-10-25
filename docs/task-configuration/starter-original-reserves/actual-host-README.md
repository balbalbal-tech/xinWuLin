# Actual integrated Host: original starter reserves

The integrated Host `15d9bbcd62b69a4e3dec859aed7cc92e6975454369be1ed0f58a141ea9d04bac` passes the no-shadow configuration-only check in actual-host-result.json. The check compiles Program.cs only and references actual Host DLLs through explicit HintPath-first assembly search. It checks the loaded Host hash. Baseline `d11daf2ef018010f5c92d2fe38be01cad22b0952b4288607ae433b35ff06a76b` is loaded separately using AssemblyLoadContext from the stable pre-change thin dependencies; no full checkout or Host output recopy is needed.

Verified: ordinary admission261/262/263 unchanged; static definition properties including reserves, explicit action/condition configuration equal the old catalog; all six accept/finish reserves equal original cells9/10 `3;50`; original contract SHA, gtask_main.txt size/SHA/Git blob, and physical216/217/218 raw-row SHA pins pass. Build has zero warnings and errors.

No actual accept/finish, service, grant, gameplay, Lua or original GS execution occurred. Original six-file component packet remains frozen historical evidence; this supplement establishes actual-Host verification. Historical hash reports are not rewritten. Parent Host/passive/preflight joint evidence remains separate and authoritative for integration; this checker does not establish broad gameplay equivalence.

## Reproduce

```sh
dotnet build actual-host-check/ActualHostCheck.csproj -c Release -p:ActualHostDirectory=/absolute/actual/host/output
dotnet actual-host-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source/root /absolute/stable/baseline/output 15d9bbcd62b69a4e3dec859aed7cc92e6975454369be1ed0f58a141ea9d04bac
```

Baseline output must supply its dependency DLLs. Private checker output contains only required actual dependency DLLs and SourceItems resources; no source catalog is linked or compiled. Do not include generated bin/obj in publication.
