#!/usr/bin/env python3
"""Bounded adapter regression tests. Never invoke gameplay or original programs."""
import argparse
import copy
import gzip
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import unittest
import query as q

ROOT = HOST = TASK = None
MATERIAL = q.UNITY + ':0b12f9a1aac6dde4cafd6f5166fc07e4'
NPC = 'npcs:914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47:48:755c855309ad8a6c7100c9c99ab823acc59e7b2015605d409ac8e7609857c252'
ORIGIN = 'gs:101:09514ae105f38977641d3e5d2a4fe49e7ad9ece89860fbaeefba689b766c28e0:1bf2dc4121620e8bbd3ab5eea3c9ddaeeb0753aef89873f0cfa0e5e57c98f225:12:0'


class Queries(unittest.TestCase):
    def query(self, kind, **args):
        value = q.execute(ROOT,kind,args,HOST)
        self.assertEqual(value['runtimeAcceptance'],q.RUNTIME)
        self.assertIs(value['grantsRuntimeAdmission'],False)
        self.assertIs(value['gameplayExecuted'],False)
        self.assertIn('runtime-acceptance-not-evaluated-not-implied',value['unresolved'])
        return value

    def test_01_registry_loads_nothing(self):
        completed = subprocess.run([sys.executable,str(Path(q.__file__)), '/absent/configuration-root','views'],
                                   check=True,capture_output=True,text=True)
        value = json.loads(completed.stdout)
        self.assertEqual(value['sourceData'],'not-loaded')
        self.assertEqual(value['views'],q.VIEWS)

    def test_02_skill_reader_results_unchanged(self):
        reader = q.load_reader(ROOT,'tools/skill-configuration-query/query.py')
        index = reader.load(ROOT,'v4')
        for version in range(1,5):
            wrapped = self.query('skill',id='30023',level='1',version=str(version))
            self.assertEqual(wrapped['readerResult'],index.query(30023,1,version))
            self.assertTrue(wrapped['sourceData']['available'])

    def test_03_skill_unknown_and_unsupported_not_filled(self):
        unknown = self.query('skill',id='2147483647',level='1')
        self.assertEqual(unknown['status'],'NotFoundInPinnedScope')
        self.assertEqual(unknown['readerResult']['records'],[])
        empty = self.query('skill',id='18',level='1')
        self.assertTrue(empty['sourceData']['available'])
        self.assertFalse(empty['readerResult']['readable'])
        self.assertEqual(empty['readerResult']['records'],[])

    def test_04_optional_diagnostic_is_separate(self):
        normal = self.query('skill',id='18',level='1')
        diagnostic = self.query('skill',id='18',view='table-default-diagnostic')
        self.assertTrue(diagnostic['readerResult']['available'])
        self.assertFalse(diagnostic['readerResult']['literalRecordsMerged'])
        self.assertEqual(normal['readerResult']['records'],[])
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)/'root'; shutil.copytree(ROOT,root)
            catalog = root/'tools/skill-configuration-query/table-default-diagnostic-catalog.v1.json'
            catalog.unlink()
            self.assertEqual(q.execute(root,'skill',{'id':'18','level':'1'})['readerResult'],normal['readerResult'])
            rejected = q.execute(root,'skill',{'id':'18','view':'table-default-diagnostic'})
            self.assertEqual(rejected['status'],'ConfigurationIntegrityRejected')

    def test_05_map_reader_results_unchanged(self):
        reader = q.load_reader(ROOT,'tools/source-map-relations/query_configuration.py',
                              helper=('chunked_evidence','tools/source-map-relations/chunked_evidence.py'))
        catalog = reader.MapConfiguration(ROOT/'config')
        for namespace,key in [('client-map',q.UNITY+':107'),('gs-map',q.GS+':100'),('client-map',q.UNITY+':2147483647')]:
            wrapped = self.query('map',namespace=namespace,key=key)
            self.assertEqual(wrapped['readerResult'],catalog.query(namespace,key))
        self.assertFalse(self.query('map',namespace='client-map',key=q.UNITY+':2147483647')['sourceData']['available'])

    def test_06_material_known_unknown_unchanged(self):
        reader = q.load_reader(ROOT,'tools/source-material-contract/query_configuration.py',
                              helper=('source_facts','tools/source-material-contract/source_facts.py'))
        catalog = reader.MaterialSourceFacts(ROOT/'config')
        for key in [MATERIAL,q.UNITY+':'+('0'*32)]:
            wrapped = self.query('material',key=key)
            self.assertEqual(wrapped['readerResult'],catalog.query(key))

    def test_07_bundle_absence_partial_and_tamper(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)/'root'; shutil.copytree(ROOT/'tools',root/'tools')
            self.assertEqual(q.execute(root,'material',{'key':MATERIAL})['status'],'BundleUnavailable')
            target = root/'config/source-material-contract'; target.mkdir(parents=True)
            self.assertEqual(q.execute(root,'material',{'key':MATERIAL})['status'],'ConfigurationIntegrityRejected')
            shutil.copytree(ROOT/'config/source-material-contract',target,dirs_exist_ok=True)
            path = target/'map134.v1.json.gz'; path.write_bytes(path.read_bytes()+b'tamper')
            self.assertEqual(q.execute(root,'material',{'key':MATERIAL})['status'],'ConfigurationIntegrityRejected')

    def test_08_reader_pin_tamper_and_no_arbitrary_import(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary); target=root/'tools/skill-configuration-query/query.py';target.parent.mkdir(parents=True)
            target.write_text("raise RuntimeError('must-never-execute')\n")
            result = q.execute(root,'skill',{'id':'18','level':'1'})
            self.assertEqual(result['status'],'ConfigurationIntegrityRejected')
            self.assertIn('reader-byte-pin:',result['unresolved'][0])
            self.assertIsNone(result['sourceData']['available'])

    def test_09_invalid_keys_do_not_fallback(self):
        queries = [('skill',{'id':'01','level':'1'}),('skill',{'id':'18','view':'table-default-diagnostic','level':'1'}),
                   ('map',{'namespace':'client-map','key':q.GS+':100'}),('material',{'key':q.UNITY+':ABC'}),
                   ('item',{'genre':'-1','detail':'0','particular':'1'}),('npc',{'key':'无赖'}),
                   ('npc-placement',{'map_id':'100','origin':ORIGIN})]
        for kind,args in queries:
            value = self.query(kind,**args)
            self.assertEqual(value['status'],'InvalidQuery')
            self.assertIsNone(value['readerResult'])

    def test_10_host_executable_missing(self):
        value=q.execute(ROOT,'item',{'genre':'0','detail':'0','particular':'1'},Path('/absent/HostReader.dll'))
        self.assertEqual(value['status'],'ReaderUnavailable')
        self.assertIsNone(value['sourceData']['available'])

    def test_11_host_item_pass_through(self):
        for view in ('raw','restrictions','native-keys'):
            direct=json.loads(subprocess.run(['dotnet',str(HOST),'item',view,'0','0','1'],check=True,capture_output=True).stdout)
            wrapped=self.query('item',view=view,genre='0',detail='0',particular='1')
            self.assertEqual(wrapped['readerResult'],direct['readerResult'])
            self.assertEqual(wrapped['status'],direct['status'])
        value=self.query('item',genre='2147483647',detail='2147483647',particular='2147483647')
        self.assertFalse(value['sourceData']['available'])

    def test_12_task_unsupported_plan_stays_unsupported(self):
        for view in ('raw','references','finish-plan','finish-item-links','prize-targets'):
            direct=json.loads(subprocess.run(['dotnet',str(HOST),'task',view,'924',str(TASK)],check=True,capture_output=True).stdout)
            wrapped=self.query('task',id='924',view=view,resource_root=TASK)
            self.assertEqual(wrapped['readerResult'],direct['readerResult'])
            self.assertTrue(wrapped['sourceData']['available'])
        value=self.query('task',id='2147483647',resource_root=TASK)
        self.assertFalse(value['sourceData']['available'])

    def test_13_npc_is_template_not_enemy(self):
        for view in q.VIEWS['npc']:
            direct=json.loads(subprocess.run(['dotnet',str(HOST),'npc',view,NPC,str(ROOT/'config')],check=True,capture_output=True).stdout)
            wrapped=self.query('npc',key=NPC,view=view)
            self.assertEqual(wrapped['readerResult'],direct['readerResult'])
            self.assertEqual(wrapped['entity']['namespace'],'source-npc-template')
            self.assertTrue(wrapped['sourceData']['available'])

    def test_14_placement_distinct_namespace(self):
        for view in q.VIEWS['npc-placement']:
            direct=json.loads(subprocess.run(['dotnet',str(HOST),'npc-placement',view,'101',ORIGIN,str(ROOT/'config')],check=True,capture_output=True).stdout)
            wrapped=self.query('npc-placement',map_id='101',origin=ORIGIN,view=view)
            self.assertEqual(wrapped['readerResult'],direct['readerResult'])
            self.assertEqual(wrapped['entity']['namespace'],'source-npc-placement-origin')

    def test_15_profile_optional_layers_stay_optional(self):
        expected = self.query('skill',id='30023',level='1',profile='v1')['readerResult']
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)/'root'; shutil.copytree(ROOT,root)
            catalog = json.loads((root/'tools/skill-configuration-query/input-catalog.v1.json').read_bytes())
            for entry in catalog['inputs']:
                if entry['version'] > 1: (root/entry['path']).unlink()
            actual = q.execute(root,'skill',{'id':'30023','level':'1','profile':'v1'})
            self.assertEqual(actual['readerResult'],expected)
            self.assertEqual(q.execute(root,'skill',{'id':'30023','level':'1'})['status'],'ConfigurationIntegrityRejected')

    def test_16_host_absence_is_not_broken_path(self):
        # Controlled temporary links only: no permission changes or external targets.
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            task_link = root/'task-link'; task_link.symlink_to(root/'missing-task',target_is_directory=True)
            task_partial = root/'task-partial'; task_partial.mkdir()
            task_file = root/'task-file'; task_file.write_text('not a directory')
            task_valid_link = root/'task-valid-link'; task_valid_link.symlink_to(task_partial,target_is_directory=True)
            tasks = [('true-absent',root/'missing-task','BundleUnavailable'),
                     ('dangling-root',task_link,'ConfigurationIntegrityRejected'),
                     ('dangling-ancestor',task_link/'child','ConfigurationIntegrityRejected'),
                     ('valid-link-missing-child',task_valid_link/'child','ConfigurationIntegrityRejected'),
                     ('file-ancestor',task_file/'child','ConfigurationIntegrityRejected'),
                     ('partial',task_partial,'ConfigurationIntegrityRejected')]
            for name,path,status in tasks:
                with self.subTest(kind='task',case=name):
                    value=q.execute(root,'task',{'id':'261','resource_root':path},HOST)
                    self.assertEqual(value['status'],status)
                    self.assertIs(value['sourceData']['available'],False if status=='BundleUnavailable' else None)
            for name,relative in [('authoring','source-monster-authoring'),
                                  ('supplement','source-monster-unlinked/unlinked-components.v1.json.gz'),
                                  ('receipt','source-monster-unlinked/unlinked-components.v1.receipt.json'),
                                  ('config','')]:
                case=root/name; config=case/'config'; link=config/relative if relative else config
                link.parent.mkdir(parents=True);link.symlink_to(root/('missing-'+name),target_is_directory=name in ('authoring','config'))
            partial=root/'partial';(partial/'config/source-monster-authoring').mkdir(parents=True)
            for name in ('authoring','supplement','receipt','config','partial','true-absent'):
                for kind,args in [('npc',{'key':NPC}),('npc-placement',{'map_id':'101','origin':ORIGIN})]:
                    with self.subTest(kind=kind,case=name):
                        value=q.execute(root/name,kind,args,HOST)
                        status='BundleUnavailable' if name=='true-absent' else 'ConfigurationIntegrityRejected'
                        self.assertEqual(value['status'],status)
                        self.assertIs(value['sourceData']['available'],False if status=='BundleUnavailable' else None)


