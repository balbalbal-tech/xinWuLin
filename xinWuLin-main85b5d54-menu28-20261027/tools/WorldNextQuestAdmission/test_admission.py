import copy,json,pathlib,tempfile,unittest
import admission as a
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):cls.inputs=a.read_inputs(a.ROOT/'inputs');cls.matrix=a.build(cls.inputs);cls.rows={q['questId']:q for q in cls.matrix['quests']}
 def test_28_unique(self):self.assertEqual(len(self.rows),28)
 def test_legacy27_not28(self):self.assertEqual(self.matrix['counts']['legacyCandidateRows'],27)
 def test_missing686_correction(self):self.assertEqual(self.matrix['errata']['legacyListMissingQuestIds'],[686])
 def test_400_role_vs_condition(self):self.assertTrue(self.rows[400]['roleMapsAdmitted']);self.assertFalse(self.rows[400]['allContactMapsAdmitted']);self.assertEqual(self.rows[400]['blockedMapIds'],[42])
 def test_686_map26(self):self.assertEqual(self.rows[686]['blockedMapIds'],[26]);self.assertFalse(self.rows[686]['roleMapsAdmitted'])
 def test_31_maps(self):self.assertEqual(len(self.matrix['admittedMapIds']),31)
 def test_26_all_contacts(self):self.assertEqual(sum(q['allContactMapsAdmitted'] for q in self.rows.values()),26)
 def test_21_variants(self):self.assertEqual(sum(q['priorityClass']=='SAME_SHAPE_CAREER_VARIANT' for q in self.rows.values()),21)
 def test_6_story_chains(self):self.assertEqual({q['questId'] for q in self.rows.values()if q['priorityClass']=='BLOCKED_STORY_CHAIN'},{400,686,696,766,834,1058})
 def test_all_denied(self):self.assertTrue(all(q['runtimeAdmission']=='DENY_NOT_A_RUNTIME_REGISTRY' and not q['engineInteractionVerified'] for q in self.rows.values()))
 def test_next1204_not_successor(self):n=self.matrix['safestNextIndependentAcceptanceChain'];self.assertEqual(n['questId'],1204);self.assertEqual(n['requiredCareerEnumUnderNEWBitMaskPolicy'],2);self.assertTrue(n['executionStillDenied'])
 def test_actual1201_successors(self):self.assertEqual([(q['questId'],q['prerequisites'],q['conditions'][0]['typeName'])for q in self.matrix['actual1201SourceContinuation']],[(1202,[1201],'KillCreature'),(1203,[1202],'PlayExplorer')])
 def test_source1204_fields(self):q=self.rows[1204];self.assertEqual(q['sourceFields']['questReqCareer'],4);self.assertEqual(q['sourceFields']['questConditions'][0]['conditionIds'],[1003]);self.assertEqual(q['conditionDialogue']['groupId'],1204200);self.assertEqual(q['sourceFields']['questRewardCheques'][0]['chequeValue'],70)
 def test_766_missingdialogue(self):self.assertEqual(self.rows[766]['conditionDialogue']['sourceStatus'],'NOT_CONFIGURED');self.assertIn('condition-dialogue-policy-missing',self.rows[766]['beyond1201Mechanisms'])
 def test_story_prerequisite_counts(self):self.assertEqual({i:self.rows[i]['prerequisiteClosure']['count'] for i in [400,686,696,766,834,1058]},{400:25,686:34,696:44,766:63,834:35,1058:11})
 def test_686_initialgrant(self):self.assertIn('initial-grant-ledger-needed',self.rows[686]['beyond1201Mechanisms'])
 def test_rawfields_preserved(self):raw={q['questId']:q['sourceFields']for q in self.inputs['population-task-acceptance.v1.json']['quests']};self.assertTrue(all(q['sourceFields']==raw[i]for i,q in self.rows.items()))
 def test_no_generic_probability_claim(self):self.assertTrue(all('reward-chance0-semantics-explicit-NEW-policy' in q['universalGates'] and not q['originalServerSemanticsRecovered']for q in self.rows.values()))
 def test_deterministic(self):self.assertEqual(a.canonical(a.build(self.inputs)),a.canonical(self.matrix))
 def test_duplicate_ids_reject(self):x=copy.deepcopy(self.inputs);x['quest-execution-capabilities.v1.json']['quests'].append(x['quest-execution-capabilities.v1.json']['quests'][0]);self.assertRaises(a.Rejected,a.build,x)
 def test_changed_raw_row_reject(self):x=copy.deepcopy(self.inputs);next(q for q in x['population-task-acceptance.v1.json']['quests']if q['questId']==1204)['sourceFields']['questReqMinLv']=99;self.assertRaises(a.Rejected,a.build,x)
 def test_wrong_admitted_marker_reject(self):x=copy.deepcopy(self.inputs);next(q for q in x['quest-execution-capabilities.v1.json']['quests']if q['questId']==400)['conditions'][0]['targets'][0]['admittedMap']=True;self.assertRaises(a.Rejected,a.build,x)
 def test_wrong_worlddb_reject(self):x=copy.deepcopy(self.inputs);x['population-task-acceptance.v1.json']['worlddbSha256']='0'*64;self.assertRaises(a.Rejected,a.build,x)
 def test_duplicate_json_reject(self):self.assertRaises(a.Rejected,json.loads,'{"x":1,"x":2}',object_pairs_hook=a.unique_pairs)
 def test_input_tamper_reject(self):
  with tempfile.TemporaryDirectory() as td:
   p=pathlib.Path(td)
   for name in a.PINS:(p/name).write_bytes((a.ROOT/'inputs'/name).read_bytes())
   with (p/'explicit-talk-candidates.json').open('ab') as f:f.write(b' ')
   self.assertRaises(a.Rejected,a.read_inputs,p)
 def test_cycle_detected(self):q={1:{'acceptanceFields':{'questReqQuests':[2]},'sourceShape':'TEST','conditions':[]},2:{'acceptanceFields':{'questReqQuests':[1]},'sourceShape':'TEST','conditions':[]}};self.assertEqual(a.prerequisites(1,q)['cycles'],[[1,2,1]])
 def test_missing_dependency_detected(self):q={1:{'acceptanceFields':{'questReqQuests':[9]},'sourceShape':'TEST','conditions':[]}};self.assertEqual(a.prerequisites(1,q)['missingIds'],[9])
if __name__=='__main__':unittest.main(verbosity=2)
