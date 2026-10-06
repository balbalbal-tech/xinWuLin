# Independent source-script encounter selection

## Result

**No selected candidate is ready for formal monster combat.** This bounded pass found no ordinary script that supplies a complete spawned target's combat inputs or a fixed-damage encounter that removes those inputs. It does not prove that none exists elsewhere in the repository.

The strongest independent script-authored slice is the **2019 Nian/firework interaction**, but it is an event callback with task-bit admission and visual/reward calls. It does not calculate damage, lower life, establish a death, or demonstrate attacker/kill attribution. It must not be represented as real monster combat or used to make the wanted logical-task lane appear combat-ready.

## Scope and source identity

- Repository: `balbalbal-tech/gs`
- Fixed commit: `5988037fa7f800370581c30c23d3b12a37655a9c`
- Script tree: `5319ec7381b0392c9d400caf8fd8d064961db646`
- Only ordinary Lua source and script-tree metadata were read. Seven Lua files in five compact candidate groups were screened. No production changes, source execution, original GS execution, binary downloads, or reverse engineering occurred.
- NPC configuration contents, paused NPC-column work, paused Lua runtime work, and worlddb were not read or used.
- Three connector searches (`SetNpcLife`, `SetNpcAttack`, `DamageNpc`) returned no indexed hits. The search endpoint covers the default branch, so these empty results are **not** evidence of absence at the fixed commit. All actual candidate reads use the fixed commit.
- Source byte verification and all exact source links/hashes are recorded in `sources.json`. Six files reconstruct to the reported Git blob SHA exactly. `practice_main.lua` is only a connector text view; replacement characters prevent exact original-byte acceptance.

## Candidate decisions

### 1. Nian/firework: useful event callback, not damage authority

Sources:
- `script/isolate/online_activites/2019/spring_festival/nian_monster.lua`, blob `63bf62972aa28548f330122d0b46d1382862d76d`
- `script/isolate/online_activites/2019/spring_festival/firework_skill.lua`, blob `65b314ea7de8b183c24d9cce911099ad05760f16`

Exact script behavior:
- `nian_monster.lua:61-70` calls `CreateNpc` using the named big-Nian template at four explicit map/position triples: 6300/1281/3373, 302/1455/2951, 406/1411/3103, 151/1518/2835.
- It adds `state_specified_skill_effect` with value 5, duration `18*3600*48`, state source 2123; and `state_ignore_poison_damage` with value 100, the same duration, state source 2124. It selects `AT_SM_MOVE`.
- These two additions do not clear or enumerate other inherited states. They provide no authority to assume any unmentioned passive is absent.
- `firework_skill.lua:90-102` calls `sf2019_check_main_date()` and routes skill 2737 to `OnHitMonster`. This is the body of a callback; skill registration and engine target-admission binding were not established.
- `OnHitMonster:29-49` checks target display name, target map against four map entries, a per-map bit of task 2823, and `CustomAwardCheckCondition("chunjie_danianshou", 0, 1)`.
- On that branch, lines 51-66 set the map's task bit, choose one of four source-authored waypoints, update movement, emit player/NPC text, request SFX 936 for `3*18`, and call `CustomAwardGiveGroup("chunjie_danianshou", 0)`.
- There is no damage value, life decrement, death transition, drop-on-death, or kill-progress update in this callback. Matching a display name/map is only the script's event check; it is not authoritative proof of combat identity.

A source-level example can assert only this conditional dispatch: with date predicate true, callback skill 2737, a supplied target whose queried name matches and whose map is 6300, task 2823 bit 1 clear, and award check 1, the body writes task bit 1, selects a listed waypoint, requests SFX/text, and invokes the named award group. Those are callback preconditions, not reconstructed live-game facts.

Missing for a complete visible event interaction:
1. Callback/skill registration and engine-side admission, including authentic target identity and triggering actor context.
2. The activity-date predicate implementation and actual admissible time.
3. Authoritative task-bit API binding and persistence behavior.
4. The `chunjie_danianshou` award definition, inventory/capacity semantics, failure behavior, and concrete resulting items/counts.
5. Movement/SFX/message bindings and client presentation verification.

