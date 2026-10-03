# Runtime worlddb dependency inventory and authority correction

Date: 2026-10-03. Scope: read-only tracing of the existing A–D server plus the frozen, unpublished E working tree. This document changes no runtime code, data, saved state, protocol, IDs or rewards. No gameplay suite was rerun for this audit; no GS binary or Lua was executed.

## Controlling requirement and result

The user clarified that server functionality must come from old GS reverse engineering, scripts and configuration, and then explicitly instructed: **“不要依赖worlddb.bin”**. This includes indirect dependence through exported JSON, CSV, copied constants or renamed DTOs. A hash-verified client export does not become GS authority.

**Current result: the opt-in `unity-source` runtime does depend on worlddb for server decisions.** It does not open the binary at runtime; it opens derived JSON. The absence of a runtime `worlddb.bin` filename is therefore not independence. Stage B/C quests are **`REBUILT_PENDING_GS_AUDIT`**, historical client-data-guided reconstructed fixtures. Stage E is frozen and must not be enabled as a newly available feature. Stage F was not implemented.

Client UI layouts, textures, models and clips can remain visual references. They do not establish which GS actor, item, skill, task or map they represent. Missing server-to-art mappings must remain unresolved rather than being filled from worlddb.

## 1. Runtime entry and file chain

| Entry | Current dependency and consequence |
|---|---|
| `server/Program.cs`; `GameServer.cs` constructor | `--unity-runtime` calls `LoadUnityRuntime`; save mode is `unity-source`; `LoadUnityZones` follows. `--unity-combat` adds `LoadUnityCombatWorld`. Frozen E adds `--unity-skills`. These gates isolate fixtures but do not remove their data dependency |
| `UnityRuntime.cs:ReadUnityData` | Reads JSON from `UnityDataDirectory` (`--unity-data` or bundled `data`), checks expected SHA-256, format version and pinned Unity commit, then supplies the document to gameplay consumers |
| `UnityConfiguration.cs:LoadUnityConfigurationCore` | Requires all nine export files below. Bundled `data/unity_sources.lock.json` is copied from `server/config/sources.lock.json`. Without a manifest, all files must match locked bytes; with one, baseline, outputs and embedded provenance must agree |
| `server/Jianxia2.Server.csproj` | Copies `data/*.json` and the source lock into the server output. Thus packaging also retains the dependency even if the binary input is absent |
| `AuthResult.Configuration` / `WorldSnapshot.Configuration` | D's `Unity-unmodified` / `NEW-over-Unity`, hashes and field origins describe artifact consistency and edits, not GS legitimacy or original-server equivalence |

Required export set and actual consumers:

| File | Runtime use |
|---|---|
| `unity_roles.json` | Selected role1011, body/career, initial inventory, birth, client basic-action list; combat action lookup; frozen E initial skill grants |
| `unity_npcs.json` | NPC identity, population, positions, models/props, interactions and service metadata; also map/scene/client-map joins and zone bounds |
| `unity_items.json` | Inventory item IDs, class/slot, stack and level limits, equipment model/attachment; combat weapon-type mask and external-damage interval |
| `unity_item_icons.json` | Item icon ID to resource name and atlas mapping |
| `unity_quests.json` | IDs1201/1202/1203, publisher/verifier, prerequisites, conditions, dialogue, reward cheque values and request validation |
| `unity_skills.json` | C's11017 restrictions, range, stages and action/effect identifiers; frozen E's16-record state/display projection |
| `unity_monsters.json` | C's1087 prototype,210 spawn rows, AI reference, level, model, attack range, respawn flag/timers |
| `unity_script_literals.json` | C validates the client Lua `attack1.X` factor after a worlddb skill-to-script join; frozen E reads rank1 client cost/cooldown literals |
| `unity_bootstrap_text.json` | No current gameplay reader found; still a mandatory startup file because D verifies the complete nine-file set |

The last two payloads originate from the supplied client runtime/script archive rather than necessarily from worlddb table rows. They still do not become GS scripts: the current spell-to-script association is worlddb-derived, their exporter/lock chain includes the client worlddb baseline, and their reachable GS host/dispatch semantics have not been established.

## 2. Component-by-component authority use

### Roles and player state

`UnityRuntime.cs:LoadUnityRuntime`, `CreateUnityCharacter`, `UnityPlayerInfo` consume `auto_create_role` and related exported rows. The current fixture enables only role1011 / career1 / body1 / male / `sword`; uses client-selected body models1135..1138 and birth `(-21.2317008972, 0, -29.5210895538)`; creates client-listed initial inventory; and uses client map metadata to validate saved positions. Combat revival returns to that same table birth.

The worlddb role record is not a verified GS account-creation, sect/career, stat-growth, item-grant or birth policy. The noncombat1HP/0MP sentinel, combat HP120 and NEW fixture attack/defense policies are separate reconstruction choices. `NativeExperience` is a new durable ledger, not a proven GS level/experience implementation.

### NPCs and services

