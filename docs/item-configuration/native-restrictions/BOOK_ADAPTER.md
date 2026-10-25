# Book: authored route plus constructor constants, not three source cells

This recovers one source-evidence family: `settings/item/book.txt`, genre 0 /
details 107 and 112. Both details share the proven loader and constructor branches.
`RecoveredBookSubset` is appended at ordinal 12; all previous ordinals are retained.
This is not an equip, book-learning, actor, script, save or grant implementation.

## Source corpus and equipment classification

Original revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.
Table: 81,040 bytes, 279 physical rows (header, 273 numeric descriptors, five
non-descriptor rows), 30 columns. Detail 107 has 246 descriptors; detail 112 has 27.

- SHA256: `f7208c755495b2018bebd0611b08ca8d26f7aa1adf070ea0bdeb6dc8865166bc`
- Git blob: `e91595b73ad6776a441ef4cc75519721f9fb21bb`
- Authored restriction cells: **273 route cells**, comprising 170 canonical
  integers and 103 empty cells. No authored sex or body cell is inferred.
- Constructor assignments: **546 constants** across 273 rows, sex 0 and body -1.
  These are not 546 additional source restriction cells.
- The original column 16/17 cells remain untouched: 383 contain semicolons,
  123 are other numeric strings and 40 are empty. 226 rows contain at least one
  semicolon quality cell. They are book quality / appendix data, not restrictions.

The default native equipment-position resolver 0x762704, called by CanEquip at
0x763f96, reads `g_nItemEquipMap`: GOT relocation 0x1e896c0 -> 0x1e96400.
The map places genre 0 detail 107 at slot 11 and detail 112 at slot 9. The map's
72-byte SHA256 is `5baebd7f923a35ebc7affedd0878b98e91a0ca0df12b5bbbddb1826b529f2848`.
This establishes a native equipment classification, not eligibility or approval.
No resolver, predicate, original binary or Lua was executed.

`book-remaining-family-inventory.json` accounts for all 21,490 previously
unsupported canonical descriptors against the unchanged 38,339-descriptor
denominator. It separates table/key counts from default slot classifications;
neither classification nor source readability proves loaded templates or live
equipment availability. Left-pearl and gang-token source families remain separate
work. Appearance and non-default-slot rows are not bulk-admitted by this change.

## Exact producer and constructor evidence

`BOOK_PINS.json` binds the complete data-only ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, seven complete
FDEs, selected byte windows, the slot-map relocation and previously established
getter/default/copy closure. `book-disassembly.txt` contains those bounded paths.

1. Initializer call 0x78a05a passes exact literal `\settings\item\book.txt`
   at 0x13eee62 into common loader 0x78a288.
2. Loader tests 0x78a591..0x78a5ba select genre 0 and either detail 107 or 112.
   The dedicated branch reads book data rather than the generic equipment
   integer-sex/body mapping. In particular, 0x78a94a..0x78aa08 reads columns
   16/17 through the string getter, then calls 0x4b3a3a and writes template+d4/+d8.
   Those family-dependent quality values are not interpreted by this adapter.
   At 0x78aa67 the branch jumps to common continuation 0x78ba39; it never executes
   the generic column-16/17 restriction reads or body decrement.
3. Common 0x78bdb6..0x78bdf5 calls the integer getter for column 28, supplied
   default 0, writing template+f0. The existing getter semantics distinguish
   empty/default from an explicit numeric zero in the typed raw evidence.
   The 0x114-byte payload copy preserves this route into constructor stack+f0.
4. Constructor 0x77aea6 selects genre 0, then detail 107 or 112 at
   0x77b2aa..0x77b2c0. Its book-specific processing is followed by **direct
   immediate writes**, not copies of template+d4/+d8: sex 0 at 0x77b38b into
   item+8e, and body 0xffff at 0x77b39b into item+90. There is no body decrement
   to reconstruct for this family. Signed stored body is -1.
5. At 0x77b3a4..0x77b3b7, template+f0 / local rbp-0x50 is narrowed to low16
   into item+9c. The final call at 0x77b3cb goes to 0x74cee6, whose complete
   FDE proves it only changes item+624 flags. It does not replace these fields.
   The branch then jumps through 0x77b843 to the constructor return.

Book-quality construction, book learning, level requirements, other CanEquip
conditions and script/state gates are intentionally not recovered here. The
constructor's constants do not mean a book can be equipped or learned by anyone.

## Additive evidence API and compatibility

`SourceBookRestrictionEvidence` is deliberately independent of the existing
three-authored-cell `SourceEquipmentRestrictionEvidence`. It exposes row identity,
one `RouteEvidence` (raw text, lexical reason, int32 output), raw route and stored
signed16 route, plus two explicitly named constructor constants. It has no
`RawSex`, `RawBody`, three-cell `NumericEvidence`, or equipment predicate.

For this family, `SourceItemRestrictionView.Book` is populated and `Equipment`
remains null. Existing families continue to use the identical Equipment type and
the unchanged ordinary adapter. The new nullable Book property is marked
`JsonIgnore(WhenWritingNull)` so old query serialization does **not** acquire a new
null field. A missing source tuple still returns no view; no fallback is invented.

Authentication remains exact path / table SHA256 / Git blob / genre-detail /
physical row / raw-row hash / complete raw configuration. The route numeric
domain is unchanged; no broad atoi imitation or quality-string interpretation
was added. Every original raw cell remains available in the owning descriptor.

## Bounded verification

`book-row-projections.v1.json.gz` preserves all 273 row identities, raw route
cells, original non-restriction quality cells, separate constructor constants
and expected native route values. Compressed/expanded hashes are in BOOK_PINS.
The Python tool authenticates each row and reconstructs the exact GB18030/CRLF
table before emitting projections. It never runs the ELF.

The checker compiles against the real Host and reads immutable configuration
only. It verifies every book row, all 38,339 canonical descriptor classifications,
constant-versus-authored-field separation and absence of Book fields on all old
serialized queries. The same `StableFamilySnapshot.cs` is independently compiled
against the previous verified Host and the candidate. It covers complete old
eight-family raw/numeric/typed outputs **and actual default System.Text.Json query
serialization** over 16,849 rows. Expected digest:
`a51bbef0d72f956cc90e18af695d62f749bc85f0dd4195f788ca32cf0f0e46b4`.
Five relevant baseline compiled-source PDB hashes match captured parent sources.

```sh
dotnet build tools/source-book-restriction-check/SourceBookRestriction.Check.csproj -c Release -m:1
dotnet tools/source-book-restriction-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tools/source-book-restriction-check/pin_source.py . /path/to/verified-derived.data /tmp/book-pins
```

No Host entry point, BusinessStore, inventory mutation, equip/learning predicate,
original GS/Lua execution, actor/script execution, RNG, gameplay or full regression
is invoked. The adapter is source-evidence only and does not activate enforcement.

Recorded results: actual Host Release build passed with 0 warnings / 0 errors;
661 Host PDB source documents matched with 0 mismatches. The checker passed
118,036 pure assertions and all 273 independent Python row comparisons.
All 38,066 non-book serialized views omit the new Book field. The complete
16,849-row old-family evidence-and-query-shape digest is unchanged. The canonical
38,339 descriptors now comprise 16,849 unchanged Equipment views, 273 independent
Book views and 21,217 unsupported table-family views. These remain source-evidence
counts, not grants, loaded template counts, or runtime equipment availability.
