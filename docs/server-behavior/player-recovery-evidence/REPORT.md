# Player recovery assessment (2026-10-06)

## Result

**The examined ordinary Lua/config files do not establish a general death-to-playable recovery contract for the current wanted encounter. Do not add a free/full-HP respawn, pick a town destination, infer a death fee, or turn a special-event revive into an ordinary player right.**

The smallest relevant ordinary healing candidate is one existing inventory medicine, **金创散 (genre 1, detail 0, particular 2)**. Its original item row is explicit, but its life-state execution, use admission, timing and consumption are native dependencies. It is a candidate for the next bounded adapter proof, not a currently proven HP-changing implementation and not a solution for HP=0.

If the immediate product goal is to make a downed wanted player playable without further native recovery evidence, the necessary decision is whether the user wants an explicitly **NEW provisional recovery policy** alongside the existing NEW combat profile. The policy must separately choose recovery eligibility, resulting HP rule, destination rule, costs/penalties, timing, and encounter handling. None of those values or permissions is selected by this report.

## Scope and evidence quality

- Source repository: balbalbal-tech/gs at 5988037fa7f800370581c30c23d3b12a37655a9c
- Current candidate: candidate-wanted-warrant-20261006
- Read-only assessment; only this player-recovery-plan directory was written
- No candidate, source implementation, tests or current runtime files were changed; no builds or source program execution
- No NPC16 parser, settings/npcs.txt content, stopped Lua stderr work, or native disassembly was used
- No whole-repository download: specific directories were listed and named Lua/config files read through the existing GitHub connector
- Eleven relevant original source files were preserved and independently matched to their Git blob SHA-1. The connector base64 transport contains an auto-decoded UTF-8 text view, so the transport itself is **not** the original bytes. A lossless inverse encoding was accepted only when the pinned blob SHA-1 matched exactly. See source-manifest.json and original/
- text/ contains readable GB18030/UTF-8 views derived from those verified originals; line references below refer to those normalized text views
- GitHub code searches returned zero even for RevivePlayer, which is present in a fetched pinned file. Search absence is therefore **not** evidence that no other recovery scripts exist. This is a finite named-path assessment, not an exhaustive repo-wide absence claim

## Current implementation constraints

1. WantedWorldService imports explicit trusted HP once. Import rejects a character already present in the combat store (lines 63-68). It is not an existing heal/revive operation.
2. The persisted player has Hp, Status, Profile, Revision, attack clocks and combat events; there is no recovery receipt, recovery destination or recovery policy (StoredWantedCombat.cs lines 41-65).
3. NPC strikes set Status to downed at Hp=0. The stored event explicitly says: NEW downed state; no original death penalties or automatic resurrection (WantedWorldService.cs lines 360-365).
4. Attack rejects zero HP (line 303). Wanted target talk and fighting admission require positive HP (lines 110-113, 154, 288). Primary reward/spawn admission also rejects zero HP (line 445).
5. WantedWarrantService.TravelAdmission rejects a missing, mismatched, non-alive or zero-HP combat player (lines 297-298).
6. Do not generalize (5) into all travel being guarded: the older NpcLearningService.TransferAdmission (lines 451-466) checks actor travel context, interaction domain, world resources and party state, but not wanted HP. BusinessServer installs a snapshot-capacity admission callback, not a liveness guard. This is a separate integration consideration, not a recovery mechanism.
7. Event validation is damage-oriented: only spawn/attack/miss/death/expiry/source are admitted, HpAfter may not exceed HpBefore, and Damage must equal HpBefore-HpAfter (WantedWorldService.cs lines 672-677). A real healing feature needs an explicitly supported event contract and persisted state migration/validation, not a damage event with a negative amount.
8. CombatProfiles.cs explicitly calls the current attributes/policy NEW and requires a per-player trusted import. Existing MaxHp and combat profile authorization do not establish a revival right or native recovery rule.
9. WantedLifecycleWorlds admits the current town/instance/wanted-map domain. The SL medicine maps 807/809 are outside it. Map membership is also explicitly not movement permission.

