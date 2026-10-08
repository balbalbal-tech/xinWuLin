# Normal novice → Shaolin route: bounded source plan

Status: SOURCE_ONLY_NOT_IMPLEMENTED. These are finite source findings and proposed dependencies for later development. They are not implemented features or runtime/visual acceptance. Original GS was not executed.

## Recommendation and finite endpoints

The next implementation slice should finish **279–283 from a real ordinary character after278**, preserving earned inventory and EXP: collect five actual rabbit tails, turn in279, visit百晓生 for280, return to野叟 for281, craft one窝头 and finish282, manually spend earned EXP to reach10, choose少林 via283, use the source门派接引人 transport, and meet玄慈 onGS204 to finish283. This is a male-character Shaolin slice; female characters may complete279–282 but must receive a truthful unavailable-Shaolin response at283. Do not alter their sex or silently assign another faction.

A separate later endpoint is **293–300→302, then actual skill33 passive and skill34/176 activation including the changed175 ordinary attack**. It is not enough to set two learned IDs or play an animation. Keep35 outside this endpoint until real income supports level12 plus its teacher fee.

From the confirmed8/146EXP/21potential/850copper state, the quest-only baseline is:
-279: +300EXP, total446, still8
-280: +500EXP/+50copper; manual8→9 costs643, leaves303EXP/potential24
-281: +500EXP, leaves803
-282: +500EXP; manual9→10 costs965, leaves338EXP/potential28
-283: +500EXP, leaves838EXP
-293–300: eight ×20EXP, leaves998EXP
-302: no EXP or cash prize

These are a **quest-only lower-bound ledger**, not values to write over the real character. Rabbit kills may yield additional actually computed EXP; any lawful extra cash must also remain. The finite recipes grant0EXP. A level10 character with exactly998EXP needs another3562EXP to pay level11(1302), level12(1758), and skill35(1500), before any other spending. The900 quest-only copper is enough for35's750 fee, but that alone does not unlock it.

## Required prerequisite: ordinary profile and growth-history migration

This is a blocking dependency before283, not optional cleanup after skills. Exact current files are relative to the existing project:

- `server-business/Online/OrdinaryGrowth/OrdinaryGrowthService.cs:192` (`Eligibility`), especially195–198, permits only the known creation profile, no isolated CombatSkills/ActiveSkills owner, Sect0, Route0, CombatResources null, MaxHp100. It additionally requires live HP and FightState0 at199 and rejects pending2024 timer at201.
- `server-business/Online/OrdinaryGrowth/OrdinaryGrowthService.cs:213–246` (`Validate`) requires growth policy/version1, the original EXP/module hashes,1–11 sequential receipts, Sect0/Route0/MaxHp100/null resources, actor.Level == receipt count+1, and actor.Potential == sum of receipt potential gains. The per-receipt and timer schemas enforce target/cost/gain, unique request ID, generation, monotone revisions/times, exact logical handle and delay, and timer completion invariants.
- `server-business/Online/OrdinaryGrowth/OrdinaryGrowthModels.cs` owns StoredOrdinaryGrowth, StoredOrdinaryGrowthReceipt, StoredOrdinaryGrowthTimer and OrdinaryGrowthPolicy. Historical receipts are operation evidence, not copies of current EXP/HP.
- `server-business/Online/BusinessStore.cs:110` calls OrdinaryGrowthService.Validate as part of whole-store validation. Consequently a direct283 SetPlayerFaction(1) makes an otherwise legitimate existing upgrade-history snapshot fail with ordinary_growth_schema.
- `server-business/Online/Adventure/AdventureCreationService.cs:79` requires an exact existing task dictionary domain; `AdventureInitialPolicy.cs` defines the old creation/profile identity and task whitelist. New3017/3360 and optional NEW resource fields need a versioned validated adoption, not extra dictionary entries that bypass validation.
- `OrdinaryGrowthService.cs:145–153` validates before/after a staged operation and preserves currentHP, MaxHP and cash across a manual level purchase. A migrated school profile should preserve that no-autoheal/no-unpriced-resource-change rule while allowing a previously earned passive MaxHP that is no longer100.

