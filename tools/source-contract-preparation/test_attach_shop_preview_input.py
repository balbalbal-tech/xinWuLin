import argparse, copy, importlib.util, json, os, tempfile, unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('author',Path(__file__).with_name('attach_shop_preview_input.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class Tests(unittest.TestCase):
 def setUp(self):
  self.tmp=tempfile.TemporaryDirectory();self.root=Path(self.tmp.name)
  self.envelope=dict(version=1,kind='NEW-source-world-contract-preparation-v1',inputs=dict(planVersion=2,launchSchemaVersion=2,fixedPopulation={},sourceRevisionSha1=m.REVISION))
  # These are only bounded synthetic fixtures. Real audited-table pins are restored after each test.
  self.saved=m.PINS.copy();m.PINS.clear()
  for n in ('buySell','goods'):
   b=(n+'\r\n').encode();(self.root/n).write_bytes(b);m.PINS[n]=m.sha(b)
  b=b'function main() Sale(30) end\r\n';(self.root/'script.lua').write_bytes(b)
  self.input=dict(version=1,sourceRevisionSha1=m.REVISION,nativeSemantics=m.PROFILE,buySell=dict(relativePath='buySell',sha256=m.PINS['buySell']),goods=dict(relativePath='goods',sha256=m.PINS['goods']),bindings=[dict(originIdentitySha256='a'*64,scriptVirtualPath='\\script\\fixture.lua',script=dict(relativePath='script.lua',sha256=m.sha(b)),saleArgument=30)])
 def tearDown(self):m.PINS.clear();m.PINS.update(self.saved);self.tmp.cleanup()
 def run_prepare(self,e=None,s=None,mode='paired-new-server-v1'):
  return m.prepare(json.dumps(e or self.envelope).encode(),json.dumps(s or self.input).encode(),self.root,mode)
 def test_valid_no_derived(self):
  e,r=self.run_prepare();self.assertFalse(r['capabilityReady']);self.assertNotIn('expectedPlanSha256',e['inputs']);self.assertEqual(e['inputs']['shopPreview']['bindings'][0]['saleArgument'],30)
 def test_envelope_mode_and_existing(self):
  for mode in ('',None,'legacy'):
   with self.assertRaises(ValueError):self.run_prepare(mode=mode)
  for key,val in [('kind','runtime-launch'),('version',True)]:
   e=copy.deepcopy(self.envelope);e[key]=val
   with self.assertRaises(ValueError):self.run_prepare(e=e)
  for key in ('shopPreview','expectedPlanSha256'):
   e=copy.deepcopy(self.envelope);e['inputs'][key]=None
   with self.assertRaises(ValueError):self.run_prepare(e=e)
 def test_spec_strict(self):
  for key,val in [('version',True),('nativeSemantics','other'),('bindings',[]),('extra',1)]:
   s=copy.deepcopy(self.input);s[key]=val
   with self.assertRaises(ValueError):self.run_prepare(s=s)
  with self.assertRaises(ValueError):m.parse(b'{"a":1,"a":2}')
 def test_paths_and_pin(self):
  for path in ('../goods','/etc/passwd','a//b','a/./b','a\\b','C:/goods'):
   s=copy.deepcopy(self.input);s['goods']['relativePath']=path
   with self.assertRaises(ValueError):self.run_prepare(s=s)
  (self.root/'link').symlink_to(self.root/'goods');s=copy.deepcopy(self.input);s['goods']['relativePath']='link'
  with self.assertRaises(ValueError):self.run_prepare(s=s)
  (self.root/'goods').write_bytes(b'changed')
  with self.assertRaises(ValueError):self.run_prepare()
 def test_binding_values(self):
  for key,val in [('saleArgument',True),('saleArgument',0),('originIdentitySha256','bad'),('scriptVirtualPath','\\script\\..\\x')]:
   s=copy.deepcopy(self.input);s['bindings'][0][key]=val
   with self.assertRaises(ValueError):self.run_prepare(s=s)
  s=copy.deepcopy(self.input);s['bindings']*=2
  with self.assertRaises(ValueError):self.run_prepare(s=s)
 def test_real_loader_budget(self):
  raw=json.dumps(self.envelope).encode()
  with self.assertRaises(ValueError):m.prepare(raw+b' '*65536,json.dumps(self.input).encode(),self.root,'paired-new-server-v1')
  # Input fits, but pretty serialization plus actual attached inputs exceeds64KiB.
  e=copy.deepcopy(self.envelope);spec=copy.deepcopy(self.input)
  spec['bindings'][0]['scriptVirtualPath']='\\script\\'+'a'*70000+'.lua'
  ep=self.root/'envelope.json';sp=self.root/'spec.json';ep.write_text(json.dumps(e));sp.write_text(json.dumps(spec))
  self.assertLess(ep.stat().st_size,65536)
  a=argparse.Namespace(envelope=ep,spec=sp,source_root=self.root,paired_version='paired-new-server-v1',output=self.root/'new-output')
  with self.assertRaisesRegex(ValueError,'output_envelope_budget'):m.generate(a)
  self.assertFalse(a.output.exists());self.assertFalse(list(self.root.glob('.new-output-*')))
 def test_atomic_no_overwrite(self):
  target=self.root/'target';target.mkdir();stage=self.root/'stage';stage.mkdir();(stage/'marker').write_text('kept')
  with self.assertRaises(OSError):m.publish(stage,target)
  self.assertTrue((stage/'marker').exists());self.assertEqual(list(target.iterdir()),[])
  fresh=self.root/'fresh';m.publish(stage,fresh);self.assertTrue((fresh/'marker').exists())
if __name__=='__main__':unittest.main()
