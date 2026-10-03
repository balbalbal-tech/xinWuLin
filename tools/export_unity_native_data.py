#!/usr/bin/env python3
"""Reproducible scoped native NPC/role/item/quest/skill exports, no invented rules."""
from __future__ import annotations
import argparse
from collections import Counter
from pathlib import Path
import re

from decode_unity_worlddb import DecodeError, Schemas, SOURCE_COMMIT, decode_worlddb, sha256, write_json
from decode_unity_runtime_text import decode_runtime
from unity_lua_literals import extract_literal_functions


def keyed(rows, field):
    result = {row[field]: row for row in rows}
    if len(result) != len(rows):
        raise DecodeError(f'Duplicate export join key {field}')
    return result


def enum_values(path):
    source = path.read_text(encoding='utf-8-sig')
    body = source[source.index('{') + 1:source.rindex('}')]
    result, current = {}, -1
    for entry in body.split(','):
        entry = entry.strip()
        if not entry:
            continue
        match = re.fullmatch(r'(\w+)(?:\s*=\s*(\d+))?', entry)
        if not match:
            raise DecodeError(f'Unsupported enum entry {entry}')
        current = int(match[2]) if match[2] else current + 1
        result[match[1]] = current
    return result


class ModelResolver:
    def __init__(self, source, rows):
        self.source = source
        self.models = keyed(rows, 'Id')
        self.prefabs = {}
        self.animations = {}
        self.cache = {}
        for directory in ['Assets/AssetUse/NPC', 'Assets/AssetUse/Monster', 'Assets/AssetUse/Role', 'Assets/Resources']:
            for path in sorted((source / directory).rglob('*.prefab')):
                self.prefabs.setdefault(path.stem, []).append(path)
        for path in sorted((source / 'Assets/Resources').rglob('*.anim.meta')):
            match = re.search(r'(?m)^guid:\s*(\w+)', path.read_text(encoding='utf-8-sig'))
            if match:
                self.animations[match[1]] = Path(str(path)[:-5])

    def resolve(self, model_id):
        if not model_id:
            return None
        if model_id in self.cache:
            return self.cache[model_id]
        if model_id not in self.models:
            raise DecodeError(f'Missing native model {model_id}')
        row = self.models[model_id]
        result = {'native': row, 'prefab': None, 'defaultAnimation': None}
        candidates = self.prefabs.get(row['strFile'], [])
        # The supplied AddressableManager.ResolveLoadPath prefers Resources/Model.
        preferred = self.source / 'Assets/Resources/Model' / (row['strFile'] + '.prefab')
        resource_short = self.source / 'Assets/Resources' / (row['strFile'] + '.prefab')
        chosen = preferred if preferred in candidates else resource_short if resource_short in candidates else candidates[0] if len(candidates) == 1 else None
        if chosen is not None:
            path = chosen
            if len(candidates) > 1:
                result['prefabAlternatives'] = [{'source': str(p.relative_to(self.source)), 'sha256': sha256(p.read_bytes())} for p in candidates]
                result['prefabResolution'] = 'source AddressableManager Resources/Model then Resources priority'
            data = path.read_bytes()
            result['prefab'] = {'source': str(path.relative_to(self.source)), 'sha256': sha256(data)}
            match = re.search(r'(?m)^\s*m_Animation: \{fileID: \d+, guid: ([a-f0-9]+), type: \d+\}', data.decode('utf-8-sig'))
            if match:
                animation = self.animations.get(match[1])
                if animation:
                    result['defaultAnimation'] = {'source': str(animation.relative_to(self.source)),
                                                  'guid': match[1], 'name': animation.stem,
                                                  'sha256': sha256(animation.read_bytes())}
                else:
                    result['animationGap'] = {'guid': match[1], 'reason': 'clip missing from supplied Resources'}
        else:
            result['prefabGap'] = {'reason': 'not found' if not candidates else 'ambiguous',
                                   'candidates': [str(p.relative_to(self.source)) for p in candidates]}
        self.cache[model_id] = result
        return result