## Verified ordinary script/config findings

### Ordinary medicine: the useful next source-backed candidate

[settings/item/usable.txt](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/item/usable.txt)

The table header distinguishes item identity, template price, maximum stack, up to four recovery attributes/values, effect duration, replacement/stacking field, PK flag, script, level, cooldown and effect ID.

- Line 53: 绷带, identity (1,0,1), state_life_restore_per8f=10, raw duration=10, raw replacement/stacking field=1, effect ID=101
- Line 54: 金创散, identity (1,0,2), state_life_restore_per8f=100, raw duration=10, raw replacement/stacking field=1, effect ID=199, no Lua script filename
- Line 84: 九转回魂丹, identity (1,0,32), immediate life/mana percentage attribute slots each contain 100, and the slots are repeated. Its description says immediate full life/internal energy recovery; raw cooldown=5400 and effect ID=190
- Line 85: 猪肉水饺, identity (1,0,33), life/internal-energy restore attributes each 1500 and raw duration=1; description calls this instantaneous

**Do not turn these literals into a complete execution formula.** In particular:
- Per8f names, the half-second header wording, raw duration values and description wording do not establish frame scheduling, first/last tick, online/offline behavior or rounding
- Repeated instant percentage slots are not authority to add two full heals
- Max-HP saturation, zero-HP admissibility, active states, effect replacement, PK restrictions and actual inventory use/removal order remain native
- A template price of zero for 金创散 does not grant a free purchase or free use entitlement
- Only authentic server-owned inventory can provide an item; this report does not mint medicines or grant a starting supply

Selected raw rows and header fields are in ordinary-medicine-rows.json.

### Pharmacy entry, not a proven purchase contract

[汴京药店老板.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/%E4%B8%AD%E5%8E%9F%E4%B8%80%E5%8C%BA/%E6%B1%B4%E4%BA%AC/npc/%E8%8D%AF%E5%BA%97%E8%80%81%E6%9D%BF.lua) lines 7-8 simply execute Sale(30).

settings/buysell.txt and settings/goods.txt are retained as relevant shop dependencies. The apparent shop row has medicine-related goods references, but the Sale table indexing, price interpretation, purchase ownership and atomic cash/inventory transfer were not verified here. No sell-price, free-purchase or exact shop-item mapping is promoted into an implemented rule.

### Explicit Lua medicine use is restricted to a different game context

[sl_medicine_head.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/item/sl_medicine_head.lua), with life1_sl.lua:

- life1_sl.lua selects medicine type 110 and the name 战场专用金创散
- sl_medicine_head.lua line 4 gives type 110 the exact CastState attribute tuple (state_life_restore_per8f,10,18*30)
- Lines 47-61 allow only maps 807 or 809; other maps return before effects or removal
- Lines 64-80 consult player route and the route table; the multiplier applies only to internal-energy entries, not this type-110 HP entry
- The accepted path calls CastState first, then DelItem(2,12,g_meditype,1), then announces success (lines 80-85)
- The Lua does not test DelItem's return, does not explicitly prove item ownership first, and does not implement life ticks or dead-player admission

This is a useful exact script callback-order example, but it cannot be imported into ordinary wanted maps as a general heal. Relaxing its map restriction would be a new gameplay rule.

### The visible revival script is special-context and consumption-first

[count_down_revive.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/count_down_revive.lua):

- Lines 21-22 associate revive IDs 1 and 2 with 四灵试炼关卡 and 恩怨台, each requiring one 天骄令 (2,97,236)
- OnRevive validates the table/function/item shape, then opens confirm/cancel choices (lines 25-48)
- Confirm checks GetItemCount; insufficient count returns 0. DelItem must return 1 or confirm returns 0 (lines 51-59)
- After successful deletion it announces the consumption and invokes the selected callback (lines 60-65)
- ID 1 calls RevivePlayer(0,PlayerIndex,1), with a full-HP-revival comment; **the very next statement unconditionally says 当前无法复活！** (lines 6-9)
- ID 2 delegates to the EYT mission VM via eyt_Revive (lines 11-12)