`UnityRuntime.cs` converts client `creature_spawn`, `char_prototype`, `auto_npc_function` and model-resource joins into68 server NPCs:65 from client map25 and3 selected through the client quest chain. It uses raw spawn IDs as runtime IDs, includes XYZ/heading/scale, props and interaction distances, and exposes function parameters with `Supported=false`.

The names/functions cannot establish a reachable GS shop, trainer, transport or quest handler. Blocking a guessed service prevents invented transactions; it does not prove the displayed NPC identity or spawn policy is GS-correct.

### Items and equipment

`MakeUnityItem` uses the role's `initialInventory` plus `item_prototype` / `auto_item_equip_prototype`; item1001戒刀×1 starts unequipped. Class/subclass selects the weapon slot; table stack/level/hand/attachment fields control inventory/equip metadata. `NativeWeaponAllowed` uses the item third-class and client skill weapon mask. `NativePlayerAttack` takes client equipment20..40 and applies the NEW midpoint policy.

The icon chain is worlddb item1001 → icon10001 → `auto_resource_texture.strFile=wea_bla_003a0` → actual `UI_Item` atlas sprite. The atlas rectangle/padding/material/PNG can be independently inspected as art. GS item identity → that sprite/weapon model3009 is not independently mapped. A valid art asset does not validate initial ownership or the server damage interval.

### Quests

`UnityQuests.cs:LoadUnityQuests`, `UnityQuestInfo`, `UnityQuestReward` and request handlers interpret worlddb client quest records. The fixture uses publisher/verifier spawn13154/13420/13548, prerequisite IDs, talk condition1, kill condition2 and displayed cheque70/200. Type8/target2 remains blocked. The career mask interpretation borrows client item-limit semantics; the one-use dialogue token and state transitions are NEW server reconstruction.

The client `CreatureController.cs:262–325` `ExecuteQuest`/`SendQuestDialogueFinished` fragment is commented out and explicitly marked unported. It shows presentation intent, not a running GS callback. A GS audit must separately prove a reachable entry, correct version, task variables, event ownership, acceptance and delivery predicates, reward execution and durable storage. No numeric ID or Chinese-name match suffices.

`UnityCombat.cs:ApplyNativePlayerImpact` explicitly credits `UnityQuestKey(1202)` for a server-killed entry1087 and takes the required count from the exported client condition. This proves the fixture rejects client kill counts; it does not prove old-GS quest behavior. Saved `Quests["unity:1201"]`, `Quests["unity:1202"]` and `NativeExperience` must not be imported as GS task variables/rewards without a reviewed mapping.

### Combat and monsters

`UnityCombat.cs:LoadUnityCombatWorld` selects client spell11017 and validates role.actionId5 membership, MP/HP0, stages `[0,500,500,0]`, range1 and the script reference. It derives `act_d1_m1` and `sfx_d_hit|1` from client cast data. It selects monster1087, model4000/monster_10001,210 client spawn rows,201 respawn-enabled flags, AI448 and timers6000/24000ms. It quarantines off-navigation positions such as13176 rather than moving them.

`client/assets/characters/manifest.json` supplies actual converted monster clip names/durations only after the worlddb model-resource selection. Player hurt/death lookup additionally uses exported `auto_basic_actions` with body1/weapon4/action7 or10. Clip contents remain art evidence; the GS actor/weapon/action binding is unresolved.

`native_combat_rules.json` is explicitly NEW: HP120/90, retaliation3, unarmed10, hit100%, defense0, midpoint weapon damage, action priority, interruption and corpse replacement. These numbers are not themselves worlddb extraction. Nevertheless the host embeds them around worlddb-derived participants, weapon interval, skill restrictions, hit timing, map/range and task routing. Relabeling the rules NEW does not remove that dependency. The old-GS combat research was only a reference; no compatible per-field migration was proven, and an old level80 same-name monster cannot be copied onto this client level1 identity.

### Frozen E skill state (unpublished working tree)

`UnitySkills.cs` reads the client role `InitialSkills`, `spell_info`, study rows and script literals. It initializes rank1 ownership of1038/11027/11033 plus basic11017 and projects12 genre1 tree records as unlearned. It checks11036/fence4 and never grants it. Active effects are not implemented;11033 is blocked for unresolved script213 dispatch; learning remains blocked.

These are **reconstructed server grants from client metadata**, not GS learned-skill records. Persistence and anti-forgery tests cannot legitimize their ownership source. E is frozen; no further projection, gameplay execution or F implementation is part of the replacement plan.

### Maps, navigation and identifiers

`UnityClientMap` binds client `map_info.Id` through `scene_info` to scene filename IDs:1→10001 and25→10025. `LoadUnityZones` takes bounds/names from that join and finds the converted map in the asset catalog. `NavigationSurface.Load` reads Unity navigation sidecars; its generic geometric validation is reusable, but using client geometry as GS authoritative collision requires separate evidence and coordinate/world binding.

The filename join is a client map/art relationship, not a GS map-ID mapping. Preserve Unity map art; do not silently identify an old-GS map by an equal number/name or by this worlddb relation.

