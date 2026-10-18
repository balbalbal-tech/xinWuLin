# NEW read-only current equipment test attributes

## Status

Locally validated only; publication remains paused pending fresh user confirmation. This batch follows the locally accepted EquipmentCombat31 profile and does not change its save schema or capability flags. The Host/production Networking fixture passed 117 finite checks over actual local TCP. Godot C# validation is recorded below; no rendered UI acceptance is claimed.

## Actual missing display and misleading wording

The mobile backpack's item tooltip currently contains equip/unequip, the original item name and icon diagnostics. `MobileEquipmentItem` retains only storage/slot/serial/Guid/type/owner/creator, not source Attack pairs. There is no template Attack display to replace. Actual weapon pairs are held in `StoredMobileWeaponInstance.PhysicalPacked/MagicPacked` with immutable seed/time and rebuilt/validated on cold read. EquipmentCombat also has the actual projected physical/magic pairs, but only in server receipts.

The old NPC weapon entry and claim panel said weapons did not increase Attack. That remains accurate for the old appearance-only profiles but was misleading for the new EquipmentCombat profile, where physical projection changes. This batch changes those two messages only for EquipmentCombat and preserves the statement that these physical-only weapons do not increase original Type1 GS35 damage.

## Narrow source and wire contract

- Reuse `MobileEquipmentCombatPolicy.ProjectKnown`, extracted from the exact already validated damage path. Both real damage and inspection call this one pure function: known packed20 inputs, pinned `faction_bounce` prefix, and source zero-modifier60877c projection. It does not initialize, sample or advance an RNG and does not persist anything.
- Resolve current wire Storage0/Slot10 through the existing authoritative combined inventory getter; bind exact character/generation/Guid/Serial to the saved weapon instance. Native GS weapon slot2 remains a distinct namespace. No template mean or client reconstruction is used.
- Use existing NEW2430/2431 practice state query/reply. `OrdinaryCombatState.EquipmentInspection` is omitted unless EquipmentCombat is negotiated, the current state is saved/admitted, and all bounded inputs are known. Level1 and old appearance-only equipped items produce no numeric view. Missing is never represented as zero Attack.
- The immutable NEW DTO carries current character/generation, actor revision, server preview revision, total physical/magic pair and optional actual weapon Guid/Serial/type/durability/physical/magic pair. Empty weapon is genuinely empty, not an unknown instance. It does not add guessed properties to original82/106/417 ItemProp serialization, expose seeds, or claim original normal-bag attribute protocol restoration.
- Existing source boundaries remain unchanged: explicit NEW five bases10, zero corrections, actual level2/route0, no pet, only known spear/bow source instances or empty weapon. Physical and magic ranges are attributes, not final damage. GS35/177/178 still use Type1 magic.

## UI and lifetime

The existing original NPC template gains `查看测试属性（NEW只读）` under the EquipmentCombat entry. It reuses the retained lesson panel in an explicit read-only mode with Refresh and Close; it does not chain Open/Learn/Supply requests. The page displays the server total pairs, actual weapon instance pairs/durability and equipment revision, plus the NEW test-producer and GS35 magic caveats. Other profiles keep the old entry and wording.

The client only formats server numbers. One explicit request captures current role/scope, Hero object, EquipmentState object and local inventory revision. On response it requires the same lifetime and exact current Guid/Serial/type. It rejects a duplicate request while pending. Equipment Begin/swap/create revisions invalidate the previous view; a late pre-swap reply cannot restore it. Dismissal discards the pending display ownership. Reconnect, character leave and scope retirement clear the state. Unknown or invalidated data shows a clear not-ready message rather than retaining old numbers or showing zero.

## Actual finite validation (2026-10-17 UTC)

The integrated tree is `integration/equipment-combat-inspect`. All 15 initial candidate leaves matched the author's `FILES.json` (`3eab3670521ff3ceff8a0c3bbc9512f534e205e5b5aa8a3e9201fd2b48c94e96`). The integrator's normalized schema has a different manifest hash, not different source bytes. The initial complete prebuild lock covers 2,675 source/resource leaves including runtime and six external inputs. It was captured before the first compile. A later comparison retained that historical lock and confirmed the only changed leaf was the diagnostic/fixed test Program; production inputs did not change.

