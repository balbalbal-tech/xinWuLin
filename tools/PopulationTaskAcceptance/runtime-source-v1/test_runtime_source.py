import copy,gzip,hashlib,json,unittest
from unittest.mock import patch
import build_runtime_source as b

class RuntimeSourceTests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.good=b.build_bundle();cls.manifest=json.loads((b.ROOT/'bundle-manifest.json').read_text())
 def choices(self):return [c for n in self.good['npcs'] for c in n['choices']]
 def rejects(self,edit):
  doc=copy.deepcopy(self.good);edit(doc)
  with self.assertRaises(b.a.Rejected):b.validate_bundle(doc)
 def test_01_exact_artifact_hashes(self):
  raw=(b.ROOT/'npc-readonly-source.v1.json.gz').read_bytes();plain=gzip.decompress(raw)
  self.assertEqual(hashlib.sha256(raw).hexdigest(),self.manifest['gzipSha256']);self.assertEqual(len(raw),self.manifest['gzipBytes'])
  self.assertEqual(hashlib.sha256(plain).hexdigest(),self.manifest['jsonSha256']);self.assertEqual(len(plain),self.manifest['jsonBytes'])
  self.assertEqual(b.a.canonical(b.a.parse(plain.decode())),b.a.canonical(self.good))
 def test_02_counts(self):
  c=self.good['counts'];self.assertEqual((c['npcs'],c['choices'],c['questChoices'],c['functionChoices']),(1152,1763,1563,200));self.assertEqual(c['maximumChoicesPerNpc'],59)
 def test_03_headless_not_menu_choices(self):
  self.assertTrue(all(c['headless'] is False for c in self.choices()));self.assertEqual(sum(len(n['suppressedQuestReferences']) for n in self.good['npcs']),18)
 def test_04_precise_spawn_join(self):
  n=next(n for n in self.good['npcs'] if n['spawnId']==15549);self.assertEqual(n['prototypeId'],1156);self.assertIn('quest:1:publisher',[c['key'] for c in n['choices']])
 def test_05_original_stage_enum(self):self.assertEqual(self.good['questWhenTypes'],dict(Accept=0,Finish=1,Failed=2,Cancel=3,Submit=4))
 def test_06_real_quest_names(self):
  for c in self.choices():
   if c['kind']=='Quest':
    self.assertEqual(c['labelSource']['stringId'],str((15<<32)+c['sourceId']));self.assertEqual(c['labelSource']['status'],'PRESENT');self.assertTrue(c['label'])
 def test_07_dialogue_text_not_title_fallback(self):
  lines=[l for c in self.choices() for g in c['dialogueGroups'] for l in g['lines']];self.assertEqual(len(lines),5664)
  for l in lines:
   self.assertEqual(l['textSource']['stringId'],str((32<<32)+l['dialogueId']));self.assertEqual(l['textSource']['status'],'PRESENT');self.assertTrue(l['sourceTitleNotUsedAsText']);self.assertFalse(l['placeholdersExpanded']);self.assertFalse(l['behaviorExecutionEnabled'])
  self.assertTrue(any(l['text']!=l['sourceTitle'] for l in lines))
 def test_08_gap_is_source_only_not_injected_npc(self):
  gaps=self.good['globalDialogueReferenceGaps'];self.assertEqual(len(gaps),4);self.assertEqual({x['questId'] for x in gaps},{1284,1305});self.assertTrue(all(x['groupId']==1 and x['index']==4 and x['phase']=='Submit' and not x['hasNpcRoleBinding'] for x in gaps))
  self.assertFalse(any(c['kind']=='Quest' and c['sourceId'] in (1284,1305) for c in self.choices()))
 def test_09_function_not_fake_original_label_or_implementation(self):
  f=[c for c in self.choices() if c['kind']=='Function'];self.assertEqual(len(f),200);self.assertTrue(all(c['labelSource']['status']=='NOT_ORIGINAL_MENU_LABEL' and c['executionStatus']=='unsupported-read-only' and not c['eligibilityEvaluated'] for c in f))
 def test_10_source_zero_maps_remain_zero(self):self.assertFalse(any(n['mapId'] in (168,170) for n in self.good['npcs']))
 def test_11_no_exec_credit(self):
  self.assertTrue(self.good['executionPolicy']['readOnly']);self.assertFalse(self.good['executionPolicy']['questExecutionEnabled']);self.assertTrue(all(not n['taskExecutionEnabled'] and not n['rewardExecutionEnabled'] for n in self.good['npcs']))
 def test_12_mutated_execution_rejected(self):self.rejects(lambda d:d['executionPolicy'].update(questExecutionEnabled=True))
 def test_13_changed_name_rejected(self):self.rejects(lambda d:next(c for n in d['npcs'] for c in n['choices'] if c['kind']=='Quest').update(label='fabricated'))
 def test_14_identity_swap_rejected(self):self.rejects(lambda d:d['npcs'][0].update(spawnId=d['npcs'][0]['prototypeId']))
 def test_15_unknown_field_rejected(self):self.rejects(lambda d:d.update(acceptQuest=True))
 def test_16_false_is_not_zero(self):self.rejects(lambda d:d['executionPolicy'].update(questExecutionEnabled=0))
 def test_17_no_caller_expected_override(self):
  with self.assertRaises(TypeError):b.validate_bundle(self.good,expected=self.good)
 def test_18_missing_text_not_fabricated(self):
  text,src=b.source_text({},32,99);self.assertIsNone(text);self.assertEqual(src['status'],'MISSING_SOURCE_ROW')
  text,src=b.source_text({(32<<32)+99:{'stringCN':''}},32,99);self.assertEqual(text,'');self.assertEqual(src['status'],'EMPTY_SOURCE_CN')
 def test_19_extra_source_pin_tamper_rejected(self):
  with patch.dict(b.PINS,{'QuestWhenType.cs':'0'*40}):
   with self.assertRaisesRegex(b.a.Rejected,'extra_source_pin:'):b.checked_extra_sources()
 def test_20_duplicate_nonfinite_json_rejected(self):
  for s in ['{"x":1,"x":2}','{"x":NaN}']:
   with self.assertRaises(b.a.Rejected):b.a.parse(s)
if __name__=='__main__':unittest.main(verbosity=2)