Required design: add explicit, authenticated, versioned ordinary progression-profile transitions for the pre-sect novice → Sect1/Route0 state at283, and Sect1/Route4 plus ordinary learned/passive/resource state at302. Retain the creation provenance and all original growth receipts byte-for-byte where the historical format is unchanged; introduce a separately identifiable migrated validation domain instead of rewriting the old source hashes/costs or calling an ordinary actor isolated QA. All new current-state domains must have evidence in the committed transition history. A v2 compatibility reader may retain v1 historical receipts, but an unversioned relaxation of every v1 check is not a migration.

Never drop OrdinaryGrowth or its receipt list to make faction/HP changes load. Never renumber old request IDs/timer handles or manufacture a replacement level/potential history. Carry pending2024 state, reserved snapshot capacity, generations and current actor/player revisions safely. Prefer completing a pending timer before the faction/route transition; if carrying it through is selected, prove one original continuation and no lost/extra firing.

Separate total earned potential from current unspent/allocated potential before any allocator or ResetProperty becomes active: the old equality currentPotential == sum(growth gains) only holds while nothing has been allocated. A migrated profile needs a conservation invariant over actual allocation/refund history, not fabricated starting attributes or a deleted growth ledger. ResetProperty must restore real allocated points into the same earned pool.

The first route performs8→9→10 before travelling because the source Shaolin transport setsFightState1. Subsequent manual growth must retain or explicitly extend the existing fight-state availability rule through a deliberate ordinary stance/combat lifecycle; removing the check to avoid a rejected upgrade is not a legitimate migration.

Required migration tests before either endpoint can be called complete:
1. Load unchanged known v1 ordinary male/female saves with real1→8 and1→10 receipts; validate no level/EXP/cash/HP/task/item/potential/history mutation.
2. Upgrade a real character normally, finish pending timer, atomically migrate+finish283, save, reconnect and cold-load through BusinessStore.Validate. Sect1/Route0 and original receipts must coexist validly; rewards occur once.
3. Reject a snapshot edited toSect1/Route4/resources/MaxHP≠100 without the corresponding admitted transition. Reject wrong/missing migration version, source identity, actor generation and competing route transition.
4. Replaying any original upgrade request after283 or302 returns the same historical outcome without another EXP charge, another level, another potential gain or a new timer. Conflicting reused IDs still reject.
5. Migration during pending2024, failed checkpoint, capacity exhaustion and a lost reply must either defer the transition or atomically preserve and later fire the original timer once; startup/reconnect must never silently discard the history.
6. Continue legitimate manual growth within1–12 after school adoption when its normal availability/resource conditions hold. Source costs, Lua OnLevelUp, one-shot timer policy, gas/mana ownership, and currentHP/MaxHP preservation remain consistent with the migrated domain.
7. At302, stage route4, gifts,33 passive,34 ownership,resource/stat admission and ResetProperty with the profile-version transition in one durable proposal. Inject failure between each effect and before save/publication; cold loading must observe either complete prior state or complete next state.
8. Exercise actual potential allocation and reset: historical gains remain unchanged, unspent+allocated conservation holds, reset refunds exactly the actual spend, and currentHP is not autohealed. Passive regeneration/maxHP rebuild must not mutate the historical upgrade receipts.
9. Reject malformed/discontinuous receipts, missing/null potential, duplicate timers, fake120/QA ownership, unknown old profiles and stale actor/player revisions under both schema versions. A compatibility reader must not weaken unrelated invariant checks.

No migration was implemented in this preparation task.

## Exact task graph

All rows below are from GS commit5988037fa7f800370581c30c23d3b12a37655a9c. Full source dialogues, table line numbers, conditions, prizes and ordered expressions are in route-source-contract.json. Every selected row has action/prize room-and-weight checks3;50. In these rows Ex_Condition1 means completed previous task, throughgtask_head.lua:check_ex_task; it is not unconditional true.

