# Existing GS116/722 L1: static source consumption

The existing private `RootWeaponCombatArithmetic` Stick/Spear parameter caches previously reached `RootWeaponSourceConfig.Read` → `OriginalManaBatch.ReadLevel` → `LuaVm` when loading their source configuration. The production store uses this arithmetic at `BusinessStore.MobileBladeRootCombat.cs:679–681`. This packet switches only that existing configuration load to the already deployed nonexecuting literal reader; it does not restore another gameplay feature.

## Source authority and ownership

Both original scripts are present and byte-verified, not reconstructed from final numbers: source116 is 1,502 bytes / SHA256 `60cc4786f6b997cce5efda6b117102cde738b43f499105f0d3e0f9e046cfa7ae`; source722 is 1,173 bytes / SHA256 `fcaa63b18838132c6bc3f366ad2e344725455de4a0cf0fd0d413a7306f679aac`. `source-authority.json` records their original Git blobs, the exact helper/master/manifest, master physical rows110/684, and all seven/four ordered L1 records.

`PrepareOriginal` is an extraction of the previous catalog → level → manifest → deployed identity → master path → helper/script byte checks, in the same order. The legacy `Read` method still calls that preparation and then its unchanged VM reader/cost parser. `ReadOriginalLiteral` shares the same preparation, then calls `SourceSkillLiteralReader.ReadLevel` and the pure `ReadManaPointCost`. It never invokes `OriginalManaBatch.Reader`, `ReadLevel`, `Query`, `ReadCategory` or `LuaVm`.

The existing private Lazies remain the only production parameter owners. They read `CombatSkills/Resources/root-weapons`, not the mutable NEW cost-profile tree. Caller-supplied configurations cannot replace either cache. The entire old `ValidateConfiguration` still requires exact IDs, L1, MP3 and all seven/four records before damage parsing. C55/E45/X80, X30, PB20 and all helper defaults come from authenticated source parsing; the commented source116 F100 line remains inactive/F0. Missing cost is not silently converted to free.

## Preserved behavior and intentional operational change

Only two production files change. The arithmetic consumer has exactly one call substitution; all its remaining bytes, including finite domains, private caches, item/snapshot ownership, RNG/draw order, seeds, clocks, health, stages, receipts and serialization are unchanged. No next/sub skills, source levels, missile shapes, cost/admission rules or playable denominator expand. The static parameter reader remains a data API, not an admission API.

For these source loads, native-Lua availability/load/query failures intentionally disappear. The static literal parser instead rejects unsupported syntax and a non-original helper even if a separately altered manifest could have allowed a VM to evaluate it. Therefore this is **not** a claim that every former failure case/error is preserved. Existing catalog/level/manifest/path/identity preparation errors retain their order; failures after that boundary are parser-specific. The legacy VM-reading API remains available and was not executed for comparison.

## Focused checks

The two full changed production files compile together against frozen actual Host `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b` with zero warnings/errors. Seventy checks cover exact original bytes/master identity, complete configurations accepted by the **old compiled pure validator**, all unchanged damage coefficients, helper defaults, script/helper tampering, level and record/cost rejection, 30 pure factor combinations at existing bounds, out-of-range input rejection and immutable input output. No legacy source VM call, Resolve, RNG, Cast/Tick, replay, original Lua/GS or gameplay was run. This is a thin component, not the final integrated Host build.

Minimal reproducible command (baseline must be pre-change managed DLLs):

```sh
dotnet build tools/root-weapon-static-source-integrity/RootWeaponStaticSourceIntegrity.csproj -c Release -m:1 \
  -p:BaselineHostDirectory=/absolute/pre-change-managed-output \
  -p:SourceResourceRoot=/absolute/repository/server-business/Online/CombatSkills/Resources
dotnet tools/root-weapon-static-source-integrity/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/repository
```

`scope-proof.json` separates exact inverse-diff evidence from executed checks. Root owns full-Host compilation, PDB identity and the paired independent V17 preflight delta. V16 and all historical artifacts remain untouched. V17 adds five reviewed source pins, three deployed original seals and two source-configuration observations; its 29 `runtimeSources` are existing cost/source data entries, not a count of C# files.