- Host plus actual production Networking: three builds, all natural exit0, zero warnings/errors. The first Program was the source-only candidate; the second added diagnostics; the third fixed only test timing as explained below.
- Real finite TCP: the third fresh run passed **117** checks, natural exit0. It uses actual register/create/select/map admission, source261/622 level2 setup, original equipment98→106/99/417, eight measured2430/2431 queries, and one leave/reconnect. It performs no damage cast, teaching, or combat RNG initialization.
- Every measured query retains byte-for-byte equality of the complete serialized in-memory state and on-disk save, and verifies no accepted gameplay frame occurs during the measured frozen-time query. It covers level1 omission, empty weapon, persisted spear/bow instance pairs, old appearance-only omission, duplicate requests, inventory invalidation, pre-swap late response rejection, dismissal, leave and new-scope fresh query.
- The seventh runtime argument was supplied: the actual prior EquipmentCombat successful save, SHA256 `f20d0f323fefedbc77b1c3621cf56471952487b01a6dd73b3d9df6b5c536173d`. Its six original damage receipts were validated through the newly shared pure projection, with the prior object and file unchanged. This was executed, not SKIP, and does not claim a new combat run.
- Legacy optional-field omission is checked by serialization and production capability guards; a second legacy-profile TCP matrix was not run.
- Godot production C# build: natural exit0, zero warnings/errors, elapsed1:29.58. This compiles the actual UI/Business/Networking integration; it does not constitute rendered visual acceptance.

The successful fresh instances are specific saved instances, not universal template values: empty weapon total physical5–5/magic10–10; iron spear instance physical9–30/magic0–0, durability70 and total physical14–35/magic10–10; bamboo bow instance physical9–23/magic0–0, durability50 and total physical14–28/magic10–10. All displayed weapon pairs are decoded from the saved source instance; the client neither samples nor reconstructs them. Another explicitly generated seed can legitimately produce different physical pairs.

### Preserved fixture failures and exact correction

The first TCP run exited134 on the level1 full-state/disk equality assertion. No before-image was captured in that first run, so its specific state difference is not retroactively invented. The second fresh diagnostic run reproduced the assertion failure and recorded accepted frame20→21 during transport polling, with rejected polls0→26. Only four fields changed in both memory and disk: original Idle18C4 and Counter18B0 each4→5, plus metric and player revisions each5→6. At level1 the existing admission code suppresses the optional DTO before `InspectKnown` runs.

The source `Core.Breathe` accepts exactly one pending frame per poll. Holding the test clock fixed does not discard a previously due frame. The fixture now drains ordinary Poll at the same controlled time until a real rejected frame is observed, then captures the read-only baseline. It preserves all original idle/resource/save behavior, retains complete equality, and additionally asserts Accepted remains unchanged during the query. The third run visibly settled its initial pending frame64→65 before baseline and then held65→65 throughout the first read. Production Breathe, resource restoration, persistence and projection were unchanged. Both failed logs and saves remain preserved.

Final test Program SHA256: `a7960ee49df1a762349cd73d4f28209546c47295d0a0adbb889c2092c6f46f78`.

### Logs and validation boundary

- `integration/validation/equipment-inspect-build-first.log`: exit0, SHA256 `2d54cb602aea37d5010ce3d4fce6162be1a200578afa35043846991e74d57985`.
- `integration/validation/equipment-inspect-build-second.log`: exit0, SHA256 `779d1c024b0c84bfab6a8319c8a81e4387297d9ada0d55dd4ffa272cdfac9466`.
- `integration/validation/equipment-inspect-build-third.log`: exit0, SHA256 `ae2ca4c605152c5cc6cada1739a4da5e657e333a4c4189c84914d95e9dacb0ce`.
- `integration/validation/equipment-inspect-tcp-first.log`: exit134, SHA256 `623bf8c6816798b932e8250d6642c096c717385caff4d2faf3669390b880dbf2`.
- `integration/validation/equipment-inspect-tcp-second.log`: exit134, SHA256 `5732d8171512355109471ab21115cad544f244f798960f0aefd3c892fb94329d`.
- `integration/validation/equipment-inspect-tcp-third.log`: exit0, SHA256 `0530954383750862173b516d84925b737f7f254c41a208f3ec628ef41aafe0ee`.
- `integration/validation/equipment-inspect-godot-first.log`: exit0, SHA256 `2b9736c1a8fbea10ac9c36f50b0477543553325f0901454e9ff7acccea5a41de`.

No original GS executable, Windows double-click, rendered UI acceptance, original ItemProp attribute restoration, new combat damage run, or expanded legacy-profile regression is claimed. Publication and Library upload remain paused; these results are local validation only.