| Task | Contact and source condition | Acceptance | Completion, in source order |
|---|---|---|---|
|279 开启储物箱|物品保管人→same;278 complete; finish condition295 owns5 ×(2,1,2)兔尾|241: add1 to3359|Delete five tails using normal item-condition completion path;250:+300EXP;7003 unknown/missing|
|280 了解十大门派|物品保管人→百晓生;279 complete|241|251:+500EXP;245:+50copper|
|281 门派问答|百晓生→野叟;280 complete|241|251:+500EXP;256:(2,96,79)新手头饰包|
|282 窝头送野叟|野叟→same;281 complete;294 owns1 ×(1,1,1)窝头|241|Consume one窝头;251:+500EXP;968:MainTask_New21B statistic;1099:set3359=20|
|283 加入门派-少林|野叟→玄慈;(347 OR302) AND822 AND805 AND304|969:MainTask_SL_B statistic;1098:set3359=21|251:+500EXP;783:SetPlayerFaction(1)|
|293|玄慈→玄明;305=task283 complete|257:add1 to3360|246:+20EXP|
|294|玄明→伙工头;293 complete|257|246|
|295|伙工头→玄明;294 complete|257|246|
|296|玄明→拜山香客;295 complete|257|246|
|297|拜山香客→same;296 complete;823 owns3 ×(1,1,1)窝头|257|Consume3窝头;246:+20EXP;704:(2,0,5)腊八粥|
|298|拜山香客→玄明;297 complete;824 owns(2,0,5)|257|Consume腊八粥;246|
|299|玄明→玄慈;298 complete|257|246;258:(2,96,80)少林派外装包|
|300|玄慈→same;299 complete|257|246|
|302 加入流派-少林武宗|玄慈→玄苦;306=task300 complete AND307=3360==8|257:add1 to3360|261:飞鱼手(0,0,10001,1,1,-1,-1,-1,-1,-1,-1);981:MainTask_MenPai4E statistic;761:SetPlayerRoute(4);793:LearnSkill(33);794:LearnSkill(34);782:ResetProperty();851:(2,96,105)师门推荐信|

283 expansion:
-347: source player effective level (reborn-count×100 + level)≥10
-302 condition ID, distinct from quest302: task282 already completed
-822:gf_IsPlayerRoute()!=1, meaning no valid advanced route in its source route table; do not substitute faction==0 and claim identical behavior
-805 condition ID, distinct from storage task805:GS sex1
-304:task3359≤20

302 admission is checked while3360==8; accepting it immediately makes3360=9. Persist9 as the accepted/final branch value. This increment also fences the sibling301/303 route choices. Do not require3360==8 again as a completion invariant or assign two routes from stale menus.

Selected source dialogue evidence:
-279 asks for five兔尾, then says it will open storage
-282 directs F5技能界面→生活→江湖技艺→窝头
-283:玩家“我决定加入少林”；野叟祝一路顺风
-293/294 send the player to玄明, then伙工头 beside the stream to bathe
-296/297 send the player to拜山香客, who trades腊八粥 for窝头
-300 explains三大路线 and warns the choice is permanent
-302 selects武宗, names达摩堂首座玄苦, and the finish dialogue explicitly says重洗潜能

The table contains no additional quiz condition for281; do not invent questions/answers merely because its title says门派问答. The actual full wording remains in the extracted dialogue rows.

## Items and ordinary acquisition

**兔尾** is source item(2,1,2), weight0, level1, maximum stack9999 inother.txt line10. The source NPC rows named小白兔(line329) and小灰兔(line330) point to136 and137 drop files. Read only the approved named scalar fields recorded in JSON:
-小白兔 raw level2, raw HP50, raw EXP1=2/EXP2=2, drop count1, npcdroprate136.ini
-小灰兔 raw level5, raw HP104, raw EXP1=6/EXP2=6, drop count1, npcdroprate137.ini
-Both files haveRandRange1000000 and first item entryGenre2/Detail1/Particular2/RandRate500000
-The generic row named兔子(line208) usesnpcdroprate095.ini, whose selected entries do not contain this tail. It is not the correct source drop row for this plan.

