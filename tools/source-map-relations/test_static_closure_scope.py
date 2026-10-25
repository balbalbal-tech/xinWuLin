import gzip,json,pathlib,tempfile,unittest
from inspect_static_closure_scope import inspect
class ScopeInspectionTests(unittest.TestCase):
 def bundle(self,root,extra=None):
  c={'version':1,'kind':'NEW-full-static-render-source-dependency-audit-v1','rows':[{'clientMapId':134,'renderReady':False,'runtimeActivation':False,'physicalSceneBindingProven':False}]}
  if extra:c.update(extra)
  (root/'closure.v1.json.gz').write_bytes(gzip.compress(json.dumps(c).encode(),mtime=0))
  (root/'source-witnesses.v1.json.gz').write_bytes(gzip.compress(json.dumps([{'path':'Assets/a.asset','bytes':1,'sha256':'a'*64,'gitBlob':'b'*40,'verified':True}]).encode(),mtime=0))
  (root/'converted-texture-witnesses.v1.json').write_text(json.dumps([{'path':'client/assets/maps/textures/a.png','decodedBytesVerified':True}]))
 def test_receipt_scope_and_pins(self):
  with tempfile.TemporaryDirectory() as d:
   r=pathlib.Path(d);self.bundle(r);x=inspect(r);self.assertEqual(x['sourceReceiptFiles'],1);self.assertEqual(x['clientMapIds'],[134]);self.assertEqual(len(x['sourceAuditRederiveExpectedSha256']),64)
 def test_urls_and_credential_keys_rejected(self):
  for extra in ({'url':'https://example.invalid/file'},{'password':'dummy'},{'opaque':'ghp_'+'a'*24}):
   with self.subTest(extra=extra),tempfile.TemporaryDirectory() as d:
    r=pathlib.Path(d);self.bundle(r,extra)
    with self.assertRaises(ValueError):inspect(r)
 def test_unexpected_source_path_rejected(self):
  with tempfile.TemporaryDirectory() as d:
   r=pathlib.Path(d);self.bundle(r);p=r/'source-witnesses.v1.json.gz';v=json.loads(gzip.decompress(p.read_bytes()));v[0]['path']='elsewhere/a';p.write_bytes(gzip.compress(json.dumps(v).encode()))
   with self.assertRaises(ValueError):inspect(r)
 def test_admission_claim_rejected(self):
  with tempfile.TemporaryDirectory() as d:
   r=pathlib.Path(d);self.bundle(r);p=r/'closure.v1.json.gz';v=json.loads(gzip.decompress(p.read_bytes()));v['rows'][0]['renderReady']=True;p.write_bytes(gzip.compress(json.dumps(v).encode()))
   with self.assertRaises(ValueError):inspect(r)
if __name__=='__main__':unittest.main()
