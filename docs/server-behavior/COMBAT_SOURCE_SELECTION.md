# First visible combat slice: source selection and decision boundary

Read-only selection, 2026-10-05. Published base: `xinWuLin@187c25f8940bc0bbe9d4f3a8a800339cecbb1a5e`.

## Result

There is a concrete source-spawn candidate and a published six-file player-display resource set identified, not materialized or runtime-accepted. There is **not yet a source-proved legal target / initialized combat state / impact / final death lifecycle closure**. No combat runtime, new scene, model download, build, GS execution or product change was made in this selection.

The strongest bounded candidate is one of four explicit `CreateNpc` statements for `新手练功木桩` on GS map108. This avoids silently turning the current city learning NPC into an enemy. The word “training post” does not establish attack permission, mortal HP, absent passives, or reward behavior.

## 1. Source-spawn candidate

GS source commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

- `script/isolate/function_list.lua`, blob `8063c166c9cc29c7b1d22303fa834d90ea6df49c`: accepted old-system enable chain, reused from the published NPC-learning source manifest
- `script/isolate/functions/old_sys/main.lua`, blob `42ea386696bfe070c64bd3a5b3be68941803f20a`: accepted server-start event registration to autoexec
- `script/global/autoexec.lua`, blob `26e3f989b54f5ad4ca2ca7d38303f9180d98a5a7`: `handle_event` calls `main` (lines29–30), `main` includes an uncommented `AddNpcMz()` call (line61)
- `AddNpcMz` starts at line2710; lines2764–2767 call `CreateNpc` with template/name `新手练功木桩`, map108, raw CreateNpc arguments `(1451,3190)`, `(1444,3190)`, `(1444,3200)`, `(1451,3200)`
- These are original **script CreateNpc arguments**, not world-unit, Godot, collision, reachability or impact-offset proof. The many preceding original calls/includes are not executed or replaced by successful empty callbacks
- No `SetNpcScript` occurs in this function. The same-name script `script/西南区/翠烟/npc/门派练功木桩.lua` (blob `ae0c7605911163f586110fb148e7d33bcca3ced6`) has an empty OnDeath, but **its binding to this template is unproved**; it must not be attached by name inference

Source link: https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/autoexec.lua#L2763-L2767

## 2. Map evidence and limit

New loose files were reconstructed to original bytes and verified against their Git blob SHA, not accepted merely from text decoding. See [source manifest](combat-source-selection/sources.json).

