# Fixed GS config bytes to an actual owned cold NPC pool

## What is now composed

`server/GS/ConfigNpcPool` reads the **fixed original** `\settings\game_setting.ini` through the existing immutable `Recovered_GsFileSource`, uses the existing plain-byte `KIniFile`, and passes the resulting source NPC maximum directly to the published actual cold pool factory. No report JSON, guessed maximum, replacement registry or caller materialization flag drives construction.

The library returns the actual `Recovered_ColdNpcPool` on bounded success. Its roots can be reserved, inspected and disposed using the already verified same-instance APIs. The caller owns disposal of a returned pool. Mutation results are value types, avoiding a new diagnostic allocation after the pool becomes owned. This module has no filesystem or host-path APIs and does not change the default configuration CLI or self-written server entry point.

## Actual supplied fixture

Original `settings_s.pak` is3,532,496 bytes, SHA256 `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`.

The fixed member has package ID **0x69c6b8e1**,141 decoded bytes, SHA256 **d23ccd853b3b1f3372d82257155a7208414f827c5b438f5a9087824b6589d264**. Its exact `[ServerConfig] MaxNpcCount` is **60000**, with integer getter status1. Source input arithmetic therefore requests total60000, stride6000 and **5999 first-block roots**. These are read-derived values, not synthetic fixture expectations or the default.

The existing NEW audit budgets reject this actual capacity before construction. Source data is not silently reduced to fit them. The first current rejection is the explicit registry/domain budget; the rich per-byte/history KNpc representation also has a separate conservative root ceiling. The report preserves source maximum/stride/requested roots and the actual cold-factory refusal independently.

The tests then edit only `MaxNpcCount=60000` in the actual decoded member to20 or30, retain all other bytes, and place that edited member in a clearly named one-member **test fixture PAK**. They are not described as the unchanged original archive. The same fixed lookup/parser/composition path produces actual owned first blocks of1 or2 roots, reserves the same held root and releases all backing through real owner disposal. Changed content hashes and actual counts are recorded. These small fixtures validate the composition path; they are not a production-capacity acceptance test.

## Exact source input and control flow

Pinned ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. All native evidence is read statically.

- `.ctors` slot1c1cad8 points to8a34df. That wrapper calls89d788 with1/ffff; its normal static-initialization body calls89d4a8 on the relocated `g_GlobalValue` receiver at8a346c
-89d4a8 initializes the contained smart pointer at+20, then explicitly writes NPC maximum **30000** at global-value+8 through89d4dd. That is the proved cold default, not a CLR zero or an arbitrary warm observation. Other global/contained construction and native allocator/lifetime behavior are not executed here
-4b04db loads the literal at135dc3c: `\settings\game_setting.ini`.4b04e2 calls4b1327;4b1344 then calls89d512 on `g_GlobalValue` from GOT1e8b250. The dynamic symbol resolves to2e595a0
-89d512 rejects null/empty path and callsf56b28 with ordinary open/create flags0/0. Its smart-pointer check returns0 on a null loader result before any integer getter. A cold maximum therefore remains30000 in that branch
-f56b28 opens viaf55a87, obtains a KIniFile, and invokesf56db8. The stream load requires a complete read, then calls the plain parserf57192. A short read returns false;f56b28 releases the INI and returns null. No KTabFile/KAes selector is used on this path
-On normal load, the exact integer getter vtable slot+50 resolves to **f57e12**. It uses32 bytes, at most31 value bytes, then decimalatoi. Missing writes its explicit default and returns0; found blank/nonnumeric writes0 and returns1. Individual getter statuses are ignored by89d512
-The seven calls occur in source order: MaxSubWorldCount(default400), MaxPlayerCount(1200), **MaxNpcCount(30000)**, MaxItemCount(300000), MaxObjCount(20000), **MaxMissleCount(50000)** and MaxWeaponEffectCount(30000), all in exact section`ServerConfig`. The source misspelling`MaxMissleCount` is preserved. The actual file's differently spelled`MaxMissileCount` does not change that original lookup
-The third getter at89d651 writes directly to global-value+8. A normally completed89d512 returns1 at89d747. The startup caller at4b04e7 does **not check** its return before continuing
-Later4b0849 requests the pool's40-byte allocation,4b085c calls the cold pool constructor4bae52, and4b0886 publishes the original global pool pointer.4b088d reads global-value+8;4b0894..4b08a8 implement signed maximum/10.4b08aa reads the same maximum for total and4b08c7 calls4baeaa

The module reproduces this finite input/read/arithmetic/composition path. The intervening startup work, arbitrary external/warm mutation of globals, original static-lifetime execution, global publication timing and complete startup transaction remain outside scope. As documented by the cold-pool module, its NEW private factory exposes an owner only after its first block succeeds, unlike native publication before initialization.

## API and observations

Namespace: `Jianxia2.Server.GS.ConfigNpcPool`.

