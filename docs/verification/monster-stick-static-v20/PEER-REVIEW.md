# GS2336/2337 static configuration and V20: bounded peer review

Reviewed on 2026-10-26. **No remaining source-review blocker found.** This reviewer inspected bytes, source and recorded evidence only; no build, checker, VM, Resolve, RNG, service or gameplay execution was performed.

## Exact reviewed snapshots

- `skill-monster-stick-static-20261026/manifest.json`: SHA-256 `b9576b843073c00f6fbbe6d264b0a8e0635596653ad6984bc5012186b518ec9e`.
- `monster-stick-preflight-v20-20261026/manifest.json`: SHA-256 `4f8c69291e5ba8849c97edca518735062109f1a6cacfe32fbb4d12ecb074418e`.
- Fixed production/preflight baseline: `a09d50d3fa5269a6555d15861471a16699a0139f`, with published V19 expected hash `f296dca85f289dca8494b3e4b286aa95fba6ba1a2593d7f86dd15e55547e8e1b`.

All 16 explicit output byte counts, SHA-256 values and Git blobs were checked. The four production preimages and preflight-runner preimage were checked against retained remote bytes, not the staged shared tree.

The production files, all under `server-business/Online/ActiveSkills/`, are:

| File | Reviewed output SHA-256 |
|---|---|
| `QiongtuSourceConfig.cs` | `261b672b45560b10c7173ea6fa777311c6e5bc31740656f56580df272a4b301c` |
| `GunsaoSourceConfig.cs` | `a96c13583d63752bea04ab4d7845495a3a8f88f68c726021f5006269ca515aa1` |
| `QiongtuRootCombatArithmetic.cs` | `ad882981daa51e82680ddf03c7b4370f102b0152ce30634cce1860340c774290` |
| `GunsaoRootCombatArithmetic.cs` | `f502e2b6da23495ff16272d0ea952f6896ddfa9973ddfe0ef982b5680a244f29` |

## Source, lifetime and behavior boundary

The two arithmetic files each change exactly one reader call. Reversing those substitutions restores the whole original files. Their private caches, full five-record validators, snapshot/weapon/target gates, damage arithmetic, clocks, RNG and persisted contracts are otherwise byte-identical.

Both configuration classes extract the original preparation and completion blocks unchanged. The old query/lifetime blocks and complete remaining validation/native-reader tails also match exactly. Legacy `Read` still evaluates `Complete` within its original `using var` lifetime, preserving VM disposal on successful return and completion failure. Its category/index/query/instruction/memory budgets remain intact. The unused Gunsao `RawL1` fixture is untouched.

The static entry executes original-byte checks before its new catalog-maximum lookup and literal parser. Qiongtu retains level-before-ID rejection; Gunsao retains its combined source-ID/L1 guard. Helper and script identity checks remain in order. The owning arithmetic cache still checks the raw master table first. The additional catalog lookup can fail after the old identity gates; native availability/load/query failures disappear for this new path. This is not equivalence of every former native error or a claim that all server startup is Lua-free.

The original scripts each contain 1,354 bytes. Their source SHA/blob, the 7,016-byte helper, 470,245-byte master and physical master rows 2031/2032 were checked against `docs/skill-configuration/monster-stick-static-v1/source-authority.json`; both maximum levels are 1. Actual source tables contain equal repeated curve endpoints, handled by the literal reader's existing equal-Y constant branch without division by zero.

All five records are preserved: sub-probability 30, sub-factor 20, MP 1, missile-collide 0 and `damage_life_monster` with A–E 432 or A–E 162. Other damage terms and PA/PC remain 0, with PB 20 and PD/PX 100. Qiongtu's reader completion itself retains only its original MP check; the private consumer then performs the unchanged full five-record validation. Gunsao retains its own full validation as well. `SourceDamageMonsterParameters.Parse` remains closed to 2336/2337 L1, exactly five ordered records, canonical Int32 factors and M 0. No weaker general compiler replaces it.

The static parser and completion path call no native Lua. Private original-source caches remain independent of NEW cost files. Original child 2340/2342 and missile facts remain configuration witnesses, not newly dispatched effects. This packet does not add monster AI or enlarge existing gameplay admission.

## V20 closure

The old V19 runner and all 107 prior reviewed pins remain the exact predecessor. V20 adds six reviewed pins (four C# files and two scripts), two deployed original-script seals, and two full configuration/typed-parameter observations. Their values were independently matched to the source authority. Existing direct dependency pins for `SourceDamageMonsterParameters`, `TumoSourceConfig` record definitions, `SourceSkillLiteralReader` and `SourceSkillConfiguration` match actual bytes; helper/master deployment seals already exist. No direct typed dependency is omitted.

Expected V20 SHA-256 is `3dacd7b99a8bff0e4c3d9464b19d6567c19df81c7dc54ef7224c4e5bc7673e2d`. Intended checkpoint: 113 reviewed sources / 43 resources / 29 runtime sources, with 26 cost rows unchanged; 100 output lines preserve 97 prior non-checkpoint lines. Expected metadata updates its base commit to a09d50d; historical expected files are not rewritten. The explicit seven-path raw-byte protection list covers the six added pins and new expected manifest.

## Recorded component evidence and limitations

The source-linked component contains all four changed production files and compares complete configurations with unchanged pure validators from frozen Host `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b`. The recorded 47 checks cover full records, strict typed vectors, pure factors, missing/changed records, identity/error precedence and private-cache independence from an invalid isolated NEW cost file. Invalid-cost independence is not invalid-profile acceptance.

The first `Private=false` launch failed before checker entry with Host `FileNotFoundException`; its empty stdout and retained stderr hash were checked. It is neither a passed check nor a source-guard failure. The BCL-only launcher registers a resolver against the supplied frozen managed directory before loading the checker and checks the Host SHA first. It is confined to `tools/monster-stick-static-integrity`; no resolver is installed in production. The separately retained successful launch reports 47 checks with empty stderr. This review verified those artifacts but did not reproduce their execution.

Actual integrated Host/PDB, V20 preflight and checkout-byte preservation remain separate parent acceptance evidence. No original Lua/GS, cast/damage/RNG, child dispatch, network, engine, user save or broad gameplay acceptance is established here.
