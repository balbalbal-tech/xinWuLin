import importlib.util, pathlib, tempfile, types, unittest
p=pathlib.Path(__file__).with_name('prepare_gs100_input.py');spec=importlib.util.spec_from_file_location('recipe',p);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class InputChecks(unittest.TestCase):
 def test_binarywriter_strings(self):
  self.assertEqual(m.string('a'),b'\x01a');self.assertEqual(m.string('x'*128),b'\x80\x01'+b'x'*128)
 def test_duplicate_nonfinite(self):
  for v in [b'{"a":1,"a":2}',b'{"a":NaN}']:
   with self.assertRaises(ValueError):m.obj(v)
 def test_escape_and_symlink(self):
  with tempfile.TemporaryDirectory() as d:
   root=pathlib.Path(d)
   for v in ['../a','\\maps\\..\\a','C:/a']:
    with self.assertRaises(ValueError):m.source_path(root,v)
   (root/'link').symlink_to(root,target_is_directory=True)
   with self.assertRaises(ValueError):m.source_path(root,'link/a')
 def test_existing_output_fails_before_reads(self):
  with tempfile.TemporaryDirectory() as d:
   with self.assertRaises(ValueError):m.generate(types.SimpleNamespace(output=pathlib.Path(d)))
 def test_plan_pins_not_generated(self):
  s=p.read_text();self.assertIn("'expectedPlanSha256' not in inputs",s);self.assertNotIn("expectedPlanSha256=",s)
if __name__=='__main__':unittest.main()
