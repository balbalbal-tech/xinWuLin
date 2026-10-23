# 九转回魂丹配置选择：隔离 CombatTest

This batch changes selection data, not per-item C# dispatch. Revision 2 contains exactly source tuple 1/0/32 (九转回魂丹). Six complete GS tables remain the identity authority; usable.txt physical line 84, raw content row without CRLF, all 30 cells are copied exactly. Item source SHA is 3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7; row SHA is 9c427ce62192c89d3c4402eefbd197b9e8222bf4e85614da65c152333ed3a26a.

Selection SHA256: c105eccc3c0c1ef2226fb5eb6b1e52a2cc570cf4d4dd7d2b3edbaba1871ce03d. Embedded and external selection bytes must be deployed together. This identity is carried by the typed consumable grant receipt and checked by normal save validation/recomputation. It is separate from equipment and legacy potion identities. Use a new isolated test character/save; no save migration or removal is provided.

## Source versus NEW rules
- Source: immediate HP100% and mana100%, stack9999, weight0, effect190, original cooldown cell5400, empty script/duration and identical alternate effect pair. The two pairs are alternatives, never doubled.
- NEW test rule: the selected command grants exactly one unit once per character, even after that unit is consumed. Existing legacy grant-potions remains a repeatable refill to990 for its own three definitions only.
- NEW existing shared use rule:1000ms cooldown. Source5400 is retained as evidence, NOT interpreted as milliseconds or advertised as restored original timing. No wound cure, resurrection, tick effect, condition script, shop purchase or price is inferred from descriptive text.
- Existing source/profile validation, NPC lease, owner/auth/role, canonical action, budget, receipt and replay guards remain mandatory. The source description saying 商城有售 is not a transaction capability.

## Prepared tests, not execution evidence
ConfiguredConsumables verifies actual deployed source cells and strict rejection. ConfiguredEquipment/Policy exercises real grant/use/recompute, selection identity forgery rejection, exact1→0 consumption and old990 independence. ConfiguredEquipment/Service exercises real Service commits and normal BusinessStore Save/OpenStore, auth/menu/refusal/replay, persistent issuance history after item removal and separate legacy receipt identity. No mock production types, stub parser or reflection is used. The existing fixture supplies explicit authentication/contact callbacks; this tests Service guards, not actual game-world proximity.

The Service runner now creates a GUID-named child directory under the supplied test parent. It never opens an existing test save and never deletes any data. Reopening uses the directory created in that same test run only. Resource deficit is created by actual level/learn/equip/travel/cast transactions before Use. Only placement on the actual monster legal cell is fixture setup; no HP/mana is manually changed in the Store test. Service asserts MP after Use is strictly greater than before. HP100% is independently tested in the source/Policy tests; this Store scenario does not claim real injury recovery.

Current deployed grant groups can occupy at most55 cells (legacy equipment19, legacy potions30 stacks, appearance2, configured equipment3, this consumable1), so a valid full64-cell inventory is not reachable via these grants. Tests assert the actual bound and reject a malformed duplicated-slot full bag atomically; they do NOT claim to execute a valid bag-full branch. Production generic FreeCells preflight is unchanged.

Only static source/hash/bound checks were run in the cloud. No C# compilation, C# test execution, game launch or real-player acceptance has been performed. This candidate must be independently reviewed before publication.
