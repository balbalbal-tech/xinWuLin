# Native Lua4 record-constructor order: V4 data-only cohort

## Result

V4 resolves the last **40 duplicate-key levels, across IDs 1793 and 30023**, without repairing their authored data. All 24,151 previously readable V3 levels retain identical records. Only 19 levels remain unsupported: 11 non-finite curve results and 8 missing-magic record shapes. This is a configuration/data-reader change, not skill admission or evidence of working gameplay.

## Controlling evidence is the pinned GS binary, not modern Lua

The original GS commit is `5988037fa7f800370581c30c23d3b12a37655a9c`. Existing static-unpack provenance ties packed SHA256 `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884` to derived ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`; both UPX checksums matched. No original code was run. `native-pins.json` pins the exact byte ranges and opcode dispatch entries, and `bounded-native-disassembly.txt` contains only the relevant static disassembly. Analytical names are not invented exported symbols.

- `record_field` at `0xf8c979` emits a name key, then its expression value, in authored order. `record_fields` at `0xf8ca13` flushes **31 pairs** using opcode 22 (`OP_SETMAP`), then emits the remainder. The division/remainder arithmetic is by 31; `0xf8caa2` passes 31 directly.
- `code1` forwards to `code2`. Opcode 22's jump-table entry `0x1581200` targets `0xf9d04e`: a zero-pair flush is omitted; nonzero count adjusts stack depth by minus twice that count. It does not merge SETMAP batches.
- VM opcode 22's verified dispatch entry `0x1580198` targets `0xf93f81`. The handler derives `finaltop = top - 32*n` for 16-byte objects, then decrements the top by 32 bytes before each write. It writes the value following each key and repeats while decrementing n. Thus each batch is applied **backwards**.
- Hash-set at `0xf8f9bc` finds an equal existing key and returns that node's value cell at +16; the VM overwrites that cell. There is no duplicate-key rejection or append-only behavior.

**Consequently the first authored occurrence wins within one 31-pair batch; later batches overwrite earlier batches.** This is neither a universal first-wins rule nor a universal last-wins rule. A 64-field fixture with the same key at positions 1, 63 and 64 selects position 63.

The official [Lua 4.0.1 parser](https://www.lua.org/source/4.0/lparser.c.html), [VM](https://www.lua.org/source/4.0/lvm.c.html), [limits](https://www.lua.org/source/4.0/llimits.h.html), and [code generator](https://www.lua.org/source/4.0/lcode.c.html) provide the structural naming map. The native byte evidence is authoritative; a version string or contemporary Lua behavior alone is not a semantic proof.

## The two source outcomes

`source-audit.json` pins each exact original script Git blob, SHA256, byte count, indexed maximum, raw master row hash, relevant source lines and example records.

- **1793 / 烟雨迷离标记:** seven named root fields fit one batch. The repeated `SKILL_MAGIC_IMME_ATTRIB` fields are both empty. The earlier empty table wins; six missile records remain, with no invented immediate-effect record.
- **30023 / 孙悟空冲撞:** the four entries are `magic=damage_knockdown`, Z curve, `magic=damage_life`, X curve. The earlier magic wins. Distinct X and Z keys both remain in the **same one** damage record: Z=2, X=100..500 at levels 1..10 then 100..500 at 11..20. Do not choose damage_life or split this into two records. No downstream interpretation of these unusual factors is asserted.

## Bounded implementation and historical preservation

`ReadLevel` now selects V4; `ReadLevelHelperV3` preserves the preceding behavior. `ReadLevelMillionV1` and `ReadLevelInt32V2` remain unchanged, and the V3 integrity tool explicitly calls the V3 entry point. The entire bounded input is still parsed before reading helper-observable values; discarded duplicates cannot smuggle arbitrary expressions, calls, bad integer tokens or unsupported syntax into execution.

Only duplicate tables consisting entirely of named fields with comma separators are resolved. Mixed positional/named duplicate tables, semicolon-part duplicate constructors and bracket-key syntax remain unsupported. These are deliberate NEW conservative reader fences, not claims that native Lua forbids every such construction. The 64-field budget counts **authored** fields before overwrite, including duplicates. Existing byte/depth/node/name/finite-Int32/factor-order constraints remain. This is not a general Lua parser or VM.

The additive `literal-levels.duplicate-v4.v1.json.gz` contains exactly 2 master rows, 40 levels and 180 records. It does not rewrite old V1/V2/V3 cohorts or the aggregate historical status inventory, add embedded deployment resources, or activate skills. Independent source-specific rational arithmetic verifies all 180 records.

## Verification and integration boundary

Focused V4 compilation: zero warnings/errors. All 2,047 fixtures pass, including all 2,016 duplicate-position pairs within 64 fields, batch-boundary cases, three-key selection, authored-field budget, forbidden expressions and historical duplicate rejection.

Against the exact old reader preimage from main `2a6a0ed66fa06095c08733cb5cbfd295f4e5a9a2`, every output or error snapshot for each of the **24,210 indexed levels** is byte-identical in each historical V1/V2/V3 mode. V3's complete newly-read and still-rejected JSON files are also byte-identical to the prior artifacts. Existing **26 runtime-cost source outcomes** and **18 mana values** match exactly; the runtime-cost configuration hash is unchanged. `validation.json` records these checks and evidence hashes.

Only pure reader/data checks ran. No original GS/Lua execution, gameplay test, host/server/store listener, user-computer action, Git write or admission change. Parent owns Host integration compilation and rerunning its config-only preflight. Its existing dated preflight pins the old reader SHA; after integrating V4, regenerate the new preflight source lock/results rather than rewriting the old dated evidence. No preflight file is modified by this overlay.
