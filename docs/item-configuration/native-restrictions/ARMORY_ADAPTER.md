# Armory: two source producer branches, one restriction constructor

This adds only `settings/item/armory.txt`, genre 0 / details 113..117, to the
authenticated, pure source restriction query. `RecoveredArmorySubset` is appended
at ordinal 11. The previous seven families and all previous ordinals are unchanged.
It is not a grant, equip, mount, save or native runtime-admission change.

## Why this is an equipment configuration gap

The inventory in `armory-remaining-family-inventory.json` accounts for all 21,830
previously unsupported canonical descriptors, grouped by exact table and genre /
detail. The denominator is 38,339 canonical numeric descriptors, not all physical
rows or all original templates. It does not label every unsupported row equipment.

The native CanEquip default-position call at 0x763f5d..0x763fa3 reads genre and
detail through 0x74cf50 and 0x74cf86, then calls resolver 0x762704. For genre 0,
this resolver scans 36 signed-short entries. The ELF relocation at GOT 0x1e896c0
is `g_nItemEquipMap` at 0x1e96400; its 72 bytes hash to
`5baebd7f923a35ebc7affedd0878b98e91a0ca0df12b5bbbddb1826b529f2848`.
Details 113/114/115/116/117 map to slots 25/26/27/24/28 respectively. This is
direct source evidence of equipment classification, **not live equip approval**.
No predicate or resolver was executed.

Other slot-classified source families remain separate work, notably book,
left_pearl and gang_tokens. The surface table is a separate 17-column appearance
loader, not another instance of this 30-column template mapping. Rows absent from
the default slot map are not automatically classified as consumables: special
placement paths and gates have not all been recovered.

## Exact source and field coverage

Original revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.
The source table has 58,937 bytes, 345 physical rows including header and four
non-descriptor rows, 30 columns and 340 numeric descriptors:

| Detail | Descriptors | Native producer | Explicit route rows |
|---|---:|---|---:|
|113|69|Dedicated armory branch|44|
|114|69|Dedicated armory branch|44|
|115|69|Dedicated armory branch|44|
|116|69|Dedicated armory branch|44|
|117|64|Generic branch|44|

SHA256: `5244f6d4b99fb97a3b73d5bf7c2dd40e2e0c714f6ab964f314f1f1a578fe86cc`.
Git blob: `f141d65e3d94744287d87fa379bc9f34fffce81c`.
All 680 sex/body cells are empty; 220 route cells are canonical integers and
120 are empty. Thus 1,020 restriction cells comprise 800 empty / 220 integer
cells. These meaningful route requirements were previously only raw data.
Each source row and the reconstructed whole GB18030/CRLF table are authenticated.
Readable bytes and numeric descriptors do not prove original table-load success,
map insertion, selected lookup winner, or runtime-enabled equipment.

## Exact native producer / constructor chain

`ARMORY_PINS.json` and `armory-disassembly.txt` bind the hash-verified data-only
ELF `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
Six complete FDEs, selected instruction windows, the slot-map relocation and the
existing getter/copy closure were checked. The original executable was not run.

1. Initializer literal `\settings\item\armory.txt` is at 0x13ef0fb; relative
   call 0x78a248 targets the common loader 0x78a288.
2. **Details 113..116, 276 rows:** 0x78af31..0x78af5e selects genre 0 and
   unsigned detail strictly above 112, at most 116. At 0x78b05a..0x78b0ec,
   integer columns 16 and 17 use default 0 and write template+d4 / +d8.
   Body is decremented at 0x78b0de. The jump at 0x78b0e7 reaches 0x78ba39.
3. **Detail 117, 64 rows:** it fails the armory upper bound, the ornament
   119..121 branch, the genre-2 branches and the left-pearl detail-122 branch.
   It reaches generic 0x78b627, then 0x78b87f. Column 16 writes +d4 with
   default 0; the genre-1 sex scaling is bypassed because genre is 0. Column 17
   writes +d8 with default 0 and is decremented at 0x78b923. These are separately
   traced producers, not a claim that 117 uses the dedicated armory loader.
4. Both paths reach the common column-28 route getter at 0x78bdb6..0x78bdf5,
   default 0 into template+f0. No intervening write replaces these three fields.
   Existing 0x114-byte payload-copy adapters preserve them.
5. Constructor 0x77aea6 selects genre 0 / details 113..117 at
   0x77b3d5..0x77b3ef. Its separate stores at 0x77b435..0x77b46e copy the
   low 16 bits of template+d4 / +d8 / +f0 into item+8e / +90 / +9c. This is
   neither the ordinary nor the ornament constructor block. The subsequent
   constant-100 fields and property copies do not replace the restrictions.

The strict numeric adapter is reused only because both proven producer paths
and this constructor have the same three-field mapping. Raw blank remains
observable; defaults are 0 / 0 / 0 before body decrement and signed-16 narrowing.
No numeric grammar, comparator semantics, or admission policy was changed.

### Important path difference outside the recovered subset

The dedicated 113..116 producer jumps directly to common continuation.
Detail 117 additionally reaches the column-18 nonempty faction-text producer
at 0x78b9e1..0x78ba30, which writes template+54. That distinction is deliberately
not flattened into the three-field evidence. Full faction/script/level/actor
requirements and native CanEquip behavior remain unproven. In particular,
zero restriction mismatches would not constitute permission to equip.

## Bounded verification

`armory-row-projections.v1.json.gz` contains all 340 raw row hashes, source tuples,
raw restriction cells, producer-branch labels and native field projections. Its
compressed and expanded hashes are pinned. The Python pinning tool independently
reconstructs source bytes and verifies all 1,020 fields.

The C# checker compiles against the real Host graph, reads only immutable source
configuration and checks all 38,339 descriptors for unintended expansion. It also
hashes every prior seven-family raw configuration, numeric reason/value, typed
field and completeness name/ordinal. The same snapshot code, independently
compiled against the preceding verified Host, produces the 16,509-row baseline:
`e19671e118d383dc3df8f280df723a73725699434e838e748251505a25ab44af`.
Five relevant compiled-source PDB hashes match the captured parent preimages.

```sh
dotnet build tools/source-armory-restriction-check/SourceArmoryRestriction.Check.csproj -c Release -m:1
dotnet tools/source-armory-restriction-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tools/source-armory-restriction-check/pin_source.py . /path/to/verified-derived.data /tmp/armory-pins
```

No Host entry point, BusinessStore, inventory mutation, equip predicate, original
GS/Lua execution, gameplay, RNG or full regression is invoked. This remains a
source-only partial evidence query, not an equipment enforcement integration.

Recorded checks: real Host graph Release build passed with 0 warnings / 0 errors;
658 Host PDB documents matched, 0 mismatches. The checker passed
82,133 pure assertions and all 340 independently pinned row comparisons.
The prior seven-family digest is unchanged. There are now 16,849 partial source
views and 21,490 unsupported table-family views; the canonical total stays 38,339.
See `armory-configuration-check-result.json` and the stable-family baseline.
