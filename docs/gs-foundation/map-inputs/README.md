# Original GS map/region inputs: a read-only descriptor slice

This slice traces original GS map selection, `.wor` region bounds and fixed-NPC
binary records, then parses those inputs without creating a map world or an NPC.
No original GS executable, Lua script, Godot process, Unity mapping, `worlddb.bin`
or derived worlddb input is used. Raw resource bytes come from the pinned GS
`maps_s.pak`; existing KAPK and byte-oriented configuration readers are unchanged.

## Verified result and exact scope

- Build: **0 warnings, 0 errors**
- **18 test categories, 412 assertions** pass, including all supplied map-100
  candidate paths and the fixed record bytes
- GS map ID **100** resolves through `map_list.ini` to original GBK bytes for
  `江南区\泉州`; `.wor` has `rect=76,85,105,102`
- Inclusive rectangle: **30 × 18 = 540** region candidates
- **301 ReadableRegionMember**, **239 AbsentRegionMember**, **637,202 bytes** of
  readable region data, all with six directory descriptors
- The third section contains **38 fixed NPC records across 36 regions**
- Candidate/member digest and the concatenated raw-record/script digest match an
  independent Python scan of the original package
- The fixed `settings_s.pak` and `maps_s.pak` directories share **0 member IDs**;
  this specific earlier supported package does not override any map candidate

The 38 records are **not all NPCs in the map**: separate random-NPC and dynamic
script creation paths exist, including previously audited Addsh/Addtj. Script
references, template resolution, actual script validation and NPC creation are
not performed. Package bytes do not establish the effective deployed value if
a higher-priority loose file exists. The complete mounted-input boundary is in
the preceding [filesystem report](../filesystem/README.md).

## Primary source identities

GS source pin: `5988037fa7f800370581c30c23d3b12a37655a9c`.
Original `maps_s.pak`: Git blob `ef81bca6a2989c585b2456036b11f3bec0ad2337`,
27,162,910 bytes, SHA256
`97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`.

| Queried original byte path | Member ID | Bytes | SHA256 |
| --- | --- | ---: | --- |
| `\maps\map_list.ini` | `27e6088c` | 46,414 | `53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495` |
| `\maps\worldset_1.ini` | `43570256` | 1,853 | `908f55002b3912370c8e4d942ce46443bd94a957942e8fdfbfda756297a3d552` |
| `\maps\江南区\泉州.wor` | `ef51e1bc` | 113 | `565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3` |

Each of the 540 candidate paths is generated from the traced filename format and
rectangle, then hashed and queried. The package directory itself contains IDs,
not names; this does not recover names for all 56,068 map-package entries.
`quanzhou-regions.json` records every candidate's raw path hex, ID, status and
each present member's SHA256/length/section bounds. `quanzhou-fixed-npcs.json`
records all 38 source records with their source path/ID/SHA, file byte offset,
exact 80-byte record hex and exact script payload hex. These JSON files are
forensic test reports, not runtime replacement configuration or spawn caches.

## Selection: ServerCount and ServerIndex have different roles

The original `0x6e7430` chain opens map_list and servercfg. At
`0x6e7608..0x6e7619`, `[Server]/ServerCount` is read with default 1 into object
offset `+0x2cc8`. The source requires **1..16** (`0x6e76a3..0x6e76bd`). At
`0x6e76d0..0x6e76ec` that same **ServerCount** formats
`\maps\worldset_%d.ini`. It is not a ServerIndex suffix.

`[Server]/ServerIndex` is separately read into up to 16 integer slots, and the
first slot is forced to 1 if nonpositive (`0x6e767a..0x6e769c`). For each key in
`[WorldList]`, the source reads up to ServerCount assigned-server values and
checks them against the effective ServerIndex slots (`0x6e77c7..0x6e785d`).
Matching keys must begin `World_`, and the suffix is passed to `atoi` as the map
ID (`0x6e7863..0x6e78cc`). Duplicate assignment matches are not silently deduped.

The new API describes a **caller-selected map ID** with explicitly supplied
ServerCount and already-effective selected server indices. It does not enumerate
all original INI keys, apply startup defaults, load servercfg, create duplicate
world instances or replace `KSubWorldSet` lifecycle behavior. Tests explicitly
supply count 1 and selected index `[1]`; they do not claim to have determined
the effective deployment's server configuration.

