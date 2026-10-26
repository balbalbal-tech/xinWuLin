import copy,json,unittest
from pathlib import Path
from unittest.mock import patch
import acceptance_catalog as a
class AcceptanceTests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):cls.good=a.build_catalog()
 def rejects(self,edit):
  d=copy.deepcopy(self.good);edit(d)
  with self.assertRaises(a.Rejected):a.validate_catalog(d)
 def test_01_source_denominators(self):
  d=self.good['denominators'];self.assertEqual((d['mapInfoRows'],d['creatureSourceRows'],d['projectedNpcRows'],d['projectedMonsterRows'],d['projectedPortalRows']),(189,29896,1152,28730,295));self.assertEqual((d['mapsWithPopulation'],d['mapsWithoutPopulation']),(149,40))
 def test_02_real_quest_tables(self):
  d=self.good['denominators'];self.assertEqual((d['questPrototypeRows'],d['questDialogueRows'],d['npcFunctionRows']),(844,3194,193));self.assertEqual((d['publisherVerifierBindingEdges'],d['npcsWithPublisherVerifierBindings'],d['tasksWithPublisherVerifierBindings']),(1581,185,791));self.assertEqual(d['unmatchedNonzeroRoleReferences'],0)
 def test_03_spawn_not_prototype_join(self):
  rows=[r for r in self.good['questRoleBindings'] if r['questId']==1 and r['role']=='questPublisher'];self.assertEqual(len(rows),1);self.assertEqual(rows[0]['sourceSpawnId'],15549);self.assertEqual(rows[0]['prototypeId'],1156);self.assertEqual(rows[0]['joinField'],'sourceSpawnId')
 def test_04_prototype_join_enum4(self):
  rows=[r for r in self.good['questRoleBindings'] if r['sourceObjectType']==4];self.assertTrue(rows);self.assertTrue(all(r['sourceObjectId']==r['prototypeId']==1858 and r['joinField']=='prototypeId' for r in rows))
 def test_05_name_cannot_bind(self):
  self.assertEqual(a.role_targets({'objType':2,'objID':17},{18:{'name':'same'}},{17:[{'name':'same'}]}),[])
 def test_06_29_old_counts_not_new_run(self):
  old=[r for r in self.good['maps'] if r['historicalHeadlessNodeCountEvidence']];self.assertEqual(len(old),29);self.assertEqual(sum(r['expectedCounts']['Npc'] for r in old),748);self.assertEqual(sum(r['expectedCounts']['Monster'] for r in old),6097);self.assertTrue(all(not r['historicalHeadlessNodeCountEvidence']['taskInteractionTested'] for r in old))
 def test_07_no_source_maps_not_empty_claim(self):
  zero=[r for r in self.good['maps'] if not sum(r['expectedCounts'].values())];self.assertEqual(len(zero),40);self.assertTrue(all(r['sourcePopulationStatus']=='NO_RETAINED_POPULATION_ROWS_NOT_ORIGINAL_EMPTY_PROOF' and r['originalGsNpcCount'] is None and r['originalGsMonsterCount'] is None for r in zero))
 def test_08_source_exclusions_explicit(self):
  x=self.good['excludedSourceCreatureRows'];self.assertEqual(len(x),14);self.assertEqual(sum(r['reason']=='SOURCE_MAP_ABSENT' for r in x),10);self.assertEqual(sum(r['reason']=='SOURCE_PROTOTYPE_ABSENT' for r in x),4)
 def test_09_missing_dialogue_groups_not_faked(self):
  missing=[(q['questId'],g['groupId']) for q in self.good['quests'] for g in q['referencedDialogueGroups'] if g['status']=='SOURCE_GROUP_MISSING'];self.assertEqual(missing,[(1284,1),(1305,1)])
 def test_10_legacy_not_transferred(self):
  self.assertEqual(self.good['implementation']['legacySemanticContactsCount'],2);self.assertFalse(self.good['implementation']['legacyCapabilityTransferred']);self.assertTrue(all(n['newHostBindingStatus']=='UNBOUND' for n in self.good['npcs']))
 def test_11_source_present_not_implemented_or_tested(self):
  self.assertTrue(all(b['sourceStatus']=='EXACT_RETAINED_SOURCE_REFERENCE' and b['interactionTestStatus']=='NOT_RUN' and b['newHostImplementationStatus']=='NOT_IMPLEMENTED_IN_INSPECTED_PROFILE' for b in self.good['questRoleBindings']))
 def test_12_saved_gzip_validates(self):self.assertEqual(a.validate_catalog(a.read_catalog(a.ROOT/'config/population-task-acceptance.v1.json.gz'))['status'],'PASS')
 def test_13_runtime_activation_rejected(self):self.rejects(lambda d:d['policy'].update(questRoutingEnabled=True))
 def test_14_save_mutation_rejected(self):self.rejects(lambda d:d['policy'].update(saveMutation=True))
 def test_15_source_id_swap_rejected(self):self.rejects(lambda d:d['questRoleBindings'][0].update(sourceSpawnId=d['questRoleBindings'][0]['prototypeId']))
 def test_16_invented_quest_rejected(self):self.rejects(lambda d:d['npcs'][0]['sourceTaskIds'].append(999999))
 def test_17_invented_npc_on_empty_map_rejected(self):self.rejects(lambda d:next(r for r in d['maps'] if r['clientMapId']==168)['expectedEntityIds']['Npc'].append(100000001))
 def test_18_render_count_not_interaction_credit(self):self.rejects(lambda d:d['npcs'][0].update(interactionTestStatus='PASS'))
 def test_19_unknown_fields_rejected(self):self.rejects(lambda d:d.update(defaultNpcInjection=True))
 def test_20_bool_integer_confusion_rejected(self):self.rejects(lambda d:d['policy'].update(questRoutingEnabled=0))
 def test_21_duplicate_rows_rejected(self):self.rejects(lambda d:d['maps'].append(copy.deepcopy(d['maps'][0])))
 def test_22_source_pin_tamper_rejected(self):
  original=a.bounded
  def altered(path,*args,**kwargs):
   b=original(path,*args,**kwargs);return b+b' ' if str(path).endswith('/inputs/worlddb.bin') else b
  with patch.object(a,'bounded',altered):
   with self.assertRaisesRegex(a.Rejected,'input_pin:'):a.build_catalog()
 def test_23_caller_cannot_override_truth(self):
  with self.assertRaises(TypeError):a.validate_catalog(self.good,self.good)
  with self.assertRaises(TypeError):a.validate_catalog(self.good,expected=self.good)
 def test_24_duplicate_json_rejected(self):
  with self.assertRaises(a.Rejected):a.parse('{"x":1,"x":2}')
 def test_25_nonfinite_rejected(self):
  with self.assertRaises(a.Rejected):a.parse('{"x":NaN}')
 def test_26_53_tasks_without_nonzero_role_reference(self):self.assertEqual(sum(not q['roleBindingIndices'] for q in self.good['quests']),53)
 def test_27_967_npcs_without_role_edge_not_missing_proof(self):self.assertEqual(sum(not n['sourceTaskIds'] for n in self.good['npcs']),967)
 def test_28_input_hashes_unchanged(self):a.checked_inputs()
if __name__=='__main__':unittest.main(verbosity=2)
