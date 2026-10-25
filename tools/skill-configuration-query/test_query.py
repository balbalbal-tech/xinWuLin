#!/usr/bin/env python3
"""Pure configuration integrity tests; input root contains only published JSON/gzip."""
from __future__ import annotations
import argparse
import copy
from dataclasses import FrozenInstanceError
import gzip
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import unittest
import query as q

ROOT = None
REPORT = {}

class QueryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.catalog = json.loads(Path(q.__file__).with_name('input-catalog.v1.json').read_bytes())
        cls.entries = cls.catalog['inputs']
        cls.docs = {}
        totals = [0, 0]
        for entry in cls.entries:
            cls.docs[entry['path']] = q.read_pinned(ROOT, entry, totals)
        cls.indexes = {v:q.load(ROOT, 'v'+str(v)) for v in range(1,5)}
        REPORT.update(inputFiles=len(cls.entries), storedBytes=totals[0], canonicalBytes=totals[1], profiles={str(v):i.summary() for v,i in cls.indexes.items()})

    def entry(self, version=None, role=None):
        return next(e for e in self.entries if (version is None or e['version']==version) and (role is None or e['role']==role))

    def changed(self, entry, mutate, expected):
        documents = self.docs.copy()
        doc = copy.deepcopy(documents[entry['path']])
        mutate(doc)
        documents[entry['path']] = doc
        with self.assertRaisesRegex(q.IntegrityError, expected):
            q.build_index(self.catalog, documents, 4)

    def test_01_exhaustive_raw_record_reachability_and_history(self):
        # Independent oracle: stored records, not parser execution or index internals.
        snapshots = {}
        expected = {}
        observations = 0
        for version in range(1,5):
            for e in self.entries:
                if e['version'] != version or e['role'] not in ('baseline','cohort'):
                    continue
                for row in self.docs[e['path']]['rows']:
                    for level in row['levels']:
                        key = row['sourceSkillId'],level['level']
                        status = level.get('status',q.READABLE[2])
                        expected[key] = dict(records=level['records'],readable=status==q.READABLE[version],reason=level.get('reason',''),sourceVersion=version,artifact=e['path'])
                        observations += 1
            if version == 3:
                e = self.entry(3,'rejection-audit')
                for script in self.docs[e['path']]['scripts']:
                    for sid in script['sourceSkillIds']:
                        for remaining in script['remaining']:
                            key = sid,remaining['level']
                            if key not in expected or expected[key]['sourceVersion']==3:
                                continue
                            expected[key] = dict(records=[],readable=False,reason=remaining['reason'],sourceVersion=3,artifact=e['path'])
            snapshots[version] = expected.copy()
        queries = 0
        for version, expected in snapshots.items():
            for (sid,level), wanted in expected.items():
                result = self.indexes[4].query(sid,level,version)
                direct = self.indexes[version].query(sid,level)
                for field in ('records','readable','reason','sourceVersion','artifact'):
                    self.assertEqual(result[field],wanted[field],(version,sid,level,field))
                    self.assertEqual(direct[field],wanted[field],(version,sid,level,field))
                self.assertFalse(result['grantsRuntimeAdmission'])
                self.assertEqual(result['history'][-1]['records'],result['records'])
                queries += 2
        REPORT.update(rawCohortRowLevelObservations=observations, exhaustiveHistoricalQueries=queries, latestMasterRowLevelQueries=len(snapshots[4]))

    def test_02_denominators_and_all_master_row_classifications(self):
        summary = self.indexes[4].summary()
        self.assertEqual((summary['masterRows'],summary['indexedMasterRows'],summary['uniqueIndexedScripts'],summary['aliasExtraMasterRows']),(2895,2835,2420,415))
        self.assertEqual((summary['knownMaximumMasterRowLevels'],summary['nonIndexedKnownMaximumMasterRowLevels']),(30602,617))
        self.assertEqual((summary['indexedMasterRowLevels'],summary['uniqueScriptLevels'],summary['unsupportedMasterRowLevels'],summary['unsupportedUniqueScriptLevels']),(29985,24210,39,19))
        master = self.docs[self.entry(role='master')['path']]
        refs = self.docs[self.entry(role='source-index')['path']]['references']
        statuses = {}
        no_script = []
        missing = []
        unknown_max = []
        for ref in refs:
            result = self.indexes[4].query(ref['sourceSkillId'],1)
            self.assertEqual(result['sourceReferenceStatus'],ref['status'])
            self.assertEqual(result['rawLevelScript'],ref['sourcePath'])
            statuses[ref['status']] = statuses.get(ref['status'],0)+1
            if ref['status'] != 'indexed-not-downloaded-not-executed':
                self.assertEqual(result['status'],ref['status'])
                self.assertFalse(result['readable'])
                self.assertEqual(result['records'],[])
                self.assertIsNone(result['sourceVersion'])
                self.assertEqual(result['artifactSha256'],q.INDEX_SHA)
            if ref['status']=='no-level-script':
                self.assertEqual(ref['sourcePath'],'')
                no_script.append(ref['sourceSkillId'])
            if ref['status']=='missing-exact-path':
                self.assertNotEqual(ref['sourcePath'],'')
                missing.append(ref['sourceSkillId'])
            if result['maxLevel'] is None: unknown_max.append(ref['sourceSkillId'])
        self.assertEqual(len(master['skills']),sum(statuses.values()))
        self.assertEqual((len(no_script),len(missing),len(unknown_max)),(41,19,5))
        REPORT.update(allMasterRowsQueried=len(master['skills']), noLevelScriptIds=no_script, missingExactPathIds=missing, unknownMaximumIds=unknown_max)

    def test_03_aliases_and_remaining_invalid_unique_levels(self):
        refs = self.docs[self.entry(role='source-index')['path']]
        unique_unsupported = {}
        aliases_checked = 0
        for script in refs['scripts']:
            common = {}
            for sid in script['sourceSkillIds']:
                first = self.indexes[4].query(sid,1)
                self.assertEqual(first['aliases'],script['sourceSkillIds'])
                self.assertEqual(first['script']['gitBlob'],script['gitBlob'])
                for level in range(1,first['maxLevel']+1):
                    result = self.indexes[4].query(sid,level)
                    semantic = result['readable'],result['reason'],result['records']
                    if level in common:
                        self.assertEqual(common[level],semantic)
                        aliases_checked += 1
                    common[level] = semantic
                    if not result['readable']:
                        unique_unsupported[script['path'],level] = result['reason']
        reasons = {}
        for reason in unique_unsupported.values(): reasons[reason] = reasons.get(reason,0)+1
        self.assertEqual(reasons,{'literal_skill_unsupported:curve_result_domain':11,'literal_skill_unsupported:magic_record_shape':8})
        self.assertEqual(self.indexes[4].query(2444,1)['sourceVersion'],3)
        self.assertEqual(self.indexes[4].query(1793,1)['sourceVersion'],4)
        self.assertEqual(len(self.indexes[4].query(1793,1)['records']),6)
        self.assertTrue(any(r['value'].startswith('damage_knockdown,') for r in self.indexes[4].query(30023,1)['records']))
        self.assertEqual([h['sourceVersion'] for h in self.indexes[4].query(1793,1)['history']],[1,3,4])
        REPORT.update(aliasRowLevelsCompared=aliases_checked, unsupportedUniqueReasons=reasons)

    def test_04_query_and_immutability_boundaries(self):
        idx = self.indexes[4]
        self.assertEqual(idx.query(2147483647,1)['status'],'unknown-source-skill-id')
        self.assertEqual(idx.query(1793,21)['status'],'outside-source-level-domain')
        self.assertEqual(idx.query(18,1)['levelDomainStatus'],'unknown-source-maximum')
        for sid,level,version in [(0,1,4),(True,1,4),(1793,0,4),(1793,1001,4),(1793,1,0),(1793,1,True)]:
            with self.assertRaises(q.IntegrityError): idx.query(sid,level,version)
        with self.assertRaisesRegex(q.IntegrityError,'requested_layer_not_declared'): self.indexes[3].query(1793,1,4)
        with self.assertRaises(FrozenInstanceError): idx.profile_version=1
        with self.assertRaises(TypeError): idx._rows[1793]=None
        with self.assertRaises(FrozenInstanceError): idx._rows[1793].maximum=1
        result = idx.query(1793,1)
        result['records'].clear();result['history'].clear();result['aliases'].clear()
        self.assertEqual(len(idx.query(1793,1)['records']),6)
        summary = idx.summary();summary['masterRows']=0
        self.assertEqual(idx.summary()['masterRows'],2895)

    def test_05_every_input_stored_pin_and_declared_missing(self):
        checks = 0
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            for entry in self.entries:
                with self.assertRaisesRegex(q.IntegrityError,'declared_input_missing_or_unreadable'):
                    q.read_pinned(root,entry,[0,0])
                path = root/entry['path'];path.parent.mkdir(parents=True,exist_ok=True)
                data = (ROOT/entry['path']).read_bytes()
                path.write_bytes(bytes([data[0]^1])+data[1:])
                with self.assertRaisesRegex(q.IntegrityError,'input_pin'): q.read_pinned(root,entry,[0,0])
                path.write_bytes(data)
                with self.assertRaisesRegex(q.IntegrityError,'canonical_pin'):q.read_pinned(root,dict(entry,canonicalSha256='0'*64),[0,0])
                with self.assertRaisesRegex(q.IntegrityError,'input_pin'):q.read_pinned(root,dict(entry,gitBlob='0'*40),[0,0])
                path.unlink();checks += 4
        REPORT['physicalStoredCanonicalGitPinAndMissingCases'] = checks

    def test_06_explicit_optional_profile_not_corrupt_fallback(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)/'inputs';shutil.copytree(ROOT,root)
            v4 = self.entry(4,'cohort');path=root/v4['path'];path.unlink()
            with self.assertRaisesRegex(q.IntegrityError,'declared_input_missing_or_unreadable'): q.load(root,'v4')
            self.assertEqual(q.load(root,'v3').query(1793,1)['status'],'unsupported-pinned-helper-v3-audit')
            path.write_bytes(b'corrupt')
            with self.assertRaisesRegex(q.IntegrityError,'input_pin'): q.load(root,'v4')
            self.assertFalse(q.load(root,'v3').query(1793,1)['readable'])
            # Requesting a historical result does not weaken the default profile load.
            process = subprocess.run([sys.executable,'-B',q.__file__,str(root),'--id','1793','--level','1','--version','1'],capture_output=True,text=True)
            self.assertEqual(process.returncode,2);self.assertEqual(process.stdout,'')
            self.assertEqual(json.loads(process.stderr)['status'],'configuration-integrity-rejected')

    def test_07_duplicate_partial_and_identity_mutations(self):
        v4 = self.entry(4,'cohort');v3=self.entry(3,'cohort');v2=self.entry(2,'cohort');v1=self.entry(1,'baseline')
        self.changed(v4,lambda d:d['rows'].append(copy.deepcopy(d['rows'][0])),'duplicate_layer_row')
        self.changed(v4,lambda d:d['rows'][0]['levels'].pop(),'partial_row_levels')
        self.changed(v1,lambda d:d['rows'][0]['levels'].pop(),'partial_row_levels')
        self.changed(v4,lambda d:d['rows'][0]['levels'].__setitem__(1,copy.deepcopy(d['rows'][0]['levels'][0])),'duplicate_level')
        self.changed(v4,lambda d:d['rows'][0].__setitem__('rawRowSha256','0'*64),'master_row_identity')
        self.changed(v4,lambda d:d['rows'][0]['script'].__setitem__('gitBlob','0'*40),'script_original_identity')
        self.changed(v4,lambda d:d['rows'][0]['script'].__setitem__('sha256','0'*64),'overlap_script_identity')
        self.changed(v4,lambda d:d['rows'][0].__setitem__('execution','admitted'),'execution_boundary')
        self.changed(v3,lambda d:d['rows'].pop(),'audit_readable_missing|v3_complete_cohort')
        self.changed(v2,lambda d:d['rows'].pop(),'v2_complete_cohort')
        self.changed(v4,lambda d:d.__setitem__('runtimeAdmissionChanged',True),'cohort_version')
        self.changed(v4,lambda d:d.__setitem__('recordFieldsPerFlush',32),'v4_native_source_pin')
        self.changed(self.entry(3,'rejection-audit'),lambda d:d['scripts'].pop(),'audit_script_closure')
        self.changed(self.entry(role='source-index'),lambda d:d['references'].append(copy.deepcopy(d['references'][0])),'reference_id')
        self.changed(self.entry(role='master'),lambda d:d['skills'].append(copy.deepcopy(d['skills'][0])),'duplicate_master_id')
        self.changed(self.entry(role='baseline-closure'),lambda d:d['artifacts'].pop(),'baseline_catalog_closure')
        missing = self.docs.copy();del missing[v4['path']]
        with self.assertRaisesRegex(q.IntegrityError,'declared_document_set'):q.build_index(self.catalog,missing,4)
        REPORT['structuralMutationCases'] = 17

    def test_08_conflicting_alias_records_and_historical_identity(self):
        scripts = self.docs[self.entry(role='source-index')['path']]['scripts']
        alias = next(s for s in scripts if len(s['sourceSkillIds'])>1 and self.indexes[4].query(s['sourceSkillIds'][0],1)['sourceVersion']==1 and self.indexes[4].query(s['sourceSkillIds'][0],1)['records'])
        sid = alias['sourceSkillIds'][0]
        entry = next(e for e in self.entries if e['role']=='baseline' and any(r['sourceSkillId']==sid for r in self.docs[e['path']]['rows']))
        def mutate(doc):
            row = next(r for r in doc['rows'] if r['sourceSkillId']==sid)
            value = row['levels'][0]['records'][0]['value'].split(',')
            value[-1]=str(int(value[-1])+1)
            row['levels'][0]['records'][0]['value']=','.join(value)
        self.changed(entry,mutate,'inconsistent_historical_alias_level')
        entry=next(e for e in self.entries if e['role']=='baseline' and any(r['sourceSkillId']==1793 for r in self.docs[e['path']]['rows']))
        def readable_conflict(doc):
            row=next(r for r in doc['rows'] if r['sourceSkillId']==1793)
            row['levels'][0].update(status=q.READABLE[1],reason='',records=[])
        self.changed(entry,readable_conflict,'inconsistent_readable_overlap')

    def test_09_json_gzip_path_and_byte_budgets(self):
        for data in [b'{"a":1,"a":2}',b'{"a":NaN}',b'{"a":Infinity}',b'\xff',b'{']:
            with self.assertRaises(q.IntegrityError):q.parse(data)
        def entry(data,canonical,fmt='json',name='fixture.json'):
            return dict(path=name,bytes=len(data),canonicalBytes=len(canonical),sha256=q.sha(data),gitBlob=q.git_blob(data),canonicalSha256=q.sha(canonical),format=fmt)
        with tempfile.TemporaryDirectory() as folder:
            root=Path(folder);raw=b'{"a":1}';valid=entry(raw,raw);p=root/valid['path'];p.write_bytes(raw)
            self.assertEqual(q.read_pinned(root,valid,[0,0]),{'a':1})
            for field,value,reason in [('bytes',q.MAX_FILE+1,'compressed_file_budget'),('canonicalBytes',q.MAX_CANONICAL+1,'canonical_file_budget')]:
                e=dict(valid);e[field]=value
                with self.assertRaisesRegex(q.IntegrityError,reason):q.read_pinned(root,e,[0,0])
            for totals in ([q.MAX_TOTAL_FILE,0],[0,q.MAX_TOTAL_CANONICAL]):
                with self.assertRaisesRegex(q.IntegrityError,'total_byte_budget'):q.read_pinned(root,valid,totals)
            for name in ['../fixture.json','/fixture.json','a\\b','a/../fixture.json']:
                with self.assertRaisesRegex(q.IntegrityError,'input_path'):q.read_pinned(root,dict(valid,path=name),[0,0])
            p.unlink();p.symlink_to(root/'other')
            with self.assertRaisesRegex(q.IntegrityError,'symlink_input'):q.read_pinned(root,valid,[0,0])
            p.unlink();os.mkfifo(p)
            with self.assertRaisesRegex(q.IntegrityError,'nonregular_input'):q.read_pinned(root,valid,[0,0])
            p.unlink()
            compressed=gzip.compress(raw,mtime=0)
            for data,canonical,reason in [(compressed,b'{}','decompression_budget'),(compressed+compressed,raw,'gzip_frame_or_budget'),(compressed[:-4],raw,'gzip_frame_or_budget'),(b'notgzip',raw,'invalid_gzip')]:
                e=entry(data,canonical,'gzip-json');p.write_bytes(data)
                with self.assertRaisesRegex(q.IntegrityError,reason):q.read_pinned(root,e,[0,0])
            e=entry(compressed,raw,'gzip-json');p.write_bytes(compressed)
            self.assertEqual(q.read_pinned(root,e,[0,0]),{'a':1})
            self.assertEqual(q.parse(b'{}'),{})

    def test_10_record_boundaries(self):
        invalid=[([{'category':'UNKNOWN','index':1,'value':'x,1'}],'record_schema'),([{'category':q.CATEGORIES[0],'index':True,'value':'x,1'}],'record_index'),([{'category':q.CATEGORIES[0],'index':2,'value':'x,1'}],'record_index'),([{'category':q.CATEGORIES[0],'index':1,'value':'x,2147483648'}],'record_integer_domain'),([{'category':q.CATEGORIES[0],'index':1,'value':'x,01'}],'record_integer_format'),([{'category':q.CATEGORIES[0],'index':1,'value':'x,'+'1'*320}],'record_string_budget')]
        for records,reason in invalid:
            with self.assertRaisesRegex(q.IntegrityError,reason):q.records(records)
        self.assertEqual(q.records([]),())

if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('root',type=Path);parser.add_argument('--report',type=Path);args=parser.parse_args()
    ROOT=args.root.resolve()
    result=unittest.TextTestRunner(verbosity=2).run(unittest.defaultTestLoader.loadTestsFromTestCase(QueryTests))
    REPORT.update(testsRun=result.testsRun,failures=len(result.failures),errors=len(result.errors),originalScriptsRead=False,originalOrLuaExecuted=False,gameplayExecuted=False,runtimeAdmissionChanged=False)
    if args.report:args.report.write_text(json.dumps(REPORT,ensure_ascii=False,indent=2)+'\n')
    raise SystemExit(0 if result.wasSuccessful() else 1)