The fixture also conflates client spawn IDs with network runtime entity IDs. `NextCharacterId` starts10001 and increments without checked overflow or a global cross-kind reservation; eventually it can collide with a client spawn such as13154. Snapshot client cross-kind uniqueness can then reject a valid character. This is a recorded allocation defect, not corrected in this docs-only pass. A replacement must define an independent server identity namespace and preserve existing saved IDs unless a migration is explicitly reviewed. Hardcoding the278 worlddb spawn IDs into a future GS allocator would retain the prohibited source dependency.

## 3. Export and editable-CSV chain

1. `tools/export_unity_native_data.py:export_native` explicitly reads `input_dir/worlddb.bin`, decodes tables and creates eight JSON outputs. Main tables are `map_info`, `scene_info`, `char_prototype`, `creature_spawn`, `auto_npc_function`, `auto_create_role`, `item_prototype`, `auto_item_equip_prototype`, `quest_prototype`, `quest_dialogue`, `spell_info`, `spell_level_info`, `spell_level_effect_info`, `auto_Spell_Cast`, `auto_spell_study`, `auto_spell_cost`, `auto_char_spell_cover`, `auto_basic_actions`, `auto_resource_model` and `string_text_list`. Additional role/stat display tables are preserved, even where unused by the runtime
2. `tools/export_unity_item_icons.py:export_icons` separately decodes `auto_create_role`, `item_prototype` and `auto_resource_texture`, then joins the actual Unity atlas/material/texture assets. This produces the ninth JSON
3. `tools/compile_config_tables.py:source_snapshot/initialize/compile_tables` loads and pins those nine JSON baselines. The six CSVs expose NPCs, spawns, quests, items, skill display fields and read-only skill-level references. They contain61 NPC prototypes,278 spawn rows,3 quests,23 items,473 skill rows and482 level-reference rows
4. Compilation preserves original IDs and all unexposed baseline fields, applies bounded NEW edits, and outputs full derived JSON with manifest/hashes. An unchanged compile preserves baseline bytes. Both variants still inherit worlddb semantics; sparse edits and `origin=NEW` are not an independent GS configuration source
5. `--unity-data` selects that output, and D accepts only its consistent provenance/hash chain. This verifies reproducibility, not authorization to use it as authoritative GS data

Do not regenerate JSON/CSV under new filenames, copy their selected constants into C#, or hand-transcribe their records into a new “GS” schema. Those changes would only hide the dependency.

## 4. Replacement classification

No drop-in GS replacement is verified by this dependency audit. The separate GS authority audit owns actual script/config/code entry evidence. The following categories describe what can be reused or what evidence is required, not completed migration.

| Category | Components | Required boundary |
|---|---|---|
| Reusable without worlddb values | TCP framing, request ownership checks, rate limits, atomic-save mechanics, rollback, checked reward arithmetic, idempotency, typed generations, event deduplication, generic geometry algorithms | Preserve as NEW infrastructure; do not describe protocol/storage design as recovered GS |
| Suitable for direct **GS-only input adapters**, once semantics are verified | GS NPC spawn/config records, reachable NPC script bindings, actual shop lists, GS item/skill definitions, host task state/events/rewards | Use the GS identity domain and GS values exclusively. Verify layouts, units, reachable handler and version. Existing client IDs are not a compatibility contract |
| Requires independent mapping beyond loading GS rows | GS role/sect ↔ visual body; GS item ↔ icon/model; GS NPC/monster ↔ model/props; GS skill ↔ animation/VFX; GS map/coordinates ↔ Unity art/navigation | Use evidence independent of worlddb. Preserve unresolved mappings and do not infer from same name/number |
| Cannot be carried over as GS state by default | `NativeRoleId`, native inventory grants, `NativeSkillRanks`, `unity:*` quest flags, `NativeExperience`, worlddb spawn IDs, native map IDs and persisted monster state | Separate save namespace/version and explicit reviewed migration; no silent reinterpretation or renumbering |
| Reference fixture only | Current B/C behavior, frozen E tests/state, current CSV compiler outputs, legacy demo combat/economy/dungeons | Useful historical regression evidence, not original GS authority or a fallback that satisfies the new requirement |

The first GS-backed slice should therefore begin with a proven GS input/entry and a small independent DTO rather than populating the existing `Unity*` DTOs with assumed mappings. Whether an already converted visual asset can attach to that entity is a separate, evidenced decision. Unknown task branches, startup returns, commented calls and dormant functions remain blocked until the GS audit establishes reachability.

## 5. Verification and frozen-state boundary

This pass inspected current source references, exporter/compile paths and the commented client callback. It did not rerun exporters, compile CSV, launch the server, execute E/F, mutate source exports, inspect production credentials, or change `shared/Protocol.cs`.

The16 E files were frozen and individually SHA-256 checked before this docs-only correction; the parent received the complete path/hash manifest. Last pre-freeze recorded results were E3/3 scenarios686 assertions, C6/6 520, B5/5 738, D3/3 103 and demo29/29 2409. These are historical fixture results only. Later documentation validation must not be reported as fresh gameplay verification.

Further code, data authority, UI/server contract changes and publication remain coordinated separately. This audit intentionally preserves all historical behavior and artifacts so they can be checkpointed and compared without concealing their provenance.
