# Three independent later Player members, with the preceding configuration gap retained

## Scope and usable behavior

`New_OwnedIndependentPlayer87220Members.New_ConstructIndependentMembers()` owns the individually proved +87220, +87260 and +872b0 prerequisites. It **does not execute, satisfy or skip** preceding Player+871a8 (`a8d350`). `PrecedingPlayerConfigBoundaryClosed` remains false. This is an independently usable group of later components, not a complete or contiguous Player constructor past the gap. Player capacity and pool materialization are unchanged.

Actual state is compact: 56 managed scalar bytes plus three immutable symbolic function identities for +87220; two distinct existing fresh tree headers with their own actual sentinel identities; and a typed final DWORD for +872b0. The unchanged `Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe()` representation is reused only after independently proving each new source closure has the exact same ordered nine-store effect. No shared factory/source is edited. Unknown tree prefix/padding and bytes outside proved extents remain unknown.

A warm construction+disposal measurement allocates **752 CLR bytes per independent set**, excluding one-time static metadata and test snapshots. It is not retained/peak size, native sizeof or a full-Player/pool budget. Private scalar and function-reference arrays are actually cleared and nulled on NEW disposal/failure. Retained views hold only a guarded owner reference; the owner drops the tree/header references. Tests verify clearing and reference removal, not immediate CLR garbage collection.

## Original constructor and cleanup proof

Authority: static original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. `evidence/construction-contract.json` pins complete local instruction ranges/hashes, real caller setup, dynamic normal calls/stores/reads, branch paths, symbol relocations and final known/unknown byte facts. No native code is executed.

| Player offset | Real call | Normal functions / calls / stores / reads | Fresh cleanup functions / calls / stores / reads | Extent |
|---|---|---|---|---|
| +87220 | `4d925a -> 4e8970` | 1 / 1 / 8 / 0 | 1 / 0 / 0 / 0 | 0x38 |
| +87260 | `4d926c -> 4f4248` | 6 / 5 / 9 / 0 | 7 / 6 / 0 / 1 | 0x30 |
| +872b0 | `4d927e -> 4f2db6` | 7 / 6 / 10 / 0 | 8 / 7 / 0 / 1 | 0x34 |

No prior member byte is read by these constructors, and no native allocation/free is reached. Source allocator and native exception behavior are not replaced with claimed equivalents. The imported memset uses the previously approved explicitly NEW exact-byte-clear semantics, not recovered native provider code.

### +87220: real symbolic function stores

Source order is QWORD null at +30 (`4e8980`), `memset(this,0,0x30)` at `4e8999`, then three function-identity/QWORD-zero pairs at offsets 0/+8, +10/+18, +20/+28. Relocations independently prove:

- GOT `1e8bd68` -> `_ZN19KPlayerRestrictions27_ProcessUseItemRestrictionsEi`, source address `4f2e0c`
- GOT `1e89860` -> `_ZN19KPlayerRestrictions37_ProcessUseEquipMagicAttrRestrictionsEi`, source address `4e8bb0`
- GOT `1e8d798` -> `_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi`, source address `4e8e82`

These are saved symbolic identities, not native process pointers, delegates, or executed callbacks. The original enclosing constructor type is not asserted merely from nearby symbol text. The member holds the three identities as actual references, and its scalar backing is read by observations. Tests poison storage before memset and again before the repeated adjacent zero stores, so metadata-only success cannot pass.

Unwind `4d9fad -> 4f2e02` at the matching this offset independently proves the entire `[4f2e02,4f2e0c)` cleanup body has no object effects/calls. This exact empty cleanup is not confused with the separate later reset at `4e8a28` or owner setup at `4e89f0`; those later operations are not invoked here. After the proven empty cleanup, NEW disposal clears/drops managed backing and symbolic references.

### +87260 and +872b0: independently proven fresh headers

The first tree chain is `4f4248 -> 4f67d2 -> 4f9ec4 -> 4fcfbc -> 4fe936`, with header finalizer `4fcfd6`. The second is `4f2db6 -> 4f3a40 -> 4f5d76 -> 4f967a -> 4fcaaa -> 4fe7e8`, with finalizer `4fcac4`; after that returned tree, `4f2dd2` writes DWORD +30 = 0.

Both allocator leaves have complete decoded no-object-effect bodies. Each header writes DWORD +8=0; null root +10; temporary null left/right +18/+20; QWORD count +28=0; then repeats DWORD +8 and root +10 and assigns both end links to its own +8 sentinel. Independent exact write-order/value/offset equality with the already published `4f3ebe` closure permits reuse of the unchanged owned representation. Neither native template element type, comparator, nonempty tree operations nor class sizeof is inferred.

Known header bytes are 36/48: scalar bytes +8..+b, +10..+17, +28..+2f and symbolic self references +18..+27. Bytes +0..+7 and +c..+f remain unknown. The last member adds only known DWORD +30..+33.

