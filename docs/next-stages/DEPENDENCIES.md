# Dependency matrix

Status: SOURCE_ONLY_NOT_IMPLEMENTED. Original resources listed here are research dependencies, not payload or implemented behavior.

Status vocabulary: READY_SOURCE means the exact research inputs exist, not that the feature has run. NEW_POLICY means a selected managed adaptation is required. RECOVERABLE_RESOURCE means upstream existence was verified. UNRESOLVED_MAPPING means this inspection does not prove the exact upstream resource identity. NATIVE_GAP means original runtime semantics are not established.

## First279–283 endpoint

| Area | Evidence / source-ready input | Existing seam | Required implementation and completion evidence | Status |
|---|---|---|---|---|
|279–282 table/dialogue|route-source-contract.json contains all rows and exact dialogue|StarterStoryService.Town, StarterTownCatalog, current inventory transaction|Admit finite original rows; previous-task checks; actual item consumption; reward order; duplicate/reconnect/cold-load behavior|READY_SOURCE; implementation pending|
|279 prize7003|Complete local pinnedgtask_prize has no row7003|No known implementation|Deferred marker or explicitly NEW usable storage policy; preserve known rewards; user-visible difference; never claim native805 recovery|NATIVE_GAP|
|Rabbit scalar and tail source|npcs.txt selected named fields;136/137 entry1 and weight/range|TrainingArithmetic and existing combat ownership are potential kernels only|Admit ordinary encounters, field provenance, actual death ownership and loot transfer, RNG/receipt persistence; noNPC16 parsing|READY_SOURCE + NEW_POLICY|
|Rabbit server spawn|No legitimate original spawn binding established|Ordinary navigation/monster dispatch not yet extended|Select/document NEW finite place in admitted world, with actual original rabbit display; do not infer spawning fromworlddb|NEW_POLICY|
|Rabbit appearance|No mapped白兔/灰兔 display identity in inspected current catalog|Only admitted monster天阴死卫 available|Recover original display mapping, model, idle/move/attack/hurt/death resources; no placeholder model|UNRESOLVED_MAPPING|
|窝头 recipe1|Exact verifiedrecipe.txt, usable item row40, source quest crafting instructions|No ordinary life-skill/stamina owner|Versioned family1/recipe1 adoption; known stamina; cost2; timing54 adapter; actual item result; staged craft/replay/interruption|READY_SOURCE + NEW_POLICY|
|Production UI|Existing original skill UI backgrounds/skill panel|Current client skill form|Expose F5→生活→家传/江湖技艺→窝头 from admitted source recipe; progress, resource amount, failure and retry states|UI extension required|
|百晓生 contact|GS100 locator1415,3057; original display entry1467/spawn24870|Current Quanzhou contact/navigation pattern|Add authenticated range-bound contact and exact quest routing using declared coordinate adapter|READY_SOURCE + NEW_POLICY|
|百晓生 appearance|npc_10132 glTF/bin/PNG all verified separately, not included in this overlay|Existing resource loader|Admit original resources through explicit runtime integration; verify source-idle rendering and foot placement|RECOVERABLE_RESOURCE; bytes verified separately|
|接引人 source transport|泉州wrapper→faction_head:list_content(1); freego_to_faction(1)→204,1501,3328 then fight1|Current GS100-only ordinary movement|Finite trusted travel command; actor selection/generation checks; persist position/fight before event; invalidate old menus/movement|READY_SOURCE + NEW_POLICY|
|接引人 appearance|npc_10041 glTF/bin/PNG all recovered|Existing loader|Source contact display and walkable access, no fake model|RECOVERABLE_RESOURCE; bytes verified separately|
|Shaolin map|Remote10007_shaolin map/ground/navigation/rendering identities exact inSTATIC_RESOURCE_IDENTITIES.json|AdventureNavigation currentlyGS100/Unity10025 only|Recover all referenced original files,881textures closure, explicitGS204 projection, walkable arrival, cross-map lifecycle/contacts|RECOVERABLE_RESOURCE; not downloaded|
|玄慈 contact|GS204 locator1599,3182; source comments and dialogues identify少林方丈 as玄慈|Task name dispatcher|Declared alias mapping for presentation, exact server task name玄慈, source map/range checks|READY_SOURCE + NEW_POLICY|
|玄慈 appearance|npc_10018 glTF/bin/PNG recovered; source known binding is map1|Existing loader|Same-character appearance reuse is possible under explicit NEWGS204 placement; map1 spawn is never claimed Shaolin-native|RECOVERABLE_RESOURCE; bytes verified separately|
|283 school assignment|Male, level≥10 OR282, no valid route,3359≤20; source500EXP+Faction1|Ordinary actor faction exists|Atomic admission/progression receipt and persist; reject female/stale/duplicate/other route; no automaticroute4|READY_SOURCE|
|Migration/persistence|Current task whitelist lacks3017,3360; current profile has no life resource|AdventureInitialPolicy/AdventureCreationService/OrdinaryGrowth snapshots|Versioned adoption for known ordinary profiles only, task-bit31 semantics, receipts and capacity; unknown old profiles remain unsupported|NEW_POLICY|
|Source dialogue routing|npc_talk.lua accepts map100,204 and task names; wrappers differ by version|Current finite NPC request dispatch|Route named quest path deliberately; do not call legacyfaction_main_sl1001 as substitute|READY_SOURCE|

