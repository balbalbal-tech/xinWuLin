# GS region Barrier and MapTrap byte contract

This slice restores two read-only region data fields and the static Barrier query. It is backed by the fixed original GS executable, the original `maps_s.pak`, and independent C# / Python byte validation. It does not construct a world, update entities, run scripts, or admit movement.

The first two `Region_S.dat` sections are **not two obstacle layers**:

1. Section 0 is a 16 × 32 array of 32-bit Barrier values, stored in `region + 0x170`
2. Section 1 is a run list that expands to a 16 × 32 array of MapTrap script IDs, stored in `region + 0x970`

Both arrays use `x * 32 + y`, so Y varies fastest. The enclosing world region array has a different order: `(regionY - top) * width + (regionX - left)`.

## Source identity and proven names

- Original GS repository pin: `5988037fa7f800370581c30c23d3b12a37655a9c`
- Static ELF: `SO2GameSvrD.decoder-verified.elf`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`
- Original `maps_s.pak`: 27,162,910 bytes, Git blob `ef81bca6a2989c585b2456036b11f3bec0ad2337`, SHA256 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`
- Container decoder reused from the published PAK foundation; directory/CRC/decode bounds remain intact
- Existing Maps reader supplies the six-section directory, source rectangle and raw member paths. Existing validation of all directory sections and fixed NPC records remains in force

Original Lua registration pairs prove the public names below. They do not recover the C++ method names of the downstream functions. The managed types use `Recovered_` names and do not claim an original `GetObstacle` symbol.

| Original exposed name | Registration pair address | Original callback | Relevant downstream chain |
|---|---:|---:|---|
| `TestBarrier` | `0x1e9a470` | `0xe38e19` | `0x6da05e` → `0x6cf854`, `r9 = 0` |
| `AddMapTrap` | `0x1e994e0` | `0xe35c3d` | path → `0xf5680b` hash, then `0x6d93fe` → `0x6d225a` |
| `ClearMapTrap` | `0x1e994d0` | `0xe35bb7` | `0x6d93b2` → `0x6d2230` |

The latter two chains write/clear the same `+0x970` field loaded from section 1. At `0x5f098c`, a consumer reads this field; when its value changes and is nonzero, `0x5f09a3..0x5f0a02` stores it and passes the ID with literal `main` to `0x4b223a`. That function looks it up through `g_LuaScript` at `0x4b2323`. This proves script-ID use. It does not recover filenames from hashes or show that the referenced scripts are present or callable in this input profile.

`evidence/elf-witness.json` records 23 code ranges totaling 3,301 bytes, five small strings, and three registration pairs. `selected-instructions.asm` removes objdump's misleading nearest-symbol-plus-large-offset labels. No original executable is included or executed.

## Loader and state preservation

The region loader `0x6cdf44` dispatches section 0 at `0x6ce166` and section 1 at `0x6ce1b6`.

| Observed input | Barrier at `+0x170` | MapTrap at `+0x970` | Source branch |
|---|---|---|---|
| Entire original file open fails | Clear 2,048 bytes | Clear 2,048 bytes | `0x6ce277..0x6ce2ae` calls both loaders with null stream / size 0 |
| Present file length 0–51 | Clear 2,048 bytes | **Retain existing state** | `0x6ce038..0x6ce066` skips both field loaders |
| Present file length ≥52, section 0 length exactly 2,048 | Read 512 little-endian dwords | Determined by section 1 | `0x6ce2e8..0x6ce361` |
| Other section 0 length | Clear 2,048 bytes; field-loader result 0 | Determined by section 1 | same function |
| Section 1 missing/under 12 bytes or mismatched count/size | Determined by section 0 | Clear 2,048 bytes; field-loader result 0 | `0x6ce362..0x6ce3e7` |
| Valid section 1 | Determined by section 0 | Clear then expand runs; field-loader result 1 | `0x6ce3e7..0x6ce4aa` |

The whole region load returns 1 at `0x6ce2a9`, even after an open failure. This is not evidence that any requested region data existed or that movement is allowed. The field read calls do not validate the number of bytes actually read. The bounded managed reader requires actual section bytes to be inside the supplied member and rejects truncated/overlapping directories. It does not reproduce partial writes from failed native reads.

