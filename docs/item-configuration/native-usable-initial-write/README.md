# Usable genre1: initial-write construction metadata, not gameplay capability

`SourceNativeItemUsableInitialWriteConfiguration` is a separate, additive source-evidence API for **477 genre1 rows** of `settings/item/usable.txt`, limited to physical columns **16, 17, 18 and 28**. It deliberately does **not** assign units, resolve/enable the 58 authored effect symbols, change a consumable profile or grant/equip/use an item. `LaterFinalState` remains **Unknown**. No shared query or existing consumer is edited.

## Exact table/domain

Source GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`:

- 115,583 bytes, GB18030, **CRLF with final CRLF**, 481 physical rows including header, 30 columns.
- SHA256 `3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7`.
- Git blob `55597aab9f4d748a925bdc056cccb6c22c6d3dcb`.
- Canonical expanded corpus SHA256 `a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7`.

All 480 data rows retain their exact owned native declaration objects. Only 477 with parsed/canonical/stored genre exactly 1 are projected. The three **excluded genre2 declarations** remain available separately and are never mapped through genre1 logic:

| Physical line | Tuple |
|---|---|
| 462 | 2 / 0 / 417 |
| 463 | 2 / 0 / 418 |
| 464 | 2 / 0 / 419 |

Genre1 detail counts: 0:275, 1:42, 2:16, 3:29, 5:108, 6:1, 7:6. This is not a table-label inference. Initializer call `0x78a0cc` and literal `0x13eeef5` authenticate the common-loader path. Source identity is reused from the exact native-key owner and independently reconstructed with explicit CRLF; opposite-LF length/hash are recorded and the wrong format is rejected, never normalized.

Canonical keys are unchanged. The existing 30,216 native declarations (30,132 canonical + 84 native-only), 127 unsupported declarations and their prelude evidence remain unchanged. Restriction coverage remains **18,021 partial / 20,318 unsupported** of 38,339 descriptors: construction metadata is not newly enabled equipment restriction semantics.

## Native evidence and exact arithmetic

Data-only ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Complete initializer/loader/constructor FDEs and relevant helper bodies are pinned in `USABLE_INITIAL_WRITE_PINS.json`; three disassembly files omit misleading nearest-symbol labels. Existing factory/getter/vtable/template-copy/initial-constructor closure is byte-reverified. Original code, parser, RNG and Lua are never executed.

The loader's genre1 branch at `0x78b20a..0x78b23e` performs separate effect-symbol/property reads; its `0x78b4ba` jump reaches the common metadata producer at `0x78b87f`. The effect resolver's output targets other template fields; its symbols and execution are not modeled here. The concrete integer getter is vtable +50h -> `0xf5afd8`, using default 0. This deliberately bounded textual domain is blank/default-zero or canonical signed ASCII Int32, not a generic `atoi` implementation. Missing/noncanonical/overflow text is unsupported, not defaulted.

| Column | Getter call | Template DWORD | Arithmetic before storage | Initial constructor copies |
|---|---|---|---|---|
| 16 | `0x78b8bc` | +D4 | `shl eax,3; add eax,edx; add eax,eax` = **wrap32 ×18**, store `0x78b8d8` | 32 bits to +204 (`0x77b8a1`), +228 (`0x77b92c`), +70 (`0x77b99e`) |
| 17 | `0x78b91b` | +D8 | **wrap32 −1** at `0x78b923`; constructor **wrap32 +1** at `0x77b9a4` | low16 to +90 at `0x77b9b0` |
| 18 | `0x78b9dd` | +DC | identity Int32; selected only by genre1 branch `0x78b995` | low16 to +84 at `0x77b9c3`, then conditional stores below |
| 28 | `0x78bdf3` | +F0 | identity Int32 | low16 to +9C at `0x77ba18` |

All arithmetic uses explicit unchecked 32-bit wrap where the native instructions require it; narrowing keeps low16 bits rather than saturating, validating ranges or inventing a signed gameplay interpretation. Column17's two arithmetic stages are retained separately even though their composition restores the getter value modulo 2³². The 18 multiplier is just an observed integer transformation: **no seconds, ticks, frames, milliseconds or other unit is assigned**.

The selected producer-tail audit scans every getter destination and direct template write from `0x78b87f` through loader return. Only the four listed getter calls and two arithmetic stores overlap these template fields. Later common loader operations do not overwrite them. Existing 0x114-byte staging/lookup/local-copy evidence is reverified, without claiming insertion success or a duplicate winner.

The constructor selects genre1 from its **original genre argument** at `0x77b237..0x77b240`; the view explicitly conditions on that argument being 1 and this declaration's template being selected. Its complete genre1 block is `0x77b848..0x77ba24`, ending in a direct jump to the return epilogue `0x77c0c2`. The preceding flag setter `0x74cee6` writes only item+624. The common prelude helper `0x783a40` writes item+630; `0xf5680b` only reads the template+58 string and writes stack locals; optional `0xf628c6` touches its fixed RNG global and stack, not the local template. These bodies are pinned solely for static dataflow, with no RNG execution, replay, ownership or state-restoration claim. Earlier name/hash/reset and template-copy helpers are reverified from the prior initial-write closure.

### Column18 conditional stores: signedness and absence matter

After low16 is stored at +84:

1. `test ax,ax` / `je` at `0x77b9d8..0x77b9db`: **nonzero low16** reaches byte constant 1 at +221 (`0x77b9e4`).
2. `test ax,ax` / signed `jle` at `0x77b9f9..0x77b9fc`: **signed16 > 0** reaches byte constant 1 at +1FD (`0x77ba05`).

These are tests of the narrowed word, not the authored Int32 or an unsigned-positive test. Authored -1 becomes FFFF: the first store is reached, the second is not. Values narrowing to zero skip both; the second signed predicate is not reached, explicitly recorded as `PredicateReached=false` (114 source rows). A skipped store is represented as `BranchTaken=false, WrittenBits=null`, **not a zero write and not an assertion about final state**. Unsupported values yield unknown/null branch outcomes. The native constant 1 is clearly distinct from the authored column18 value.

Other constructor constants/effect-property copies in this block are outside the four-column projection. Initial-write means initial source-derived stores after earlier initialization, not first-ever memory writes or a whole object simulation. Although this selected constructor block directly returns, runtime behavior after construction is outside this adapter; `LaterFinalState` stays Unknown.

## Source observations

| Column | Blank/default-zero | Canonical authored Int32 | Observed domain |
|---|---:|---:|---|
| 16 | 194 | 283 | 1..1800 when authored; largest template result 32400 |
| 17 | 177 | 300 | authored 1; blank stays distinct from authored zero/one |
| 18 | 114 | 363 | 348 authored −1; 15 authored +1 |
| 28 | 214 | 263 | authored 18..5400; no units assigned |

Column18 reaches 363 nonzero conditional stores and 15 signed-positive conditional stores. All 477 independent Python row projections are published as a deterministic compressed JSON artifact and compared to the compiled API by an ordered digest. The 58 raw effect symbols remain unresolved/unenabled.

## API / ownership / unchanged consumers

`Current.Declarations` and `Current.SourceTable` retain exact native owner references. `Rows` contains only the 477 supported declarations in physical order; `ExcludedGenre2Declarations` contains the original three other rows. `ForDeclaration` rejects foreign/copied/excluded records. Parsed/stored lookup methods preserve every in-domain duplicate, never select a native winner or use a cross-family fallback. Raw configuration remains accessible through each original declaration; fields preserve raw, strict parsed, getter/default, template, constructor intermediate, widths, instruction addresses and stored bits separately.

The **five existing `ConfiguredConsumableCatalog` selections are unchanged**: two `static-immediate-percent-consumable-v1` profiles and three `new-zero-duration-immediate-percent-no-state-v1` profiles. The latter's blank authored column17 is not rewritten to source value 1. Selected tuples remain 1/0/32, 1/0/422, 1/0/43, 1/0/46 and 1/0/49. `VerifySources` is run as a pure configuration consumer against the canonical corpus; its exact definitions, source cells, profile strings and selection identity are compared with an independently compiled pre-change Host snapshot. No consumable-use action runs and no selection is broadened to the other 472 metadata rows.

The same snapshot checks all old restriction, native-declaration, prelude and base-scalar evidence outputs for shape/value parity. Focused fixtures cover signed Int32 extrema, multiply/subtract/add wrap, low16 truncation, signed16 conditional branches, missing/noncanonical/overflow strings, owner rejection, excluded genre2 rows and wrong line endings. This is compilation plus necessary configuration integrity, not broad gameplay regression.

Reproduce from repository root:

```sh
python tools/source-item-usable-initial-write-check/pin_source.py . /path/to/data-only-derived-ELF /tmp/usable-pins
dotnet build tools/source-item-usable-initial-write-check/SourceItemUsableInitialWrite.Check.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-item-usable-initial-write-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll \
  /tmp/usable-pins/USABLE_INITIAL_WRITE_PINS.json \
  docs/item-configuration/native-usable-initial-write/stable-output-baseline.json
```
