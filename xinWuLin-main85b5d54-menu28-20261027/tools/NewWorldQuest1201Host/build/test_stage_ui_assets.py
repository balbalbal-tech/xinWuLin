import hashlib,json,runpy,tempfile,unittest
from pathlib import Path
SOURCE=Path(__file__).with_name('stage_ui_assets.py')
class Tests(unittest.TestCase):
 def setUp(self):
  self.temp=tempfile.TemporaryDirectory();self.w=Path(self.temp.name);self.t=self.w/'new-world-quest1201-host-20261026';self.p=self.t/'build/client';self.p.mkdir(parents=True)
  self.rows=[]
  for i in range(10):
   f=self.w/f'inputs/{i}.bin';f.parent.mkdir(exist_ok=True);f.write_bytes(f'asset{i}'.encode());self.rows.append(dict(path=f'client/assets/ui/source/{i}.bin',sourcePath=str(f.relative_to(self.w)),bytes=f.stat().st_size,sha256=hashlib.sha256(f.read_bytes()).hexdigest(),gitBlob=str(i)*40))
  for n,rows in [('new-world-quest1201-ui-20261026',self.rows[:6]),('new-world-quest1201-dialogue-ui-20261026',self.rows[5:])]:
   d=self.w/n;d.mkdir();(d/'manifest.json').write_text(json.dumps(dict(existingAssetDependencies=rows)))
  self.g=runpy.run_path(str(SOURCE));self.g['stage'].__globals__.update(W=self.w,T=self.t,P=self.p)
 def tearDown(self):self.temp.cleanup()
 def test_complete_regular_closure(self):
  result=self.g['stage']();self.assertEqual(result['uniqueAssets'],10);self.assertTrue(all((self.w/r['runtimePath']).read_bytes()==(self.w/r['sourcePath']).read_bytes() for r in result['rows']));self.g['stage'](True)
 def test_verify_only_missing_never_writes(self):
  with self.assertRaises(ValueError):self.g['stage'](True)
  self.assertFalse((self.p/'assets').exists())
 def test_bad_source_checked_before_all_writes(self):
  (self.w/self.rows[-1]['sourcePath']).write_bytes(b'bad')
  with self.assertRaises(AssertionError):self.g['stage']()
  self.assertFalse((self.p/'assets').exists())
 def test_bad_existing_not_overwritten(self):
  f=self.p/'assets/ui/source/0.bin';f.parent.mkdir(parents=True);f.write_bytes(b'bad')
  with self.assertRaises(AssertionError):self.g['stage']()
  self.assertEqual(f.read_bytes(),b'bad')
 def test_symlink_existing_refused(self):
  f=self.p/'assets/ui/source/0.bin';f.parent.mkdir(parents=True);f.symlink_to(self.w/self.rows[0]['sourcePath'])
  with self.assertRaises(ValueError):self.g['stage']()
 def test_disagreeing_duplicate_rejected(self):
  p=self.w/'new-world-quest1201-dialogue-ui-20261026/manifest.json';j=json.loads(p.read_text());j['existingAssetDependencies'][0]['sha256']='f'*64;p.write_text(json.dumps(j))
  with self.assertRaises(AssertionError):self.g['stage']()
  self.assertFalse((self.p/'assets').exists())
if __name__=='__main__':unittest.main()
