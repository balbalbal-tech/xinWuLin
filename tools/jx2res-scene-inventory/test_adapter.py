from pathlib import Path
import contextlib,hashlib,importlib.util,io,json,tempfile,unittest
root=Path(__file__).resolve().parent
p=root/'run_inventory.py'
spec=importlib.util.spec_from_file_location('inventory_adapter',p);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class AdapterTests(unittest.TestCase):
 def setUp(self):
  self.tmp=tempfile.TemporaryDirectory();self.r=Path(self.tmp.name);b=b'fixture';(self.r/'input').write_bytes(b);self.row={'path':'input','bytes':len(b),'sha256':hashlib.sha256(b).hexdigest(),'gitBlob':hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()}
 def tearDown(self):self.tmp.cleanup()
 def test_valid(self):m.read_checked(self.r,self.row)
 def test_size_rejected(self):
  with self.assertRaises(ValueError):m.read_checked(self.r,{**self.row,'bytes':0})
 def test_sha_rejected(self):
  with self.assertRaises(ValueError):m.read_checked(self.r,{**self.row,'sha256':'0'*64})
 def test_blob_rejected(self):
  with self.assertRaises(ValueError):m.read_checked(self.r,{**self.row,'gitBlob':'0'*40})
 def test_traversal_rejected(self):
  for s in ('../input','/input','a\\input'):
   with self.assertRaises(ValueError):m.read_checked(self.r,{**self.row,'path':s})
 def test_symlink_rejected(self):
  (self.r/'link').symlink_to(self.r/'input')
  with self.assertRaises(ValueError):m.read_checked(self.r,{**self.row,'path':'link'})
 def test_parent_symlink_rejected(self):
  (self.r/'dir').mkdir();(self.r/'dir'/'input').write_bytes(b'fixture');(self.r/'alias').symlink_to(self.r/'dir',target_is_directory=True)
  with self.assertRaises(ValueError):m.read_checked(self.r,{**self.row,'path':'alias/input'})
 def test_unknown_inventory_argument_rejected(self):
  with contextlib.redirect_stderr(io.StringIO()):self.assertEqual(m.main(['--audit-workspace',str(self.r),'build','--inventory','anything']),2)
if __name__=='__main__':unittest.main(verbosity=2)
