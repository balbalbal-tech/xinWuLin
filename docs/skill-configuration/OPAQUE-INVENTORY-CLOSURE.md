# Opaque syntax inventory closure

This closure pins 24 compressed source-syntax inventories: baseline 00/02/03 and inventories 04–24. SHA-256 values bind both exact gzip carrier bytes and canonical uncompressed payloads. Source/index/helper identity and original-byte token spans are verified by the generic authoring CLI; no special-case skill handler is added.

## Preserved source syntax

- 2420 unique original script bodies represented, matching all recoverable bodies in the level-script inventory closure.
- 2418 strict literal syntax trees preserved, containing 69194 exact integer lexemes.
- 828 integer lexemes outside the runtime reader bound are retained as opaque source strings across 263 scripts. They are not decoded as packed fields, converted to floating point, interpolated, or admitted as runtime values.
- Two duplicate-key scripts remain explicitly syntax-unsupported with original raw bodies retained: `script/skill/npc技能/孙悟空冲撞.lua` and `script/skill/外传新增/剑荡燕云/烟雨迷离标记.lua`. No last-key-wins behavior is invented.

Original byte offsets use a one-byte Latin1 view, not decoded GB18030/UTF16 offsets. Every preserved integer slice exactly equals its original ASCII decimal lexeme, including signs and leading zeros when present.

## Separate denominators

These are script-syntax counts, not skill-row or gameplay counts. Existing computed-level classifications remain 2835 source-present rows, 2532 fully parsed rows / 27326 levels, and 303 rows / 2659 unsupported levels. Syntax preservation does not promote an unsupported computed result. In particular, original oversized literals are source-present configuration even when numeric evaluation remains unsupported.

Outside this closure are 19 exact references absent in fresh fixed-original-repository parent observations, and 41 table-only source-present master rows with no LvlSetScript. The latter are not missing configuration. See `LITERAL-INVENTORY-CLOSURE.md` for exact identities.

## Reproduce and limits

Each artifact is verified with the unchanged `--verify-opaque-inventory` mode and the pinned source-bundle SHA documented in its group document. Verification regenerates bounded canonical data and deterministic gzip bytes; it never decompresses an untrusted supplied artifact. Compressed-byte reproduction is tied to the documented .NET 8.0.21 Linux x64 toolchain; canonical payload hashes separate semantic identity from compressor byte identity.

Baseline00 wraps the already-pinned 26 original runtime-source bodies only to use the generic schema. Its 29 rows / 145 levels equal legacy batch01 after removing local carrier-path metadata. Baseline02/03 are generic subsets, so their generic-only hashes intentionally differ from cumulative legacy artifacts; source pins, raw table rows and all per-level records/statuses were compared exactly with matching legacy rows. Existing files and commands are unchanged.

No runtime reader bounds, costs, primary profiles, admission policy or grants changed. No original Lua/GS execution, gameplay test, listener or default launch occurred. This is source preservation, not proof of native numeric equivalence or full skill playability.

## Exact byte recovery

Inventory24 separately recovers row1675 from the authorized original binary URL:1260bytes and original Git blob match, including the invalid comment byte. Its byte-preserving strict parser preserves one AST and32 exact integer lexemes without replacement decoding. All2420 indexed bodies are now represented; frozen older closure/history are superseded, not rewritten.

The missing-reference statement is supported by `EXACT-LEVEL-SCRIPT-PATH-AUDIT.v1.json`:18 exact entries absent from9 bounded parent listings and one parent404. It does not rely solely on the derived source index or imply a whole-repository semantic search.
