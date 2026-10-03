# Read-only GS world-map query

`Recovered_WorldMapQuery` is a NEW managed composition of the published original-source Maps, FileSource and RegionGrid contracts. A server caller supplies an immutable map descriptor and immutable source instance, then queries original GS integer positions. Each answer carries independent field knowledge and source evidence. The module performs no entity/world creation, movement, pathfinding or Lua execution.

```csharp
var query = new Recovered_WorldMapQuery(mapDescriptor, suppliedFileSource);
Recovered_MapPointQuery result = query.QueryGsPoint(gsX, gsY);
// Inspect result.Status and each field's Status/IsKnown independently.
// StaticBarrier.Value is the original integer return code; it is not movement admission.
```

The caller chooses the descriptor and source profile. This API does not read server configuration, select/validate assignments, infer a source profile from a label, or construct a live original `KSubWorld`. The descriptor's original path bytes, inclusive rectangle and map ID remain unchanged. No Unity, previous client grid, NavMesh or `worlddb.bin` data is used.

## Source behavior being composed

The original machine-code and byte contracts are in the already-published foundations:

- [RegionGrid](../region-grid/README.md), commit `f3dbd0337f110d8e0126d3ec24701312f9e9ca44`: section 0 Barrier, section 1 MapTrap script IDs, exact load/retain decisions and signed coordinate arithmetic
- [Map inputs](../map-inputs/README.md): original source descriptor, rectangle, paths and bounded six-section parser
- [Filesystem](../filesystem/README.md): normal startup loose-file precedence and first matching mounted package, with no decode/parse-failure fallback
- [PAK](../pak-dotnet/README.md): owned input bytes and bounded C# original container decoding

`evidence/dependency-contract.json` records exact sizes/SHA256 of the twelve dependency source/project files, published Python container oracle, and compact RegionGrid source evidence. This slice adds no claimed original method names or native class layouts. Its composition, cache and result model are explicitly NEW managed APIs.

The original static query chain is exposed as Lua `TestBarrier` → `0xe38e19` → `0x6da05e` → `0x6cf854` with `r9 = 0`. The API takes the original **GS integer inputs of `0x6da05e`**, after any caller conversion; it does not apply the Lua wrapper's `<<5` or any client scaling. MapTrap reads use the field/consumer proved by `AddMapTrap` and `ClearMapTrap` registration chains. IDs retain all 32 raw bits and are not resolved into filenames or executed.

## Result and failure boundaries

Every result includes map ID, requested GS point and the source-coordinate location. For an attempted region read it includes requested raw path hex and original filename hash. When FileSource returns bytes, it also includes exact selected origin, decompressed byte length and SHA256 of those bytes. `SourceId` is the caller's label; the digest is computed from the returned content, not trusted from the label.

| Condition | Query status | Static Barrier | MapTrap ID | Source behavior |
|---|---|---|---|---|
| Valid complete present region | `Resolved` | Known source code | Known ID, including zero | Decode and parse once, retain owned grids |
| Outside map rectangle | `OutsideMap` | Known original 255 | Not applicable | No source read |
| Unsafe original cell index or unsupported signed16 delta | `CoordinateUnsupported` | Unsupported | Unsupported | No source read or fabricated return |
| No member/observation in supplied source | `RegionNotObserved` | Not observed | Not observed | No clear action or zero grid |
| Selected package decode rejects | `SourceReadRejected` | Rejected | Rejected | No later package fallback |
| Present bytes fail bounded region parsing | `RegionFormatRejected` | Rejected | Rejected | Keep selected origin/hash; no fallback |
| Present 0–51-byte region, no prior | `PriorStateRequired` | Known 0 | Missing prior | Preserve partial knowledge |
| Same short region, wrong prior map/region identity | `PriorStateMismatch` | Known 0 | Prior mismatch | No use of mismatched state |
| Same short region, explicitly supplied matching prior | `Resolved` | Known 0 | Known retained prior ID | Apply original retain decision to owned prior |