## Rectangle units, ordering and paths

`0x6da64f` gets `List[decimal map ID]` into an 80-byte map-stem buffer;
`0x6da6c5` formats `\maps\%s.wor`. `0x6da855` calls the `KIniFile` slot +0x80
for four values from `MAIN/rect`.

At `0x6da871..0x6da8a0`, dimensions are right-left+1 and bottom-top+1, then
multiplied. Thus both endpoints are included. The `.wor` values are **region
indices**, not cell coordinates and not Unity world coordinates. The original
region initializer `0x6cde00` records origins as `regionX << 9` and
`regionY << 10`; a region spans **512 original GS X-units × 1024 original GS
Y-units**. The position converter `0x6d9ade` divides X by 512 and Y by 1024 with
signed truncation toward zero. No physical metre/pixel interpretation is added.

The map loop `0x6dac61..0x6dad13` enumerates Y outside/X inside. Current path is
set to `\maps\<stem>`; `0xf55fa3` normalizes it and appends a separator.
`0x6cdf86..0x6cdfd8` formats `\%sv_%03d` using Y, then `%s\%03d_%s` using X
and `Region_S.dat`. The minimum-three-digit convention is not a maximum width.
The resulting example is:

`\maps\江南区\泉州\v_087\090_Region_S.dat`

## Region directory and absent members

For present files of at most **51 bytes**, the original loader takes its short
file branch (`0x6ce038`, compare `0x33`) and clears the first region-data buffer.
It is distinct from the absence of an archive member. At 52 bytes or more, the
loader reads a uint32 section count and six `(uint32 relativeOffset, uint32
length)` pairs. For count > 6 it skips the remaining descriptor pairs. The
payload base is **4 + 8 × count** (`0x6ce109..0x6ce118`), and section offsets are
relative to that base, not to the file beginning. The first four consumers are
visible in `0x6ce131..0x6ce264`; fixed NPCs use descriptor **index 2**.

The new descriptor retains all bounded section offsets/lengths and raw bytes.
It does not claim to decode collision or object section semantics. Its safe
subset requires count 6..64, non-overlapping in-file sections, and a complete
NPC subsection. Other actual format revisions may be rejected explicitly.

An original region open failure at `0x6ce277` invokes the first two region-data
initializers with null/zero. `0x6ce2a9` still returns 1. The outer map loop does
not check the result before continuing. Therefore the 239 absent candidates
are labeled **AbsentRegionMember**, not corrupt files, mandatory missing assets
or proof that map initialization failed. This read-only stage records absence;
it does not generate artificial empty region data.

## Fixed NPC record layout and field consumption

`0x6ce4aa` requires a 12-byte subsection header. Its first int32 is the record
count; the other two uint32 values remain raw. Each record is 80 bytes followed
immediately by its declared script payload:

| Record offset | Field supported by direct evidence |
| ---: | --- |
| 0..31 | Raw template-key C-string field; passed to the template-ID lookup by `0x4ca89d..0x4ca8d2` |
| 32..63 | Raw display-name C-string field; consumed at `0x4ca951..0x4ca969` |
| 64..67 | int32 GS position X |
| 68..71 | int32 GS position Y |
| 72..73 | Raw uint16, unnamed; all 38 observed values are 0 |
| 74..75 | Raw uint16, unnamed; all 38 observed values are 3 |
| 76..77 | Raw uint16, unnamed; all 38 observed values are 1 |
| 78..79 | uint16 script payload byte length, original buffer limit 127 |
| 80 onward | Exact script payload; it may already include a terminating NUL |

Coordinates are loaded by `0x4ca891/0x4ca899`, forwarded at `0x4ca8c7/0x4ca8ca`
to `0x4cb242`, then to the region/cell converter `0x6d9ade`. This proves their
GS coordinate role without reverse-inferring from `npc_search.ini`. Every one
of the 38 position pairs maps to the named containing region by that source
division rule.

Before AddNpc, the region loader invokes a name helper at `0x6ce5fc`; the
descriptor preserves the record **before any such runtime transformation**.
The original loader also checks the script through `0x6ce5b0` and clears its
path on failure. This stage neither validates script existence through all
sources nor clears or executes references. Payload bytes and logical pre-NUL
path bytes are separately exposed.