`Recovered_ConfigNpcPool.Recovered_InitializeFromFileSource(source, newLimits=null)` always requests the original fixed path. The supplied FileSource contains explicit already-successful mounted archives and loose observations; this entry does not independently implement the earlier package mount startup. Tests label those bindings and pin their bytes. The unchanged FileSource chooses successful loose content first, then the first matching mounted archive, preserving its actual `Recovered_FileOrigin` object and raw requested-path hex.

All seven getter calls run in order, including getters for values outside the NPC projection. Their other values are discarded. This retains an earlier or later NEW safe-subset failure rather than masking it with an already-read NPC value. The returned observation contains only path/origin, decoded length/hash, NPC getter status/value and derived operands, completed-getter count and source-global-loader return when established. Original configuration content, unrelated values and trailing bytes are not emitted or retained by the result.

`Recovered_InitializeAfterExplicitLoaderNull(cause, callerObservationSourceId, newLimits=null)` is a separately named **external observation** route. Its allowed causes are known open failure and known short-read failure. The label is caller-provided provenance, not verified disk evidence. The factory has no warm-value input: the source-proved fresh default30000 remains when the loader returns null, source global-config return0 is reported, and the source caller's ignored-result behavior reaches the same cold composition attempt. Current budgets refuse that default capacity. This route never claims a file or parser was actually observed by this module.

The distinctions are deliberate:

- A FileSource catalog miss is **UnobservedFixedConfigPath**: no source maximum or native failure is inferred, and no pool is attempted
- A selected package decode rejection is a NEW reader boundary, final with no later-package fallback or default construction. The existing reader throws before yielding a completed Origin; this entry does not invent one
- Successfully opened malformed/unsupported loose or package bytes remain selected. Their origin/hash are kept; parse, NUL, integer overflow or byte-budget rejection does not retry another file or masquerade as source loader-null
- Missing exact key/section uses source default30000 with getter status0. Found blank/nonnumeric uses0 with status1. Decimal prefixes, signs, case-sensitive raw hash lookup, duplicate-key replacement and31-byte truncation reuse the original reader's proved subset
- The original caller has no range clamp here. Negative, zero, nondivisible and oversized operands are preserved in the observation; the existing cold pool's explicitly NEW guards reject them before unsafe division/allocation
- A source global-config loader return1 says those bounded getter calls completed; it is distinct from actual pool success, whose original initializer return is independently reported. A NEW pool refusal is not reclassified as native startup failure0

`New_ConfigNpcPoolResult.OwnedPool` is the same actual pool returned by the cold factory. It is null for any reading boundary or managed capacity/initialization refusal. Source fields are never reconstructed from serialized output. `ServerReady=false`, complete-startup and original-global-publication flags remain false. No identity counter seed, identity-map publication, automatic source index assignment, heartbeat, actor activation, DB/login, scripts or world registration is performed.

## Ownership, guards and configuration overrides

FileSource's immutable input copying and reader bounds remain unchanged. This composition adds an explicit8MiB decoded INI bound before parser construction. It neither interprets a virtual name as a host path nor changes CWD, filesystem, authentication or settings. The known-null observation label is bounded and nonempty; it has no authority over a numeric maximum.

Returned pool/root lifetime and external serialization rules are those of the actual cold owner. Borrowers must not independently Dispose roots. An independently supported source operation may use the same root under external serialization, but this entry invokes none automatically.

A future explicit self-written-server override should bind the fixed virtual INI as a clearly labeled loose input while preserving the source PAK. Because loose selection replaces the **whole file**, retain the original remaining lines when changing only MaxNpcCount; a two-line replacement would make other fields fall back to defaults, including changing the actual MaxPlayerCount1800 to default1200. An override of2000 would mean stride200 and199 requested first-block roots. This slice retains the current conservative root limits and does not claim that199-root capacity is implemented or measured.

## Verification and reproduction

```sh
export DOTNET=/path/to/existing/dotnet
export GS_ELF=/explicit/path/SO2GameSvrD.decoder-verified.elf
export GS_SETTINGS_PAK=/explicit/path/settings_s.pak
export GS_PACKAGE_DIRECTORY=/explicit/path/gs-packages
# Staging only; after integration this defaults to the containing repository
export GS_FOUNDATION_REPO=/path/to/published/baseline
bash tests/GsFoundation.ConfigNpcPool/run-tests.sh
```

The new suite requires the named original settings package and verifies its fixed hash before using it. The unchanged Files regression uses the three existing explicitly named package fixtures. There are no downloads or package dependencies; the supplied NuGet configuration has no feeds.

The runner snapshots only required source/project files and unchanged regression sources/resources under its own runtime, tests Debug/Release, and builds a separate default-relative dependency graph. The pinned source verifier checks the original literals, loader/getter/default/receiver/call bytes and actual real/edit result relationships. Older ActorPool, FreshConstruction, BlockMaterialization, ColdInitialization, EntityPrefixIntegration, IdentityStore, Configuration and Files assertion programs remain byte-for-byte unchanged and run independently.

Exact counts, dependency and assertion hashes are in`evidence/acceptance-summary.json`, `evidence/dependencies.json` and`baseline-changes.json`. Only`files.txt` is the publication whitelist. Extracted original bytes, research probes, temporary fixture payloads, runtimes and binaries are excluded.