## Blocking profile migration before283

This dependency is required before the first faction assignment, and must be expanded again before302/skill33 changes HP and ordinary resources. See PLAN.md “Required prerequisite: ordinary profile and growth-history migration” for the full migration and nine-test contract.

| Current guard | Exact existing path in the existing project | Required change, without erasing history |
|---|---|---|
|Growth eligibility assumes Sect0/Route0/HP100/null resources|server-business/Online/OrdinaryGrowth/OrdinaryGrowthService.cs:192–201|Versioned ordinary novice/Shaolin/route4 domains with separately validated transition provenance. Retain no-QA isolation and legitimate fight-state/timer/resource guards.|
|Cold validation has the same pre-sect restrictions|server-business/Online/OrdinaryGrowth/OrdinaryGrowthService.cs:213–246|Admit transitioned current state while preserving v1 receipt/source-cost/module identity and sequence validation. Direct faction writes without a transition must still reject.|
|Every snapshot invokes growth validation|server-business/Online/BusinessStore.cs:110|Atomic profile transition plus283/302 rewards; validated pre/post snapshots and cold restart after each endpoint. No temporary on-disk invalid state.|
|Receipt/timer models encode source history|server-business/Online/OrdinaryGrowth/OrdinaryGrowthModels.cs|Preserve original IDs, target/cost/gain, generations, handles, due/completed times and revisions. Version compatibility cannot fabricate or discard receipts.|
|Potential currently equals all historical growth gains|server-business/Online/OrdinaryGrowth/OrdinaryGrowthService.cs:223|Before allocation/reset, introduce actual earned/unspent/allocated conservation and refund history; old receipts continue to establish growth earnings.|
|Manual upgrade transaction freezes current HP/MaxHP/cash|server-business/Online/OrdinaryGrowth/OrdinaryGrowthService.cs:145–153|Preserve those current values across each purchase even after source33 legitimately changes the current MaxHP; no level-up autoheal.|
|Creation/task schema is exact|server-business/Online/Adventure/AdventureCreationService.cs:79; AdventureInitialPolicy.cs|Adopt3017/3360 and finite new owners through a versioned schema; preserve original creation provenance and reject arbitrary imported defaults.|

Migration acceptance is blocking: unchanged v1 load, real283 save/reconnect/cold-load, unauthorized field-change rejection, historical request replay after both transitions, pending2024/failure/capacity preservation, legitimate later1–12 upgrades, atomic302 rollback, real allocation/reset conservation, and negative malformed-history coverage. Nothing here authorizes deleting the old growth receipt list or reclassifying ordinary players as mature QA.

## Later293–302 and skill execution