Additional missing inputs for formal combat:
1. Target current/max life, attack/defense/accuracy/evasion and all other attributes consumed by the actual hit/damage path.
2. Target side/camp, hostile relation, fight/admission state, skill IDs/levels and AI attack selection.
3. Full relevant initial/passive/state set and the effects of the two explicit state additions.
4. Attacker authority, damage calculation, target life mutation, death transition, kill credit, drop authority and task progress linkage.

None of those can be replaced by the target name/template/visual. The little-Nian reward functions in `nian_monster.lua:79-103` begin after an assumed kill callback; they do not prove the kill.

### 2. World boss: explicit spawn/lifetime/death-script binding, inherited combat inputs

Source: `script/function/world_boss/wb_head.lua`, blob `eb54db9b83e248b7ef2cf10c10874c3ab8ebfd88`.

Lines 10-40 check the switch, choose boss/position through included tables, check map presence, call `CreateNpc`, bind `wb_boss_death.lua`, and set lifetime 7200 seconds. Lines 67-86 query existing damage-by-name; they do not define how damage is produced. Lines 126-127 delegate an award to `tAllAward[8]:giveClause()`.

Missing: concrete included selection data plus all life/attack/defense/skill/side/admission/passive inputs above, the calculation producing the queried damage totals, death callback actor context, and concrete reward semantics. Further death/reward reads cannot close the upstream combat-input gap in this candidate; this chain was stopped there.

### 3. Practice room: no spawned combat target

Sources:
- `script/task/practice/practice_head.lua`, blob `a3c7f8652c620e48aa2840484b2f38df7f567887`
- `script/task/practice/practice_main.lua`, reported blob `5c6d25e0fdca040f93b85c173341b4a33b1a7c27` (text view only)

The head supplies room positions, cards and triggers. The main callback consumes a faction card, initializes timers/player state and moves the player to the room. Lines 61-65 set fight state, close PK, and disable skill use. Neither inspected file creates a target or defines damage. No independent formal monster chain is present.

### 4. Liyu rescue: dialogue/item exchange with SFX

Source: `script/isolate/online_activites/liyu_challenge/liyu_mission2.lua`, blob `7ce73a8cf2c458e868d465a09b5a400edbf2cd62`.

The file declares a named template/position table and handles medicine consumption, dialogue, SFX 901, item/EXP rewards and daily counts. It does not turn those effects into life/damage authority. The spawn and other dependencies are outside the inspected file. Bulk callbacks also pass `nIndex` from no visible local binding in `liyu_handle_use_med`; that is an unresolved context, not a value to invent. Rejected as a combat candidate without expanding its unrelated reward chain.

### 5. Battle emulation wrapper: template adapter, not independent stats

Source: `script/battles/emulation_battle.lua`, blob `aac4565fe31b184d465847f68aea27f060a67c6e`.

The `AddNpc` wrapper at lines 150-169 maps certain numeric IDs to template strings and otherwise defaults to a named general template. It calls `CreateNpc`; its `level` and `removewhendeath` parameters are not used in the visible body. No life/attack/defense/skill setters are present there. `SetCurCamp` at lines 125-126 sets player PK state; it cannot be reused as proof of the spawned NPC's side. Rejected.

## Decision and stop condition

- Formal monster readiness remains **blocked**.
- There is **no safe selected combat implementation** from this source-only pass.
- Retain the Nian/firework pair only as an independently sourced, optional event-interaction reference with the explicit gaps above. It is not a proposed substitute for combat and does not authorize expanding this lane.
- The bounded selection pass is complete. Do not continue by reopening paused NPC-column analysis or Lua-runtime failures under a different label.

## Verification

Original source reconstructions were accepted only when Git's `SHA1("blob " + byteLength + NUL + bytes)` exactly matched the source-tree blob. This independently catches newline and encoding mistakes. Source-view hashes and original SHA-256 hashes are in `sources.json`.

The direct Git-blob connector route rejected two non-UTF-8 source files with `HTTPError: 400: GitHub Fetch only accepts UTF-8 text`. No access restriction was bypassed; the already returned text representations for the same authorized ordinary-script reads re-encode reversibly as Latin-1 and match both Git blob identities exactly. No guessed replacement text was accepted for the practice main file.

No tests or runtime execution were performed: the deliverable is source selection and gap analysis only.

