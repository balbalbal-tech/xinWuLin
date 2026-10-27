import copy,json,unittest
from unittest.mock import patch
import capability_catalog as c

class CapabilityTests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.good=c.build_catalog();cls.policy=c.parse(c.read(c.ROOT/'config/quest1201-new-policy.v1.json',c.POLICY));cls.q=cls.policy['sourceQuest'];cls.enums=cls.good['enums']
 def field_rejects(self,edit):
  q=copy.deepcopy(self.q);edit(q)
  with self.assertRaises(c.Rejected):c.validate_quest_fields(q,self.enums)
 def catalog_rejects(self,edit):
  d=copy.deepcopy(self.good);edit(d)
  with self.assertRaises(c.Rejected):c.validate_catalog(d)
 def test_01_exact_denominator(self):self.assertEqual(len(self.good['quests']),844)
 def test_02_single_talk_not_generically_enabled(self):
  kinds=self.good['counts']['sourceShapeCounts'];self.assertEqual(kinds['SINGLE_EXPLICIT_TALK_NPC'],28);self.assertEqual(kinds['SINGLE_CONTEXTUAL_OR_UNSUPPORTED_TALK_NPC'],201)
 def test_03_host_denies_all(self):self.assertTrue(all(not q['hostExecutionEnabled'] and q['defaultDecision']=='DENY_HOST_EXECUTION' for q in self.good['quests']))
 def test_04_only_1201_new_policy(self):self.assertEqual([q['questId'] for q in self.good['quests'] if q['newPureModelPolicy']],[1201])
 def test_05_source_enums_not_invented(self):
  e=self.enums;self.assertEqual(e['QuestConditionType']['TalkNPC'],1);self.assertEqual(e['ChequeType']['Exp'],1);self.assertEqual(e['PlayerCareer']['shaolinsujia'],1);self.assertEqual(e['PlayerCareer']['shaolinchanzong'],2);self.assertEqual(e['QUEST_STATUS']['QMGR_QUEST_AVAILABLE'],4)
 def test_06_source_fields_shape(self):self.assertEqual(c.validate_quest_fields(self.q,self.enums),[])
 def test_07_false_not_uint(self):self.field_rejects(lambda q:q.update(questReqMinLv=False))
 def test_08_negative_uint(self):self.field_rejects(lambda q:q.update(questReqMinLv=-1))
 def test_09_uint64_overflow(self):self.field_rejects(lambda q:q['questRewardCheques'][0].update(chequeValue=1<<64))
 def test_10_flags_not_integers(self):self.field_rejects(lambda q:q['questFlags'].update(isAutoAccept=0))
 def test_11_extra_field_rejected(self):self.field_rejects(lambda q:q.update(forceEligible=True))
 def test_12_missing_field_rejected(self):self.field_rejects(lambda q:q.pop('questReqCareer'))
 def test_13_stage_array_size(self):self.field_rejects(lambda q:q['questBeforeDialogues'].append(0))
 def test_14_chance_nan(self):self.field_rejects(lambda q:q['questRewardCheques'][0].update(chance=float('nan')))
 def test_15_question_byte_bound(self):self.field_rejects(lambda q:q['questReqQuestion'].update(optionId=256))
 def test_16_script_args_nullable_not_numeric(self):
  q=copy.deepcopy(self.q);q['questReqExtra']['scriptArgs']=[None,''];self.assertEqual(c.validate_quest_fields(q,self.enums),[])
  q['questReqExtra']['scriptArgs']=[3]
  with self.assertRaises(c.Rejected):c.validate_quest_fields(q,self.enums)
 def test_17_unknown_enum_remains_gap(self):
  q=copy.deepcopy(self.q);q['questConditions'][0]['conditionType']=999;self.assertEqual(c.validate_quest_fields(q,self.enums),['questConditions[0].conditionType'])
 def test_18_source_same_identity(self):
  q=next(q for q in self.good['quests'] if q['questId']==1201);self.assertEqual(q['publisher']['targets'][0]['spawnId'],13154);self.assertEqual(q['verifier']['targets'][0]['prototypeId'],1002);self.assertEqual(q['conditions'][0]['targets'][0]['spawnId'],13420);self.assertTrue(q['bothRoleTargetsInCurrent31Maps'])
 def test_19_conditional_dialogue_is_independent_source(self):
  q=next(q for q in self.good['quests'] if q['questId']==1201);self.assertEqual(q['conditions'][0]['conditionDialogue'],dict(groupId=1201200,sourceStatus='SOURCE_TEXT_PRESENT',kind='CLIENT_TALK_DIALOGUE_ARGUMENT'));self.assertEqual(len(self.policy['sourceDialogues']['accept']['rows']),4);self.assertEqual(len(self.policy['sourceDialogues']['talk']['rows']),1)
 def test_20_new_not_original_probability(self):
  q=next(q for q in self.good['quests'] if q['questId']==1201);self.assertEqual(q['rewards']['cheques'][0]['originalProbabilitySemantics'],'NOT_PROVEN');self.assertFalse(q['originalServerSemanticClosure']);self.assertTrue(self.policy['newPolicy']['rewardRule'].startswith('NEW'))
 def test_21_fresh_save_no_old_import(self):self.assertTrue(self.good['policy']['freshQuestEnabledSaveRequired']);self.assertTrue(self.good['policy']['noOldSaveImportOrMigration'])
 def test_22_scoped_source_maps(self):self.assertEqual(len(self.good['admittedMapIds']),31);self.assertIn(1,self.good['admittedMapIds']);self.assertNotIn(169,self.good['admittedMapIds'])
 def test_23_candidate_source_exact(self):self.assertEqual(c.sha(c.canonical(self.q)),self.policy['source']['questRowSha256'])
 def test_24_host_enable_tamper_rejected(self):self.catalog_rejects(lambda d:d['policy'].update(hostExecutionEnabled=True))
 def test_25_generic_talk_allowlist_tamper_rejected(self):self.catalog_rejects(lambda d:next(q for q in d['quests'] if q['questId']==1204).update(newPureModelPolicy='quest1201-only-explicit-NEW-policy'))
 def test_26_invented_original_server_credit_rejected(self):self.catalog_rejects(lambda d:d['quests'][0].update(originalServerSemanticClosure=True))
 def test_27_target_identity_tamper_rejected(self):self.catalog_rejects(lambda d:next(q for q in d['quests'] if q['questId']==1201)['publisher']['targets'][0].update(spawnId=1001))
 def test_28_unknown_field_rejected(self):self.catalog_rejects(lambda d:d.update(forceExecute=True))
 def test_29_no_caller_expected_override(self):
  with self.assertRaises(TypeError):c.validate_catalog(self.good,expected=self.good)
 def test_30_extra_enum_pin_tamper_rejected(self):
  with patch.object(c,'SOURCE_PINS','0'*64):
   with self.assertRaisesRegex(c.Rejected,'input_pin:'):c.inputs()
 def test_31_duplicate_json_rejected(self):
  with self.assertRaises(c.Rejected):c.parse('{"x":1,"x":2}')
 def test_32_catalog_saved_artifact_exact(self):self.assertEqual(c.canonical(c.read_document(c.ROOT/'config/quest-execution-capabilities.v1.json')),c.canonical(self.good))
if __name__=='__main__':unittest.main(verbosity=2)
