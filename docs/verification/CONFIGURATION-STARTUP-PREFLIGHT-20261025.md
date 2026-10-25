# Configuration startup checkpoint — 2026-10-25

**PASS: compiled and resource-loaded configuration only.** This additive checkpoint does not change production behavior. Earlier reports remain historical.

## Baseline and distinct evidence

- Verified main baseline: `93d641c9f81d854f1a9444066f0262f5f9366000`.
- Production helper-V3 code commit: `2a6a0ed66fa06095c08733cb5cbfd295f4e5a9a2`.
- Separately generated production build/PDB proof: 654 source documents, 0 mismatches; Host DLL SHA256 `4c19471700d36aded0425273b73043cf85aa000ab7c895eccb98ffd454a2f83e`; PDB SHA256 `2faf0b24f9fbfadc28c3b3fb98f6d5e66a90820c4b783ef367bfe08ed8aa9c16`. Those are historical proof artifact identities, not reproducible-build hash requirements for a different checkout path.
- Separately verified map9 static closure on main: **689 payloads, 687 metadata entries, 187 PNGs; original null-cell retained**. See [map9 static closure](../map-source-linkage/MAP9-STATIC-RENDER-CLOSURE.md) and `config/source-map-render-closure-map9/closure.v1.json.gz.chunks.json` (logical compressed SHA256 `d9315d1fd1dc882cc0feda47fd7c021955c600d5b35e968762282882875f9dfe`). The preflight below did **not** execute this closure checker, load scene assets or prove visual completeness. Loading Shared's existing offline map9 definition does not admit map9 to runtime.

## New actual-consumer preflight

The standalone friend executable references the real Host project, which references real Shared. Production sources are not reimplemented or replaced. Assembly name `Jianxia2.BusinessHost.Tests` uses the existing friend declaration; no test framework or gameplay test suite is run.

Before invoking consumers it checks a tool-pinned manifest containing 19 reviewed production source/project hashes, 38 actual embedded resource hashes, the runtime configuration hash, and 29 runtime source hashes. Production readers additionally retain their own schema, SHA256, Git-blob and capability fences. New packaging harness build: 0 warnings/errors; configuration-only execution: exit 0, empty stderr. Machine-readable results: [evidence JSONL](configuration-startup-preflight-20261025.evidence.jsonl).

| Actual loader | Observed result |
|---|---|
| `RuntimeSkillCostSource.ValidateStartup` | All 26 original-gs runtime rows passed; 29 deployed source files |
| Shared map/portal lazy readers | 3 existing map definitions (25/8/offline 9), 2 portal direction records |
| Canonical item manifest/chunks | 195 tables; 38,339 numeric descriptors |
| Canonical weapon/cloth/other bytes | Exact reconstruction, byte hashes and Git-blob checks passed |
| Actual `GsWeaponSourceCatalog.Shipping` parser | 2,772 rows; 30 columns |
| Skill master table plus coverage | 2,895 rows; 61 columns |
| Selected row/learning readers | Source IDs 35/1228; maximum levels 7/8; teacher/helper pins resolved |
| Actual embedded resources | 38 resources enumerated and hashed |

Runtime configuration SHA256: `9b14a89bf32ca3cf7c43813ce9be7de9de5d2fb61b4a6c5ca578ae5765777aed`.

Original isolated preflight additionally compared 32 output files byte-for-byte between Host and friend output (Host/Shared DLLs, runtime manifest, 29 sources). All matched without manually copying resources. Its 1,913 copied source files matched parent before and after the run. The additive packaged harness was then independently compiled and executed with its explicit pins, producing the attached evidence.

## Exact reproduction

Requires .NET SDK 8 (observed 8.0.415). Run from a repository checkout containing this checkpoint. To avoid writing build output into the working checkout, use a disposable worktree:

```sh
git worktree add --detach ../jianxia-config-preflight HEAD
cd ../jianxia-config-preflight
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
mkdir -p artifacts/configuration-startup-preflight
dotnet build tools/configuration-startup-preflight/ConfigurationStartupPreflight.csproj \
  --nologo -m:1 -v minimal \
  > artifacts/configuration-startup-preflight/build.log 2>&1
dotnet tools/configuration-startup-preflight/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll \
  --source-root . \
  > artifacts/configuration-startup-preflight/evidence.jsonl \
  2> artifacts/configuration-startup-preflight/stderr.log
```

Require both command exits to be zero, build summary 0 warnings/errors, empty stderr, and final JSONL `complete` status `pass`. A later source/config change intentionally fails checkpoint pins; review and version the checkpoint rather than removing or silently refreshing them. No server executable is launched. The original default parallel build attempt failed without diagnostics; serial `-m:1` completed, hence the explicit serial command.

## Reviewed execution boundary

- `ValidateStartup` → immutable runtime configuration/template parsing → `ReadPinned` → **only** `OriginalManaBatch.Pinned` (file reading/hashing), `RuntimeSkillGasTable.Read`, skill catalog/coverage loaders and `SourceSkillLiteralReader.QueryMana` (bounded literal parser, **not Lua execution**).
- Map and portal consumers only initialize pinned embedded immutable configuration.
- Item consumers read/hash/decompress/parse canonical configuration; the shipping weapon reader parses the reconstructed table, with no grants or equipment admission.
- Learning consumers read bounded teacher/helper text and parse parameters. No learning request, learning admission or level/cost action is performed.

**Not validated or claimed:** runtime admissions, correctness of casts/effects/damage, item grants/use/equip, NPC behavior, map entry/navigation, visual completeness, live networking, client receipts, gameplay/end-to-end behavior, full regressions, native original GS or Lua execution. No store/server/listener/RNG was created, no user's computer was used. Gameplay testing remains deferred per “先全部配置完了，再测试”. No product changes or unresolved configuration blockers were found.