def export_native(source: Path, input_dir: Path):
    schemas = Schemas(source)
    world = (input_dir / 'worlddb.bin').read_bytes()
    tables, catalogue = decode_worlddb(world, schemas, ['auto_shitu_quest'])
    scripts, texts, runtime = decode_runtime(input_dir, schemas)
    meta = {'formatVersion': 1, 'provenance': {'sourceRepository': 'balbalbal-tech/jianxia2',
            'sourceCommit': SOURCE_COMMIT, 'worlddbSha256': sha256(world),
            'scriptSha256': runtime['script']['input']['sha256'],
            'schemaCatalogue': 'docs/runtime-data/worlddb-catalogue.json'},
            'coordinateSystem': 'Original Unity XYZ coordinates and heading degrees; no projection in data export'}
    make = lambda **kwargs: {**meta, **kwargs}
    models = ModelResolver(source, tables['auto_resource_model'])
    strings = keyed(tables['string_text_list'], 'stringID')
    enums = enum_values(source / 'Assets/Scripts/Assembly-CSharp/Data/STRING_TEXT_TYPE.cs')
    def text_record(kind, identity):
        return strings.get((enums[kind] << 32) + identity)
    def text(kind, identity):
        row = text_record(kind, identity)
        return row['stringCN'] if row else None
    maps = keyed(tables['map_info'], 'Id')
    scenes = keyed(tables['scene_info'], 'sceneId')
    def map_record(identity):
        row = maps[identity]
        scene = scenes[row['sceneId']]
        match = re.fullmatch(r'.*/(\d+)_.*', scene['strSceneFile'] or '')
        return {'map': row, 'scene': scene, 'clientMapId': int(match[1]) if match else None}
    prototypes = keyed(tables['char_prototype'], 'charTypeId')
    spawns = keyed(tables['creature_spawn'], 'spawnId')
    quests = [r for r in tables['quest_prototype'] if r['questTypeID'] in (1201, 1202, 1203)]
    if len(quests) != 3:
        raise DecodeError('Requested native quest chain incomplete')
    starter_ids = {r[k]['objID'] for r in quests for k in ('questPublisher', 'questVerifier') if r[k]['objType'] == 2}
    selected = [s for s in tables['creature_spawn'] if
                (s['map_id'] == 25 and s['map_type'] == maps[25]['type'] and
                 not prototypes[s['entry']]['charFlags']['isJoinCombat']) or s['spawnId'] in starter_ids]
    def npc_record(spawn):
        proto = prototypes[spawn['entry']]
        return {'spawn': spawn, 'prototype': proto, 'name': text('CHAR_NAME', spawn['entry']),
                'nameText': text_record('CHAR_NAME', spawn['entry']),
                'titleText': text_record('CHAR_TITLE', spawn['entry']),
                'model': models.resolve(proto['modelId']),
                'leftWeapon': models.resolve(proto['weaponLModelId']),
                'rightWeapon': models.resolve(proto['weaponRModelId']),
                'functions': [r for r in tables['auto_npc_function'] if spawn['entry'] in (r['protoIDs'] or []) or spawn['spawnId'] in (r['spawnIDs'] or [])]}
    npc_records = [npc_record(s) for s in sorted(selected, key=lambda r: r['spawnId'])]
    output = {'unity_npcs.json': make(scope={'neutralMapId': 25, 'starterQuestIds': [1201, 1202, 1203],
                                                   'starterSpawnIds': sorted(starter_ids)},
              maps=[map_record(i) for i in sorted({s['map_id'] for s in selected})], npcs=npc_records)}

    roles = []
    for row in tables['auto_create_role']:
        for field in ('modHr', 'modHd', 'modBd', 'modLe'):
            if row[field] is None or len(row[field]) != 2:
                raise DecodeError(f"Role {row['Id']}: missing two-choice {field}")
        if len(row['item'] or []) != len(row['itemNum'] or []):
            raise DecodeError(f"Role {row['Id']}: item/count mismatch")
        roles.append({'native': row,
                      'defaultBodyModels': {field: models.resolve(row[field][1]) for field in ('modHr', 'modHd', 'modBd', 'modLe')},
                      'initialInventory': [{'itemTypeID': item, 'count': count} for item, count in zip(row['item'] or [], row['itemNum'] or [])],
                      'initialEquipmentSpecifiedByRoleData': False})
    output['unity_roles.json'] = make(roles=roles,
              bodyTypeEnum=enum_values(source / 'Assets/Scripts/Assembly-CSharp/Character/BodyType.cs'),
              maps=[map_record(i) for i in sorted({r['birthMap'] for r in tables['auto_create_role']})],
              playerAttributeRows=tables['auto_player_attribute'],
              genreInfo=tables['auto_paly_genreinfo'], genreLevel=tables['auto_paly_genrelevel'],
              levelInfo=tables['auto_paly_levelinfo'], lifeNeili=tables['auto_paly_lifeneili'],
              basicActions=tables['auto_basic_actions'],
              gaps=['auto_player_attribute is empty; do not fabricate original derived HP/damage formulas',
                    'Initial inventory is listed separately from equipment; role data has no equip flag'])
    initial_item_ids = {item for row in tables['auto_create_role'] for item in row['item'] or []}
    items = []
    for row in tables['item_prototype']:
        if row['itemTypeID'] not in initial_item_ids:
            continue
        equip = next((r for r in tables['auto_item_equip_prototype'] if r['itemTypeID'] == row['itemTypeID']), None)
        items.append({'native': row, 'name': text('ITEM_NAME', row['itemTypeID']),
                      'nameText': text_record('ITEM_NAME', row['itemTypeID']),
                      'descriptionText': text_record('ITEM_DESC', row['itemTypeID']),
                      'equipment': equip, 'model': models.resolve(equip['itemModeId']) if equip else None})
    if len(items) != len(initial_item_ids):
        raise DecodeError('Missing initial item prototype')
    output['unity_items.json'] = make(scope='All items in native auto_create_role initial inventories', items=items)

    quest_records = []
    for row in quests:
        groups = {value for field in ('questBeforeDialogues', 'questAfterDialogues') for value in row[field] if value}
        for condition in row['questConditions'] or []:
            if condition['conditionType'] == 1 and len(condition['conditionArgs'] or []) >= 2:
                groups.add(condition['conditionArgs'][1])
        dialogues = [r for r in tables['quest_dialogue'] if r['groupId'] in groups]
        supported = all(c['conditionType'] in (1, 2) for c in row['questConditions'] or [])
        quest_records.append({'native': row, 'name': text('QUEST_NAME', row['questTypeID']),
                              'texts': {kind: text_record(kind, row['questTypeID']) for kind in
                                        ['QUEST_NAME', 'QUEST_DESC', 'QUEST_INTRO', 'QUEST_PROMPT', 'QUEST_DONE', 'QUEST_NOT_DONE']},
                              'dialogues': [{'native': r, 'text': text_record('DIALOGUE', r['dialogueId'])} for r in dialogues],
                              'runtimeSupport': 'candidate_talk_or_kill_only' if supported else 'blocked_unknown_condition',
                              'unsupportedConditionTypes': sorted({c['conditionType'] for c in row['questConditions'] or [] if c['conditionType'] not in (1, 2)})})
    output['unity_quests.json'] = make(quests=quest_records,
                    chequeTypeEnum=enum_values(source / 'Assets/Scripts/Assembly-CSharp/Character/ChequeType.cs'),
                    gaps=['Quest 1203 condition type 8 is preserved and blocked; no authored completion or reward bypass'])

    skill_ids = {spell for role in tables['auto_create_role'] for spell in role['InitialSkills'] or []}
    # Include source medicine spells/items as data, without claiming a supported effect engine.
    medicine_spells = {r['spellID'] for r in tables['spell_info'] if (r['spellLevelScript'] or '').startswith('skills/yaopin/')}
    study_skills = {r['spellid'] for r in tables['auto_spell_study']}
    role_action_skills = {spell for role in tables['auto_create_role'] for field in ('actionId4', 'actionId5', 'actionId6') for spell in role[field] or []}
    selected_skills = skill_ids | medicine_spells | study_skills | role_action_skills
    spells = []
    for row in tables['spell_info']:
        if row['spellID'] not in selected_skills:
            continue
        levels = [r for r in tables['spell_level_info'] if r['spellID'] == row['spellID']]
        cast_ids = {r['spellCastID'] for r in levels}
        path = row['spellLevelScript']
        spells.append({'native': row, 'name': text('SPELL_NAME', row['spellID']),
                       'nameText': text_record('SPELL_NAME', row['spellID']),
                       'descriptionText': text_record('SPELL_DESC', row['spellID']),
                       'levels': levels,
                       'effects': [r for r in tables['spell_level_effect_info'] if r['spellID'] == row['spellID']],
                       'casts': [r for r in tables['auto_Spell_Cast'] if r['id'] in cast_ids],
                       'study': [r for r in tables['auto_spell_study'] if r['spellid'] == row['spellID']],
                       'studyCosts': [r for r in tables['auto_spell_cost'] if r['spellId'] == row['spellID']],
                       'scriptStatus': 'literal_data_available' if path in scripts else 'missing' if path else 'not_referenced',
                       'initialSkill': row['spellID'] in skill_ids,
                       'sourceStudySkill': row['spellID'] in study_skills,
                       'sourceRoleAction': row['spellID'] in role_action_skills})
    if skill_ids - {r['native']['spellID'] for r in spells}:
        raise DecodeError('Missing initial spell definition')
    output['unity_skills.json'] = make(skills=spells,
                 medicineItems=[{'native': r, 'name': text('ITEM_NAME', r['itemTypeID'])} for r in tables['item_prototype'] if r['itemSpellId'] in medicine_spells],
                 gaps=['Lua numeric literals are not a recovered effect interpreter or an original server damage formula',
                       'Native level table and script overrides can differ; retain both and do not silently substitute'])
    literal_records = []
    script_metadata = {r['name']: r for r in runtime['script']['files']}
    for name in sorted(scripts):
        parsed = extract_literal_functions(scripts[name])
        literal_records.append({'path': name, 'sha256': script_metadata[name]['sha256'], **parsed})
    output['unity_script_literals.json'] = make(scripts=literal_records,
                 grammar='Constant return values only; pure arrays use JSON arrays, named fields use objects, mixed array slots use $array; explicit numeric keys retain key/value pairs in $indexed',
                 gaps=['main dispatch is not interpreted; unsupported and duplicate functions are explicitly omitted',
                       'No scriptable table is present; AI id 448 cannot be resolved to a supplied AI program'])
    enemy_spawns = [r for r in tables['creature_spawn'] if r['entry'] == 1087]
    output['unity_monsters.json'] = make(monsters=[{'prototype': prototypes[1087], 'name': text('CHAR_NAME', 1087),
              'nameText': text_record('CHAR_NAME', 1087), 'model': models.resolve(prototypes[1087]['modelId']),
              'spawns': enemy_spawns, 'respawningSpawnCount': sum(s['flags']['isRespawn'] for s in enemy_spawns),
              'aiStatus': 'blocked_missing_scriptable_mapping_and_AI_448',
              'spellCovers': [r for r in tables['auto_char_spell_cover'] if r['monsterID'] == 1087]}],
              gaps=['Raw speed/range/respawn data is available; missing AI is not replaced with invented original behavior'])
    output['unity_bootstrap_text.json'] = make(texts=texts)
    report = {'formatVersion': 1, 'sourceCommit': SOURCE_COMMIT,
              'worlddbSha256': sha256(world), 'neutralNpcCount': sum(r['spawn']['map_id'] == 25 for r in npc_records),
              'starterNpcCount': sum(r['spawn']['spawnId'] in starter_ids for r in npc_records),
              'npcCount': len(npc_records), 'roleCount': len(roles), 'initialItemCount': len(items),
              'questCount': len(quests), 'initialSkillCount': len(skill_ids), 'exportedSkillCount': len(spells),
              'medicineSpellCount': len(medicine_spells), 'sourceStudySkillCount': len(study_skills),
              'sourceRoleActionSkillCount': len(role_action_skills), 'scriptCount': len(scripts),
              'literalFunctionCount': sum(len(s['literalFunctions']) for s in literal_records),
              'unsupportedFunctionCount': sum(len(s['unsupportedFunctions']) for s in literal_records),
              'monsterSpawnCount': len(enemy_spawns), 'monsterRespawnCount': sum(s['flags']['isRespawn'] for s in enemy_spawns),
              'opaqueBlocks': [r['name'] for r in catalogue['tables'] if r['status'] != 'schema_validated'],
              'missingScriptReferences': [{'spellID': r['native']['spellID'], 'path': r['native']['spellLevelScript']} for r in spells if r['scriptStatus'] == 'missing'],
              'scriptExecuted': False}
    return output, report


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source-root', type=Path, required=True)
    parser.add_argument('--input-dir', type=Path, required=True)
    parser.add_argument('--output-dir', type=Path, required=True)
    parser.add_argument('--report', type=Path, required=True)
    args = parser.parse_args()
    output, report = export_native(args.source_root, args.input_dir)
    for name, data in output.items():
        write_json(args.output_dir / name, data)
    report['outputs'] = [{'name': name, 'bytes': (args.output_dir / name).stat().st_size,
                          'sha256': sha256((args.output_dir / name).read_bytes())} for name in sorted(output)]
    write_json(args.report, report)
    print(f"Exported {report['npcCount']} NPCs, {report['roleCount']} roles, {report['initialItemCount']} initial items, {report['questCount']} quests, {report['exportedSkillCount']} skills, {report['scriptCount']} inert script literal records")


if __name__ == '__main__':
    main()
