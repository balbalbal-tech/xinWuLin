#!/usr/bin/env python3
"""Pure configuration tests for the explicit optional row-diagnostic accessor."""
from __future__ import annotations
import argparse
import copy
from dataclasses import FrozenInstanceError
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import unittest
from unittest import mock
import query as q

ROOT=None
REPORT={}
BASELINE_READER_SHA='34f071d4396b547d5bdf590b90ee53315b35f747d91331cccb28b33961139ece'
# Original reader bytes were verified before this oracle was computed. These
# streams contain ordinary responses only, never newly generated skill levels.
BASELINE={
    'v1':dict(sha256='0dd6cdf90deeb5543c55effb7861e26ec243a37e76f562a42d1f7a3de98d6433',jsonlResponses=33505,jsonlBytes=75740383),
    'v2':dict(sha256='1bf6d35fdeb50d1273d71675f5baf9dfba291ed8596a66364009f1be0235f757',jsonlResponses=67009,jsonlBytes=154893038),
    'v3':dict(sha256='2ad643a7b197624908fd3f26bca5e34e21f8ede3e5123fb808c7afdf3703cf1a',jsonlResponses=100513,jsonlBytes=234204078),
    'v4':dict(sha256='9719a38fd52b893e3987e7c5473792a5675d529b863103b12b5a403fbeec3ba5',jsonlResponses=134017,jsonlBytes=313559427),
}

def fingerprint(index):
    digest=hashlib.sha256();count=0;size=0
    def add(value):
        nonlocal count,size
        raw=(json.dumps(value,ensure_ascii=False,separators=(',',':'))+'\n').encode('utf-8')
        digest.update(raw);count+=1;size+=len(raw)
    add(index.summary())
    for version in range(1,index.profile_version+1):
        for sid,row in sorted(index._rows.items()):
            levels=(1,1000) if row.maximum is None else range(1,row.maximum+2)
            for level in levels:add(index.query(sid,level,version))
        for level in (1,1000):add(index.query(2147483647,level,version))
    return dict(sha256=digest.hexdigest(),jsonlResponses=count,jsonlBytes=size)

class Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.off=q.load(ROOT)
        cls.on=q.load(ROOT,table_defaults=True)
        cls.catalog=json.loads(Path(q.__file__).with_name('table-default-diagnostic-catalog.v1.json').read_bytes())
        cls.entries={x['role']:x for x in cls.catalog['inputs']}
        cls.projection=json.loads((ROOT/cls.entries['projection']['path']).read_bytes())

    def test_01_all_historical_default_outputs_byte_identical(self):
        measured={}
        for enabled in (False,True):
            key='optional-selected' if enabled else 'normal'
            measured[key]={}
            for version in range(1,5):
                profile='v'+str(version)
                index=q.load(ROOT,profile,table_defaults=enabled)
                result=fingerprint(index)
                self.assertEqual(result,BASELINE[profile],(enabled,profile))
                measured[key][profile]=result
        REPORT.update(baselineReaderSha256=BASELINE_READER_SHA,ordinaryResponseCompatibility=measured,
                      uniqueBaselineJsonlResponses=sum(x['jsonlResponses'] for x in BASELINE.values()),
                      newReaderResponsesCompared=2*sum(x['jsonlResponses'] for x in BASELINE.values()))

    def test_02_all_rows_separate_identity_and_no_admission(self):
        selected={r['sourceSkillId']:r for r in self.projection['rows']}
        available=0
        for sid,row in self.on._rows.items():
            result=self.on.table_default_diagnostic(sid)
            self.assertFalse(result['grantsRuntimeAdmission'])
            self.assertFalse(result['literalRecordsMerged'])
            self.assertNotIn('records',result)
            self.assertNotIn('level',result)
            self.assertNotIn('readable',result)
            self.assertEqual(result['originalMaxLevel'],row.maximum)
            if sid in selected:
                available+=1
                self.assertTrue(result['available'])
                self.assertEqual(result['diagnostic'],selected[sid])
                self.assertEqual(result['diagnostic']['levels'],[])
                self.assertFalse(result['diagnostic']['grantsRuntimeAdmission'])
                self.assertEqual(self.on.query(sid,1)['status'],'no-level-script')
                self.assertFalse(self.on.query(sid,1)['readable'])
            else:
                self.assertFalse(result['available'])
                self.assertEqual(result['status'],'outside-empty-script-diagnostic-cohort')
                self.assertIsNone(result['diagnostic'])
        self.assertEqual(available,41)
        self.assertEqual(self.on.table_default_diagnostic(2147483647)['status'],'unknown-source-skill-id')
        for sid in (18,19,20,669,2006):
            result=self.on.table_default_diagnostic(sid)
            self.assertIsNone(result['originalMaxLevel'])
            self.assertIsNone(result['diagnostic']['originalMaxLevel'])
            self.assertFalse(result['diagnostic']['nativeManagerMaximumReadDiagnostic']['authorizesLevelEnumeration'])
        cells=self.on.table_default_diagnostic(20)['diagnostic']['finalDefaultTableCells']
        self.assertEqual({x['attribute']:x['value'] for x in cells},{'skill_cast_interval':9,'cost_stamina_point_pk':5})
        REPORT.update(masterIdsDiagnosed=2895,availableDiagnosticRows=41,notInDiagnosticCohortRows=2854,
                      originalUnknownMaximaPreserved=5,defaultAssignments=11,newLevelsEnumerated=0)

    def test_03_default_mode_never_accesses_optional_dependencies(self):
        with tempfile.TemporaryDirectory() as folder:
            root=Path(folder)/'root';shutil.copytree(ROOT,root)
            for e in self.catalog['inputs']:(root/e['path']).unlink()
            tool=root/'isolated-tool';tool.mkdir()
            shutil.copyfile(Path(q.__file__).with_name('input-catalog.v1.json'),tool/'input-catalog.v1.json')
            # No optional catalog here either. The normal load must not even
            # enter the optional loader, nor compile any verifier module.
            with mock.patch.object(q,'__file__',str(tool/'query.py')), \
                 mock.patch.object(q,'load_table_defaults',side_effect=AssertionError('optional load attempted')), \
                 mock.patch('builtins.compile',side_effect=AssertionError('verifier compile attempted')):
                index=q.load(root)
                self.assertEqual(index.summary(),self.off.summary())
                self.assertEqual(index.query(20,1),self.off.query(20,1))
                with self.assertRaisesRegex(q.IntegrityError,'table_default_diagnostic_not_declared'):
                    index.table_default_diagnostic(20)
        REPORT['normalModeOptionalFilesRequired']=0

    def test_04_every_optional_file_missing_or_corrupt_before_exec(self):
        checked=0
        with tempfile.TemporaryDirectory() as folder:
            root=Path(folder)/'root';shutil.copytree(ROOT,root)
            for entry in self.catalog['inputs']:
                path=root/entry['path'];original=path.read_bytes()
                for replacement in (None,b"raise AssertionError('unpinned verifier executed')\n"):
                    if replacement is None:path.unlink()
                    else:path.write_bytes(replacement)
                    with mock.patch('builtins.compile',side_effect=AssertionError('compile before all pins verified')):
                        with self.assertRaisesRegex(q.IntegrityError,'declared_input_missing_or_unreadable|input_pin'):
                            q.load(root,table_defaults=True)
                        # An unrelated/unknown-ID query cannot obtain an index.
                        with self.assertRaises(q.IntegrityError):
                            q.load(root,'v1',table_defaults=True).table_default_diagnostic(2147483647)
                    path.write_bytes(original);checked+=2
        REPORT['optionalPhysicalMissingCorruptProfileCases']=checked

    def test_05_optional_catalog_pin_and_normal_absence(self):
        with tempfile.TemporaryDirectory() as folder:
            tool=Path(folder)
            shutil.copyfile(Path(q.__file__).with_name('input-catalog.v1.json'),tool/'input-catalog.v1.json')
            target=tool/'table-default-diagnostic-catalog.v1.json'
            with mock.patch.object(q,'__file__',str(tool/'query.py')):
                for content in (None,b'{}'):
                    if content is not None:target.write_bytes(content)
                    self.assertEqual(q.load(ROOT).query(20,1),self.off.query(20,1))
                    with self.assertRaisesRegex(q.IntegrityError,'declared_input_missing_or_unreadable|input_pin'):
                        q.load(ROOT,table_defaults=True)
        REPORT['optionalCatalogMissingCorruptCases']=2

    def test_06_identity_join_rejects_partial_duplicate_or_changed_rows(self):
        mutations=[
            (lambda d:d['rows'].pop(),'diagnostic_cohort_closure'),
            (lambda d:d['rows'].append(copy.deepcopy(d['rows'][0])),'diagnostic_duplicate_or_unselected_identity'),
            (lambda d:d['rows'][0].__setitem__('sourceSkillId',1793),'diagnostic_duplicate_or_unselected_identity'),
            (lambda d:d['rows'][0].__setitem__('sourceLine',999999),'diagnostic_master_row_identity'),
            (lambda d:d['rows'][0].__setitem__('rawRowSha256','0'*64),'diagnostic_master_row_identity'),
            (lambda d:d['rows'][0].__setitem__('originalMaxLevel',20),'diagnostic_master_row_identity'),
            (lambda d:d['rows'][0].__setitem__('originalRawLevelScript','substitute.lua'),'diagnostic_master_row_identity'),
            (lambda d:d['rows'][0].__setitem__('levels',[1]),'diagnostic_level_or_admission'),
            (lambda d:d['rows'][0].__setitem__('grantsRuntimeAdmission',True),'diagnostic_level_or_admission'),
            (lambda d:d.__setitem__('runtimeAdmissionChanged',True),'diagnostic_scope'),
            (lambda d:d.__setitem__('sourceCommit','0'*40),'diagnostic_source_identity'),
        ]
        for mutate,reason in mutations:
            value=copy.deepcopy(self.projection);mutate(value)
            with self.assertRaisesRegex(q.IntegrityError,reason):q.join_table_defaults(self.off,value,self.entries)
        # Bypass physical reads only inside this structural negative test:
        # the reused verifier must also reject changed assignment contents.
        real=q.read_pinned_bytes
        def changed(root,entry,totals,**kwargs):
            raw=real(root,entry,totals,**kwargs)
            if entry.get('role')=='projection':
                value=json.loads(raw);next(r for r in value['rows'] if r['sourceSkillId']==20)['finalDefaultTableCells'][0]['value']=3
                return json.dumps(value).encode()
            return raw
        with mock.patch.object(q,'read_pinned_bytes',side_effect=changed):
            with self.assertRaisesRegex(q.IntegrityError,'diagnostic_projection_content'):q.load(ROOT,table_defaults=True)
        REPORT['diagnosticStructuralMutationCases']=len(mutations)+1

    def test_07_immutability_and_api_boundaries(self):
        value=self.on.table_default_diagnostic(20);value['diagnostic']['levels'].append(1)
        value['diagnostic']['finalDefaultTableCells'].clear()
        fresh=self.on.table_default_diagnostic(20)
        self.assertEqual(fresh['diagnostic']['levels'],[])
        self.assertEqual(len(fresh['diagnostic']['finalDefaultTableCells']),2)
        with self.assertRaises(TypeError):self.on._table_defaults_json[20]='{}'
        with self.assertRaises(FrozenInstanceError):self.on._table_defaults_json=None
        for sid in (True,0,-1,2147483648):
            with self.assertRaises(q.IntegrityError):self.on.table_default_diagnostic(sid)
        with self.assertRaisesRegex(q.IntegrityError,'table_defaults_flag_type'):q.load(ROOT,table_defaults=1)
        with self.assertRaises(TypeError):self.on.table_default_diagnostic(20,1)

    def test_08_cli_explicit_row_only_contract(self):
        def run(*args):return subprocess.run([sys.executable,'-B',q.__file__,str(ROOT),*args],capture_output=True,text=True)
        good=run('--table-default-diagnostic','--id','20')
        self.assertEqual(good.returncode,0,good.stderr)
        self.assertEqual(json.loads(good.stdout),self.on.table_default_diagnostic(20))
        original=run('--id','20','--level','1')
        self.assertEqual(original.returncode,0)
        self.assertEqual(original.stdout,(json.dumps(self.off.query(20,1),ensure_ascii=False,separators=(',',':'))+'\n'))
        for args in [(),('--level','1'),('--id','20','--level','1'),('--id','20','--version','1')]:
            result=run('--table-default-diagnostic',*args)
            self.assertEqual(result.returncode,2);self.assertEqual(result.stdout,'')
            self.assertEqual(json.loads(result.stderr)['reason'],'table_default_diagnostic_requires_only_id')
        REPORT['cliPositiveAndNegativeCases']=6

    def test_09_raw_byte_reader_retains_bounded_pins(self):
        with tempfile.TemporaryDirectory() as folder:
            root=Path(folder);data=b'not json; pinned raw evidence\n';(root/'fixture').write_bytes(data)
            entry=dict(path='fixture',format='raw',bytes=len(data),canonicalBytes=len(data),sha256=q.sha(data),canonicalSha256=q.sha(data),gitBlob=q.git_blob(data))
            self.assertEqual(q.read_pinned_bytes(root,entry,[0,0],raw=True),data)
            with self.assertRaisesRegex(q.IntegrityError,'input_format'):q.read_pinned(root,entry,[0,0])
            for field,value in [('bytes',q.MAX_FILE+1),('canonicalBytes',q.MAX_CANONICAL+1),('sha256','0'*64),('gitBlob','0'*40),('canonicalSha256','0'*64)]:
                with self.assertRaises(q.IntegrityError):q.read_pinned_bytes(root,dict(entry,**{field:value}),[0,0],raw=True)

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('root',type=Path);parser.add_argument('--report',type=Path);args=parser.parse_args()
    ROOT=args.root.resolve()
    result=unittest.TextTestRunner(verbosity=2).run(unittest.defaultTestLoader.loadTestsFromTestCase(Tests))
    REPORT.update(status='PASS' if result.wasSuccessful() else 'FAIL',testsRun=result.testsRun,failures=len(result.failures),errors=len(result.errors),originalOrLuaExecuted=False,gameplayExecuted=False,runtimeAdmissionChanged=False)
    if args.report:args.report.write_text(json.dumps(REPORT,indent=2)+'\n')
    raise SystemExit(not result.wasSuccessful())