`Recovered_RegionGridLoadDecision` exposes `Clear`, `Replace`, or `Retain`, input origin and individual field-loader results. `Apply` **requires an explicit prior snapshot**, even when both fields will be replaced. There is no invented initial memory state. Short-file tests supply a nonzero prior MapTrap field and verify its retention. Parsing, including safety-limit rejection, leaves prior snapshots unchanged. Inputs and returned arrays are defensively copied.

`ObserveOpenFailure` requires an observation that the whole original open operation failed. A missing ID in `maps_s.pak` alone does not establish that: normal GS open checks loose files before packages. Unobserved members have no load decision. The 239 missing PAK candidates in the fixture report are not materialized into zero-filled states.

## Section 1 exact run layout

The first 12 bytes contain unsigned count at +0 and unnamed raw dwords at +4/+8. The source requires exactly `12 + count * 8` bytes, computing this comparison in 64 bits. Each record contains:

| Offset | Width | Proven consumption |
|---:|---:|---|
| 0 | byte | starting X cell |
| 1 | byte | Y cell |
| 2 | byte | number of consecutive X cells |
| 3 | byte | preserved, unused by this loader |
| 4 | dword | raw script-ID bits written to every covered cell |

At `0x6ce412..0x6ce431`, Y >31 or `startX + lengthX - 1 > 15` skips that record. Later records still run. The inputs are zero-extended bytes; the second comparison is signed 32-bit. Thus zero-length runs at X 0 through 16 pass the check but write nothing. Overlapping records are applied in file order, including a later zero ID overwriting a nonzero ID. No run sorting/merging occurs.

The managed limit of 65,536 records is a NEW allocation limit. The original count loop uses a signed comparison, but all inputs under this bounded limit have the same signed/unsigned behavior. A huge original count/size combination is not emulated.

## Static Barrier return codes

`0x6cf854` extracts `code = raw & 15` and `shape = (raw >> 4) & 15`. For its `r9 = 0` mode, code 0 returns 0 immediately. Otherwise:

| Shape nibble | Condition returning the original code | Otherwise |
|---:|---|---:|
| 2 | `withinX + withinY <= 32` | 0 |
| 3 | `withinX >= withinY` | 0 |
| 4 | `withinX <= withinY` | 0 |
| 5 | `withinX + withinY >= 32` | 0 |
| 0, 1, 6–15 | always | — |

All diagonal equalities are retained. The additions use 32-bit wrapping x86 `LEA`, followed by signed comparison. `EvaluateStaticBarrier` preserves this even for negative/extreme integer offsets. It does not interpret higher bits or rename codes as walkable, water, wall, or other gameplay categories.

The dynamic consumer `0x6cf71c` differs: if the filtered static result is zero, it reads byte grids at `+0x1570` and `+0x1170`, with `y * 16 + x` ordering, returning 5 then 4 when nonzero. The alternative `0x6cf854` with nonzero `r9` consults overlays only when the original low nibble is zero, before shape filtering. These dynamic modes are **unsupported by this API**; no dynamic overlay state is supplied or silently assumed zero.

The barrier reader itself has no native cell bounds check. The managed snapshot rejects out-of-range Barrier cell indices. The MapTrap getter `0x6cf6ca` does check X 0–15 / Y 0–31 and returns zero outside them, which `ReadMapTrap` preserves.

## GS coordinates and region boundaries

`LocateGsPoint` reproduces the bounded, memory-safe coordinate portion of `0x6da05e`:

- Region coordinates: signed truncation toward zero of GS X /512 and Y /1024
- Region origin: X ×512, Y ×1024, matching source fields +0x168 / +0x16c
- Cell coordinates: signed truncation of the relative coordinate /32
- Within-cell offsets: relative coordinate minus cell ×32
- Outside the inclusive map rectangle: source static query result 255
- Region array index: Y-major formula from `0x6dd720`

The original `0x6dd720` packs region coordinates and narrows relative indices to signed 16 bits. Rectangles with an in-range delta >32,767 produce an explicit unsupported status. Bounds/size limits from the managed Maps foundation still apply. Negative positions near a map at origin demonstrate why division cannot be replaced by floor: GS (-1,-31) resolves to cell (0,0), with negative within-cell offsets. GS (-32,0) would produce a negative native cell index and is reported as unsafe, without a fabricated source return. Negative regions outside the map return source 255.