These values do not prove final effective HP/EXP after original scaling, the full native drop draw schedule, original respawn, placement, or loot ownership. No attack-column16 parsing was done or is needed for this source plan. A bounded implementation can choose the NEW policy described below, but must not present500000/1000000 as proof of an original independent50% Bernoulli algorithm.

**窝头** is recipeID1 insettings/skill/compose/recipe.txt line2, Belong1, produced triple(1,1,1), required recipe skill level1, StaminaCost2, ExpGain0, RecipeDetail1, MakeTime54. All material and tool quantities are blank; no material or tool is required by this row. The family is called家传技艺 in currentskills_compose.txt while quest dialogues say江湖技艺; preserve this versioned naming difference. One loaf is required by282, three more by297, so four crafted loaves consume8 source stamina units. Initial life-skill/recipe ownership, starting stamina and MakeTime54's runtime unit are not proved by this recipe alone.

usable.txt line40 defines the same(1,1,1) food and stamina-recovery magic. Do not interpret or enable eating it as part of the first craft-to-quest slice unless that effect is implemented. Crafting must create actual owned inventory; turn-in must consume actual instances/quantities.

**腊八粥** here is(2,0,5), weight2, max-stack1, level1 inquest.txt line6. The remote excerpt is saved with source blob identity, but full original-byte/hash verification has not been performed for that file. Do not substitute the unrelated(2,111,128)帮会食物 with the same name.

**飞鱼手** must use(0,0,10001), weapon.txt line974, not similarly named ordinary(0,0,3). The row supplies weight35 and its own equipment metadata; these are not automatically native final damage or animation bindings.

The headgear/outerwear bags and recommendation letter have item-use scripts. First endpoint may grant the真实 unopened bag with a truthful unsupported-use state. Do not silently make an unusable bag disappear or claim that clothing/career-follow-up is implemented. Later full character presentation should recover those scripts and body-specific assets separately.

## Transport, named contacts and presentation

Source泉州/npc/门派接引人.lua includesfaction_head.lua and callslist_content(1). The selectedfaction_head path is free:moneygo() returns1; earlier cash checks are commented. Selecting少林 callsCleanInteractive(),NewWorld(204,1501,3328),SetFightState(1), in that order. No level/faction prerequisite was found in this selected path. The source menu explicitly names门派接引人 and offers the school destinations.

Generic task dispatch is a separate source path:npc_talk.lua builds names fromgtask_main, requiresIsNewTaskSystemOpen()==1, includesGS100 and204 inMap_Information, then dispatches byGetTargetNpcName. Therefore a local玄慈/玄明/伙工头/拜山香客main() lacking task dialogue is not evidence that the quest is absent. Do not route this slice through legacyfaction_main_sl task1001, which belongs to a different chain.

GSnpc_search.ini provides **locator hints, not authoritative recovered spawn/navigation**:
-泉州百晓生:GS100,(1415,3057)
-少林方丈 /玄慈:GS204,(1599,3182)
-玄苦:GS204,(1572,3122)
-玄明:GS204,(1540,3154)
-拜山香客:GS204,(1530,3378)
-伙工头:GS204,(1418,3264)

There is a precise Unity presentation lead for泉州百晓生 (entry1467/spawn24870/model4252→npc_10132, x64.1633/z39.2458) and门派接引人(entry1138/spawn22611/model4071→npc_10041, x77.8/z53.1). These are display contacts only; GS↔Unity pairing and server interaction positions remain an explicit NEW adapter, as in the existing Quanzhou policy.

A玄慈 presentation model exists (entry1001/model4023→npc_10018), but its inspected Unity spawn13154 belongs to novice village map1, not Shaolin. Reuse of that same character appearance at an explicitly NEWGS204 contact can be proposed; do not pretend its novice-village spawn proves a Shaolin spawn.

