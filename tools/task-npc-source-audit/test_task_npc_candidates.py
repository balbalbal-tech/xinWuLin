import copy
import json
import os
import struct
import tempfile
import unittest
from collections import Counter
from pathlib import Path
import task_npc_candidates as m

# Optional source integration inputs; never infer a private research workspace.
TASK = Path(os.environ['TASK_NPC_TASK_ROOT']) if os.environ.get('TASK_NPC_TASK_ROOT') else None
NPC = Path(os.environ['TASK_NPC_NPC_ROOT']) if os.environ.get('TASK_NPC_NPC_ROOT') else None
PINS = json.loads((Path(__file__).parent / 'source-pins.json').read_text())

TASK_HEADERS = 'Task_Name\tTask_ID\tTask_Flag\tFrom_NPC\tTo_NPC\n任务名字\t任务ID\t重复、记录标记\t接任务npc名字\t完成任务npc名字\n'

class CandidatesTests(unittest.TestCase):
    def setUp(self):
        self.row = dict(taskId=7, line=3, name='test', giver='same', recipient='same')
        self.record = dict(targetName='same', mapId=100, templateKey='original', scriptPath='\\script\\x.lua', recordIndex=0)
    def associate(self, records, rows=None):
        return m.associate(rows or [self.row], records, {100,103}, Counter({'original':1}))[0]['endpoints']['accept']
    def test_single_never_grants(self):
        r = self.associate([self.record])
        self.assertFalse(r['automaticBindingAllowed'])
        self.assertFalse(r['taskAcceptanceEnabled'])
        self.assertEqual(len(r['candidates']), 1)
    def test_same_name_instances_preserved(self):
        r = self.associate([self.record, dict(self.record, recordIndex=1)])
        self.assertEqual(len(r['candidates']), 2)
        self.assertIn('same_name_multiple_source_instances', r['diagnostics'])
    def test_same_name_maps_preserved(self):
        r = self.associate([self.record, dict(self.record, mapId=103)])
        self.assertIn('same_name_cross_map', r['diagnostics'])
        self.assertFalse(r['automaticBindingAllowed'])
    def test_unlisted_map(self):
        self.assertIn('map_not_in_source_task_gate', self.associate([dict(self.record,mapId=999)])['candidates'][0]['diagnostics'])
    def test_missing_script_template(self):
        issues = self.associate([dict(self.record,scriptPath='',templateKey='')])['candidates'][0]['diagnostics']
        self.assertIn('source_script_missing', issues)
        self.assertIn('source_template_missing_or_ambiguous', issues)
    def test_empty_name_not_wildcard(self):
        self.row['giver'] = ''
        self.assertEqual(self.associate([self.record])['candidates'], [])
    def test_no_template_name_fallback(self):
        self.assertEqual(self.associate([dict(self.record,targetName='other',templateKey='same')])['candidates'], [])
    def test_duplicate_task_rejected(self):
        self.assertIn('duplicate_task_id', self.associate([self.record], [self.row,dict(self.row)])['diagnostics'])
    def test_exact_columns(self):
        raw=(TASK_HEADERS + 'Task\t17\t0\tGiver\tRecipient\tcondition\n').encode('gb18030')
        r=m.task_rows(raw)[0]
        self.assertEqual((r['giver'],r['recipient'],r['taskId']), ('Giver','Recipient',17))
    def test_map_literal_unsupported(self):
        for text in ['Map_Information = {\n[100] = call(),\n};','Map_Information = {\n[100]=1,[100]=1,\n};','Map_Information = {\n[100]=1,\n};\nMap_Information = {\n[103]=1,\n};']:
            with self.assertRaises(ValueError): m.source_maps(text.encode())
    @unittest.skipUnless(NPC is not None, "set TASK_NPC_NPC_ROOT for pinned-source integration")
    def test_region_truncated(self):
        b=(NPC/'maps/江南区/泉州/v_087/090_Region_S.dat').read_bytes()
        with self.assertRaises(ValueError): m.region_records(b[:-1], 'map',100)
    def test_source_tamper(self):
        pin=next(p for p in PINS['taskFiles'] if p['path'].endswith('npc_talk.lua'))
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/pin['path'];p.parent.mkdir(parents=True);p.write_bytes(b'wrong')
            with self.assertRaises(ValueError):m.read_pinned(Path(d),pin['path'],pin)
    @unittest.skipUnless(TASK is not None and NPC is not None, "set TASK_NPC_TASK_ROOT and TASK_NPC_NPC_ROOT for pinned-source integration")
    def test_real_sources(self):
        r=m.audit(TASK,NPC,PINS)
        self.assertEqual((r['sourceTaskCount'],r['sourceFixedRecordCount'],r['tasksWithCandidates'],r['matchedTaskEndpointCount']),(1272,38,78,124))
        self.assertEqual(r['automaticBindings'],[])
        for task in r['tasks']:
            for endpoint in task['endpoints'].values():
                self.assertFalse(endpoint['taskAcceptanceEnabled'])
                self.assertFalse(endpoint['automaticBindingAllowed'])
        for id in range(261,268):
            t=next(t for t in r['tasks'] if t['taskId']==id)
            self.assertTrue(all(len(e['candidates']) == 1 for e in t['endpoints'].values()))
    @unittest.skipUnless(TASK is not None and NPC is not None, "set TASK_NPC_TASK_ROOT and TASK_NPC_NPC_ROOT for pinned-source integration")
    def test_map_scope_tamper(self):
        pins=copy.deepcopy(PINS);pins['mapId']=103
        with self.assertRaisesRegex(ValueError, 'map_stem_binding'):m.audit(TASK,NPC,pins)



