#!/usr/bin/env python3
"""Small transport/variant regression tests; retains its private temporary fixtures."""
from pathlib import Path
import copy,hashlib,json,subprocess,sys,tempfile,unittest,shutil
ROOT=Path(__file__).resolve().parents[2];sys.path.insert(0,str(ROOT/'tools'))
from runtime_skill_cost_manifest import read,validate
from runtime_skill_cost_variant import change,COSTS
class Tools(unittest.TestCase):
 def setUp(self):self.work=Path(tempfile.mkdtemp(prefix='gas-schema2-tools-'));self.raw,self.doc=read(ROOT/'config/runtime-skill-costs.json')
 def call(self,name,*args):return subprocess.run([sys.executable,str(ROOT/'tools'/name),*map(str,args)],capture_output=True,text=True)
 def fixture(self):
  config=self.work/'config';shutil.copytree(ROOT/'config',config);return config/'runtime-skill-costs.json',config/'runtime-skill-sources'
 def test_original_26(self):self.assertEqual(26,len(self.doc['rows']))
 def test_schema1_and_unknown_rejected(self):
  for mutate in [lambda d:d.update(schemaVersion=1),lambda d:d.update(unknown=True)]:
   d=copy.deepcopy(self.doc);mutate(d)
   with self.assertRaises(ValueError):validate(d)
 def test_duplicate_json_rejected(self):
  p=self.work/'duplicate.json';p.write_bytes(self.raw.replace(b'"schemaVersion": 2',b'"schemaVersion": 2, "schemaVersion": 2',1))
  with self.assertRaises(ValueError):read(p)
 def test_invalid_amounts_and_owner(self):
  for value in [0,-1,1.5,True,1000001]:
   d=copy.deepcopy(self.doc);d['rows'][0]['cost']['amount']=value
   with self.assertRaises(ValueError):validate(d)
  d=copy.deepcopy(self.doc);d['rows'][0]['cost']['consumerKind']='gas'
  with self.assertRaises(ValueError):validate(d)
 def test_path_escape(self):
  d=copy.deepcopy(self.doc);d['rows'][0]['source']['localPath']='../outside.lua'
  with self.assertRaises(ValueError):validate(d)
 def test_table_variant_exact_eight_only(self):
  f,src=self.fixture();before={str(p.relative_to(src)):p.read_bytes() for p in src.rglob('*') if p.is_file()};d=change(f,src,'table-gas')
  self.assertEqual(COSTS,{r['sourceSkillId']:r['cost']['amount'] for r in d['rows'] if r['cost']['sourceKind']=='server-table-default'})
  self.assertEqual([r for r in self.doc['rows'] if r['cost']['consumerKind']=='mp'],[r for r in d['rows'] if r['cost']['consumerKind']=='mp'])
  self.assertEqual(['native/effective-gas-skills.txt'],[p for p,b in before.items() if (src/p).read_bytes()!=b]);self.assertEqual('3341258cd147b57a294420acd53db5103d8e323c5f140fcf6944612d5c6e36c5',d['effectiveGasTable']['sha256'])
 def test_mp_variant_exact_three_only(self):
  f,src=self.fixture();d=change(f,src);changed=[r['sourceSkillId'] for a,r in zip(self.doc['rows'],d['rows']) if a!=r];self.assertEqual({46,2374,2367},set(changed));self.assertEqual(self.doc['table'],d['table']);self.assertEqual(self.doc['helper'],d['helper']);self.assertEqual(self.doc['effectiveGasTable'],d['effectiveGasTable']);self.assertTrue(all('manaCost' not in r for r in d['rows']))
 def test_source_tamper_rejected_without_manifest_write(self):
  f,src=self.fixture();before=f.read_bytes();p=src/self.doc['rows'][0]['source']['localPath'];p.write_bytes(p.read_bytes()+b'\n')
  with self.assertRaises(ValueError):change(f,src,'table-gas')
  self.assertEqual(before,f.read_bytes())
 def test_effective_table_rewrite_rejected(self):
  f,src=self.fixture();p=src/self.doc['effectiveGasTable']['localPath'];p.write_bytes(p.read_bytes()+b'\n')
  with self.assertRaises(ValueError):change(f,src,'table-gas')
 def test_package_layout_and_missing(self):
  dest=self.work/'export';dest.mkdir();r=self.call('package_runtime_skill_configuration.py','--manifest',ROOT/'config/runtime-skill-costs.json','--client-directory',dest);self.assertEqual(0,r.returncode,r.stderr);self.assertEqual(self.raw,(dest/'config/runtime-skill-costs.json').read_bytes())
  r=self.call('package_runtime_skill_configuration.py','--manifest',self.work/'missing.json','--client-directory',dest);self.assertNotEqual(0,r.returncode);self.assertEqual(self.raw,(dest/'config/runtime-skill-costs.json').read_bytes())
 def test_prepare_requires_fresh_target(self):
  r=self.call('prepare_runtime_skill_cost_variant.py','--binaries',ROOT,'--output',self.work);self.assertNotEqual(0,r.returncode);self.assertIn('fresh-deployment-required',r.stderr)
 def test_normal_copy_workflow_and_binary_ledger_reject(self):
  base=self.work/'input';base.mkdir();shutil.copytree(ROOT/'config',base/'config')
  # These are byte-only transport fixtures, never loaded as assemblies.
  for n in ['Jianxia2.Shared.dll','Jianxia2.BusinessHost.dll','Jianxia2.Client.dll']:(base/n).write_bytes(('non-executable test fixture '+n).encode())
  for name,args in [('original',[]),('new',['--variant'])]:
   r=self.call('prepare_runtime_skill_cost_variant.py','--binaries',base,'--output',self.work/name,*args);self.assertEqual(0,r.returncode,r.stderr)
  r=self.call('verify_runtime_skill_binary_identity.py',self.work/'original',self.work/'new');self.assertEqual(0,r.returncode,r.stderr);self.assertEqual(3,json.loads(r.stdout)['sameBinaries'])
  f=self.work/'new/binary-ledger.json';d=json.loads(f.read_text());d['Jianxia2.Shared.dll']='0'*64;f.write_text(json.dumps(d));r=self.call('verify_runtime_skill_binary_identity.py',self.work/'original',self.work/'new');self.assertNotEqual(0,r.returncode);self.assertIn('binary-ledger-no-longer-current',r.stderr)
 def test_standalone_variant_cli(self):
  f,src=self.fixture();r=self.call('runtime_skill_cost_variant.py',f,src,'--variant-kind','table-gas');self.assertEqual(0,r.returncode,r.stderr);self.assertEqual('NEW-test-variant',read(f)[1]['sourceProfile'])
if __name__=='__main__':unittest.main(verbosity=2)
