# Native gameplay data, export contract and limits

## Checkpoint scope

`tools/export_unity_native_data.py` decodes the verified runtime inputs afresh and joins original identifiers. Generated JSON uses `formatVersion: 1`, source commit/hash provenance, and untouched C# field names inside `native`, `spawn`, and `prototype` objects. Derived joins are separate. No coordinates are rounded or projected; consumers must apply their explicit Unity-to-Godot transform.

- `unity_npcs.json`: all 65 non-combat spawns on native map 25 plus the three publisher/verifier spawns in native quests 1201–1203, total 68. Selection is query-derived, not a list of replacement role models
- `unity_roles.json`: all 70 `auto_create_role` records, native body parts, initial inventory, body-type enum, birth maps, basic actions, genre/level/life-neili source tables
- `unity_items.json`: all 23 distinct initial inventory items with native equipment fields, text and model links
- `unity_quests.json`: native quests 1201, 1202, 1203, referenced dialogue groups, localized text, cheque enum and explicit unsupported-condition status
- `unity_skills.json`: all 65 distinct initial skills, 58 medicine spells linked to `skills/yaopin/`, 374 study-tree spell IDs and 41 native role-action spell references, total 473 unique spell records; preserves native level/effect/cast/study/cost records and relevant medicine items
- `unity_script_literals.json`: all 907 supplied Lua file identities; 2,868 constant-return functions recovered using a restricted, non-executing grammar. Two unsupported function cases are retained as explicit gaps
- `unity_monsters.json`: original prototype 1087, original model, all 210 source spawns, 201 respawn-enabled entries, source timing and missing-AI status
- `unity_bootstrap_text.json`: all 38 startup text records
- `script-source-texts.json` in this evidence directory: all 907 original script texts, source names and SHA-256, preserved as inert JSON strings so future analysis does not depend on ephemeral extracted files

`native-export-report.json` hashes each generated runtime file. `native-export-tests.txt` records all 44 passing focused decoder/export tests (no skips with original inputs). The self-contained unit-only mode passes 29 tests and explicitly skips 15 original-input checks. Gameplay engine implementation is a separate step; data availability does not mean every field or effect is supported by the Godot server.

## Contract for consumers

NPC records contain `spawn`, `prototype`, `name`, `nameText`, `titleText`, `model`, `leftWeapon`, `rightWeapon`, `functions`. Map records contain the original `map`, `scene`, and a `clientMapId` derived only from the scene resource filename. Map 25 resolves through scene 25 to `worlds/maincity/10025_quanzhou` / client map 10025.

Model records contain `native` (`auto_resource_model`), optional prefab source/hash, and an optional source prefab default-animation reference resolved by GUID. Where both AssetUse and Resources copies exist, the supplied `AddressableManager.ResolveLoadPath` priority selects Resources/Model, then Resources; alternatives and their hashes remain visible. This is asset evidence, not a glTF import or an animation acceptance test.

Role records contain `native`, `defaultBodyModels`, `initialInventory`, and `initialEquipmentSpecifiedByRoleData: false`. `PlayerController.cs:890–917` uses index 1 of the four native body-part lists when equipment does not supply those slots. `item/itemNum` list initial inventory but do not specify auto-equipping; no equipment flag is invented. The source weapon model is applied only when equipment supplies it.

Quest `runtimeSupport: candidate_talk_or_kill_only` means the record contains only condition types 1/2 for the integration layer to validate. It is not a claim that original server semantics have been fully recovered. Quest 1203 is explicitly `blocked_unknown_condition` with condition type 8; no successful-completion shortcut or invented reward trigger is allowed.

Skills retain both level-table values and script literals. They can differ: skill 11033 has level-table `spellCDTime: 0`, while `ZhuFaKongXiang.lua` has literal cooldown points `(1,40000)` and `(10,40000)`. Consumers must not silently ignore the script override or label a fabricated damage/healing formula as original.

Lua literal representation: pure sequences become JSON arrays; named and explicit string-key fields become objects; mixed positional slots use `$array`; explicit numeric-key entries preserve their key/value identity in `$indexed`. Arithmetic, variable reads, function calls, mutation and control flow are never evaluated. `main` dispatch remains uninterpreted. The two unsupported cases are a duplicate `StateRepel2` definition in `SuiMengBeng.lua` and assignment-bearing `auraattack` in `XieDuGong_zi.lua`; both full source texts remain available.

## Source anchors reproduced

| Source identity | Verified native data |
| --- | --- |
| Elder spawn 24849 | entry 1116, model 4075 / `npc_10045`, XYZ (74.4160003662, 0, 79.4822998047), heading 270, default clip `stand_176`, right prop 3035 / `wea_npc_10040_spear` |
| Weapon merchant 24834 | entry 1438, model 4115 / `npc_10069`, XYZ (54.6072998047, 0, 47.7476997375), heading 180, default clip `stand_157` |
| Traveler 24883 | entry 1455, model 4130 / `npc_10084`, XYZ (80.3280029297, 0, 60.5017013550), heading 180, default clip `stand_141`, right prop 3064 / `wea_npc_10084_box` |
| Role 1011 | genre 1, size 1 / Man_1, default body model IDs 1135/1136/1137/1138, birth map 1, XYZ (-21.2317008972,0,-29.5210895538), initial inventory item 1001 戒刀 ×1, initial skills 1038/11027/11033 |
| Quest 1201 | publisher 13154 少林方丈玄慈, verifier 13420 少林俗家首座玄悲, type-1 condition, cheque type Exp/1 ×70 |
| Quest 1202 | publisher/verifier 13420, type-2 condition on prototype 1087 ×3, Exp ×200 |
| Quest 1203 | type-8 condition preserved; unsupported and blocked |
| Monster 1087 | model 4000 / `monster_10001`, level 1, 210 original spawns, 201 respawning; min/max respawn 6000 ms; AI ID 448 unresolved |

## Explicit recovery gaps

- `auto_player_attribute` contains zero rows. Other original genre, growth, life/neili and item tables are preserved, but complete original derived combat formulas are not established
- The world database has no `scriptable` table. AI ID 448 is a numeric reference with no supplied mapping or AI program, not permission to manufacture its behavior
- `auto_shitu_quest` remains opaque because its C# schema is absent; this unrelated table is not used by these exports
- Medicine spell 12434 references missing `skills/yaopin/DouHun.lua`; medicine spell 12875 references missing `skills/yaopin/NiLin.lua`. Their native records are preserved with `scriptStatus: missing`
- Original script dispatch/effect execution, server damage formulas and the full engine condition/action vocabulary are not recovered by a literal-table parser
- No GS binary or third-party uploaded executable was executed. GS version-specific research remains separate

## Reproduce and verify

```sh
python tools/export_unity_native_data.py \
  --source-root ../source/jianxia2 \
  --input-dir ../inputs/runtime-db/db \
  --output-dir server/data \
  --report docs/runtime-data/native-export-report.json

python tools/decode_unity_runtime_text.py \
  --source-root ../source/jianxia2 \
  --input-dir ../inputs/runtime-db/db \
  --catalogue docs/runtime-data/runtime-text-catalogue.json \
  --script-archive docs/runtime-data/script-source-texts.json

UNITY_SOURCE_ROOT="$PWD/../source/jianxia2" \
UNITY_RUNTIME_DB="$PWD/../inputs/runtime-db/db" \
python -m unittest discover -s tools/tests -p 'test_unity*.py' -v
```

The original-input tests compare two full exports for exact object equality and also compare the generated runtime files in the checkout. Lightweight unit tests run without the original source/input paths; full integration checks require those paths and otherwise report explicit skips.
