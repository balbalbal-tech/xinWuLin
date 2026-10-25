#!/usr/bin/env python3
"""Focused data-only tests for the separate 41-row diagnostic."""
import argparse
import copy
import zlib
import json
from pathlib import Path
import sys
import tempfile
import unittest
import verify as v
ROOT=None
ELF=None
class Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        data=v.pinned(ROOT,v.MASTER_PATH,v.MASTER_SHA,512*1024)
        decoder=zlib.decompressobj(31);raw=decoder.decompress(data,12*1024*1024+1)
        v.check(decoder.eof and not decoder.unused_data and not decoder.unconsumed_tail and v.sha(raw)==v.MASTER_CANONICAL_SHA,'master_fixture_pin')
        cls.master=v.parse(raw)
        cls.index=v.parse(v.pinned(ROOT,v.INDEX_PATH,v.INDEX_SHA,1024*1024))
        cls.native=v.parse(v.pinned(ROOT,v.NATIVE_PATH,v.NATIVE_SHA,128*1024))
        cls.schema={x['attribute']:x for x in cls.native['scalarAttributeSchema']}
        cls.document=json.loads((ROOT/v.PROJECTION_PATH).read_bytes())
    def test_01_all_pins_and_native_static_bytes(self):
        result=v.load(ROOT,ELF)
        self.assertEqual(result['status'],'EMPTY_SCRIPT_DEFAULT_TABLE_DIAGNOSTIC_PASS')
        self.assertEqual(result['nativeCodeBytesReverified'],ELF is not None)
    def test_02_every_original_identity_no_added_level(self):
        original={r['sourceSkillId']:r for r in self.master['skills']}
        self.assertEqual(len(self.document['rows']),41)
        for row in self.document['rows']:
            sid=row['sourceSkillId'];master=original[sid]
            for a,b in [('sourceLine','sourceLine'),('rawRowSha256','rawRowSha256'),('originalMaxLevel','maxLevel')]:self.assertEqual(row[a],master[b])
            self.assertEqual(row['originalRawLevelScript'],'')
            self.assertEqual(row['levels'],[])
            self.assertFalse(row['grantsRuntimeAdmission'])
            self.assertFalse(row['completeSkillConfiguration'])
            self.assertTrue(row['emptyScriptControlFlow']['scriptTailAdjustmentsSkipped'])
            self.assertFalse(row['nativeManagerMaximumReadDiagnostic']['authorizesLevelEnumeration'])
        unknown=[r for r in self.document['rows'] if r['originalMaxLevel'] is None]
        self.assertEqual([r['sourceSkillId'] for r in unknown],list(v.UNKNOWN_IDS))
        self.assertTrue(all(r['nativeManagerMaximumReadDiagnostic']['maxLevel']==20 and r['originalRawMaxLevel']=='' for r in unknown))
        self.assertEqual(sum(r['originalMaxLevel'] or 0 for r in self.document['rows']),356)
    def test_03_eleven_independently_expected_assignments(self):
        expected={20:{'cost_stamina_point_pk':5,'skill_cast_interval':9},852:{'cost_goods_id':214,'cost_goods_num':1},853:{'cost_goods_id':215,'cost_goods_num':1},871:{'skill_param1':24,'skill_param2':24},1390:{'skill_param1':3,'skill_param2':3},1662:{'skill_interrupt_rate':-550}}
        actual={r['sourceSkillId']:{c['attribute']:c['value'] for c in r['finalDefaultTableCells']} for r in self.document['rows'] if r['finalDefaultTableCells']}
        self.assertEqual(actual,expected)
        for row in self.document['rows']:
            for cell in row['finalDefaultTableCells']:
                source=self.schema[cell['attribute']]
                self.assertEqual(cell['nativeFieldIndex'],source['nativeFieldIndex'])
                self.assertEqual(cell['category'],source['category'])
        self.assertEqual(self.schema['skill_cast_interval']['nativeFieldIndex'],18)
        self.assertEqual(self.schema['cost_stamina_point_pk']['nativeFieldIndex'],32)
        self.assertEqual(self.schema['skill_param1']['nativeFieldIndex'],66)
    def test_04_slot_order_blank_unknown_and_case(self):
        slots=[dict(slot=1,rawAttribute='skill_cast_interval',rawValue='9'),dict(slot=2,rawAttribute='',rawValue='999'),dict(slot=3,rawAttribute='skill_cast_interval',rawValue='0'),dict(slot=4,rawAttribute='SKILL_CAST_INTERVAL',rawValue='7')]
        observed,cells=v.assignments(slots,self.schema)
        self.assertEqual(len(cells),1);self.assertEqual(cells[0]['value'],0);self.assertEqual(cells[0]['winningSourceSlot'],3)
        self.assertEqual(observed[1]['status'],'empty-name-skipped')
        self.assertEqual(observed[3]['status'],'unrecognized-exact-name-no-scalar-write')
        observed,cells=v.assignments([dict(slot=1,rawAttribute='cost_goods_num',rawValue='')],self.schema)
        self.assertEqual(cells[0]['value'],0);self.assertEqual(observed[0]['valueOrigin'],'native-blank-cell-default')
    def test_05_scalar_boundaries(self):
        for text,wanted in [('',20),('0',0),('-550',-550),('2147483647',2147483647),('-2147483648',-2147483648)]:self.assertEqual(v.scalar_value(text,20)[0],wanted)
        for raw in [' 1','1 ','+1','01','-0','1.0','NaN','1e2','2147483648','-2147483649',None,1,True]:
            with self.assertRaises(v.IntegrityError):v.scalar_value(raw)
        for slots in [[dict(slot=0,rawAttribute='x',rawValue='1')],[dict(slot=True,rawAttribute='x',rawValue='1')],[dict(slot=21,rawAttribute='x',rawValue='1')],[dict(slot=1,rawAttribute='x',rawValue='1')]*2,[dict(slot=1,rawAttribute='x'*32,rawValue='1')],[dict(slot=1,rawAttribute='技能',rawValue='1')]]:
            with self.assertRaises(v.IntegrityError):v.assignments(slots,self.schema)
    def test_06_partial_and_identity_mutations_rejected(self):
        master=copy.deepcopy(self.master);master['skills']=[r for r in master['skills'] if r['sourceSkillId']!=20]
        with self.assertRaisesRegex(v.IntegrityError,'empty_script_cohort_identity'):v.project(master,self.index,self.native)
        master=copy.deepcopy(self.master);row=next(r for r in master['skills'] if r['sourceSkillId']==20);row['maxLevel']=20
        with self.assertRaisesRegex(v.IntegrityError,'raw_maximum_identity'):v.project(master,self.index,self.native)
        master=copy.deepcopy(self.master);master['columns'][48]='OtherAttrib'
        with self.assertRaisesRegex(v.IntegrityError,'default_columns'):v.project(master,self.index,self.native)
        index=copy.deepcopy(self.index);next(r for r in index['references'] if r['sourceSkillId']==20)['status']='indexed-not-downloaded-not-executed'
        with self.assertRaisesRegex(v.IntegrityError,'empty_script_identity'):v.project(self.master,index,self.native)
    def test_07_physical_corruption_and_json_guards(self):
        for raw in [b'{"a":1,"a":2}',b'{"a":NaN}',b'{"a":Infinity}']:
            with self.assertRaises(v.IntegrityError):v.parse(raw)
        with tempfile.TemporaryDirectory() as folder:
            root=Path(folder);p=root/'fixture';p.write_bytes(b'valid')
            self.assertEqual(v.pinned(root,'fixture',v.sha(b'valid'),5),b'valid')
            with self.assertRaises(v.IntegrityError):v.pinned(root,'fixture',v.sha(b'valid'),4)
            p.write_bytes(b'other')
            with self.assertRaises(v.IntegrityError):v.pinned(root,'fixture',v.sha(b'valid'),5)
            p.unlink()
            with self.assertRaises(v.IntegrityError):v.pinned(root,'fixture',v.sha(b'valid'),5)
    def test_08_deterministic_projection_and_bounds(self):
        self.assertEqual(v.project(self.master,self.index,self.native),self.document)
        self.assertEqual(v.project(self.master,self.index,self.native),v.project(self.master,self.index,self.native))
        self.assertEqual(self.document['coverage']['enumeratedLevels'],0)
        self.assertEqual(self.document['sourceAbsentDefaultSlots'],list(range(5,21)))
        self.assertFalse(self.document['literalArtifactsChanged']);self.assertFalse(self.document['combinedQueryDefaultsChanged'])

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('root',type=Path);p.add_argument('--derived-elf',type=Path);p.add_argument('--report',type=Path);a=p.parse_args();ROOT=a.root;ELF=a.derived_elf
    result=unittest.TextTestRunner(verbosity=2).run(unittest.defaultTestLoader.loadTestsFromTestCase(Tests))
    report=dict(status='PASS' if result.wasSuccessful() else 'FAIL',testsRun=result.testsRun,failures=len(result.failures),errors=len(result.errors),selectedRows=41,independentExpectedAssignments=11,originalUnknownMaximaPreserved=5,knownSourceRowLevels=356,newLevelsEnumerated=0,nativeCodeRangesVerified=15 if ELF else 0,nativeCodeBytesVerified=8181 if ELF else 0,originalOrLuaExecuted=False,gameplayExecuted=False,runtimeAdmissionChanged=False)
    if a.report:a.report.write_text(json.dumps(report,indent=2)+'\n')
    raise SystemExit(not result.wasSuccessful())
