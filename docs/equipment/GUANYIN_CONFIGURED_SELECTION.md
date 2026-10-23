# 观音莲同机制配置扩展

Selection revision3 preserves the existing九转回魂丹 entry and adds only观音莲1/0/422. No production C# file changes, no per-ID handler, no relaxed profile predicate. The static480-row scan found this is the only additional row meeting the existing immediate-percent profile after the four existing medicines are excluded.

Source: GS5988037fa7f800370581c30c23d3b12a37655a9c, settings/item/usable.txt physical474, full-file SHA3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7, raw content row SHA562f033004ccedd693067feee403e2800a20706896eb9e04f6d0f2a25fd05fb0. All30 source fields are retained. HP66%, no MP effect, weight0, stack999, original cooldown18, effect199. Source18 remains evidence, never milliseconds. No trade or purchase ability is implied by any field or description.

NEW isolated rule remains one unit once per selected action/character. Consumed stock cannot be replenished by repeating the selected command or legacy grant-potions. New selection identity d43d352210bd7637818dc90e4b82bb516be2c191e26ed7e2bf2cd4963fd7b954 is shared by the two distinct configured-consumable actions, not confused with equipment selection or legacy null grant identity. Embedded/external bytes must match. Use a new isolated test save; no migration or deletion is supplied.

Source effect199 is shared with续命丹1/0/42. The existing runtime uses one cooldown dictionary keyed by effectID. Therefore both medicines share the existing NEW1000ms cooldown. This batch does not create per-item cooldowns or reinterpret source18/3240 as timing. Existing27 equipment/legacy items retain their data and grant semantics; current maximum bag occupancy under these grants is56 cells, not64.

## Prepared real-code tests
Source test verifies both deployed rows against complete GS tables. Policy test exercises generic grant/66% restore/consumption/recompute and distinct selected actions. Its isolated resource fixture proves the arithmetic, not full combat history.

Service/Store test uses existing configurable fixture rules HitPercent0 and cast CooldownMs100, with MonsterRetaliates unchanged true. These test-only rules are validated normally and reused on Store reopening; production defaults are untouched. Real level/learn/equip/travel/cast commands create a replayable injury. There is no direct HP/MP mutation or fake ledger entry. Positioning alone uses the already established legal-monster-cell fixture pattern. Existing authorization/contact callbacks are test inputs, not an actual game proximity acceptance test.

The real command sequence uses legacy60 first, then verifies configured66 is rejected within the same group until1000ms. After configured66 succeeds, the reverse legacy60 attempt is rejected within1000ms. Explicit checks include999ms denial and1000ms success, actual HP increase/formula, quantity1→0, no use records on denial, once-only rejection, legacy990 refill isolation, receipt identities, normal Store save/replay/reopening and conserved zero-stock history. All files remain inside a GUID-named new test directory, with no deletion or old-save mutation.

No C# compilation/tests or game acceptance ran here. Only Python static source/hash/preservation/timeline checks ran.