Matching unwind calls are `4d9f8e -> 4f362c` and `4d9f6f -> 4f3646`. Their fresh paths read root +10 once (`4f687c` / `4f5e20`), skip the nonempty recursive erase, and reach complete no-object-effect allocator cleanup leaves. There are no fresh cleanup stores. NEW preflight requires the actual header/root/self/count state to remain fresh before any group release; nonfresh erase/deallocation is unimplemented. Actual headers are separate objects; borrowed sentinel views are lifetime-guarded and do not retain raw header references after owner disposal.

## Preceding +871a8 is still a real blocker

`evidence/preceding-config-boundary.json` freezes the relevant original bodies and exact boundaries; `verify_blocker.py` reproduces them without executing the loader. Actual call is `4d9248 -> a8d350` with this=Player+871a8.

At `a8d35c` the constructor reads global byte `[369b1c0]`, XORs it with 1 and tests the result. Only byte value 1 skips the loader. Otherwise `a8d36a -> a8d3d4` runs first, and `a8d36f` writes byte 1 after that call returns. There is no success check between call and flag store. In particular, the loader's open-failure diagnostic branch also returns to this store. This local write can at most record a returned attempt; it cannot be named `LoadedSuccessfully`. No live value of the flag is observed or preset by this delivery.

Only after that boundary does the source initialize the member's own null/scalar fields and `[+1c,+34)` memset. Those local defaults do not close the shared configuration step, and this slice supplies no pretend success callback or public bypass constructor for +871a8.

### Input availability is established, not loader success

The exact original path bytes at `148a6a0` are `\settings\player\momentum.ini`. `a8d3ff -> f56b28(path,0,0)` is the plain KIniFile open/load path, not KTabFile or the encrypted selector path.

A focused managed probe using the unchanged existing Pak reader resolves the source path hash in the supplied `settings_s.pak`:

- Archive SHA256: `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`
- FileId: 2465771569; directory offset: 2233757; method: `0x20000000`
- Decoded length: 10,824 bytes
- Decoded SHA256: `9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e`
- The existing unchanged KIniFile parser accepts those bytes and its General/ChangeWhenKillPlayerTimes string query has status 1

The frozen `input-probe.json` is reproducible by `GsFoundation.Player87220InputProbe`. It reports metadata/status only, not configuration values. It only proves package readability and compatibility with the existing plaintext parser. It does not run `a8d3d4`, initialize either original global container, observe/modify the native flag, or establish a successful original config load. A bounded filename scan of the authorized `inputs/gs-authority-source-texts` and `analysis-inputs` roots found no separate loose momentum.ini; the archive member is available. No runtime database, browser/auth directory, credential or unrelated configuration content is read.

To remain independent of parallel KTabFile work, the probe references only the existing Pak project and compiles unchanged `KIniFile.cs` / `Recovered_ByteContract.cs` as linked source. It does not reference or pin KTabFile. Their exact hashes are:

- KIniFile.cs: `a3b3a16ab77b8c7f4176df2f348cc2a1ed5f94b97af87b54139686292ef24564`
- Recovered_ByteContract.cs: `16a1ac4e7cc88f8f8a7c4aa0cd19ee96337f0bc8a2e6e4998b5bebfd1dc5b3b0`

### Missing reader and rule-loading pieces

Concrete KIniFile address point `1c265d0` gives these original vtable slots:

| Slot | Target | Current availability / exact needed behavior |
|---|---|---|
| +30 | `f574d0` | Section existence query, not yet exposed by the current managed reader; brackets/name hash and hash-collision identity matter; source returns 1 for matching section hash and 0 if none |
| +48 | `f57d70` | Existing byte-string getter; WorldID call `a8d9d9` uses empty default and capacity 512 |
| +50 | `f57e12` | Existing integer getter; General cycle defaults are zero, Specified cycle defaults come from the corresponding General DWORD |
| +60 | `f57f06` | Missing two-integer getter with partial-assignment semantics |

The complete pair-getter body is pinned. It queries `f57c12` with capacity 64. Missing key returns 0 without assigning either output. Found text without a comma assigns the first `atoi` result, leaves the second output untouched and returns 0. Found comma text is split in the local buffer; the **second output is assigned first**, then the first output, and the return is 1. This must not be replaced by a default-zero pair. Native atoi overflow/undefined domains and native buffer behavior still need an explicit bounded NEW policy before implementation.

Six General keys use that pair getter: ChangeWhenKillPlayerTimes, ChangeWhenKillNpcTimes, ChangeWhenKillBossTimes, ChangeWhenKilledByPlayerTimes, ChangeWhenKilledByNpcTimes, ChangeWhenKilledByBossTimes. Their General destinations are pairs at +0/+18 through +14/+2c within the 56-byte symbol `_ZN15KPlayerMomentum29ms_sGeneralMomentumChangeRuleE`. General ignores pair status, so missing/partial assignment may preserve prior global values; those values are not invented here. IncreaseOnlineCycSec and DecreaseOfflineCycSec write +30/+34 through +50 with default zero.

