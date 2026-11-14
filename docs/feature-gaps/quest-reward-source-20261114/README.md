# Original task reward fields: preserve identity before execution

Fixed original schema: `jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`. The rebuilt read-only NPC catalog is pinned at `xinWuLin@c9bb27c9`; this is a source comparison, not an original server reward trace or permission to grant rewards.

## Currency and item schemas

- `ChequeType` distinguishes `Exp=1`, `Gold=11`, `BindGold=12`, `Prestige=17` and many other domains. Type 11 is not type 12. This enum does not by itself establish that rebuilt Adventure `Cash` or another profile's currency is the same durable domain.
- `QuestCheque` stores a byte type and unsigned 64-bit amount. `QuestChequeReward` additionally stores `isExtra` and floating-point `chance`. An adapter that retains only type/amount loses source data.
- `QuestItem` stores item type, count, career and gender requirements. `QuestItemReward` additionally stores extra/binding flags and chance. Source item type is not an instance ID, a GS genre/detail/particular tuple, or a recovered stack policy.
- The inspected classes only serialize these fields. In particular, `chance=0` is preserved as zero; this evidence does not establish whether the original producer treated zero as a special unconditional value, a probability or another convention. Do not independently infer either “never awarded” or “guaranteed.”

## Concrete source task 487

The exact read-only catalog contains matching publisher/verifier copies of task 487, 风云初现. Publisher: map 2 / spawn 13588 / prototype 1116. Verifier: map 3 / spawn 13675 / prototype 1188. Minimum level 10, career mask 0 and no source prerequisite tasks. These are source requirements, not proof of current deployment readiness or player eligibility.

The source rewards retain:
- type 1, amount 1240, extra false, chance 0;
- type 11, amount 1000, extra false, chance 0;
- item 34501, count 99, career/gender 0, extra false, binding false, chance 0.

The source Talk condition retains type 1, prototype IDs [1188], count 1, args [0,0] and the remaining original condition fields. A serializer does not establish the event producer or authorize replacing the condition with mere map arrival.

## Rebuild boundary

Task 487 cannot be adapted as an XP-only task with the other rewards dropped. Nor can item 34501 ×99 be passed through current singleton crafting/storage contracts. The original item prototype and its capacity/stack semantics remain a separate evidence requirement; a NEW appearance-only mapping to a GS medicine is not that evidence.

A complete new implementation needs a fresh-save deployment and a single authoritative task/reward receipt covering all chosen reward semantics, capacity/weight, identity, experience and currency changes. Replays must not grant again, and partial reward failure must not mark completion. Existing saves are not automatically migrated or backfilled. If a temporary NEW rule is chosen later, record it as a deliberate difference, not recovered original semantics.

No runtime quest admission, automatic accept/submit, item generation, currency conversion, old-save migration or protocol permission is added by this document. Read-only source planning is not a playable or fully accepted task.
