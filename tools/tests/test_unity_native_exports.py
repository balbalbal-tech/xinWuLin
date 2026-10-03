#!/usr/bin/env python3
"""Native-export regression checks: source identity, no guessed semantics, determinism."""
import hashlib
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from unity_lua_literals import LiteralParser, extract_literal_functions
from decode_unity_worlddb import DecodeError


class LuaLiteralTests(unittest.TestCase):
    def test_numbers_arrays_named_mixed(self):
        parser = LiteralParser('{mp={{1,10},{2,20}}, startIndex=1, {x=-2.5}}')
        self.assertEqual(parser.value(), {'mp': [[1, 10], [2, 20]], 'startIndex': 1, '$array': [{'x': -2.5}]})

    def test_explicit_keys(self):
        self.assertEqual(LiteralParser("{['X?']=5, [0]=10, [4]=12}").value(),
                         {'X?': 5, '$indexed': [{'key': 0, 'value': 10}, {'key': 4, 'value': 12}]})

    def test_arithmetic_calls_variables_rejected(self):
        for source in ['{a=1+2}', '{a=os.execute("touch x")}', '{a=level}', '{[1]=2,3}']:
            with self.assertRaises(DecodeError):
                LiteralParser(source).value()

    def test_comments_and_data_strings(self):
        source = "function data()\n return { a='os.execute(1)', -- harmless text\n b=true, c=nil }\nend"
        result = extract_literal_functions(source)
        self.assertEqual(result['literalFunctions']['data'], {'a': 'os.execute(1)', 'b': True, 'c': None})
        self.assertFalse(result['executed'])

    def test_function_statements_fail_closed(self):
        result = extract_literal_functions('function data()\n x=1\n return {x=2}\nend')
        self.assertEqual(result['literalFunctions'], {})
        self.assertEqual(len(result['unsupportedFunctions']), 1)

    def test_duplicate_function_not_chosen(self):
        result = extract_literal_functions('function data()\nreturn {1}\nend\nfunction data()\nreturn {2}\nend')
        self.assertNotIn('data', result['literalFunctions'])
        self.assertIn('duplicate', result['unsupportedFunctions'][0]['reason'])

    def test_extra_calls_not_executed(self):
        result = extract_literal_functions('function data()\nreturn {1}\nend\nos.execute("bad")')
        self.assertEqual(result['literalFunctions'], {})
        self.assertTrue(result['unsupportedFunctions'])


@unittest.skipUnless(os.environ.get('UNITY_SOURCE_ROOT') and os.environ.get('UNITY_RUNTIME_DB'),
                     'set UNITY_SOURCE_ROOT and UNITY_RUNTIME_DB to verify original inputs')
class NativeExportTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from export_unity_native_data import export_native
        cls.output, cls.report = export_native(Path(os.environ['UNITY_SOURCE_ROOT']), Path(os.environ['UNITY_RUNTIME_DB']))
        cls.npcs = {r['spawn']['spawnId']: r for r in cls.output['unity_npcs.json']['npcs']}
        cls.roles = {r['native']['Id']: r for r in cls.output['unity_roles.json']['roles']}
        cls.quests = {r['native']['questTypeID']: r for r in cls.output['unity_quests.json']['quests']}
        cls.scripts = {r['path']: r for r in cls.output['unity_script_literals.json']['scripts']}

    def test_npc_scope_and_map_chain(self):
        self.assertEqual(len(self.npcs), 68)
        self.assertEqual(self.report['neutralNpcCount'], 65)
        self.assertEqual(self.report['starterNpcCount'], 3)
        maps = {r['map']['Id']: r for r in self.output['unity_npcs.json']['maps']}
        self.assertEqual(maps[25]['scene']['sceneId'], 25)
        self.assertEqual(maps[25]['clientMapId'], 10025)

    def test_elder_not_role_model(self):
        npc = self.npcs[24849]
        self.assertEqual(npc['spawn']['entry'], 1116)
        self.assertEqual(npc['prototype']['modelId'], 4075)
        self.assertEqual(npc['model']['native']['strFile'], 'npc_10045')
        self.assertEqual(npc['model']['defaultAnimation']['name'], 'stand_176')
        self.assertEqual(npc['rightWeapon']['native']['Id'], 3035)
        self.assertAlmostEqual(npc['spawn']['x'], 74.416, places=4)
        self.assertAlmostEqual(npc['spawn']['z'], 79.4823, places=4)
        self.assertEqual(npc['spawn']['o'], 270)

    def test_shopkeeper_and_traveler(self):
        for identity, entry, model, animation, x, z in [
                (24834, 1438, 'npc_10069', 'stand_157', 54.6073, 47.7477),
                (24883, 1455, 'npc_10084', 'stand_141', 80.328, 60.5017)]:
            npc = self.npcs[identity]
            self.assertEqual(npc['spawn']['entry'], entry)
            self.assertEqual(npc['model']['native']['strFile'], model)
            self.assertEqual(npc['model']['defaultAnimation']['name'], animation)
            self.assertAlmostEqual(npc['spawn']['x'], x, places=4)
            self.assertAlmostEqual(npc['spawn']['z'], z, places=4)
            self.assertEqual(npc['spawn']['o'], 180)
        self.assertEqual(self.npcs[24883]['rightWeapon']['native']['Id'], 3064)

    def test_role_1011(self):
        role = self.roles[1011]
        self.assertEqual(role['native']['genreId'], 1)
        self.assertEqual(role['native']['sizeId'], 1)
        self.assertEqual([r['native']['Id'] for r in role['defaultBodyModels'].values()], [1135, 1136, 1137, 1138])
        self.assertEqual(role['native']['birthMap'], 1)
        self.assertEqual(role['native']['InitialSkills'], [1038, 11027, 11033])
        self.assertNotIn(11036, role['native']['InitialSkills'])
        self.assertEqual(role['initialInventory'], [{'itemTypeID': 1001, 'count': 1}])
        self.assertFalse(role['initialEquipmentSpecifiedByRoleData'])
        self.assertEqual(self.output['unity_roles.json']['playerAttributeRows'], [])

    def test_native_initial_item(self):
        item = next(r for r in self.output['unity_items.json']['items'] if r['native']['itemTypeID'] == 1001)
        self.assertEqual(item['name'], '戒刀')
        self.assertEqual(item['equipment']['externalDamageMin'], 20.0)
        self.assertEqual(item['equipment']['externalDamageMax'], 40.0)
        self.assertEqual(item['model']['native']['strFile'], 'wea_knife_5')

    def test_quest_endpoints_rewards_blocker(self):
        first, second, third = [self.quests[q] for q in (1201, 1202, 1203)]
        self.assertEqual(first['native']['questPublisher']['objID'], 13154)
        self.assertEqual(first['native']['questVerifier']['objID'], 13420)
        self.assertEqual(first['native']['questRewardCheques'][0]['chequeValue'], 70)
        condition = second['native']['questConditions'][0]
        self.assertEqual((condition['conditionType'], condition['conditionIds'], condition['conditionNum']), (2, [1087], 3))
        self.assertEqual(second['native']['questRewardCheques'][0]['chequeValue'], 200)
        self.assertEqual(third['runtimeSupport'], 'blocked_unknown_condition')
        self.assertEqual(third['unsupportedConditionTypes'], [8])

    def test_enemy_spawns_respawns_ai_gap(self):
        monster = self.output['unity_monsters.json']['monsters'][0]
        self.assertEqual(monster['prototype']['charTypeId'], 1087)
        self.assertEqual(monster['model']['native']['strFile'], 'monster_10001')
        self.assertEqual(len(monster['spawns']), 210)
        self.assertEqual(monster['respawningSpawnCount'], 201)
        self.assertEqual(monster['prototype']['minRespawnTime'], 6000)
        self.assertEqual(monster['prototype']['maxRespawnTime'], 6000)
        self.assertEqual(monster['prototype']['aiScriptId'], 448)
        self.assertTrue(monster['aiStatus'].startswith('blocked'))

    def test_literal_skill_values_preserved_not_inferred(self):
        functions = self.scripts['skills/shaolin_sujia/ZhuFaKongXiang.lua']['literalFunctions']
        self.assertEqual(functions['cost']['mp'], [[1, 10], [1, 10]])
        self.assertEqual(functions['cooldown']['cdTime'], [[1, 40000], [10, 40000]])
        self.assertEqual(functions['RunAuraScript1'], {'duration': 3600000, 'percent': 50, 'count': 999})
        self.assertEqual(len(self.scripts), 907)
        self.assertTrue(all(not r['executed'] for r in self.scripts.values()))

    def test_skill_learning_separate_from_initial_grants(self):
        skills = {r['native']['spellID']: r for r in self.output['unity_skills.json']['skills']}
        study = skills[11036]['study'][0]
        self.assertEqual(study['genreId'], 1)
        self.assertEqual(study['fence'], 4)
        self.assertEqual(study['userLevel'], 12)
        self.assertEqual(study['costSpell'], [11034])
        self.assertEqual(study['costSpellLevel'], [1])
        self.assertFalse(skills[11036]['initialSkill'])
        self.assertTrue(skills[11017]['sourceRoleAction'])
        self.assertFalse(skills[11017]['initialSkill'])
        self.assertEqual(self.report['sourceStudySkillCount'], 374)

    def test_source_archive_hashes(self):
        path = Path(__file__).resolve().parents[2] / 'docs/runtime-data/script-source-texts.json'
        archive = json.loads(path.read_text())
        self.assertEqual(len(archive['scripts']), 907)
        self.assertFalse(archive['executed'])
        for script in archive['scripts']:
            self.assertEqual(hashlib.sha256(script['sourceText'].encode('utf-8')).hexdigest(), script['sha256'])
            self.assertEqual(script['sha256'], self.scripts[script['path']]['sha256'])
        self.assertEqual(self.report['literalFunctionCount'], 2868)
        self.assertEqual(self.report['unsupportedFunctionCount'], 2)

    def test_body_model_source_resolution(self):
        for role in self.roles.values():
            for model in role['defaultBodyModels'].values():
                self.assertIsNotNone(model['prefab'])
                self.assertNotIn('prefabGap', model)

    def test_deterministic_and_committed_shape(self):
        from export_unity_native_data import export_native
        output, report = export_native(Path(os.environ['UNITY_SOURCE_ROOT']), Path(os.environ['UNITY_RUNTIME_DB']))
        self.assertEqual(output, self.output)
        self.assertEqual(report, self.report)
        directory = Path(__file__).resolve().parents[2] / 'server/data'
        for name, value in output.items():
            self.assertEqual(json.loads((directory / name).read_text()), value, name)


if __name__ == '__main__':
    unittest.main()