| Area | Proven source input | Host/core addition required | Essential verification |
|---|---|---|---|
|293–300|Eight ordered tasks; each accept adds3360, each20EXP|Finite task stage/bit support and original NPC resource/contact closure|Eight increments exactly; cannot repeat acceptance or reorder turn-ins|
|297/298|3窝头→(2,0,5)腊八粥→consume|Verifiedquest.txt full-byte admission before runtime; actual inventory exchange|No fake food, no unrelated同名帮会食物; full-bag rollback; duplicate turn-in|
|302 route choice|300 complete+3360==8, accept makes9|Single branch choice transaction, stale-dialogue fencing|301/302/303 cannot double-select; retained9 is valid|
|302 item gifts|0,0,10001飞鱼手;2,96,105推荐信; earlier bags|Source item identity/required-level/equipment metadata, actual bag capacity; later item-use scripts remain bounded|Grant exact IDs once; equipment/visual use is separately admitted|
|LearnSkill33/34 gifts|Direct commands in ordered prize chain|A normal learned-skill owner with base/effective level, source-gift provenance and lifecycle; atomic passive attach and resource/stat commit|No teacher fees; no QA marker; duplicate gift does not stack or charge|
|ResetProperty|Explicit command followsLearnSkill34|Known baseline attributes, actual spent/unspent potential history, refund/reset policy, recompute dependence; record NEW where native absent|No lost earned potential, no autoheal, currentHP clamping only under chosen policy; failed reset rolls back whole302|
|33 passive admission|SourceType3/Style1=15/WeaponLimit-1/HorseLimit0/12states|Generalize ownership/admission with ordinary inputs; effect-owned modifier map; addition/removal/rebuild; preserve core semantics only where actually recovered|One attach, no repeated-add on reconnect, correct removal and refresh, unknown modifier inputs reject|
|33 regeneration|life_restore_per10s Z10 andneili_restore_per10s Z15 atL1|Real mana/current-max owner, periodic trusted clock/scheduler, masks/death/ceil behavior; existing1228 kernel is HP-only narrow evidence|Tick/cap/death/disabled/offline/restart behavior; not an immediate full heal|
|33 maxHP/accuracy/dodge|life_max_point_add Z800/B1000; accuracyA–E10/Z1; dodgeA10/B10/C20/D10/E20/Z1|Five known base stats, coefficient arithmetic and units, provenance of derived HP/AR/DR|Actual changed values computed from known stats; no hardcoded QA100 defense/hit values|
|33 remaining modifiers|physicalwound Z0 atL1;weapon_limit1;medica_neili_effect1700;abrade_attack_interval3;max_gas_limit20;observe_perfdodge-100;perfect_dodgeZ4/E30|Explicit domain consumers for every effect, stacking and ownership, native-unit interpretation or documented NEW conversion|Zero-effect entry accounted for; gas max/modifiers real; forbidden weapons/medicine/durability/evasion behavior not silently omitted|
|34 base/cost|subskill1 probability15, factor0 atL1;gaslimit1;effect persist9999/display persist180;cost_mana_point30; source row flags|Normal resource spending; source/NEW time units; state duration lifecycle; capability and weapon/horse checks|Insufficient mana/no weapon/dead/duplicate rejects without spending twice; refund/interruption policy recorded|
|34 state effects|convert_common_attack11468801;physical_parmor_poi_add15;attack_speed40;o_defence25;parmor_dec_no_effect20 atL1|Owned buff state, actual attack dispatch/speed/armor/defence consumers; replace/remove behavior|Before/after real outcomes and restore on expiration/removal; no ownership-only success|
|34 immediate effects|agggas_point1;agggas3_neili_add30;agggas6_neili_add50;agggas10_neili_add50|Ordinary gas accumulator, thresholds/consumption/regen meaning, source/NEW unit and scheduling rules|One cast/one authoritative event; cap, threshold crossings, gas3/6/10 behavior; cannot simply add all mana constants every cast|
|176 subskill|Exact recovered script repeats state/immediate paths; additionalimme_gas_add_probability with no explicit factors|Native subskill semantics or finite versioned adapter; source15 probability and factor0 relation preserved without speculation|Test whether/when triggered; distinct events and no unintended doubled gas/state application|
|175 changed ordinary attack|Exact source175七宝拳法,Type0/Series7/WeaponLimit1,damage_life X75 atL1, probabilityB20/X100|Map packed common-attack state to runtime selection under explicit proof or NEW policy; actual hit/damage/target kernel|Base attack changes while buff live; source coefficient and actually known stats; hit/miss/HP/death verified|
|Packed conversion|11468801=175×65536+1;175 exists with appropriate name|Arithmetic decomposition is a strong source lead, not original consumer-runtime proof|Mark native decoding unproved until source/native consumer proof or declared NEW packed adapter|
|33 display|UI11066/name/icon30037, no cast in inspected record|Passive icon/status presentation only|Do not invent a casting animation or report absent effect as broken|
|34 display|UI11067/icon30021;skill_sl_3001;two sfx_sl_skr3001_sf hand attachments;cmjyA|Recover original clip for actual character body, renderer/effect textures/skeleton hand nodes/audio; synchronize to authoritative events|Both hands, interrupted/repeated/reconnect states; no substitute Luohan35 clip|
|35 later|player12,34.1,1500EXP/750copper; visible30rep test is commented|Real repeatable income before learning; selected teacher adapter|No automatic12, no hardcoded rewards, no imposing a reputation gate absent from selected script|

## Narrow producer/consumer warning

The existing fresh-attribute construction/reset modules create source-derived native storage defaults. They are not a normal player's final base-stat or faction-growth system. ExistingPassiveAdmission1228 /PassiveRegeneration1228 are narrow source components. ExistingCombatSkillProfiles.CreateIsolated explicitly labels host facts asOracleFixture;ActiveSkillService35 requires mature isolated profile data. None of those fixture values establish ordinary mana, root-bone, strength, defence, accuracy, hit points or learned acquisition.

For the first endpoint, keep a small ordinary rabbit-combat host with declared known/NEW inputs and its own audited source-derived scalar bounds, instead of broadening the stopped native NPC parsing. For the later endpoint, use explicit first-class ordinary stat/resource/state owners. Each operation must stage receipt+EXP/cash+inventory+tasks+route+learned state+effects in a single durable proposal, and publish after commit.

Every implementation and visual-acceptance item in this next-stage matrix remains pending. This matrix is a plan, not a passing test report.