Two concrete original records, now supported by region bytes:

| Source region / member ID | Raw template / display name | Original GS X,Y | Script path |
| --- | --- | --- | --- |
| v_087/090 / `1af19cd8` | 谪臣 / 野叟 | 46325, 89585 | `\script\江南区\泉州\npc\野叟.lua` |
| v_093/086 / `536e7b53` | 中原武器店老板 / 武器店老板 | 44358, 96076 | `\script\江南区\泉州\npc\武器店老板.lua` |

These are no longer inferred from locator labels. They still do not bind any
Unity model, establish runtime NPC success or resolve quest behavior. GBK text
in reports is an explicitly labeled review rendering; raw hex remains primary.

## Parser API, naming and guard differences

Production namespace: `Jianxia2.Server.GS.Maps`. Types use `Recovered_` prefixes
and do not collide with the existing lifecycle `KSubWorldSet`. That class name
has a real symbol; no missing map/region method name is invented from nearby
objdump destructor annotations. The module uses the already proved `KIniFile`
class for section/key byte retrieval and does not alter its implementation.

`DescribeMap` accepts caller-supplied plain map_list/worldset/wor bytes and yields
map stem, inclusive rectangle, assignment observations and generated query
paths. `ParseRegion(ReadOnlySpan<byte>)` yields raw section and fixed-record
descriptors. Data is copied defensively; returned byte arrays are fresh, and
collections expose immutable values/read-only wrappers. No parser opens files,
queries a network, creates entities or executes scripts.

The comma-decimal helper is a deliberately **defined safe subset**, not a new
full KIni getter: the original rect getter `0xf58ba6` uses comma splitting and
`atol`; the WorldList getter `0xf58aae` uses numeric helpers. The new helper
accepts signed decimal integers with ASCII edge whitespace and consumes at most
the requested count. It rejects junk, empty fields and signed-int32 overflow.
Four initialized rect values are required; original uninitialized-tail behavior
from too few values is not reproduced.

Other NEW guard limits: 100,000 region candidates; 8 MiB present region file;
65,536 fixed records per file; rect indices 0..65535; nonempty bounded safe map
stem; exact NPC subsection consumption; bounded/NUL-terminated 32-byte key and
name fields. Script length >127 is rejected rather than reproducing the original
unsafe stream-position behavior. Unknown section contents and uint16 fields
remain raw. No record fields are assigned level, direction, camp or model
semantics merely because their current values look plausible.

## Reproduce

From repository root with the original maps/settings packages together in
`$GS_PAK_INPUTS`:

```sh
dotnet build tests/GsFoundation.Maps/Recovered.GsMaps.Tests.csproj \
  -m:1 -p:UseSharedCompilation=false
dotnet runtime/gs-foundation/maps/bin/tests/Debug/net8.0/Recovered.GsMaps.Tests.dll \
  "$GS_PAK_INPUTS/maps_s.pak" docs/gs-foundation/map-inputs/evidence
python3 docs/gs-foundation/map-inputs/verify_evidence.py \
  --elf "$GS_DECODER_VERIFIED_ELF" --maps "$GS_PAK_INPUTS/maps_s.pak" \
  --pak-reader docs/gs-foundation/pak/gs_pak.py
sha256sum -c docs/gs-foundation/map-inputs/SHA256SUMS
```

The verifier checks the frozen Python reader's own SHA before importing it,
verifies 14 ELF code ranges/16 strings, then independently checks all 540 path
hashes, 301 member identities and all 38 raw NPC source-byte witnesses. The
candidate digest is SHA256 over `(LE int32 X, LE int32 Y, LE uint32 file ID,
one-byte presence)` and, for present members, `SHA256(original member bytes)`
in source Y-major order. The NPC digest concatenates raw80+script in that same
region order and per-section record order.

Build outputs are set before SDK imports and remain under
`runtime/gs-foundation/maps/{obj,bin}/{module,tests}`; tests are outside the server
tree. Staging only overrides project-reference paths to byte-identical prior
staging dependencies. The default repository references require no relocation.
The frozen whitelist is this stage's `SHA256SUMS` plus the manifest itself.
