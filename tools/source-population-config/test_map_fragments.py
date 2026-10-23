"""Synthetic v2 continuation tests plus byte comparison of existing v1 configuration."""
from pathlib import Path
import copy, hashlib, importlib.util, json, sys, tempfile, unittest
from unittest.mock import patch
import map_fragments as f
spec=importlib.util.spec_from_file_location('population_compile',Path(__file__).with_name('compile.py'))
c=importlib.util.module_from_spec(spec);spec.loader.exec_module(c)
ROOT=Path(sys.argv.pop(1));FROZEN=Path(sys.argv.pop(1))

def sample():
    rows=[{'record':{'index':i,'name':'泉州测试\\npc','script':'x'*1200,'x':i,'y':2},'regionSource':{'sha256':'0'*64}} for i in range(180)]
    return {'schemaVersion':1,'maps':[{'gsMapId':1,'fixedRecords':[],'meta':'small'},{'gsMapId':2,'fixedRecords':rows,'meta':'large'}],
      'sourceTemplateCatalog':{'templates':[{'key':'示例'}]},'coverage':{'synthetic':True}}

class FragmentTests(unittest.TestCase):
    def create(self,root):
        data=sample();receipt=c.write_catalog(data,root);return data,root/receipt['configurationFile']
    def rewrite_part(self,path,mutate):
        manifest=json.loads(path.read_bytes());entry=manifest['largeMaps'][0];ref=entry['parts'][0]
        file=path.parent/ref['path'];part=json.loads(file.read_bytes());mutate(part);raw=f.encode(part);file.write_bytes(raw)
        ref.update(bytes=len(raw),sha256=f.sha(raw));entry['mapSha256']=f.chain(entry['gsMapId'],entry['header']['sha256'],entry['fixedRecordCount'],entry['parts'])
        path.write_bytes(f.encode(manifest))
    def test_roundtrip_and_bounds(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)/'out';data,path=self.create(root);self.assertEqual(f.read_v2(path),data)
            self.assertTrue(all(p.stat().st_size<=f.LIMIT for p in root.glob('*.json')))
            manifest=json.loads(path.read_bytes());self.assertGreater(len(manifest['largeMaps'][0]['parts']),1)
    def test_sequence_gap_rejected_even_with_valid_hash(self):
        with tempfile.TemporaryDirectory() as d:
            _,path=self.create(Path(d)/'out');self.rewrite_part(path,lambda p:p.update(recordOffset=1))
            with self.assertRaisesRegex(ValueError,'sequence'):f.read_v2(path)
    def test_foreign_map_rejected_even_with_valid_hash(self):
        with tempfile.TemporaryDirectory() as d:
            _,path=self.create(Path(d)/'out');self.rewrite_part(path,lambda p:p.update(gsMapId=99))
            with self.assertRaisesRegex(ValueError,'sequence'):f.read_v2(path)
    def test_missing_part_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            _,path=self.create(Path(d)/'out');m=json.loads(path.read_bytes());m['largeMaps'][0]['parts'].pop();path.write_bytes(f.encode(m))
            with self.assertRaisesRegex(ValueError,'sequence'):f.read_v2(path)
    def test_corrupt_bytes_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            _,path=self.create(Path(d)/'out');m=json.loads(path.read_bytes());(path.parent/m['largeMaps'][0]['parts'][0]['path']).write_bytes(b'{}')
            with self.assertRaisesRegex(ValueError,'bytes'):f.read_v2(path)
    def test_map_digest_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            _,path=self.create(Path(d)/'out');m=json.loads(path.read_bytes());m['largeMaps'][0]['mapSha256']='0'*64;path.write_bytes(f.encode(m))
            with self.assertRaisesRegex(ValueError,'digest'):f.read_v2(path)
    def test_duplicate_map_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            _,path=self.create(Path(d)/'out');m=json.loads(path.read_bytes());m['largeMaps'].append(m['largeMaps'][0]);path.write_bytes(f.encode(m))
            with self.assertRaisesRegex(ValueError,'identity'):f.read_v2(path)
    def test_header_overflow_is_not_silently_split(self):
        data=sample();data['maps'][1]['meta']='x'*f.LIMIT
        with tempfile.TemporaryDirectory() as d:
            with self.assertRaisesRegex(ValueError,'budget'):c.write_catalog(data,Path(d)/'out')
    def test_single_fixed_record_overflow_rejected(self):
        data=sample();data['maps'][1]['fixedRecords'][0]['oversize']='x'*f.LIMIT
        with tempfile.TemporaryDirectory() as d:
            with self.assertRaisesRegex(ValueError,'fixed_record_shard_budget'):c.write_catalog(data,Path(d)/'out')
    def test_reassembly_budget(self):
        with tempfile.TemporaryDirectory() as d:
            _,path=self.create(Path(d)/'out')
            with patch.object(f,'BUDGET',100):
                with self.assertRaisesRegex(ValueError,'bytes'):f.read_v2(path)
    def test_all_large_maps_no_normal_shards(self):
        data=sample();data['maps'].pop(0)
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)/'out';receipt=c.write_catalog(data,root);self.assertEqual(f.read_v2(root/receipt['configurationFile']),data)
    def test_launch_v2_reference_and_preserved_fields(self):
        spec=importlib.util.spec_from_file_location('launch',Path(__file__).with_name('prepare_launch.py'))
        launch=importlib.util.module_from_spec(spec);spec.loader.exec_module(launch)
        with tempfile.TemporaryDirectory() as d:
            root=Path(d);data=sample();data['runtimeBindingConfigurationSha256']='a'*64
            receipt=c.write_catalog(data,root/'catalog');manifest=root/'catalog'/receipt['configurationFile']
            original={'version':1,'profile':'NEW-GS105-source-display-v1','launchSchemaVersion':2,
              'runtimeMapBinding':{'configurationSha256':'a'*64},'expectedPlanSha256':'b'*64,'looseFiles':[{'path':'untouched'}]}
            source=root/'original.json';source.write_bytes(f.encode(original));result=launch.prepare(source,manifest,root/'next.json')
            self.assertEqual(result['populationCatalog']['configurationSha256'],f.sha(manifest.read_bytes()))
            self.assertEqual({k:v for k,v in result.items() if k!='populationCatalog'},original)
    def test_digest_chain_has_ascii_spec_not_reserialized_json(self):
        expected=hashlib.sha256(('NEW-population-map-fragments-v2\n12\n'+'a'*64+'\n2\n'+'b'*64+'\n'+'c'*64+'\n').encode('ascii')).hexdigest()
        self.assertEqual(f.chain(12,'a'*64,2,[{'sha256':'b'*64},{'sha256':'c'*64}]),expected)
    def test_v1_existing_43_files_byte_identical(self):
        data=c.compile_catalog(ROOT,ROOT/'new-source-runtime-map-bindings-v1.json')
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)/'out';receipt=c.write_catalog(data,root);self.assertEqual(receipt['schemaVersion'],1)
            self.assertEqual(sorted(p.name for p in root.iterdir()),sorted(p.name for p in FROZEN.iterdir()))
            for path in root.iterdir():self.assertEqual(path.read_bytes(),(FROZEN/path.name).read_bytes(),path.name)

if __name__=='__main__':unittest.main()
