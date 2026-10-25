# Ornament: distinct native branch, partial restriction evidence

This adds only `settings/item/ornament.txt`, genre0/detail119..121, to the
authenticated source restriction query. `RecoveredOrnamentSubset` is appended
at enum value10; the previous six families and all earlier enum values remain
unchanged. It does not grant, equip, mount, consume or admit an item, modify a
save, or claim full native CanEquip.

## Source and meaningful coverage

Original revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.
Source table:202112 bytes,1060 physical rows including header/non-descriptor
row,30 columns,1058 numeric descriptors:

| Detail | Source descriptors |
|---|---:|
|119|286|
|120|498|
|121|274|

SHA256 `7ec3832551d47282cc68db876f8622021fc48bce18435d109f621b819f5a0570`;
Git blob `8dd3305bee736c4bb8caf464c366d5798e6d12e4`.
1004 rows have explicit sex/body cells;54 have both empty. The3174 restriction
cells comprise2008 canonical integers and1166 empty cells; route is empty in
all1058 rows. Numeric source rows were already present in the canonical corpus;
this supplies previously missing typed field evidence, not a new alias or item
capability. Readable source bytes do not establish original load success.

## Native producer and consumer

`ORNAMENT_PINS.json` binds the entire verified data-only ELF, three complete FDEs,
six relevant instruction windows and the reused getter/copy evidence. ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
No original binary or Lua was executed; readelf/objdump only interpret its bytes.

1. The initializer passes exact literal `\settings\item\ornament.txt` at
   VA0x13ef0df through call0x78a235 to0x78a288. The relative call target and
   literal bytes were reverified.
2. Earlier genre/detail branches exclude the unrelated book, genre2 and
   detail113..116 routes. At0x78b0ec..0x78b119, the loader explicitly selects
   genre0 and unsigned detail119..121. This is **not** the ordinary/horse branch.
3. Its column8 packed-value handling writes template+b8, outside this evidence
   subset. At0x78b178..0x78b20a, integer columns16/17 write template+d4/+d8
   with supplied default0;0x78b1fc subtracts1 from body. Unlike the genre1 path,
   no sex scaling is performed. The branch jumps to0x78ba39, rejoins the common
   continuation and reaches the column28 route read at0x78bdb6..0x78bdf5,
   default0 into template+f0. Intermediate reads/lookups write other fields.
4. The existing0x114-byte payload-copy adapters retain these fields. In
   constructor0x77aea6, genre0 passes the107/112 and113..117 alternatives.
   Tests0x77b50e..0x77b528 select119..121. The **distinct** stores at
   0x77b54e..0x77b587 narrow sex/body/route to low16 at item+8e/+90/+9c.
   This is not the ordinary constructor block0x77b66d. Subsequent100 constants
   in this branch are other fields, not permission or a restriction replacement.

Thus the same bounded three-field adapter is reused because its complete
input-to-stored-field mapping is identical, not merely because table headers
look familiar. `CLOSURE_PINS.json` getter/default/copy spans were rehashed against
the ELF. Existing `SourceRestrictionInteger` rules remain unchanged: raw empty
versus zero/space stays observable; body decrement precedes signed16 narrowing.
Detail8/10-specific sex gates do not apply to119..121. This observation does not
remove any other CanEquip, faction/script, actor-identity or transaction gate.

## Repeatable bounded verification

`ornament-row-projections.v1.json.gz` retains all1058 source-row hashes/raw
restriction cells/expected native fields. Its compressed and expanded sizes and
SHA256 values are in `ORNAMENT_PINS.json`. The gzip is deterministic and keeps
publication files bounded in size; it is evidence, not an executable resource.

The checker uses the real embedded canonical loader and production restriction
query, verifies full table bytes and all3174 fields, and checks all38339 canonical
descriptors for unintended family expansion. `StableFamilySnapshot.cs` is also
compiled unchanged against the preceding verified Host to hash all prior
six-family raw/numeric/typed outputs; the candidate must match that baseline.
The source-only snapshot has no equip predicate or mutable inventory callback.

```sh
dotnet build tools/source-ornament-restriction-check/SourceOrnamentRestriction.Check.csproj -c Release -m:1
dotnet tools/source-ornament-restriction-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tools/source-ornament-restriction-check/pin_source.py . /path/to/verified-derived.data /tmp/ornament-pins
```

Host entry points, BusinessStore, original executables, Lua, equip predicates,
RNG, gameplay and full regressions are not run. Results are configuration/evidence
coverage only; full CanEquip, mounted-state, actor/save compatibility and native
runtime admission remain unproven and disabled for this query.

Recorded results: actual Host and final checker Release builds passed with0
warnings/errors;654 Host PDB source documents matched compiled bytes. The checker
passed93,621 assertions and retained the exact prior six-family15451-row evidence
digest `d9bff63616b2d7ec5b138260ba4b0837fe2c6ade8e6743ca5b16c64cae0d3189`.
There are now16509 partial source views and21830 unsupported table-family views;
the total38339 canonical descriptors is unchanged. See
`ornament-configuration-check-result.json` and
`ornament-stable-family-baseline.json` for scope and provenance.
