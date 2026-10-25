# Ordinary weapon restriction evidence and recovered subset

This follows native-admission static evidence. It adds a typed, pure source view and partial comparison routine; **no live equip, grant, save validation or migration path calls it**. A zero mismatch result is NOT permission to equip. Many other native gates, the nonempty faction-text flag, recursive checks and the final script callback remain outside this subset.

## Closed source-to-field path

Original GS revision5988037fa7f800370581c30c23d3b12a37655a9c; verified data-only ELF SHA256ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Never executed.

- Factory0xf5a0d4 obtains KTabFile via0xf5a37e/0xf5bdd8. Constructor0xf5a27a installs `_ZTV8KTabFile+16`; the GOT relocation and vtable bytes identify virtual slot0x50 as0xf5afd8.
- Integer getter0xf5afd8 subtracts1 from supplied row and column indices. On successful cell retrieval it invokes native atoi; otherwise it stores the caller's default. Retrieval0xf5b6f0 returns-1 for empty cells and0 for out-of-range. The item loader supplies default0.
- For ordinary genre0/detail0..14, the loader reaches the generic branch0x78b627, then0x78b87f: column16 (zero-based15, sex) -> template+0xd4; column17 (zero-based16, body) -> template+0xd8, then subtract1 at0x78b923. Column28 (zero-based27, route) -> template+0xf0 at0x78bdf3. Blank sex/route therefore become0; blank body becomes-1.
- Adapters0x792988 and0x792a30 preserve the complete0x114-byte template payload. Lookup0x78c5c2 returns the payload after the four-byte key for a found record; its fallback is NOT used by this evidence API, which starts from an authenticated required row.
- Constructor0x77aea6 receives genre/detail/particular separately and writes detail through setter0x74cf68 (item+0x62d). For genre0/detail0..14, the default block0x77b66d narrows template+d4/d8/f0 to low16 bits at item+8e/90/9c. This proves body decrement before signed16 comparison, rather than guessing from a UI body alias.

## Recovered comparison subset

- Route: signed16 requirement>0 must equal native signed8 actor+d2.
- Sex: signed16 requirement>0 must equal native signed8 actor+d1.
- Body: signed16 requirement>=0 must equal native signed8 actor+d0; negative bypasses.
- Extra gate: detail8 and native sex2 rejects, independently of the configured sex field.
- Extra gate: detail10 and native sex1 rejects, independently of the configured sex field.

Exact branches are0x764429..0x764469 and0x76489a..0x76499a. Lua registration evidence in the prior package anchors GetSex to d1, GetBody to d0+1, GetPlayerRoute to d2. The typed method takes signed native bytes explicitly, not reconstruction gender strings, route aliases or avatar body IDs.

## Implementation/verification boundaries

`OrdinaryWeaponRestrictionEvidenceView.Restrictions(GsWeaponSourceRow)` accepts an already authenticated ordinary weapon row and exposes raw values, normalized native signed16 values, physical line and raw-row identity. Its intentionally strict blank/canonical-int32 decimal domain does not pretend to emulate atoi's malformed-string behavior. The low16 narrowing and body subtraction use explicit unchecked arithmetic matching the native widths.

`CompareRecoveredSubset` reports independent mismatch flags, not the native first failure code, side effects or whole CanEquip result. It is intentionally unbound to current gameplay. All existing admissions/saved state remain unchanged.

Static source projection covers45 selected weapon rows from the inspected legacy/appearance/configured selections. Pure code and actual Host graph compile with zero warnings/errors; PE/PDB checksum verification passes. No original executable, gameplay tests, predicate execution or Host startup occurred. The static comparison semantics still require an eventual differential validation plan before any enforcement integration.