The function names/comment establish intent and exact call arguments, not native output. Unknowns include who may invoke OnRevive, revive ID ownership, death-state eligibility, the first/third native argument semantics, actual HP, position, immunity, battle cleanup and success reporting. The callback's consumption-before-effect behavior and unconditional failure text prohibit treating it as a ready, safe general revival. No EYT mission/native chain was followed.

### Spawn coordinates are not a respawn policy

[revival_id.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/player/revival_id.ini) lines 1-5 explicitly describe Bishop new-character creation. Its entries select spawn IDs for maps 100/200/300.

[revival_pos.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/player/revival_pos.ini) describes spawn locations for new characters/re-entry and lists coordinates. It does not choose which point a killed wanted player uses, when the choice occurs, what HP returns, or what it costs. Several rows spell region as rigion and section 318 occurs twice. A general parser/selection policy must not be inferred from the existence of coordinates.

[player_setting.ini](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/player/player_setting.ini) lines 57-58 contain Sleep Time=300. This alone proves neither an available sleep command nor sleep healing.

[player_death_punish.lua](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/player_death_punish.lua) handles enmity/normal death, honor/weekly task statistics and PvP announcements; it does not implement a life-restoration or respawn operation. Its penalty logic must not be silently added to the current NEW downed state.

## Recommended finite next slice

### If preserving original semantics

Use **one already-owned ordinary 金创散 (1,0,2)** as the next bounded healing investigation, while the actor is alive. First establish only these dependencies:

1. Ordinary usable-item admission and the exact successful-consumption boundary for this single item
2. The life-state handler for state_life_restore_per8f, including its time units, first/last tick, stacking/replacement and max-HP clamp
3. Dead-player rejection/admission, so medicine cannot accidentally become an undocumented revive
4. Whether modifiers outside the existing provisional combat profile affect the result; reject unsupported contexts instead of guessing

Stop that slice when the one-item contract is proven or a new native subsystem would be required. The record here is enough to bind the item row and define those questions; it is insufficient to ship an HP mutation. A working ordinary medicine still prevents future downing rather than unlocking characters already at zero HP.

After proof, the implementation should operate on server-owned inventory/actor identity, persist item removal and effect state safely, reject stale/replayed use, bind timer/effect state to character generation, survive restart, and represent positive HP deltas honestly. Those are engineering invariants, not claimed original-GS gameplay rules.

### If immediate recovery from zero HP is required

The exact product decision is: **authorize a NEW provisional player-recovery contract, or keep zero-HP recovery blocked until ordinary native respawn semantics are established.**

A NEW contract requires explicit choices for:
- Who is eligible and how recovery is requested
- Resulting HP rule
- Recovery destination and how a valid saved destination is chosen
- Cost, inventory use and death penalties
- Delay/cooldown and any immunity
- Fate of the active wanted encounter and pending rewards
- Whether the contract also covers the older NPC travel path

No numeric HP, map, fee, delay or entitlement is proposed as a default. This report is not authority to populate those choices.

## Deliverables and stopping condition

- REPORT.md: this decision/evidence document
- source-manifest.json: eleven verified files, provenance, original hashes and text-view encodings
- original/ and text/: narrowly selected source evidence
- ordinary-medicine-rows.json: four source item rows without inferred runtime semantics
- current-code-observations.json: five candidate file hashes
- Connector transport envelopes are intentionally excluded from this repository archive; verified original bytes and their normalized views are retained

The finite assessment is complete: ordinary healing evidence and its missing native dependencies are identified, special-event revival is separated from ordinary rights, and the precise policy fork for immediate zero-HP recovery is stated. No source implementation or QA result is claimed.

