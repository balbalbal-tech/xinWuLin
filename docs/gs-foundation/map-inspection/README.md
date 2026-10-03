# Optional Map100 inspection in GsConfigInspect

This slice connects the committed read-only Maps reader to Bootstrap and its standalone CLI. It reads actual bytes through the existing mounted/in-memory source selector. It does not consume prior report JSON as a runtime cache, create a world/NPC, bind Unity resources, execute or validate scripts, read `servercfg.ini`, run original GS, or use worlddb data.

Map inspection is explicitly optional. The old bootstrap call and CLI behavior remain unchanged when no map request is supplied. `ServerReady` remains false. MapId, ServerCount, and **already-effective** ServerIndex values must all be supplied by the caller. No deployment values or first-index startup defaults are inferred.

## Actual original-input result

With the four explicit original bootstrap files, MapId100, ServerCount1 and effective index `[1]`:

- 540 inclusive candidate paths: **301 readable**, **239 absent**,0 rejected
- 637,202 bytes of readable region data
- **38 fixed raw NPC records across36 regions**, not total/dynamic/random NPCs
- map_list, worldset and wor all resolve through the same source selector to `maps_s.pak`, original configuration key3 / successful mount index1
- Candidate digest: `400721dd1e676f206832a698e69f6e5ba192731911d6a7a71ec1d47013b2121c`
- Concatenated raw80+script digest: `1e284d7c516a527de429cbada69a7003d1fc664af80a023981670d5d10731391`

These two independent reference digests are test oracles from the preceding Maps slice, never runtime data sources. No production constant overrides computed counts or records.

The required member hashes are:

| Resource | SHA256 |
| --- | --- |
| `\maps\map_list.ini` | `53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495` |
| `\maps\worldset_1.ini` | `908f55002b3912370c8e4d942ce46443bd94a957942e8fdfbfda756297a3d552` |
| original GBK-byte Quanzhou `.wor` | `565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3` |

The original package identities remain those recorded in [bootstrap](../bootstrap/README.md) and [Maps input evidence](../map-inputs/README.md), pinned source `5988037fa7f800370581c30c23d3b12a37655a9c`. Values reflect the supplied source set only. Explicit loose overrides change the effective result and source hashes, so the original census is not reused when an input changes.

## API and selection

`Recovered_ConfigBootstrap.Inspect(baseInputs, request, mapLooseInputs)` adds:

- `MapInspectionRequest(100, serverCount, effectiveIndices)`; this integration rejects map IDs other than100
- Explicit ServerCount1..16,1..16 effective indices, positive first effective index; there is no implicit default conversion. Every supported ServerCount is covered by the integration tests
- A separate bounded optional map loose-byte catalog. Base inputs retain the existing34-entry limit; map input enumeration reads at most33 objects then rejects beyond32
- `BootstrapReport.MapInspection`, null when unrequested; otherwise selection, resource origins, status, counts, candidate observations and fixed raw records

`worldset_<ServerCount>.ini` uses ServerCount, not ServerIndex. Assignment matching follows the committed Maps reader and preserves repeated assignment matches. No match is a successful **not-selected observation**: wor/regions are not queried, and candidate counts remain0. It does not claim a world was selected or started. Repeated matches are reported but no duplicate world instances are created.

For selected Map100, the map-list stem determines the original-byte wor query. Metadata is parsed from returned bytes using the committed KIni/Maps readers. The rectangle determines Y-major/X-minor candidate queries through `Recovered_GsFileSource`. Query paths remain byte-based virtual keys; none become `System.IO` paths.

The original GS anchors are already established in the preceding Maps slice: `0x6e7608..0x6e76ec` ServerCount/worldset path; `0x6e77c7..0x6e78cc` assignment matching; `0x6da64f/0x6da6c5` map stem/wor; `0x6da855..0x6da8a0` inclusive rect; `0x6dac61..0x6dad13` region ordering; `0x6ce277..0x6ce2a9` absence path; `0x6ce4aa` and AddNpc call chain for raw fixed records. This composition adds no new claim of original method recovery or original GS runtime validation.

## Absence, rejection and raw records

A missing candidate is `AbsentRegionMember` and does not fail the map inspection. Present files at most51 bytes are readable `LegacyShortFile`, not absent. A selected-source decode failure is `SelectedSourceDecodeRejected` and stops further candidate reads with `Complete=false`; this NEW fail-fast policy bounds repeated failed decompression work. Malformed present region bytes are `RejectedPresentRegionMember`, retaining their original bytes hash and origin. The full query pass may complete with rejections, while `MapInspectionSucceeded=false` clearly marks partial fixed-record results.

Existing priority rules remain intact: exact loose, ASCII-lowercase retry, then first matching mounted package. Successful loose open followed by INI/region parse failure does not try a PAK replacement. A matching earlier archive whose decode fails does not try a later archive. Integration fixtures exercise both cases.