FileSource currently throws before returning its selected origin when extraction fails. In that case this module reports the requested path/member ID and rejection, while selected origin, decoded byte count and content hash remain unavailable. It does not infer that metadata or fabricate a digest.

`Resolved` means the requested static data fields were derived. It does not mean a field loader returned success. For example, an in-bounds section-0 payload of the wrong size causes the original loader to clear that field and return 0. The result preserves its known zero and exposes `Load.BarrierLoaderReturn = 0` and `BarrierWrite = Clear`. A section-1 count/size mismatch likewise gives a known cleared MapTrap field with loader result 0. Structurally corrupt directory/NPC data rejected by the existing bounded Maps parser remains a format rejection.

`DynamicBarrier` and `PathPlanning` are always `Unsupported`; `Movement` is `NotPerformed`; `ScriptExecuted` is false. These are execution boundaries, distinct from each data field's `Known` state. Code 0, a nonzero script ID, or `Resolved` does not execute or authorize anything.

## Prior state and ownership

Short files clear the first field but retain the second in the source. Supply prior state explicitly per query:

```csharp
var prior = new Recovered_MapRegionPrior(mapId, regionCoordinate, priorSnapshot);
var result = query.QueryGsPoint(gsX, gsY, prior);
```

The prior wrapper defensively copies both arrays and checks map/region identity when a retain action needs it. The cache does not store that prior or an applied short-file result. The regression sequence `none → prior A → prior B → none` against the same cached short member proves that the final query again reports missing prior, rather than retaining A or B in managed state.

When both fields are `Replace` or `Clear`, their result is independent of every prior value. The module applies that decision to a private zero-filled **irrelevant managed placeholder**, and exposes `UsedIrrelevantManagedPlaceholder`. Tests compare every resulting array cell with two different nonzero prior patterns before exercising this path. This placeholder is never used for `Retain` and is not called an original constructor state.

Source and descriptor objects already own their inputs. Cached grid snapshots own their arrays. The module returns only immutable scalar/record metadata and independently constructed result records; no mutable grid arrays are exposed. A caller changing its original source array, prior array, or a copied output cannot alter later queries.

## Cache and budgets

The cache is NEW, private to exactly one descriptor/source pair, synchronized for concurrent readers and keyed by that descriptor's region coordinate. It does not emulate the original global package warm cache, share results across instances, or use `SourceId` as a cache identity. Tests cover identical source labels with different byte content, and one source object queried through different map stems.

- Default cache: at most 512 entries and 2 MiB of owned decoded grid-array payload
- Hard configuration ceilings: 4,096 entries and 16 MiB of owned grid payload
- Each complete cached snapshot contains exactly 4,096 bytes of uint32 array payload; short/missing/rejected entries retain no grid arrays
- Entry count separately bounds metadata/record objects. The grid-byte statistic does **not** claim to measure CLR object overhead, strings, caller-retained result records or the immutable source's package storage
- The default accepted decompressed region member limit is 8 MiB, inherited from Maps; callers may reduce it down to 52 bytes
- FileSource/PAK has an upstream per-entry decoded limit of 32 MiB. It may allocate those bytes before returning to this module; the module's 8 MiB acceptance check is not advertised as a pre-decode memory limit
- Parsing and temporary buffers remain bounded by those existing limits. A cache-saturated query still computes the actual source result, then leaves it uncached
- The module does not retain complete region member bytes, NPC records or expanded run lists after successful complete-grid parsing

Cache zero-entry/zero-grid settings are supported. Missing/rejected/short observations may consume entry slots with no grid payload, so they remain bounded even under repeated bad queries. The thread-safety test makes 64 concurrent queries to one present member and verifies one source read, one entry and 63 cache hits.

## Original input and acceptance

