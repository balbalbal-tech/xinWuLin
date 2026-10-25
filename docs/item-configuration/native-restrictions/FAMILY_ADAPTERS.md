# Cap, shoe and ring: explicit native restriction evidence families

The configuration query now admits three additional source families to the same
partial typed `Equipment` view. A reusable family registry binds exact source
path, SHA256, Git blob, allowed genre-0 detail set, lazy byte verification, and
explicit completeness status. This replaces cloth-specific branching, not any
live equipment policy. Existing weapon and cloth statuses remain unchanged;
new statuses are appended, preserving previous enum ordinals.

## Native dispatch and offsets

FAMILY_PINS.json and family-disassembly.txt pin three exact enclosing FDE functions
from the verified data-only ELF. The source strings and direct relative call targets
were checked against ELF bytes, not inferred from matching table labels:

| Family | Path literal VA | Call site → loader | Genre/detail domain |
|---|---|---|---|
| cap | 0x13eee93 | 0x78a080 → 0x78a288 | 0 / 103,108 |
| shoe | 0x13eeec4 | 0x78a0a6 → 0x78a288 | 0 / 101,110 |
| ring | 0x13eef41 | 0x78a105 → 0x78a288 | 0 / 102 |

All five detail values follow the exact common branch already traced for cloth:
loader 0x78a591 excludes 107/112; 0x78aa6c and 0x78add2 exclude genre 2;
0x78af31 excludes 113..116; 0x78b0ec excludes 119..121; 0x78b20a excludes
genre 1/2; 0x78b4bf excludes 122, reaching 0x78b627 and 0x78b87f.
The genre-1 scale at 0x78b8be is not taken. Native columns 16,17,28 populate
template +0xd4,+0xd8,+0xf0 using the default-zero integer getter; body is decremented
at 0x78b923. Existing CLOSURE_PINS.json proves the getter and payload-copy adapters.

Constructor 0x77aea6 genre-0 branch excludes detail 107/112 at 0x77b2aa,
113..117 at 0x77b3d5, 119..121 at 0x77b50e, and 122 at 0x77b5ac. Thus all
new family details reach 0x77b66d, where template sex/body/route locals −0x6c,
−0x68,−0x50 are narrowed to low16 and stored at item +0x8e,+0x90,+0x9c.
The common signed comparisons are unchanged; detail-8/10 gates cannot fire for
these families. This is not a proof of full native CanEquip, remaining faction/
script gates, actor alias mapping, or save/admission compatibility.

## Exact source validation and boundaries

Static reconstruction checked every row hash, full-table SHA256 and Git blob:
cap 3,444 descriptors (103:2,290; 108:1,154), shoe 3,234 (101:2,294; 110:940),
ring 2,108 (102). All are 30-column rows. Exact source pins are in FAMILY_PINS.json
and the registry. No per-row allowlist or special case is introduced.

Four ring sex cells contain a literal single space, not empty text: physical lines
57,58,1963,1964 (particulars 42,43,6005,6006). The existing strict signed-int32/blank
adapter intentionally does not imitate other atoi spellings: these remain
`UnsupportedNumericDomain` with raw configuration preserved. Their raw hashes and
values are recorded in FAMILY_PINS.json. This is a source-domain limitation, not
an equipment denial decision. No whitespace normalization is silently added.

New supported partial views: 8,782. Total partial views including weapon/cloth:
15,159; unsupported numeric: 4; unsupported other-table families: 23,176; total
canonical numeric descriptors: 38,339. All other families stay explicitly
unsupported until their path and constructor branch have been independently traced.

Actual Host compile: zero warnings/errors. PE/PDB source mismatches: zero. No Host,
native executable, gameplay, or predicate was run; no live enforcement/save edits.