The loader then checks contiguous `Specified_0`, `Specified_1`, ... sections through `a8dbc4` / slot+30. Each iteration constructs a local rule at `a8d680 -> a940d0`. A pair getter return 0 causes **both** local pair values to be copied from General, including the case in which the getter had partially assigned the first value. Specified cycle getters at `a8d93d`/`a8d980` use General+30/+34 as defaults.

The specific remaining actual container operations are:

- `a8d996 -> a94142` appends the rule to `_ZN15KPlayerMomentum34ms_vecSpecifiedMomentumChangeRulesE` (GOT `1e8d540`); source in-capacity end advances 0x38, and reallocation goes through `a941b5 -> a94356`
- WorldID parsing uses `strtok` (comma delimiter), `strchr` (hyphen), `strncpy`, `atoi`, positive single IDs and inclusive positive ranges; original malformed/overflow/buffer domains need bounded analysis
- `a8dae3`/`a8db3e -> 4f3770` obtains map entries in `_ZN15KPlayerMomentum32ms_mapWorldID2SpecifiedRuleIndexE` (GOT `1e8d570`); `a8dafd`/`a8db58` actually write vector-size-minus-one, obtained through `a941bc`
- The loaded INI's normal release is `a8dbfb -> 45b8e8`; provider allocation/release and original exception/global effects must remain separate from NEW managed resource policy

The source-open null branch at `a8d427` prints at `a8d43c` and joins normal resource cleanup; the caller still stores flag 1. A missing catalog observation or NEW parser/decode rejection must not be substituted for an observed native null-return branch.

**Recommended next bounded functional task:** extend/reproduce the exact section-exists and partial pair-getter contracts, then build a real owned General/Specified/world-rule mapping from the existing Files + KIniFile route, with explicit original-prior-state preconditions, source append/map-write order, knownness, bounded parsing/NEW allocations and failure tests. Input retrieval is not the blocker. The actual configuration loader and its global initialization/failure semantics remain unclosed; this delivery does not perform them.

## Validation and remaining frontier

- 28,285 managed assertions
- 18 injected resource/source boundaries ×16 repetitions, including actual backing/reference clear/drop and completed child cleanup
- 18 static negative proofs and 6 nonzero incoming-memory patterns
- 10 independently compiled behavioral mutants, each compile success followed by assertion failure
- unchanged CharacterConstruction: 395,186 assertions
- static blocker verifier and real package/INI input probe
- serial default-reference .NET 8 Release builds, then a fresh whitelist-only snapshot

Tests perturb actual storage, symbolic references and tree root links. Failed construction never publishes a partial independent set; completed predecessors release in reverse order. Original C++ EH routing is not claimed. There are no unknown successful callbacks. Pure source-mapping facts do not substitute for executed state changes.

Only these three real prerequisites are counted closed: **32 -> 29 unresolved initial positions**. The earliest whole-Player order gap remains +871a8. The next unaudited initial member after these three is `4d9290 -> 4f42e0` at +872e8. Neither count nor this independent grouping implies the whole Player is close to complete; the 23 later local phases and 100 direct root stores remain outside complete Player composition.

Bare parallel Restore's earlier parent-reproduced exit 1 with zero diagnostics remains unexplained. Only the accepted serial `-m:1` build is claimed. Parent integration owns full-server compilation/publication; isolated module success is not a substitute.

## Reproduce

Set `GAME_DEV_ENV` to the authorized official SDK environment, `ELF` to the verified static original, `SETTINGS_PAK` to the original supplied settings_s.pak, and `PUBLISHED_ROOT` to the read-only dependency repository:

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_player_independent_87220/verify_elf.py --elf "$ELF"
python -B tools/gs_player_independent_87220/verify_blocker.py --elf "$ELF"
python -B tools/gs_player_independent_87220/test_static_contract.py --elf "$ELF"
"$DOTNET" build tests/GsFoundation.PlayerIndependent87220/GsFoundation.PlayerIndependent87220.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/player-independent-87220/bin/tests/Release/net8.0/GsFoundation.PlayerIndependent87220.Tests.dll
"$DOTNET" build tests/GsFoundation.Player87220InputProbe/GsFoundation.Player87220InputProbe.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/player87220-input-probe/bin/Release/net8.0/GsFoundation.Player87220InputProbe.dll "$SETTINGS_PAK"
python -B tools/gs_player_independent_87220/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_independent_87220/test_compiled_mutants.py --output runtime/mutants-fresh
python -B tools/gs_player_independent_87220/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/isolated-fresh
```

New output directories are required; tools never delete old runs. The strict delivery whitelist covers both test folders, the new module/tools/docs, and exact old/new-equal dependencies. Store parent integration verification outside those scopes. Target and previous frozen slices remain untouched; no native GS/library/Lua execution, worlddb or Git operation occurs.