**Resource recovery status**
-9 glTF/bin/PNG files for百晓生、接引人、玄慈 were verified against Git blobs and recovered and verified separately; their original bytes are not included in this overlay. Their exact repository/ref/path/Git blob/SHA256/bytes are inSTATIC_RESOURCE_IDENTITIES.json. No new runtime resource has been installed; all three glTF dependency sets were verified separately.
-Shaolin map's four exported files are verified to exist remotely inbalbalbal-tech/xinWuLin@734547111a317ff8f5a90921732b79f7bcfe398f. They have not been downloaded;STATIC_RESOURCE_IDENTITIES.json records exact sizes/blob IDs, and catalog-expected map SHA256 separately.
-Current source manifest advertises Shaolin10007 as converted, but its21,694,648-byte map.json is not installed in the candidate. A catalog row is not resource closure. Geometry/rendering/ground/nav and881 texture references must be recovered and verified before client travel.
-Rabbit presentation mapping and Shaolin-local models for玄苦/玄明/伙工头/拜山香客 are **unresolved mappings in inspected data**, not proven missing from the upstream repository. Do not substitute fake models, and do not claim upstream absence.
-Skill33/34 icons are locally available inUI_Skill_2d6a19a9b3.png.33 has no explicit cast animation in the inspected display record, consistent with passive presentation.
-34 has display actionskill_sl_3001, ready effectsfx_sl_skr3001_sf attached to both$zuoshou/$youshou, andcmjyA sound variants. These are exact display identifiers, but verified upstream file path/blob/size is still unresolved. No local corresponding clip or admitted effect renderer was found. Do not guess a body suffix/file or claim missing upstream.
-The no-Godot constraint means these are static checks, not rendered evidence.

## Explicit configurable NEW proposals

These are proposed implementation policies, not silently recovered original behavior. Record them in a versioned source-gap/configuration ledger and in the release's user-visible differences.

1. **279 unknown prize7003**: keep task ID, five-tail turn-in, +300EXP and all known ordering; record an explicit deferred-unknown-prize marker for7003. Show that the historical storage-unlock effect is not yet recovered. Do not claim storage works merely because279 completes. The separately inspectedglobal/路人_物品保管人.lua requires level10+ten tails and sets task805=2. This is a conflicting legacy path, not evidence for7003. If a working temporary storage unlock is chosen, name it NEW, implement usable deposit/withdraw/persistence, and do not label the inferred805 binding original.
2. **Crafting**: choose an explicit finite starting stamina/maximum and a confirmed initial recipe/life-skill policy for known ordinary profiles; proposed100/100 stamina and family1 level1/recipe1 unlocked, each craft costs2 and yields one loaf. ProposedMakeTime54 maps to3 seconds under a NEW18-tick/s bridge. No passive stamina regeneration, eating or offline craft completion is implied. Define interruption/refund/retry behavior and persist paid/pending/output receipt atomically. These proposals are adjustable; neither the resource start nor54's unit is proven by source.
3. **Rabbit encounter**: use an explicitly admitted ordinary encounter spawn and scalar policy, not recovered original spawn assertions. One proposed finite drop policy is a single server-owned draw in[0,999999] per committed qualified death, tail on draw<500000, with a persisted seed and death/loot receipt. This adopts the source weight/range as a NEW scheduler. Other drop-table categories remain visibly unsupported unless implemented. No extra story EXP is added. Effective HP and reward scaling require either admitted existing kernels with validated inputs or a named NEW raw-value policy. The stoppedNPC16 branch remains stopped.
4. **Travel/contact bridge**: extend the one canonical ordinary position owner toGS204 with an explicit transform/navigation policy using verified original display resources. Validate walkable arrival and NPC interactions. Do not project204 through the hardcodedGS100 transform. Persist world transition before publishing it; invalidate stale dialogue/movement choices. Selecting source少林 is the destination authorization, not a request to enter any unverified map.
5. **302 gift learning and reset**: preserve the exact source reward order in one staged transaction. A proposed finite gift adapter creates learned base/effective level1 for33/34 with no teacher fee, because those are direct quest calls. Whether nativeLearnSkill itself enforces teacher-like level restrictions is unproved. The normal planned route reaches10 anyway; do not smuggle teacher fees into quest gifts. ResetProperty must have an explicit implementation: refund actual allocated potential and reset to the selected baseline, preserving earned potential, then recompute all dependent fields once. In the current untouched allocation history, earned potential28 remains unallocated; that alone does not establish missing baseline attributes. No current-HP autoheal is justified.

