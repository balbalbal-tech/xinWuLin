# Common-loader base scalars: constructor INITIAL-write source evidence

This is a **domain-neutral, conditional source projection**, not final native valuation, item availability or gameplay policy. `SourceNativeItemBaseScalarInitialWriteConfiguration` adds a separate view over the existing native declaration owner. No old query shape, source key, selection, grant, equip, save or admission is changed. Later family-helper overwrite closure remains **unproven**, exposed as `Unknown` on every row.

## Fixed coverage and identities

29 exact common-loader tables, 30,343 data rows:

- **30,216 initial-write projections**: **30,132 canonical declarations + 84 native-only declarations**. Native-only rows remain canonical-key-null (cape 17, foot 14, badge 17, activity_item 36).
- **127 unsupported key declarations**, retained by reference and in order, with no scalar projection. Their existing conditional prelude evidence is unchanged: 123 empty-name skips and 4 empty-Genre skips. A getter default is not a successful key declaration.
- Canonical corpus remains 38,339 descriptors / 195 tables. Restrictions remain 18,021 partial views and 20,318 unsupported. This field coverage is **not** additional equipment restriction coverage.

Source GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`; canonical expanded SHA256 `a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7`. All source bytes, Git blobs, physical lines, raw cells, initializer calls and native declaration identities are inherited from `SourceNativeItemTemplateKeyConfiguration` and independently rechecked by `pin_source.py`. Exact per-table pins and projection digests are in `BASE_SCALAR_INITIAL_WRITE_PINS.json`.

Line endings are identities, not a parsing convenience: 28 CRLF tables and only `left_pearl.txt` LF, all with final line ending. The independent audit reconstructs each exact byte stream without normalization and records the opposite-line-ending byte count/hash. The checker rejects the wrong choice for every table and rejects unsupported enum values. No shared reader was edited.

## Static producer and initial-write path

Data-only ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original code, RNG, native parser or Lua is executed. Complete FDEs, address windows and disassembly are supplied; misleading nearest-symbol labels are removed.

| Physical column | Producer | Template DWORD | Constructor initial source-derived store |
|---|---|---|---|
| 5 | `0x78a47f..0x78a4be`, getter call `0x78a4bc`, supplied default 0 | +`0xAC` | `0x77afdd..0x77aff3`, item +`0x4CC`, **16 bits** |
| 6 | `0x78a4be..0x78a4fd`, getter call `0x78a4fb`, supplied default 0 | +`0xA8` | `0x77b022..0x77b035`, item +`0x4D0`, **32 bits** |

These producers are before genre/detail branches. The fixed initializer `0x78a040..0x78a288` has 29 calls to the complete common loader `0x78a288..0x78c11d`; `surface.txt` is deliberately excluded because it uses a different payload/loader. All 30 original call instructions and path literals are reverified, not inferred from table labels.

The concrete integer getter is vtable +`0x50` -> `0xf5afd8`, authenticated through the existing factory/vtable/cell-getter closure. For the observed bounded domain, a populated canonical signed decimal produces its Int32; empty cells write the caller's zero. Unlike key prelude calls, these two scalar caller sites do not test the getter return status. Missing columns and noncanonical numeric text are **unsupported**, not silently treated as zero. No generic `atoi` emulation is added.

The loader audit records **all 81 virtual getter destinations and maximum write widths**, plus direct template stores throughout the complete FDE. Only the two identified getters overlap template bytes +A8..+AF. The later string writes are bounded: +20 length 20h and +58 length 50h (ending before +A8). Other string/effect/dictionary calls receive a separate scratch buffer; manager-registration calls receive scalar values and manager pointers, not this template. The later +A8 read at `0x78bf30` derives **another** field +E0 at `0x78bf50`; it does not overwrite +A8. That derived field is outside this adapter.

Staging copies `0x792988` / `0x792a30` copy the 0x114-byte payload unchanged; constructor lookup `0x78c5c2` and local copy `0x77aef7..0x77af23` are reverified. This is conditional on this declaration's template being selected. Native map insertion success, duplicate precedence, transformation/load state and winner are **not** simulated or resolved.

The constructor's local template starts at rbp-140h; offsets AC/A8 are rbp-94h/-98h. Before the source-derived initial writes, reset/key/time routines receive the item pointer, not this local template. `0x74cfd6` receives the template only as name source (bounded `strncpy`); its special genre1/detail6 name branch uses a distinct local buffer. Between the two initial stores, `0x4b306a` reads template+20 as source, copies to its own buffer before case folding and does not write the template scalar cells. These relevant complete helper bodies are pinned. No whole runtime-state or arbitrary aliasing model is claimed.

**“Initial-write” means initial source-derived scalar writes after reset.** There are earlier zero stores at `0x74ae5b` and `0x74ae68`; the adapter does not mislabel the source-derived writes as first-ever memory writes. The constructor's later genre/family branches are retained in the disassembly for context but not certified as preserving these scalar values. Do not use this view as final native price/weight, merchant valuation or admission evidence.

## Data contract and composition

- `Current.Declarations` is the exact native declaration configuration owner; table/row objects retain their original references and raw `JsonElement`.
- `ForDeclaration(row)` accepts only an object owned by that exact configuration. Structurally equal copied records and declarations from another load are rejected.
- `FindParsedDeclarations` and `FindStoredDeclarations` preserve **all** duplicates in original initializer/physical-line order. Neither synthesizes canonical identities nor selects a winner.
- `Column5` / `Column6` retain raw text; strict parsed Int32 (null for blank); getter/default Int32; template Int32 and width; item offset; initial stored width and unsigned bits. Low-16 truncation is explicit, not clamp or signed gameplay interpretation. Column6 is not accidentally narrowed.
- Unknown key rows have null fields and remain unsupported; raw source cells remain on `Declaration.RawConfiguration`.
- Every row names the exact-byte/load/selection precondition and retains unknown later-helper preservation. All runtime-enabled flags remain false.

Observed source cells: column5 has 837 blanks + 29,379 canonical integers, range 0..500; column6 has 13,764 blanks + 16,452 canonical integers, range 0..45,000,000. **58 column6 values exceed signed Int16** and retain their 32-bit initial-write bits.

Task/source-query consumers can compose this standalone evidence later using their exact existing native declaration objects. No shared/unified query is edited here. Production grant/equip/consumable readers are unchanged.

## Bounded verification

`configuration-check-result.json` records the actual compiled checker result. Every data row is compared to independent Python table/all-row digests. Focused fixtures cover blanks versus authored zero, signed extrema and low16/full32 stores, missing/noncanonical/overflow text, foreign declaration ownership, duplicate query order, missing keys and wrong line endings. The unchanged snapshot helper is compiled against both pre-change and candidate Hosts to compare all 18,021 old family raw/numeric/typed/serialized outputs, all 30,343 native declarations and all 127 conditional-prelude outputs.

Reproduce from a full repository root:

```sh
python tools/source-item-base-scalar-initial-write-check/pin_source.py . /path/to/data-only-derived-ELF /tmp/base-scalar-pins
dotnet build tools/source-item-base-scalar-initial-write-check/SourceItemBaseScalarInitialWrite.Check.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-item-base-scalar-initial-write-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll \
  /tmp/base-scalar-pins/BASE_SCALAR_INITIAL_WRITE_PINS.json \
  docs/item-configuration/native-base-scalar-initial-write/stable-output-baseline.json
```

Only compilation and necessary source-configuration integrity checks are performed, not broad regression or gameplay tests.
