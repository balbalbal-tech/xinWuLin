"""Lightweight preparation regression; does not launch an engine."""
import hashlib,json,pathlib,subprocess,sys,tempfile,unittest
HERE=pathlib.Path(__file__).resolve().parent
class ImportPolicyTests(unittest.TestCase):
 def test_fresh_stage_preserves_pixels_and_pins_import_policy(self):
  with tempfile.TemporaryDirectory() as tmp:
   stage=pathlib.Path(tmp)/'stage'
   subprocess.run([sys.executable,str(HERE/'prepare_engine.py'),'--stage',str(stage)],check=True,capture_output=True)
   manifest=json.loads((stage/'resources/manifest.json').read_text())
   self.assertEqual(len(manifest['textures']),73)
   for row in manifest['textures']:
    path=stage/'resources'/row['path']
    self.assertEqual(hashlib.sha256(path.read_bytes()).hexdigest(),row['sha256'])
    policy=path.with_name(path.name+'.import').read_text()
    for setting in ('process/fix_alpha_border=false','process/premult_alpha=false','compress/mode=0','mipmaps/generate=false'):
     self.assertIn(setting,policy)
   self.assertIn('import_script/path="res://post_import.gd"',(stage/'resources/tianlao518.gltf.import').read_text())
   for name in ('user-data','user-config','user-cache'):
    self.assertTrue((stage/name/'.gdignore').exists())
   again=subprocess.run([sys.executable,str(HERE/'prepare_engine.py'),'--stage',str(stage)],capture_output=True)
   self.assertNotEqual(again.returncode,0)
   self.assertFalse((stage/'.godot').exists())
 def test_checks_remain_strict(self):
  probe=(HERE/'engine/probe.gd').read_text()
  self.assertIn('material.transparency == BaseMaterial3D.TRANSPARENCY_ALPHA',probe)
  self.assertIn('digest == receipt["rgbaSha256"]',probe)
  self.assertIn('failure_count += 1',probe)
if __name__=='__main__': unittest.main()
