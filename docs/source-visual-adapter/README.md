# NEW GS105 display-adapter catalog (inactive integration slice)

## Result and boundaries

This slice implements and actually tests a configuration reader, not an ordinary-world integration. `SourceVisualCatalog.Load(configBytes, evidenceBytes)` reads five explicit external mappings into immutable, exact-key bindings. It does not load either file automatically, change Bootstrap, grant ordinary admission, instantiate Godot resources, allocate NPCs, alter CombatTest projection, or use client data for gameplay.

`adapterPolicy=NEW`, `historicalForeignKeyStatus=UNKNOWN`, and `ordinaryWorldActivation=false` are required and enforced. The original GS-to-mobile historical foreign key remains unproven. This code does not turn an artistic correspondence into an original numeric identity.

**Activation scope:** rejecting `ordinaryWorldActivation=true` is a safety constraint of this currently unwired slice, not a permanent business gate or a rule requiring a code change whenever a mapping is added. Future unified runtime integration should determine activation with generic supported-capability and configuration validation. It must not introduce branches for these five species. This slice deliberately does not implement that runtime gate.

The standalone .NET 8 test project compiled with 0 warnings/errors and passed 120 checks. Full repository build, live integration, mesh conversion equivalence, and rendered output were not tested.

## Files and use

- `shared/SourceVisuals/SourceVisualCatalog.cs`: immutable descriptors and strict bounded JSON reader, namespace `Jianxia2.Shared.SourceVisuals`.
- `config/source-monster-visual-evidence-v1.json`: independently audited source/client/resource facts, byte-pinned by `VerifiedEvidenceSha256`.
- `config/source-monster-visual-adapter-v1.json`: five configurable NEW joins between those independently pinned identities.
- `tests/SourceVisualAdapter/`: standalone executable test project, linking only this shared source. No new package dependency or production project edit.

```csharp
var catalog = SourceVisualCatalog.Load(
    File.ReadAllBytes(configPath), File.ReadAllBytes(evidencePath));
// Obtain these fields from the independently verified GS descriptor, not a display name.
var key = new SourceVisualIdentity(
    sourceGsMapId, sourceTemplateKey, sourceTemplateLookupHash,
    sourceRevisionSha1, templateTableSha256, templateRowSha256);
if (!catalog.TryResolve(key, out var display))
{
    // No model/无赖/name-based fallback. Stop this object's display adaptation.
}
// display.Client.Scene is a verified reference, not proof of engine loading or admission.
```

No lookup by name alone, client entry alone, coordinates, sort index, or table line is provided. `ResolveRequired` throws if any source identity field differs. Caller-owned JSON buffers are copied; output collections are read-only snapshots.

The parser checks exact source metadata against the evidence snapshot and independently checks the selected target's map/prototype/model/resource tuple. It rejects unknown/missing fields, duplicate JSON properties, duplicate source bindings, incomplete source coverage, invalid numbers, nulls, wrong provenance, unknown target descriptors, target mismatches, missing resource declarations, and activation requests. Pinned evidence includes prefab/material/mesh/texture plus all five animation source references, current glTF/buffer/texture references, blob IDs, and both client row hashes. Evidence digest validation rejects any changed or incomplete declaration before using it.

Mapping data is not five `if`/`switch` cases. The code pins only the reviewed evidence digest. Tests change just the first mapping's `client` object from the verified white-rabbit display to the verified gray-rabbit display and observe model 4099 -> 4100 while every source field and the other four mappings remain unchanged. This deliberately artificial NEW test pairing is in memory only and is **not saved** to the shipped configuration. Explicit many-source-to-one target selections are allowed; no target is ever automatically substituted.

## Source identity and coordinate-lane join

Independent source identity fields correspond to the coordinate descriptor lane:

| Visual identity | Coordinate descriptor source |
|---|---|
| SourceGsMapId | Map.SourceGsMapId |
| SourceRevisionSha1 | Map.RevisionSha1 |
| SourceTemplateKey | SourceTemplateKey |
| SourceTemplateLookupHash | SourceTemplateLookupHash (uint) |
| TemplateTableSha256 | TemplateTable.Sha256 |
| TemplateRowSha256 | TemplateRowSha256, **excluding CR/LF** |

`TemplatePhysicalLine` is checked metadata, never a template ID. `RawRowIncludingNewlineSha256` is kept separately to match the earlier byte-exact raw-row audit. `NpcResType` is checked against that same independent source evidence. This component does not depend on coordinate descriptors and does not duplicate any native position/grid/slot structures.

## Provenance

- GS: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, `settings/npcs.txt`, SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`, Git blob `5e5d855977571fe3d577b615a24ab88ab1d15c57`.
- Client: `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`; client worlddb SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`, **display evidence only**.
- Converted resources: `balbalbal-tech/xinWuLin@41743e22b0b226ed9ad2a06ee239d5a608006ad2`; character manifest blob `048f41359d6f356e250687a5ec260afea2e28e82`.
- Evidence JSON SHA256 `35e0cfcee5c975dff03616a6cea4d8456f2093fa880ab1ab7853dc6c2185f9c0`.

| GS key / native hash | Client prototype / model | Original resource |
|---|---|---|
| 小白兔 / 2832777657 | 1180 / 4099 | monster_10025 |
| 小灰兔 / 2838262670 | 1181 / 4100 | monster_10026 |
| 小黑兔 / 2837822315 | 1187 / 4101 | monster_10027 |
| 无赖 / 3984787558 | 1183 / 4058 | monster_10019 |
| 小野猪 / 2840477676 | 1236 / 4062 | monster_10023 |

All native IDs remain uint32. Source map 105 and client map 8 are separate fields. No NPC count, HP, level, AI, respawn, or coordinate value is read from the client. Only the existing audited scale and primary model references are surfaced; this slice implements no weapon/SFX loader or runtime scaling logic.

Audit closure established all five original Unity prefab GUID dependency chains and byte-identical original/current textures. The current glTF files were inspected. Binary buffers were checked by remote Git blob and declared length only, not downloaded for per-vertex/keyframe revalidation. The trimmed Unity Resources loader did not demonstrate loading these AssetUse prefabs. These limitations are unchanged by this parser.

## Reproduce tests

```sh
dotnet build tests/SourceVisualAdapter/SourceVisualAdapter.csproj -p:NuGetAudit=false
dotnet run --no-build --project tests/SourceVisualAdapter/SourceVisualAdapter.csproj
```

The JSON result includes configuration/evidence SHA256, check names, the one-mapping edit witness, and explicit `ordinaryWorldActivated=false`, `rendered=false`, `fullRepositoryBuild=false`.

No production project includes/config copy behavior was changed. Integration must select where to load this configuration, retain exact source identity joins, and separately verify assets/runtime admission. Failures must stop adaptation rather than silently choose a display. Updating trusted evidence requires a new audit and code-level digest change; changing only a binding among the already verified descriptors requires only JSON.
