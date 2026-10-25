# Female original weapon: actual-Host configuration check

References an already-built Host and compiles only Program.cs; no production source, shadow class or extracted Resolve slice is compiled. Host hash is checked at runtime. HintPath precedes other assembly search paths. The checker does not build or launch the Host.

From repository root after building production Release:

```sh
dotnet run -c Release --project docs/item-configuration/female-original-weapon/FemaleOriginalWeapon.Check.csproj -- "$PWD" "<current-Host-SHA256>"
```

For an overlay, add `-p:RepositoryRoot=/absolute/repository/root` before `--`. Optional `-p:HostDirectory=/path/to/already-built/binaries` selects a baseline Host instead. Default references are root-relative `server-business/Online/bin/Release/net8.0`. Run baseline and candidate separately, with their expected hashes; compare the three `type=` lines byte-for-byte.

Checks: exact full671894 original weapon bytes versus canonical reconstruction; three unique tuples0/10/64,0/12/10013,0/13/1 and physical112/986/224 row hashes; actual production Resolve weight/WeaponTemplate against old operand constants; five unknown types and unchanged source Lazy state; distinct raw `短笛 ` and protocol `短笛` labels. Initial Lazy state is observed, not reset or assumed: this run observed false in separate actual and baseline processes, and unknown calls left it false. If a future process starts initialized, the checker reports that and only asserts unchanged state.

No StageClaim, ValidatePlayer, grant, inventory/world/service mutations, restore/replay/gameplay, Lua or GS execution is invoked. Existing PackPair arithmetic is only used to construct expected operands. Raw row class/route requirements remain inert; original configuration is not expanded capability approval.

## Dependency/error change

For admitted types, production Resolve now reads fixed original configuration via existing GsWeaponSourceCatalog.Shipping.Require, Number(4), Construction instead of returning literals. It may therefore fail on first-use canonical manifest/part/aggregate/table/row/pin validation, weapon parser, missing/ambiguous tuple, numeric or unsupported-mechanism validation. Failures are closed with no literal/loose-file fallback. Unknown types keep the same error before source access. Not all Resolve error behavior is unchanged. Protocol labels, RequiredLevel1, slots, generated male catalog, ownership/grant/wire/NEW rules remain unchanged.

## Recorded evidence

Actual Host15d9bbcd and baseline Hostd11daf2 both passed. Their three complete row/weight/template output lines are byte-identical; evidence.json records hashes and rows. Parent owns integrated production build/PDB verification and separate unchanged preflight parity. This checker does not test gameplay. Only the four manifest files are publication content; no bin/obj or copied binaries are included.
