# NEW ordinary training weapon: single-item ownership reservation

This release contains 35 product files, 18 exact test-source/project files, 10 frozen safe-evidence files and this README.

Base: `d75b52497a0c51fb625abb01c8f17d799f3ffbb3`.

## What changes

This is an explicitly **NEW training rule**, not restored GS equipment behavior or an original NPC quest reward. The existing map25 source NPC 野叟 opens an independently labelled training page. Its original source choices and execution permissions are not promoted into grant authority.

One explicit server-validated Claim grants one `NEW-mobile-item-v1:1009` 水火棍. Inventory is **total owned**: equipping reserves that same one unit in one Weapon slot; unequipping clears the reservation and never adds another item. A permanent once-per-character claim receipt and append-only operation receipts share the existing aggregate transaction and recovery chain. Repeating a claim or replaying a capability does not grant another item.

No damage, HP, attributes, level formula, weapon model, appearance, durability, consumable, sale, drop, trade, swap or additional equipment slot is implemented by this slice. The source item's original numeric properties are metadata, not applied effects.

## Fresh namespace, not a migration

Ordinary character-directory startup uses the fixed child `ordinary-training-equipment-v1` beneath the selected save directory. New characters use schema13 and profile `NEW-all31-ordinary-training-equipment-fresh-v1`. The ordinary launcher selects the matching directory credential automatically; there is no new BAT or separate manual command workflow.

Old characters are **not listed in this new namespace**. Old directories are not migrated, imported, reset, deleted or used as a fallback. Existing schema12 Store APIs remain available for historical recovery verification; that is not mixed-directory selector compatibility. The entry creates only a missing immediate namespace parent through the existing durability primitives, rejects unsupported/symlink/non-directory paths, and leaves existing parent contents and permissions unchanged.

## Authority and write boundaries

- The authenticated character, transport/connection, map, epoch, world revision and life sequence remain exact fences. Claim additionally requires the pinned NPC/source identity, current generation and actual contact within 2m.
- Read and Cancel do not write the aggregate. Prepare validates the expected root, action and contact before issuing a one-use capability with a 10-second lifetime. **Prepare may save one genuinely lagging current server pose** before returning its new root basis; this is not an equipment grant or equip commit. It never substitutes client coordinates or clears the accepted route.
- Confirm uses the returned root basis and the separate capability, revalidates current owner/contact/expiry, and performs one durable equipment transaction. Source NPC read tokens are never equipment capabilities.
- Unknown publication outcomes lock further writes. Pending Prepare and Confirm survive closing the UI; a late reply cannot reopen it or enable an old confirm button. There is no automatic mutation retry. A newly authenticated connection must recover/read the authoritative result.
- Recovery validates operation uniqueness, the exact predecessor aggregate hash, ledger prefix, claim-once and total-owned conservation. Unrelated gameplay writes carry the equipment partition rather than reconstructing it from UI or another save.

## Source provenance

Item metadata is pinned to `balbalbal-tech/gs` commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `settings/item/weapon.txt`, blob `3b72aac497c8687abc3d743d7547ceb8c5904b3e`, 671,894 bytes, SHA256 `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`. Physical row68, excluding its line ending, hashes to `ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624` and identifies tuple `(0,5,29)`.

NPC entity `100024849`, spawn `24849`, prototype `1116`, map25 is bound to source row SHA256 `921dc59a07fc4b3c8700f31fa61e2cc940747e59455eaaf65b10473479866b5f`. The canonical NEW reservation policy hashes to `7c5a795dc7a465522d4867e4ca611dda3493f4964316fe6b343f303b8a287f5b`; it was independently recomputed from the actual policy serialization and pinned source bytes. These pins do not imply original GS acquisition or equipment rules. Original source files and raw saves are not included here.

## Verified evidence and limits

Store API79, historical E5 read-only6, synthetic carry21, protocol80, final Client208, codec12, namespace filesystem14 and retired-read predicate19 checks passed. These are distinct from authenticated Host TCP and actual Main UI windows. Synthetic trusted world/contact fixtures used in Store carry tests are not actual NPC dialogue, travel or combat. The complete historical E5 schema12 recovery test is read-only and does not authorize migration.

The full Client build passed with 0 warnings/errors (compiler101.53s; driver101.96s). The original Host build failed for a missing namespace import; its retry passed (compiler161.38s). The later Entry correction passed a full Host project build (compiler28.37s), without rebuilding the unchanged Client. The TCP equipment regression used Host `00e6…`; the subsequent real Main windows use the corrected namespace Entry Host `fa994…`, unchanged Client `50d79…` and Shared `227ea…`. Do not relabel the earlier TCP run as execution of the later Entry binary. The original full-build failure, original fresh-entry failure and TCP test's rejected NPC-stop assumption remain part of the record, as do the separately identified synthetic-fixture/type/nullability/name-collision QA failures.

In particular, NPC Open clearing a route does **not** prove a persistently stale pose: the original idle loop may checkpoint immediately afterward. The moving-route TCP observations establish the optional NEW Prepare pose checkpoint and subsequent natural movement, not a fix for a proven original NPC-stop defect or observation of every internal frame.

The four Main episodes are a chain of complete independently recovered windows; all four Main, wire and Store gates passed:

| Window | Scope | Main checks / seconds | Terminal sequence |
|---|---|---:|---:|
| A02 | Original Creator/Selector, source NPC and independent empty-state Read | 55 / 10.988 | 3 |
| B01 | Explicit Claim, separate Equip, same-row inventory marker | 84 / 11.157 | 7 |
| C01 | Full B reconnect, equipped readback, explicit Unequip | 73 / 10.652 | 10 |
| D01 | Full C reconnect, one owned unit and no reservation | 62 / 11.912 | 12 |

The complete new chain has exactly Claim6, Equip7 and Unequip10 as equipment mutations. The final D window adds only Resume11/12. All three adjacent source prefixes remain byte-identical; 42 Main root markers were checked. Final HP100, level1 and earned/spent XP0 remain unchanged. A–D stationary Prepare wrote no root; the separate moving TCP test demonstrates the permitted +1 pose case. These windows do not exercise cross-map gameplay or quest/level progression.

Six separate fresh Host TCP drain windows also passed: 64 retired Reads across pages are discarded with zero old replies and a current-owner Read barrier; 65 Reads, wrong owner, Prepare, Confirm and Cancel are rejected during entry. Each complete Store chain contains one legal Travel25→1 and no writes afterward—even the disconnected negative cases retain that Travel. These are not prefixes of A–D and not Main cross-map tests.

Headless normal-input/node assertions are not renderer/pixel acceptance. PowerShell evidence concerns actual Core/Linux parsing (0 errors), 108 language cases/672 assertions and 4 namespace cases/25 assertions, not Windows, BAT, Godot or full launcher startup. Existing all31 admission matrices refer to their recorded older binaries and are not upgraded to this equipment combination.

## Test reproducibility

Preserved test sources, when included, are the exact executed bytes. Their projects reference the recorded QA tree, source assets and staged assemblies; they are not advertised as runnable from an arbitrary clean checkout. No private save, credential, capability, raw owner identifier or raw frame is a published fixture. Earlier failing QA versions remain identified by their own source/result pins rather than rewritten into successful versions.

The test programs contain clearly synthetic fixture labels (for example the training-test names), generated temporary operation IDs, and code that reads test credentials from caller-supplied private directories. They do not contain those credentials or the actual Main character's identity. Test-created source names are not user-account identities or proof of gameplay qualification.