Fixed records retain source path/hash, file offset, all80 original bytes, raw template/display key bytes, GS X/Y integers, unnamed uint16 fields, exact script payload and pre-NUL script path bytes. Raw text is hex so no character encoding is silently assigned. Template/resource IDs, model selection, script semantics and runtime name transformations remain unresolved. Script paths are not additional file-read instructions. `ScriptValidatedOrExecuted`, `NpcCreated` and `WorldCreated` are always false.

The candidate digest uses the preceding Maps format: `(LE int32 X, LE int32 Y, LE uint32 memberID, one presence byte)` plus SHA256 of each available present member, in source order. It is withheld if selected content cannot be decoded or if the scan is budget-incomplete. Raw-fixed-record digest is withheld for any rejected member or incomplete scan, avoiding a complete-census claim from partial records.

## Explicit input and NEW resource bounds

CLI adds `--map-loose VIRTUAL_PATH_HEX FILE`. Each FILE is explicitly selected by the caller before configuration queries run. All option groups are validated before content reads. Map-only options without all three selection values are rejected. Loose map inputs are limited to map_list, known worldset1..16 names, wor/region path categories under `/maps`; traversal/ambiguous components are rejected by the existing virtual-path guard. Input filenames such as normalized `servercfg.ini` remain forbidden.

A separate map input can hold at most8MiB; at most32 such files are allowed and base+map supplied bytes together remain capped at512MiB. Inspection reports are additionally bounded to2048 region candidates,64MiB total obtained region bytes and4096 fixed records. These are **NEW integration limits**, narrower than the underlying Maps parser. Over-budget work returns incomplete/rejected status and never fabricates missing data. The first failed decode stops the inspection, so decode failures cannot trigger repeated large allocations across all2048 candidates. The byte budget is checked after the bounded FileSource decode and before region parsing; a single selected archive output remains subject to the reader's32MiB cap. These byte caps do not claim a total-process heap cap; immutable copies, parser/index objects and JSON have overhead.

The CLI retains the preceding sequential symlink/reparse checks. They are not an atomic sandbox against concurrent host-path replacement and do not prove exhaustive Unix FIFO/special-file rejection. Only explicit ordinary non-secret files in the controlled input set are supported. The virtual-query isolation does not broaden this into malicious-filesystem security isolation.

## Run the optional inspection

After building, the existing CLI accepts the original four file inputs plus:

```sh
"$DOTNET" runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll \
  --package-config "$GS_PACKAGE_INI" \
  --pak 5c646174615c73657474696e67735f732e70616b "$GS_SETTINGS_PAK" \
  --pak 5c646174615c6d6170735f732e70616b "$GS_MAPS_PAK" \
  --pak 5c646174615c7365727665726c6973742e70616b "$GS_SERVERLIST_PAK" \
  --map-id 100 --server-count 1 --effective-server-indices 1
```

For multiple already-effective indices use a comma list, e.g. `1,2`, explicitly supplied rather than read from servercfg. When map inspection is requested, CLI exit0 requires configuration-read success and map-inspection success; exit2 reports failed/incomplete inspection, and64 reports invalid CLI inputs. A valid no-assignment observation returns0 with `AssignmentMatched=false` and no region query; this is not server readiness.

## Reproduce and preserve evidence

From repository root, use the already installed official .NET8 SDK and set the four explicit input file variables above. Then:

```sh
export DOTNET=/path/to/official/dotnet
export GS_PACKAGE_INI=/explicit/input/server_package.ini
export GS_SETTINGS_PAK=/explicit/input/settings_s.pak
export GS_MAPS_PAK=/explicit/input/maps_s.pak
export GS_SERVERLIST_PAK=/explicit/input/serverlist.pak
bash tests/GsConfig.MapInspection/run-tests.sh
```

For standalone staging, `GS_BASE_REPO` points to the committed baseline repo; after integration it defaults to the current repo root. The test script copies only Pak/Configuration/Files/Lifecycle/Maps `.cs`/`.csproj` dependencies into runtime and records their hashes. It compiles the original bootstrap test Program unchanged against the revised module and reruns its original CLI test script, as well as new integration tests. Baseline source files and original input bytes are never changed.

New outputs and temporary fixtures go to `runtime/gs-config/map-inspection/acceptance`; bootstrap module/CLI retain their existing runtime output locations. Generated regression and dependency projects also stay in runtime. Frozen docs/evidence and checksum manifests are not rewritten by tests. `GsConfigInspect.csproj` is unchanged from the baseline and is reused, not included as a modified delivery file.

Final validation passes old bootstrap10 scenarios/54 assertions and17 old CLI checks, plus **8 map scenarios/97 assertions and17 new map CLI checks**. All three build graphs report0 warnings/0 errors. Final output and exact computed original descriptors are recorded under `evidence/`. The real CLI test reads Map100, then changes an explicit loose wor to a1-candidate rectangle and checks the resulting source/hash/count; another override supplies malformed present region bytes and proves rejection without fallback/absence confusion. The original source files remain byte-identical. No GUI, Unity mapping, gameplay, original GS execution or world/NPC instantiation was tested or claimed.
