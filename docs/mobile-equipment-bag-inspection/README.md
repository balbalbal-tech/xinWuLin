# NEW bag entry for read-only test attributes

## Actual gap and entry

EquipmentCombat already returns a server-owned optional `MobileEquipmentInspection` DTO. Its only previous UI entry was the starter NPC's “查看测试属性”. The existing read-only StateRequest does not require NPC contact; the separate learning Open does. This adapter adds “测试属性” to the original bag's retained `$FightingBtn`, only when the current authenticated EquipmentCombat profile and practice owner are admitted. The original button's 76×30 hit rectangle is retained with a fitting label. Ordinary profiles leave that button hidden.

Open the bag through I/F4 or “系统 → 背包”, then click “测试属性”. Opening sends one explicit read-only query; “手动刷新属性” sends one more on demand. The card reuses the existing `LegacyItemTips` description, close area and action template. It labels all output as NEW test attributes and a single server query result, not live-updating final damage. Its bounded description scroll accommodates the existing formatter. There are no equip, grant, learning, transport or new storage operations.

## Authority and unknown values

The existing authentication equality check requires `EquipmentCombatAccepted == EnableEquipmentCombat`; `CanUseCombatPractice` checks the current admitted world/connection. The existing inspection method binds the current equipment state, hero, scope epoch and equipment revision. Its correlated reply validates actual equipped GUID, serial and type before exposing the DTO. This batch does not change that method, packet schema, source projection, RNG, Host or persistence.

The client displays no ranges on admission alone. Queued requests show “正在读取”; a missing DTO, error, local refusal, busy equipment, changed revision or invalid owner removes the previous numbers. Closing either the detail or bag resets the display intent. Late data cannot reopen the panel. A new detail opening or a manual refresh starts with no previous numbers; no frame/timer handler submits a request. Switching to a medicine tip replaces the inspection card safely.

The numbers come only from `MobileEquipmentInspectionText.Format` and the already validated server DTO. The existing NEW profile still uses five base values of 10 and zero corrections, and supports only its known empty hand / iron spear / bamboo bow instances. GS35 uses the magic branch, so physical weapon values are not advertised as a GS35 damage increase. Unsupported or absent data stays unknown rather than becoming zero.

## Exact retained source resources

Read-only source recovery verified the original `LegacyItemTips.json` Git blob `5e165fc4bffcbce97a626eec881c0cfd74ea48cd` (94625 bytes), and `LegacyRoleBagForm.json` blob `66f8085426932bd22d2d2027963a49eeefc1eda2` (657315 bytes). Actual JSON confirms `$FightingBtn` has a text component and button, and the item tip has `$itemDes`, `$btnGrid?` with its source action template, and `$closeBg`.

Both JSON files, their ten direct image/font dependencies, and the actual SourceFonts CJK fallback were recovered and checked against exact existing Git blob OIDs: 13 resource leaves. The two named UTM fonts are byte-identical aliases of original blob `17e8ea57b11bd91e9f06ac86254de6f128c922ce`, not system-font substitutions. No resource is added to this code batch. The resource proof is kept in the local recovery receipt. This verifies bytes and declared resource closure; it does not claim renderer/layout or pointer acceptance.

## Actual local validation

Base: locally sealed Equipment Entry4. Tested complete tree: `integration/mobile-equipment-bag-inspection`, preserving the newer layout, shortcut-session and 188-response predecessor layers. Publication remains paused.

- First focused build: natural exit 0, 0 warnings, 0 errors, 00:00:09.85; includes the actual production Networking types and existing inspection formatter.
- First run: 16 pure production-display assertions, natural exit 0. Synthetic validated DTO inputs cover no pre-request cache display, queued loading, known spear/bow results, refresh clearing, error, local refusal, missing optional DTO, busy/retired owner, new equipment revision, new owner, close/late cache, and repeated presentation observations. This is not a new network-request test.
- First Godot production C# build: natural exit 0, 0 warnings, 0 errors, 00:01:29.82. The two actual equipment bindings and new UI/Business partials compile against the complete current client.
- Before the first compile, 1171 broad Shared/Client/source-resource/fixture leaves plus 15 external inputs were locked and then rechecked unchanged after all natural terminal results. External inputs include the exact 13-leaf original resource recovery, its proof, and the environment. This is a broad inventory, not a compiler-minimal dependency trace. Lock SHA256: `459e8ad491ee93940d295ba24b88c0f3926f8edce2a1ce07e4a79c0fdcaf37f6`.
- The original candidate's CombatPractice source pin predates the accepted 188-response predecessor. Its exact two changes (cast completion guard and reply consumer) were statically reviewed before compilation; the original query and inspection API/correlation are unchanged. The original candidate manifest remains preserved; the actual input lock records the newer tested bytes separately.
- No production or fixture repair occurred during execution. The 13 original resource leaves were additionally byte/OID-verified by the integrator and included in its local deduplicated resource recovery supplement.
- Logs: `integration/validation/mobile-equipment-bag-inspection-build-first.log`, `mobile-equipment-bag-inspection-run-first.log`, and `mobile-equipment-bag-inspection-godot-first.log`, each with a natural-exit file. Exact hashes are in the validation receipt.

No Host, TCP, item mutation, RNG or rendered UI/pointer test was run. The existing read-only request and server projection are unchanged; actual layout and mouse acceptance remain visual checks with the original resources present.