def main():
    global ROOT,HOST,TASK
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('root',type=Path)
    parser.add_argument('--host-reader',type=Path);parser.add_argument('--task-resources',type=Path)
    parser.add_argument('--report',type=Path);args=parser.parse_args()
    ROOT=args.root.absolute();HOST=args.host_reader.absolute() if args.host_reader else None
    TASK=args.task_resources.absolute() if args.task_resources else None
    # Explicit host cases are opt-in; the pure Python suite needs no .NET process.
    for number in (11,12,13,14,16):
        name=next(n for n in dir(Queries) if n.startswith('test_'+str(number)+'_'))
        method=getattr(Queries,name); method.__unittest_skip__=HOST is None or (number==12 and TASK is None)
    result=unittest.TextTestRunner(verbosity=2).run(unittest.defaultTestLoader.loadTestsFromTestCase(Queries))
    if args.report:
        args.report.write_text(json.dumps(dict(status='PASS' if result.wasSuccessful() else 'FAIL',tests=result.testsRun,
            failures=len(result.failures),errors=len(result.errors),skipped=len(result.skipped),
            runtimeAcceptance=q.RUNTIME,gameplayExecuted=False),indent=2)+'\n')
    return 0 if result.wasSuccessful() else 1


if __name__=='__main__': raise SystemExit(main())