- `maps/map_list.ini`, blob `b612c51096205c04cbd99cb9f3e9b87c0335b0cb`: `108=江南区\泉州府北`, `108_name=泉州府北`
- `maps/worldset_1.ini`, blob `aa59b5ebd5c501ebdef643bef57364d8aabe4fed`: `World_108=1`
- Original uploaded `maps_s.pak`, 27,162,910 bytes, SHA256 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`, contains the matching path. Reused the accepted KAPK decompression semantics only as a bounded read-only data adapter; archive SHA, index CRC, entry lookup and exact compressed/output lengths checked
- `\maps\江南区\泉州府北.wor`: 113 bytes, SHA256 `28709eecea6e14a61de82940538974745db3374656a500f2ff4e0b972d58999f`, `rect=85,88,101,101`
- `\maps\江南区\泉州府北.ini`: 434 bytes, SHA256 `6c7e625149f174f5d6fc0b6a9bc39ed69974157e9880e210c6e3211d5d07d76d`; `NpcSorts=4`, configured random-NPC names/level ranges/count limits: 流氓/1–5/80, 铁甲虫/8–10/70, 小土狼/8–10/55, 小青狼/20/50
- These four limits are source configuration, not an observed spawn count, proved creation schedule or active target identity. No corresponding random-spawn runtime was executed
- Package map-list display names contain mixed-language bytes; only exact ASCII key and GBK path bytes are asserted. The separately verified loose map-list is distinct and supplies the Chinese display name. No unproved loose/package precedence is inferred
- The source comment about map IDs being multiples of10/100 explicitly says it is an intuitive naming convention with no program effect. Map108 being outside that convention is **not** attack-permission evidence
- These `.wor`/`.ini` files provide no established safe-area/attack-admission rule. Current accepted transfer host holds only maps100/713/718/723. Map108 is not secretly added to its authority
- No current Godot map108 mapping, global coordinate transform, obstacle passability, avatar start position or legal missile-center offset is established

## 3. Concrete ordinary skill candidate

Reuse published stage193/194 evidence, without expanding reverse engineering:

`settings/skill/skills.txt`, blob `965d2b04a914b5aa486dfa7ddb920beb4487b56d`, row ID1 `空手普通攻击`:

`MaxLevel=1`, `Series=7`, `DamageType=0`, `TargetType=2`, `WeaponLimit=32768`, `HorseLimit=1`, `CastInCity=0`, `UseAR=1`, `MissleID=74`, `MissleWaitTime=6`, `ValidObject=456`, `UseRange=96`, `EffectRadius=1`, `BurstTime=17`, `BurstSpeed=100`, `MissleNum=1`, script `\script\skill\普通攻击\普通攻击.lua`.

The ordinary script has the verified damage coefficient `X=100`. Attribute meanings already established in the published formula documents can be reused. Raw flags, use-range units, timing units, target/camp admission and missile74 hit-center behavior are not assumed from column names. A no-weapon appearance is compatible as an explicit presentation choice, but does not itself satisfy original actor weapon-state admission.

Existing arithmetic vectors remain static deductions, not original GS executions. They cover actual hit probability/random draws and ordered defense/Series arithmetic under explicit conditions; do not replace them with always-hit/flat-defense. Stage194's remaining reduction/passive/death exclusions are still binding.

## 4. Visible player profile available

The independent read-only display audit recommends existing converted `player_unity_1011`:

- Explicit test appearance: BodyType1/m1, four original parts `mod_m1_1010_0..3`, client model IDs1135..1138; no weapon, horse or accessory is silently attached
- Original source selection code: `jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`, `Assets/Scripts/Assembly-CSharp/Character/PlayerController.cs`, blob `b4ea5bd0e54ba611a0ed352485747efb8fbc8b27`, lines846–958
- Existing converted asset in `xinWuLin@734547111a317ff8f5a90921732b79f7bcfe398f`: `client/assets/characters/player_unity_1011.gltf`, blob `d80caff622acbda66facc329642a6a893c23dd0e`
- Source audit: `client/assets/characters/source-runtime-models.json`, blob `71411abd7c21c923f308adeb2c733fc015f537f9`
- Four skins,12 animations,123 tracks each; idle=`s_stand1_m1`, attack=`act_j1_m1`, hurt=`k_hit_m1`, death=`die_m1`; no unmatched path recorded for these clips
- Local workspace lacks exactly six already-published files (glTF/bin/four PNG), total1,727,592 bytes. All per-file hashes are in [avatar evidence](combat-source-selection/avatar-profile.json); no binary was downloaded during selection
- Manifest duration1 is not actual clip duration. The glTF idle samples end near2.53333354s and death near1.33333337s. Engine import/real-pixel validation is still required
- “attack” is a proved converter alias, not a proved skill1→clip or impact-time mapping. Existing Unity source includes later M4/M7 reconstruction changes; it is not asserted to be untouched original retail source
- Current Business scene creates no player; existing `Main` unity-source branch also skips generic attack/hurt/floating-text dispatch. Available resources alone do not mean feedback is connected

## 5. Minimal missing evidence for an original-equivalent live target

1. **Actor state:** trusted, non-secret test player and target effective combat attributes, initial/current HP, level, Series, attack min/max and overrides, hit/dodge/bonuses, defense/penetration, crit/destiny modifiers; target binding/kind/camp, passive/immune/revive/share state and event ownership. Unknowns cannot become0. No NPC column16 work is used to obtain these
2. **Admission/impact:** authoritative safe-area and target/camp eligibility, weapon/state checks, actual source-coordinate domain/range, missile74 impact/caller reduction values. A stationary target does not prove offset0 or absent attenuation
3. **Lifecycle:** actual target death/rollback, kill credit, OnDeath binding, drops/rewards/removal/respawn as needed for the promised player-visible loop. HP reaching0 alone does not authorize fish-task149 or any kill reward
4. **Presentation:** source target display binding and model closure, a verified local display anchor or bounded NEW display scene, plus engine-tested player animations. No source target model is guessed from the post name and no scene-name bridge is treated as coordinate authority

No password, account token or personal save is needed for these inputs. A trusted exported/imported test state can be limited to game fields. This document does not request or authorize running the original GS to obtain it.

## 6. Bounded choices, awaiting user decision

**Option A: source-equivalent live target.** Keep implementation gated on the four missing categories. Do not silently continue broad internal-function reconstruction or label the finite formula as complete combat.

**Option B: explicit NEW training replay, if chosen.** Add an isolated, clearly labelled training entry to the already authenticated own server/client, with versioned, explicit test actor/target inputs (not production initial stats), a fixed known arithmetic-domain profile, real server-owned HP and random draws, and visible player attack/hurt/HP feedback. Reject unsupported modifiers. HP0 ends the training round; do not claim original target death, original kill credit, tasks, drops, navigation or map108 deployment. A display target requires a separately approved verified asset or visibly identified test target, never a disguised source NPC. The finite known equations remain source-grounded; test values and training admission/round lifecycle remain NEW and replaceable.

No option was implemented. The next action requires a scope decision, not another unbounded reverse-engineering pass.

## Reproducing the static checks

Supply the eight exact GS files listed in [sources.json](combat-source-selection/sources.json), the existing authorized original maps_s.pak and the pinned client character manifest. Run `python3 docs/server-behavior/combat-source-selection/verify_sources.py --gs-input /path/to/raw/gs --maps /path/to/maps_s.pak --avatar-manifest /path/to/client/assets/characters/manifest.json`. The verifier reads bytes only; it does not fetch files, execute GS, initialize actors, render models or prove target permission. [Validation](combat-source-selection/validation.json) records the actual run.
