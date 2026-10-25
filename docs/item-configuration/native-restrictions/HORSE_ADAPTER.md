# Horse: source restriction evidence, not riding or equipment permission

The existing authenticated restriction query now supports the independently traced
`settings/item/horse.txt`, genre0/detail105 family. `RecoveredHorseSubset` is
appended to the status enum; all existing enum values and family behavior remain
unchanged. This is a partial source-field view, **not full CanEquip, mounted-state
eligibility, an inventory capability, or a native initialization success claim**.
No live equip, grant, save, task, or admission code is changed.

## Exact source and dispatch

Original GS revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.
The table has60952 bytes,289 physical rows including its header,288 numeric
descriptors (all0/105), and30 columns. SHA256:
`df600ad11a587baf5ea010d653013bf8b4cae36ed4fb05e0c6cebe10ee72bcdb`;
Git blob: `d0d0cdb65d5c1e30dc2da3dec01c778e7b9b3c59`.
Every original row hash and complete reconstructed byte/hash/blob identity is
checked. This extends the typed query, not the38,339-row canonical descriptor
corpus, which already contained the horse source rows.

`HORSE_PINS.json` binds exact full FDE ranges and selected windows against the
data-only ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
The original executable was not run. Native strings, relative calls, instruction
bytes and previous getter/copy/default evidence were rechecked, not inferred from
matching column labels.

- Initializer0x78a040 passes the literal at0x13eeedc
  (`\settings\item\horse.txt`) at call0x78a0b9 to common loader0x78a288.
- Genre0/detail105 passes the same exclusions as the established ordinary family:
  loader0x78a591 excludes107/112;0x78aa6c and0x78add2 exclude genre2;
  0x78af31 excludes113..116;0x78b0ec excludes119..121;0x78b20a excludes
  genre1/2;0x78b4bf excludes122. It reaches0x78b627 and0x78b87f.
- At0x78b87f..0x78b92c, one-based columns16/17 use the integer getter with
  default0, writing template+d4/+d8. The genre1 scale is not taken. Body is
  decremented before storage/construction. Column28 at0x78bdb6..0x78bdf5
  supplies route at template+f0 with default0.
- Horse does have additional branches:0x78b93e tests detail105 and
  0x78b97a requests column18, writing its result at template+54 through
  0x78b984..0x78b98a. The later0x78bb23 test selects auxiliary lookup group3.
  Its local lookup writes use other payload fields. These branches do not replace
  the recovered+d4/+d8/+f0 fields; their unrelated values are not exposed as
  riding permission, actor body aliases, or complete equipment metadata.
- Constructor0x77aea6 genre0 excludes107/112,113..117,119..121,122;
  detail105 reaches0x77b66d. The common block writes the low16 bits of sex,
  decremented body and route into item+8e/+90/+9c. Previous closure pins retain
  the0x114-byte payload-copy and getter contracts.

The named getter/copy evidence is reused from `CLOSURE_PINS.json`, whose functions
and windows are independently byte-reverified by the new pin script. The field
adapter and numeric grammar are unchanged: empty sex/route become0; empty body
becomes−1 after subtraction. Raw empty strings and explicit decimal cells remain
distinct in `NumericEvidence`. No new trimming or atoi spelling is admitted.

## Coverage, checks and limits

The864 restriction cells consist of848 empty cells and16 canonical integers.
280 rows have empty sex/body;8 rows have explicit sex/body. All288 route cells
are empty. `HORSE_PINS.json` retains each of the288 source rows and its expected
raw/native fields. The pure checker obtains the actual embedded canonical loader
and production restriction query, checks every horse row/cell, reconstructs full
table bytes, and checks all38,339 canonical descriptors for unintended family
expansion. Existing whitespace-only numeric handling remains unchanged.

Run configuration checks from the repository root:

```sh
dotnet build tools/source-horse-restriction-check/SourceHorseRestriction.Check.csproj -c Release -m:1
dotnet tools/source-horse-restriction-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
python tools/source-horse-restriction-check/pin_source.py . /path/to/verified-derived.data /tmp/horse-pins
```

The checker references the real Host project and dependencies, without stubs. It
does not start the Host entry point or invoke CompareRecoveredSubset, an equip
predicate, BusinessStore, Lua, a native binary, RNG, or gameplay. Compile and
configuration projection are not gameplay/full-regression or native differential
validation. The remaining full CanEquip, script, actor-identity, mounted-state
and persistence compatibility gates remain unproven and unenabled.

Recorded validation: actual Host/checker Release build passed with0 warnings and
0 errors;654 Host PDB source documents matched their compiled bytes. The pure
configuration checker passed81,300 assertions. The resulting partial-view counts
are weapon2,738, cloth3,639, cap3,444, shoe3,234, ring2,108, horse288;
22,888 other-table-family descriptors remain unsupported. These are source-view
counts, not equipment admissions. See `horse-configuration-check-result.json`.
