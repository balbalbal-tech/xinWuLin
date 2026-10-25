# Root original grant metadata: actual-Host checker

This checker compiles only Program.cs against an already-built production Host. It does not compile a production source shadow or helper slice, build/launch the server, or invoke a service action. It reflectively invokes ONLY private static `MobileRootWeaponExtensionPolicy.OriginalGrantMetadata` with frozen Entries and synthetic mismatched descriptor values. The helper performs pure authenticated source metadata lookup and parity checks.

From repository root after the production Release build:

```sh
dotnet run -c Release --project docs/item-configuration/root-original-metadata/RootOriginalMetadata.Check.csproj -- "$PWD" "<Host-DLL-SHA256>" "<BusinessStore.MobileRootWeaponExtension.cs-SHA256>"
```

For isolated overlays add `-p:RepositoryRoot=/absolute/repository/root` before `--`. Optional HostDirectory chooses an already-built binary directory; default is root-relative server-business/Online/bin/Release/net8.0. Explicit assembly search paths give HintPath precedence. The actual loaded DLL and current production source SHA256 are asserted against the arguments. Source hash alone is not a build correspondence proof; the parent-supplied PDB document match recorded in evidence.json supplies that additional evidence.

Checks: full671894 pinned weapon bytes versus canonical reconstruction; unique tuple0/5/29 physical68 and0/6/97 physical154 row hashes; exact metadata 水火棍/50/level1 and 铁枪/20/level1; equality with frozen constructor metadata; immutable record derivation does not alter source results; synthetic name/weight/detail/particular changes fail with root_weapon_extension_source_metadata; Entries remain two and capacity weight70. No StageGrant, NewInputs, ValidateExtension, owner/world/inventory/grant mutation, seeds, restore/replay/gameplay, Lua or GS execution is invoked.

## Dependency/error behavior

Production snapshots both descriptors after the original collision check and before either NewInputs call. It now validates authenticated source/schema/metadata and frozen parity before seed allocation; existing templates were already source-backed, but these additional failures and earlier timing are intentional. There is no fallback and not all errors are unchanged. Every previous pregrant check, replay branch, capacity50+20, Template/Create, identities/quantities/slots/wire/profile and NEW capability logic stays unchanged. Only stored Name/Weight/RequiredLevel operands are source-fed. No source reads were added to Entries initialization.

## Evidence

Actual Hostb524f3c7 checker passed; parent PDB source-document proof matches the exact production source SHA111b9c8c. Two metadata output lines equal the earlier component result. Parent owns production integrated build and fresh preflight parity, which are separate evidence—not gameplay acceptance. Only the explicit four manifest files are publication content; exclude bin/obj/copied binaries and local SDK state.