The original package profile explicitly supplies successful mount key 2 (`settings_s.pak`) followed by key 3 (`maps_s.pak`), with no loose observations. This is the same constrained profile established by the published filesystem audit; it does not turn absent `update_s.pak`/`script_s.pak` into empty packages or accept the rejected PACK-format `serverlist.pak`.

| Original input | Bytes | SHA256 |
|---|---:|---|
| `settings_s.pak` | 3,532,496 | `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0` |
| `maps_s.pak` | 27,162,910 | `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585` |

Package pin remains `5988037fa7f800370581c30c23d3b12a37655a9c`. Original map-list/worldset/wor files are read through the supplied FileSource and interpreted by the existing source-proven Maps descriptor. The independent verifier checks that the two packages have no intersecting member IDs in this fixed profile.

For map 100, all 540 candidate regions were queried: 301 present members resolved and 239 remained unobserved. All 154,112 source cells were queried at three within-cell offsets (0,0), (16,16), (31,31): **462,336 point results**. Each query's Barrier code and MapTrap ID matches the direct decoded source contract, and origin/hash stay stable on cache hits.

The independent Python package decoder and byte-level predicate produce the same point-result digest:

`2862d1f309f97845c136d02da1ecb1814ae46c05b2b4e6470bf5e8cc4d3060a0`

Digest order is present regions Y-major/X-minor, cells X-major/Y-minor, offsets 0/16/31. Each result appends five little-endian uint32 values: member ID, GS X, GS Y, source static return code and raw MapTrap ID. Return counts are 372,253 code 0; 88,296 code 1; 1,645 code 2; 142 code 4. No gameplay labels are assigned to these codes.

Two concrete original-resource checks are preserved:

- In member `0xe7309a60`, SHA256 `12e266b9610bce61e101c3cbee1c61832a1a4d93218afb6a7203318dc3a96c02`, raw Barrier `0x21` at GS (46320,88048) returns 1 on sum 32; GS (46320,88049) returns 0 on sum 33
- The actual region boundary (81,87) → (82,87) at GS X 41983 →41984, GS Y 89760 preserves MapTrap ID `0x3d72c6a5`

Final real-map cache metrics: 540 entries, 1,232,896 owned grid bytes, 540 source read attempts and 462,340 hits. The cache includes the 239 unobserved records, not manufactured missing grids.

Release verification passed with 0 warnings/errors: **27 categories / 925,292 C# assertions**, plus **1,498 independent dependency/package/query checks**. Coverage includes short-file prior independence, source/cache isolation, loose overwrite with changed digest, unavailable-loose fallback, empty/bad-loose precedence, first-package decode rejection, strict triangles, cross-region points, outside/negative/unsafe inputs, bounded caches and concurrency.

`evidence/acceptance-summary.json` retains compact results and the actual source triangle proof. `point-samples.json` retains the two cross-region and four outside-map queries. Full per-member origin observations and build/test logs are regenerated only under runtime, avoiding a duplicate 301-member source manifest already published in RegionGrid.

## Reproduction and integration boundary

With the existing .NET 8 environment and `GS_PAK_INPUTS` set to the original package directory:

```sh
bash tests/GsFoundation.WorldMap/run-tests.sh
```

For isolated staging, also set `GS_FOUNDATION_REPO` to the published source repository. The runner copies twelve dependency source/project files into its own runtime directory before building, so dependency builds do not write into that supplied repository. Test output stays in root `runtime/gs-foundation/world-map`; temporary paths in readable build logs use `<repo>`.

Production C# code directly calls the C# FileSource, PAK, Maps and RegionGrid libraries. It never launches Python. The independent Python verifier is acceptance tooling only. No new ELF disassembly claims are needed; exact published dependencies and original evidence are hash-checked.

This frozen slice is an independently callable library. Bootstrap, CLI and server request handlers are intentionally not modified here; their integration is a separate coordinated slice. Original GS/native libraries and Lua were not run. Dynamic overlays, route planning, actual movement, live region lifecycle and game-world execution remain unimplemented.
