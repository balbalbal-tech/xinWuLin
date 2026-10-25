# Empty LvlSetScript: native scalar-default evidence and separate diagnostic

The original native row/level loader applies table scalar seeds and `DefaultAttribN` / `DefaultValueN` assignments **before** testing `LvlSetScript`. An empty script field exits without Lua lookup. The 41 empty-script master rows therefore must not be described as having no table configuration. This is **not** proof of playability, complete/default-only skill implementation, learnability, or runtime admission.

`config/skill-configuration/empty-script-table-defaults.v1.json` is a separate row-level **diagnostic template**, not a replacement literal cohort and not a merged skill-level query. It preserves every original maximum and contains **zero enumerated levels**. The existing V1–V4 artifacts, combined query defaults/statuses and 26 runtime-cost rows/admission are unchanged.

## Exact static proof

Original source: GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`, SHA-256 `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884`. The existing statically unpacked ELF has 26,589,960 bytes and SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. It was read/disassembled, never executed.

`native-evidence.json` pins 15 bounded code ranges (8,181 machine-code bytes), native field strings, 87 scalar attribute names and four virtual-table pointers. `bounded-native-disassembly.txt` provides the static instructions. Function-role names below are descriptive; objdump's nearest exported-symbol labels are **not** identities of these otherwise unnamed functions.

1. **Actual table and object path.** Manager table loading at `0x6bed40` names `\\settings\\skill\\skills.txt`, calls the tab factory `0xf5a0d4`, and stores its result at manager `+0xf0`. The factory's read-only branch uses the KTabFile recycle path; constructor `0xf5a27a` installs the KTabFile vtable. Normal skill lookup `0x6c047f–0x6c067b` passes that table and the row identity to a KSkill object, constructed at `0x69c01c`; its virtual slot `0x28` points to `0x6aa77e`. The separate other-table branches are not conflated with this path.
2. **Default assignment order.** Row/level loader FDE `0x6a6200–0x6a7145` first reads ordinary scalar columns, then loops **slots 1 through 20**, starting at `0x6a694c`. It reads `DefaultAttrib%d` into a 32-byte buffer, skips empty names, and reads `DefaultValue%d` with integer default zero. Exact `strcmp` matches search the base (24), cost (38), then missile (25) attribute arrays. Recognized names store directly into `this + 0x98 + requestedLevel * 352 + nativeFieldIndex * 4`. The ascending loop means a later recognized duplicate slot overwrites the same cell; no sum is performed. Unknown names make no scalar-cell write. The pinned master has only slots 1–4; absent columns 5–20 resolve to empty names and are skipped.
3. **Empty script exit.** `LvlSetScript` is read at `0x6a6c57`; the first-byte test branches at `0x6a6c6c` directly to `0x6a7138` when empty. Thus all preceding table/default writes remain, and the Lua lookup at `0x6a6c8e` is skipped. The lazy wrapper `0x6aa77e–0x6aa83b` subsequently sets its native loaded flag and returns 1; that implementation flag is **not** playability/admission.
4. **Script precedence is scalar-cell overwrite.** With a nonempty script, `GetSkillLevelData` is visited for the six categories. For the first three scalar categories, caller `0x6a6f3a` invokes writer `0x6a7146–0x6a7396`, whose matching-name stores target the exact same scalar cells. Those later records overwrite prior table/default values. The three magic categories use a different consumer, not modeled by this diagnostic. No generic magic/default merge is inferred.
5. **Empty script skips the script tail too.** The empty exit also bypasses `0x6a6f7e–0x6a7133`: positive use-range adjustment by 32, cast-interval adjustment by -6 / clamp to zero, and call `0x69dbec`. Consequently this diagnostic must not apply that script-tail path to empty-script defaults. For example ID 20's `skill_cast_interval=9` remains an assignment of 9 here, not a fabricated 3. The called tail routine and full execution behavior are outside this projection.

## Blank MaxLevel is a separate native-read diagnostic

KTabFile cell reader `0xf5b6f0` returns -1 for a zero-length cell. Integer reader `0xf5ae5c` calls `atoi` only when that result is exactly 1; otherwise it stores the caller's supplied default. Manager `0x6bf24a` supplies **20** for `MaxLevel`, and the subsequent `MaxExpandLevel` read defaults to the preceding native MaxLevel result. `MaxExpandLevel` is absent from the pinned header. Column finder `0xf5b918` and the virtual-table pointers close the missing/blank-column path.

IDs **18, 19, 20, 669, 2006** have literally blank original MaxLevel cells. Their `originalMaxLevel` remains **null**, while `nativeManagerMaximumReadDiagnostic` separately records this code-default read. It does not modify source history or authorize generating levels 1–20. The other 36 rows have 356 known source-row levels; **no extra 100 levels are added** for the five blanks. The existing combined query still reports their unknown original maxima.

## Projection denominator and explicit assignments

41 source master rows; 35 have no named default assignment. Six rows contain 11 assignments (not 11 skill-level records):

| Source ID | Default-table assignments |
| --- | --- |
| 20 | `cost_stamina_point_pk=5`, `skill_cast_interval=9` |
| 852 | `cost_goods_id=214`, `cost_goods_num=1` |
| 853 | `cost_goods_id=215`, `cost_goods_num=1` |
| 871 | `skill_param1=24`, `skill_param2=24` |
| 1390 | `skill_param1=3`, `skill_param2=3` |
| 1662 | `skill_interrupt_rate=-550` |

Raw slots, original row hash/source line/type/maximum, native attribute indices, exact assignment provenance and the empty-script control flow are retained. `finalDefaultTableCells` means final cells from the selected **DefaultAttrib slots only**. It excludes ordinary table scalar seeds, unspecified native cells, magic records and execution rules. Empty assignment lists do not mean the whole skill has zero parameters. No alias or missing-script substitution is performed, and the separate 19 invalid unique-script levels and 19 missing-exact-path rows are untouched.

## Focused verification

Python 3.10+ standard library; source artifacts are read only:

```sh
python3 -B tools/skill-empty-script-defaults-integrity/verify.py .
python3 -B tools/skill-empty-script-defaults-integrity/test_verify.py .
```

An optional `--derived-elf /path/to/already-unpacked/derived.data` verifies its exact hash, the 15 code ranges, string tables and virtual pointers by byte reads only. No native/Lua entry point is invoked. The verifier pins the published master coverage, source index, native evidence, disassembly and separate projection, uses bounded decompression, and rejects changed or partial identities. Its numeric projection deliberately supports only the canonical Int32 subset present in these pinned cells; it is not a replacement for every input accepted by native `atoi`.

Validation covers all 41 identities, five preserved unknown maxima, the 11 independently expected values, exact names, duplicate-slot overwrite, empty/unknown names, blank-value default, malformed/out-of-domain inputs, immutable source coverage and zero new levels. Separate compatibility evidence checks that adding this diagnostic leaves the V4 summary and all 41 ordinary query responses byte-identical. There were no gameplay tests, original GS/Lua execution, listeners, parent-source edits or Git writes.
