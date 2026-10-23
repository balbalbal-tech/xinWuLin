# NEW isolated default loadout selection

This migrates an existing test convenience, not an original GS automatic-equipment rule. The previous selector was every non-potion legacy item except weapons whose Detail was not 2. Its exact ordered five-item output is now `newDefaultLoadout` inside the existing embedded legacy catalog. All 22 item definitions, their source cells and full-table pins are unchanged.

Selected source tuples and equipment slots:
- 0/2/14219, slot 2: 无我道人之四象法剑
- 0/100/13, slot 1: 蓝鲸皮甲
- 0/101/2219, slot 3: 伏魔金刚之战意装
- 0/103/2219, slot 4: 伏魔金刚之战意头盔
- 0/102/10, slot 5: 墨玉玉佩

The generic parser requires five distinct slots 1–5, unique admitted legacy tuples, non-potions, exact declared source slot, exact schema fields and explicit NEW authority. It does not admit configured/appearance/unregistered items by name, arbitrary tuple, or caller-supplied stats. Source-table verification and the full legacy capability closure remain intact.

`CompleteDefaultLoadoutIfReady` is still called only after successful `grant-equipment` or the normal `level-60` service action. The same level, live HP, existing grant, one-time flag, already-equipped-slot and inventory ownership guards are unchanged. Already equipped items are preserved. No extra grant, replacement or replenishment occurs. Existing receipt recomputation and Store validation are unchanged.

The legacy catalog byte hash changes because selection data is now explicit. `appearance-weapons.catalog.json` has a strict `legacyCatalogSha256` dependency, so that reference and its own catalog pin are updated together. Its two source definitions do not change. Existing isolated saves using old catalog identities are intentionally not migrated. Use a new isolated test character; no user save is opened, rewritten or deleted by this batch.

Tests retain the ordered five-item golden set, reject unknown tuples/wrong slots/duplicate slots/potions/unknown fields and types, and exercise actual Policy calls. Additional Service histories use ordinary grant/level/equip commands in both orders, preserve an already equipped configured weapon, validate state and reopen new Store files. Existing consumable/equipment Service regressions remain in the same executable. Contact/auth callbacks remain test fixtures, not client proximity or gameplay acceptance.

## Code-level validation

On 2026-10-23, the official .NET SDK 8.0.426 built the real Policy and Service projects in Release with zero warnings and zero errors. Their unchanged production dependencies plus this candidate ran successfully: Policy 157 checks; Service/Store 248 checks. The Service checks include valid new persisted histories and normal reopen, not mutated resource prehistory. Only the previously provenance-checked official Lua 5.5.1/project bridge was loaded for bounded skill regression tests; no original GS program or client/game was run.

The isolated compilation snapshot is commit 33c856e9999b960bbd437238292e8d8e6b68c57f plus the seven separately approved Host compilation fixes (5a9/78fb/618 manifests), then the eight touched source/config/test files from exact main fd0ec696f3b15ee042f0ab9b79e8d20c7458381b with this candidate. This is not a claim that every current-main project or rendered client has been built or accepted. Tests create new isolated directories; historical user saves are not migrated, read or deleted.

## Atomic QA identity closure (revision 2)

The first frozen proposal was blocked by review: two active client QA readers still required the old item catalog hash. That proposal was never published. This revision retains those readers' strict checks and updates their complete active input identity chain, not just the constants:

1. Legacy item catalog bytes → Host item pin and appearance catalog legacy reference → Host appearance pin.
2. Legacy item catalog bytes/hash → BATCH_SOURCE_INDEX.json item entry → client compiled index and item pins.
3. New index hash → all 13 active batch manifests' coverageIndexSha256.
4. Six actual manifest byte hashes → corresponding exact-buffer test golden assertions, calculated from new bytes.
5. The C2 item boundary probe retains its byte-hash check with the new item pin.

All 13 manifests are otherwise byte-identical apart from the one hash token; their parsed objects with coverageIndexSha256 removed compare equal. No route, action, skill policy or permission changes. The coverage input remains exactly 6,048,568 bytes, SHA256 d3d1c07240022e67c5d7d3c2d36a6909f6d8178a76d1147ea91139bf5fac8b09. The actual .NET pure QA project built with zero warnings/errors and passed all 504 checks using the revised real source buffers and six revised actual manifests. This pure test does not execute the C2 Godot probe or gameplay. Full client compilation is separately reviewed and reported.

Local source/fixture snapshots were scanned for both old catalog/index hashes; active matches found were updated here. Historical validation records and former test save outputs are not rewritten. GitHub search returned no usable results and the repository-tree connector failed; this is not claimed as an exhaustive current-repository content scan. All modified source baselines were read at exact fd0ec696f3b15ee042f0ab9b79e8d20c7458381b; the publisher must check current leaf identity before integration.
