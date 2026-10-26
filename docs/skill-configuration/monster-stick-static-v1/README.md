# Existing GS2336/2337 monster-primary configuration

The existing Qiongtu/Gunsao private source caches are consumed at `BusinessStore.MobileBladeRootCombat.cs:612/594`. Each previously invoked its source reader's private Lua VM to obtain an already byte-pinned L1 configuration. This packet changes only that parameter-loading path to the existing nonexecuting literal parser. Monster AI, damage execution, target/weapon ownership, clocks, RNG, persisted data and all admission remain unchanged.

## Original authority and complete records

Both original scripts are 1,354 bytes. GS2336 SHA256 is `db176d18f780faa8e734493c157c4e39f784ed158ece78af0ceab67dee979c11` (blob `afac5b83b699eff9ff9cdae41c6b3eb21e525a76`); GS2337 SHA256 is `fb77640abdaa522b42373d8d7652ed78c9e76a1e2977e20c658bd0aa29db17b0` (blob `d0c7c8f18210cf35dde5019aeec968bb8eb6f96c`). Master physical rows2031/2032 both declare MaxLevel1. Full helper/master/script identity and row hashes are in `source-authority.json`.

The actual literal parser produces all five original records: sub-probability30, sub-factor20, MP1, missile-collide0, then `damage_life_monster` with A–E432 or A–E162. F/M/X/Y/Z/PA/PC remain0, PB20 and PD/PX100. Equal repeated curve endpoints `{{1,y},{1,y}}` follow the existing equal-Y constant branch, not division by zero. No values are substituted for parsing, and child2340/2342 remain unadmitted.

## Four-file scope and failure boundary

Both `SourceConfig` classes retain their legacy `Read` and entire private VM implementation. Existing preparation and completion blocks are extracted verbatim. New `ReadOriginalLiteral` entries share those blocks and use the catalog maximum plus `SourceSkillLiteralReader`. Each `RootCombatArithmetic` changes exactly one reader call; every other consumer byte is unchanged, including its complete five-record validator, private caches and strict `SourceDamageMonsterParameters.Parse` dependency. The unused `GunsaoSourceConfig.RawL1` fixture is deliberately untouched.

Inverse extraction restores each old `Read` body exactly, including its `using` lifetime: completion still occurs before VM disposal on success or exception. No legacy VM API was executed for comparison. New static loads intentionally remove native availability/load/query failure modes and add a source-catalog lookup after the previous identity gates. The consumer's old raw master verification still precedes the reader. This is not all-failure-case equivalence or a claim that aggregate server startup is Lua-free.

## Thin validation and honest launch recovery

The four complete changed files compile with zero warnings/errors against immutable Host `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b`. Forty-seven focused checks cover complete configurations accepted by the old compiled pure validators, strict typed parameters, ten pure factor combinations, missing/changed records, old ID/level errors, script/helper corruption, private typed-cache equality and independence from an invalid NEW cost file. No Resolve, gameplay, RNG, Cast/Tick, replay, Lua or GS ran.

To stay within the available disk budget, references use `Private=false`; no DLL tree is copied. The first launch failed **before checker entry** because the runtime dependency manifest omitted those references. Its empty stdout and `FileNotFoundException` stderr are preserved in `scope-proof.json`. A tiny BCL-only launcher now validates the frozen Host hash and registers its managed dependency resolver before loading the checker. The second launch passed all47 checks. Combined source/resource/output allocation is approximately1.7MiB, excluding reused dependency symlinks.

```sh
tool=tools/monster-stick-static-integrity
out="$PWD/$tool/bin/Release/net8.0"
dotnet build "$tool/MonsterStickStaticIntegrity.csproj" -c Release -m:1 \
  -p:BaselineHostDirectory=/absolute/pre-change-managed-output \
  -p:SourceResourceRoot=/absolute/repository/server-business/Online/CombatSkills/Resources
dotnet build "$tool/launcher/ThinManagedLauncher.csproj" -c Release -m:1 -o "$out"
dotnet "$out/ThinManagedLauncher.dll" /absolute/pre-change-managed-output \
  "$out/Jianxia2.BusinessHost.Tests.dll" 410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b
```

Root owns full-Host/PDB and the separately versioned V20 closure. No historical expected manifest or result is rewritten, and no source records expand gameplay capability.
