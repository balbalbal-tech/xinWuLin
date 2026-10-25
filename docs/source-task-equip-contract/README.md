# Equip condition: exact source/native contract and existing mapping

**The only pinned Equip condition already maps correctly through the existing compiler and admitted task catalog. No production wrapper, predicate, compiler fix, or live behavior change is added.**

## Corpus and existing configuration

Original revision: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

- 1,870 numeric condition rows contain exactly one `Equip`: ID **7000**, physical line **1860**, raw arguments **2 / 0 / 0 / 10015**, remaining cells empty.
- Its raw-row SHA256 is `04deadf920feda99fd9f1f016ec137f36805b4859a3fb948f30fa6254b30baa7` (excluding CR/LF).
- Among 1,272 numeric main rows, its only reference is task **263**, physical line **218**, finish column **7**. There are no accept references.
- `StarterStoryConditionRules.cs:65–67` already compiles it as `SourceEquipment`, `Key=2`, `Item=(0,0,10015)`. The checker independently compiles the raw selected rows and loads the admitted pinned task263 catalog; both mappings match.

`source-and-compiled.json` retains main/condition file hashes, physical lines, raw cells, raw-row hashes, the compiled value, and every explicit-observation check. Native/source and inspected Host file identities are in `native-evidence.json`.

## Native producer, not comment-derived slot assumptions

The exact exported `GameScriptFuns` table at VA `0x1e98900`, entry **382**, contains the authenticated pair `GetPlayerEquipInfo` (`0x154ceb4`) → wrapper **`0xe3ec5b`**. Its FDE is `[0xe3ec5b,0xe3ee0b)`, SHA256 `eedb1be1e7f27c3f307d6ea00e75cfd5e2a83dd408efc110ebdca0df66ada0b2`.

The wrapper calls Lua numeric conversion for argument1, truncates the resulting double to signed Int32 with `CVTTSD2SI`, then checks **0..35**. This is **not** strict integer-input validation, and the source comment's 0..11 is not the native wrapper range. Subsequent grid dimensions/anchor checks can still reject a slot; this does not prove 36 initialized equipment locations or recover their names.

For a resolved item, the return order is:

1. Unsigned 8-bit field at item `+0x62c` (genre getter `0x74cf50`).
2. Unsigned 8-bit field at `+0x62d` (detail getter `0x74cf86`).
3. Unsigned 16-bit field at `+0x62e` (particular getter `0x74cfbe`).

All are zero-extended and pushed as numeric Lua values. The slot resolver `0x76997c` uses the player container at `+0x3a8`, grid `+0x68`, coordinate `(0, convertedSlot)`, and a positive record/item index. The bounded grid and pointer-array helpers are included in the 14 pinned FDE windows; analytical labels do not pretend to be recovered C++ symbol names.

Every **explicit normal fallback guard** in this wrapper returns numeric **`(0,0,0)`**, with return count3: rejected player context, null player, missing argument, rejected converted slot, no positive resolved item index, or null item pointer. The triple does **not** distinguish empty equipment from invalid context or failed lookup. Faults, exceptions, corrupted-memory behavior and VM/global lifetime are not proved by these normal branches.

## Source quirks and deliberate boundaries

`gtask_head.lua:1477–1489` converts the four inputs with `tonumber`, checks the converted slot against `""` rather than nil, calls the registered getter, and performs exact triple equality. The slot guard does not become a nil guard by implication; nil/nonnumeric native conversion can reach slot0 and fractions truncate. No such coercion is silently repaired or imported into the current compiler.

The compiler's existing canonical-integer slot subset **0..11** is narrower than the native post-conversion range; its raw expected key integers also have their own bounded domain. Neither difference changes the sole current row. Synthetic checks expose these boundaries without widening them. Expected tuple values are compared raw—no byte truncation, DROP genre alias, forced particular, wildcard, or winner selection.

The ordinary live adapter deliberately requires the fixed pinned reward identity, not merely an arbitrary compiled tuple. The mobile adapter adds its existing native-slot/catalog and history/location proof gates. Those adapters are stricter NEW host policies, not native getter equivalence; neither was called or changed here. The valid mapping proved here must not be generalized to arbitrary future Equip rows.

## Checks and reproduction

The tool-local immutable observation contains only a caller-supplied requested slot and returned U8/U8/U16 triple. No acquisition callback exists. Absent or other-slot observations remain **Unknown** and never enter the Boolean dispatcher. Explicit zero is an actual supplied tuple, not inferred absence; a synthetic zero expected tuple can therefore compare equal. Comparison is confined to the diagnostic executable, not added to the Host.

- Real Host compile: **0 warnings / 0 errors**.
- Diagnostic checker compile: **0 warnings / 0 errors**.
- **64** configuration-only assertions, including exact admitted mapping, mismatch dimensions, unknown observations, explicit zeros, no normalization, and existing compiler rejection boundaries.
- Independent source/native review confirms the single row/reference, registration, slot conversion, return widths and fallback ambiguity.

From a source root, build `tools/source-task-configuration/equip-contract-check/EquipContractCheck.csproj`; run its DLL with the `server-business/Online/StarterStory/Resources` directory and an output JSON path. `audit_source_native.py` accepts verified packed GS bytes, the already data-decoded ELF, the source root and an output directory. It hashes bytes and invokes only `readelf`/`objdump`; it never executes or loads the original GS. The binary is not included in this change.

No original GS/Lua execution, gameplay tests, shipping changes, equipment mutation, saves or receipts are part of this slice.