## Required host/core work and acceptance

The detailed dependency matrix is inDEPENDENCIES.md. Relevant existing seams areStarterStory/StarterTown catalogs and finite story transactions, OrdinaryGrowth, canonicalAdventurePlayerState, AdventureNavigation, and source arithmetic/ownership components. ExistingCombatSkills1228 andActiveSkills35 profiles are explicitly isolated QA and cannot be reused by adding a flag to a normal actor.

First279–283 endpoint acceptance must prove:
-Start from fresh real male and female261–278 saves; migrate only their validated known ordinary state. Extend allowed task domains with3017/3360 and any explicitly chosen storage/life fields; no arbitraryGetTask→0
-Normal hunt→source-identified tail drops→actual pickup→five-tail turn-in; double kill/pickup/lost reply cannot duplicate rewards; raw and effective HP/EXP remain distinguishable
-Normal F5 life panel crafting, resource cost2, pending state and timing policy, one output, no EXP, actual282 turn-in; full bag/weight/interruption/reconnect do not lose or duplicate items
-All279–282 dialogue pages, required NPC contact/range, current task and item checks, ordered rewards, stored deferred7003 marker, and replay idempotency
-Manual upgrades use existing OnLevelUp/timer callbacks; preserve actual earned EXP/HP and potential; do not copy the quest-only ledger into state
-Male can take283; female cannot; valid existing route, already accepted/completed task,3359 beyond20, stale menu and competing requests reject
-Free source接引人 transport plus a visible source Shaolin map and actual玄慈 contact; no map/spawn/name alias fabricated as source truth
-283 complete gives exactly one500EXP and faction1; persist through reconnect/cold reload; no automatic route4 or skills granted early

Later302/33/34 endpoint acceptance must prove:
-All eight3360 acceptance increments, actual3-loaf/porridge exchange, exact ordered gifts and one route selection;3360=9 after302 acceptance
-33 is an owned passive with real effect admission/removal/rebuild, all12 source state entries accounted for, effect-owned modifiers, currentHP/MaxHP/mana/gas and stat units validated; relog/relearn cannot stack twice
-34 actually spends30 mana, observes source weapon/horse/faction/route/admission constraints, applies/removes state, aggregates gas under its explicit gas limit and correctly handles176 and175 common-attack replacement
-175 uses its sourceType0/Series7/damage_life coefficient75 atL1, not35's full combo or a fabricated fixed damage; native/NEW inputs, hit chance, HP change and authoritative results remain reviewable
-Source34 display clip and both hand effects play under server event identity; interruptions, zero mana, full gas, repeats, relog, map change and source-empty passive presentation are tested
-Never report “all skills tested” from this finite route;35 and the remaining tree are still later work

## Source validation performed

extract_route.py ran successfully:14 selected tasks,28 dialogue rows, every referenced condition resolved, only prize7003 unresolved, quest-only ledger10/998/28/900.21 newly recovered GS files were reconstructed byte-for-byte and matched source Git blobs, then SHA256-recorded. Thequest.txt excerpt has explicit partial-verification status. Nine original exported client asset files matched exact Git blobs; no visual test was run.

Main deliverables:
-route-source-contract.json: exact selected tables, dialogue, raw rabbit scalar fields, recipe and arithmetic ledger
-STATIC_RESOURCE_IDENTITIES.json: local presence/absence and inspected presentation identifiers
-STATIC_RESOURCE_IDENTITIES.json: nine fully recovered file identities
-STATIC_RESOURCE_IDENTITIES.json: remote-only map metadata and unresolved mapping distinctions
-VERIFIED_SOURCE_IDENTITIES.json: recovered GS bytes/hashes
- Original source/resource bytes are deliberately not included here. Identity manifests retain verified hashes and permanent source links for later admission.

