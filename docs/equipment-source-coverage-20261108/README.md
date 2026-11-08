# Original equipment sources versus current selection coverage

Read-only audit of main b40e2c878. This is new source-integration evidence, not a
newly playable equipment feature or an assertion that omitted items are safe to
admit. Production files, gameplay policy, saves and assets are unchanged.

## Verified findings

The canonical configuration matches all 15,235 physical rows of the five original
equipment tables. The audit verifies each compressed part, compressed/expanded
package, original table byte length/SHA256/Git blob, canonical row hash/cells,
restriction-column headers and all 87 configured directory bindings. It also
checks source cells for the legacy, basic-weapon and appearance selections.
Source repository commit and exact original GitHub table URLs are in REPORT.json.
The sixth legacy table is consumables, not equipment, and is excluded here.

Current configured directory: **87 weapon rows**, zero cloth/cap/shoe/ring rows.
Existing legacy/basic/appearance selections independently cover 24 unique gear
keys: 20 weapons plus one each of cloth, cap, shoe and ring. The directory and
legacy selections are not presented as the full runtime grant/ownership policy.

Outside both selections:

- Weapon: 2,631 rows, including 103 with all five inspected fields literally empty.
- Cloth: 3,638 rows; none with all five fields empty.
- Cap: 3,443 rows; none with all five fields empty.
- Shoe: 3,233 rows; none with all five fields empty.
- Ring: 2,107 rows, including 44 with all five fields empty.

The five fields are required gender, body, faction, school and script path.
Counts overlap; they must not be summed as distinct blocked items. Empty means
only an empty cell, not that the original game had no restriction. Level,
visual dependencies, native slot mapping, source-bound ownership, grant origin,
script behavior and actual gameplay validation still need separate proof.
No duplicate typed equipment keys were found within any of these five tables.

The report supplies up to five exact source rows per family outside current
selections with empty fields, including key, physical line, level text and row
hash. This gives a bounded, reproducible starting point for later integration;
it does not auto-select or enable them. The absence of empty-field armor rows
means armor expansion cannot be justified by merely copying the weapon subset.

## All-branch duplicate check and scope

Remote equipment branches were checked with `git ls-remote --heads origin`;
all 316 local origin tracking branches and all-ref history were inspected during
this task, rather than looking only at main. No prior version of this coverage
audit was found. Existing branches are not conflated with the main snapshot:

- 7ae74a7bba1051c3a0cb619f9698ca1d20fe5a10 adds isolated source eligibility for
  candidate swaps, rejecting unsupported nonempty restrictions. It does not
  quantify the main directory versus source-table coverage.
- 91bebe9c3b545793f7c17e3be2e26ed1ba56ca9d verifies single-training-weapon Store
  fault recovery, not configuration coverage.
- 512654fad5b85717ffd1912b1be5f09d841b1938 and
  a95aaa35093a9331a4fdb1249fac2edb830039e9 cover equipment/potion bag policy and
  codec reload, not source-table expansion.
- Existing equipment-source-binding and equipment-canonical-binding tools verify
  configured consumers. This audit adds omitted-source population and exact
  source-row evidence; it neither replaces those tools nor claims their results.

## Reproduction and validation

From the repository root, using Python 3 standard library only:

    python tools/equipment-source-coverage/audit.py . > report.json
    python tools/equipment-source-coverage/test_audit.py

On 2026-11-08: all four unittest methods passed, including corruption subcases
for canonical part bytes, directory bytes and original table bytes; exact digest
and expanded-length/budget rejection; and the actual repository closure. Two
independent complete audit executions produced byte-identical JSON. No input
files are written by the audit; corruption tests intercept reads in memory.
`git diff --check` passed.

No C# compilation, server, network, Godot or scene execution was attempted.
The two separate pending capacity/persistence candidates remain untouched and
unpublished. No rejected resource was read or incorporated into this change.