import hashlib
import struct
import tempfile
import unittest
from pathlib import Path
import task_npc_candidates as m

class ExtraReview(unittest.TestCase):
    def pin(self,b):
        return dict(bytes=len(b),sha256=m.sha(b),gitBlob=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest())
    def test_parent_traversal_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            with self.assertRaisesRegex(ValueError,'path'):m.read_pinned(Path(d),'../x',self.pin(b''))
    def test_child_symlink_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d);(root/'real').write_bytes(b'ok');(root/'link').symlink_to(root/'real')
            with self.assertRaisesRegex(ValueError,'symlink'):m.read_pinned(root,'link',self.pin(b'ok'))
    def test_blob_mismatch_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d);(root/'x').write_bytes(b'ok');p=self.pin(b'ok');p['gitBlob']='0'*40
            with self.assertRaisesRegex(ValueError,'source_blob'):m.read_pinned(root,'x',p)
    def test_oversize_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)
            with (root/'x').open('wb') as f:f.truncate(8*1024*1024+1)
            with self.assertRaisesRegex(ValueError,'file_budget'):m.read_pinned(root,'x',{})
    def test_unterminated_cstring_rejected(self):
        with self.assertRaisesRegex(ValueError,'cstring_termination'):m.cstring(b'name')
    def test_region_overlap_rejected(self):
        b=struct.pack('<I12I',6,0,12,0,12,0,0,0,0,0,0,0,0)+bytes(12)
        with self.assertRaisesRegex(ValueError,'region_overlap'):m.region_records(b,'x',100)
    def test_region_count_budget_rejected(self):
        b=struct.pack('<I12I',6,0,0,0,0,0,12,0,0,0,0,0,0)+struct.pack('<III',10001,0,0)
        with self.assertRaisesRegex(ValueError,'region_count'):m.region_records(b,'x',100)
    def test_region_trailing_rejected(self):
        b=struct.pack('<I12I',6,0,0,0,0,0,13,0,0,0,0,0,0)+bytes(13)
        with self.assertRaisesRegex(ValueError,'region_trailing_bytes'):m.region_records(b,'x',100)
    def test_missing_map_separator_should_reject(self):
        with self.assertRaises(ValueError):m.source_maps(b'Map_Information = {\n[100]=1[103]=1\n};')
    def test_nonblank_malformed_task_should_reject(self):
        with self.assertRaises(ValueError):m.task_rows((TASK_HEADERS + 'Task\tbogus\t0\tGiver\tRecipient\n').encode('gb18030'))
    def test_commented_out_map_literal_should_reject(self):
        with self.assertRaises(ValueError):m.source_maps(b'--[[\nMap_Information = {\n[100]=1\n};\n]]')


class GrammarRegression(unittest.TestCase):
    def test_long_comments_and_decoy_strings(self):
        text = '--[=[\nMap_Information = {\n[999]=1\n};\n]=]\nx = [==[\nMap_Information = {\n[888]=1\n};\n]==]\nMap_Information = {\n[100]=1, -- comment\n[103]=1,\n};'
        self.assertEqual(m.source_maps(text.encode()), [100,103])
    def test_quote_comment_markers_are_not_comments(self):
        self.assertEqual(m.source_maps(b'x="--[["\nMap_Information = {\n[100]=1\n};'),[100])
    def test_unterminated_tokens_rejected(self):
        for text in [b'--[=[open',b'"open', b'[[open']:
            with self.subTest(text=text), self.assertRaises(ValueError):m.source_maps(text)
    def test_bad_separators_rejected(self):
        for body in ['[100]=1,,[103]=1','[100]=1;[103]=1','[100]=1 [103]=1',', [100]=1']:
            with self.subTest(body=body), self.assertRaises(ValueError):m.source_maps(('Map_Information = {\n'+body+'\n};').encode())
    def test_exact_headers_required(self):
        with self.assertRaisesRegex(ValueError,'task_header'):m.task_rows(b'header\nheader2\nTask\t1\t0\tA\tB')
    def test_blank_line_retains_source_line(self):
        rows=m.task_rows((TASK_HEADERS+'\nTask\t1\t0\tA\tB\n').encode('gb18030'))
        self.assertEqual(rows[0]['line'],4)
    def test_short_and_comment_rows_rejected(self):
        for line in ['bad','Task\t1','-- not a supported table comment','  ']:
            with self.subTest(line=line), self.assertRaisesRegex(ValueError,'task_row_invalid'):
                m.task_rows((TASK_HEADERS+line+'\n').encode('gb18030'))

if __name__=='__main__': unittest.main(verbosity=2)