The Lua `TestBarrier` callback shifts its caller's X and Y left by 5 before calling this world query. `LocateGsPoint` accepts the **world query's GS integer inputs**, not Lua input units, Unity positions or any prior client-coordinate conversion. The source wrapper's potentially overflowing Lua `<<5` conversion is not exposed by this module.

The relative dynamic query at `0x6d9e28` was checked statically but is not implemented. It adjusts fixed-point within-cell offsets by 0x8000 once, then follows X neighbors before Y neighbors. Neighbor fields are X− `+0x130`, X+ `+0x140`, Y− `+0x138`, Y+ `+0x128`; absent neighbor index −1 returns −1. It finally shifts offsets right 10 and calls `0x6cf71c`. A different relative query at `0x6da1f2` has repeat-normalization loops; it must not be substituted with this single-adjustment path. No neighbor graph, motion integration or dynamic occupancy is reconstructed here.

## Original map 100 fixture results

The fixture regenerates raw source member paths from the already-proven map descriptor: rectangle (76,85) through (105,102), 540 candidate paths. Of those, 301 IDs exist in the supplied original package and 239 are absent. This remains a PAK-only observation profile; loose-file precedence and missing `update_s.pak` / `script_s.pak` inputs are not overridden.

- All 301 present section-0 payloads are exactly 2,048 bytes: 154,112 original cells
- 296 section-1 payloads are empty; five contain 20 runs expanding to 40 nonzero cells
- MapTrap ID `0x3d72c6a5` occurs in 16 expanded cells; `0x76ef7626` in 24
- The true region boundary from (81,87), cell (15,21), to (82,87), cell (0,21), retains original MapTrap ID `0x3d72c6a5`
- Aggregate SHA256 is `5db71189e4c9af302acaf04416b9945414b6f4f297c25be55a9bab088d1f2b64`

The aggregate processes present regions in Y-major/X-minor order, appending little-endian uint32 X, Y, member ID, then the original 2,048-byte Barrier section and the expanded 2,048-byte MapTrap array. It omits absent observations rather than manufacturing their contents.

`quanzhou-grid-members.json` retains each raw path hex, member ID, source-member byte size/SHA256 and both section hashes. `quanzhou-trap-runs.json` retains all five small original section payloads and their decoded raw run fields. No full package or server-address data is copied.

## API and validation

- `DescribePresent(existingRegionDescriptor)` creates a load decision only
- `ObserveOpenFailure()` represents an explicit complete-open failure observation
- `decision.Apply(explicitPriorSnapshot)` creates a new owned snapshot
- `ReadBarrierRaw`, `ReadMapTrap`, `QueryStaticBarrier` inspect that snapshot
- `EvaluateStaticBarrier` is the pure original static-cell predicate
- `LocateGsPoint` returns region/cell/offset information or a precise unsupported/outside status; it performs no hidden member lookup

The independent project is `server/GS/RegionGrid`, with namespace `Jianxia2.Server.GS.Maps`. It references the existing Maps module without placing a second project's sources under the Maps project's recursive source glob. SDK intermediate and binary files are redirected before SDK imports to root `runtime`.

Run with the existing .NET 8 environment, `GS_ELF` pointing to the fixed original ELF, and `GS_PAK_INPUTS` pointing to the package input directory:

```sh
bash tests/GsFoundation.RegionGrid/run-tests.sh
```

For isolated staging, additionally set `GS_FOUNDATION_REPO` to the published source repository. The runner copies only eight dependency source/project files into its own runtime directory; dependency builds do not write into that supplied repository. C# production code uses the C# PAK/Maps implementations directly, never a Python subprocess. Python is a separate independent acceptance verifier.

Verified: Release build with 0 warnings/errors; 23 synthetic categories and 571,934 C# assertions, including all 256 shape/code combinations at every 32 ×32 cell offset, every original cell's byte index and GS origin, immutable state, short/invalid inputs and the true cross-region example. Independent verification passed 64 static ELF checks and 1,775 original-package checks, with an identical aggregate digest. Test output and raw build logs stay under runtime; committed instruction headings use `<input>`.

Not run or claimed: original GS or its libraries, Lua execution, live world/entity creation, complete file-source resolution, pathfinding, player movement, dynamic Barrier overlays, original relative-motion queries, client/Unity integration, or gameplay acceptance. No `worlddb.bin`, its derivatives, old client grid or native NavMesh data was used.
