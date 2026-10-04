#!/usr/bin/env python3
import hashlib,importlib.util,json,os,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('v',ROOT/'tools/gs_buffer_data_alias/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
class Proof(unittest.TestCase):
 @classmethod
 def setUpClass(cls):cls.e=v.load(Path(os.environ['GS_NETWORK_VERIFIER'])).Elf(Path(os.environ['GS_ELF']))
 def test_real_source(self):self.assertEqual(v.verify(self.e),dict(instructionRegions=21,virtualSlots=4,originalGsExecuted=False))
 def test_every_small_proof_byte(self):
  class Changed:
   def __init__(self,e,a):self.e,self.a=e,a
   def named(self,n):return self.e.named(n)
   def read(self,a,n):
    b=bytearray(self.e.read(a,n))
    if a<=self.a<a+n:b[self.a-a]^=1
    return bytes(b)
  points={a+i for a,h in v.PROOFS.items() for i in range(len(bytes.fromhex(h)))}
  points.update(0x1c20550+offset+i for offset in [0x10,0x18,0x20,0x28] for i in range(8))
  for a in points:
   with self.subTest(address=hex(a)),self.assertRaises(ValueError):v.verify(Changed(self.e,a))
 def test_only_fixed_shared_file(self):
  b=json.loads((ROOT/'docs/gs-foundation/buffer-data-alias/baseline.json').read_text());changes=[]
  for r in b['files']:
   old=ROOT/'docs/gs-foundation/buffer-data-alias/before'/r['path'];self.assertEqual(hashlib.sha256(old.read_bytes()).hexdigest(),r['sha256'])
   if hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()!=r['sha256']:changes.append(r['path'])
  self.assertEqual(changes,b['permittedProductionEdits'])
 def test_identity_and_borrow_do_not_call_source_retain_or_copy(self):
  text=(ROOT/'server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs').read_text();region=text[text.index('    internal sealed class NewBufferDataIdentity'):text.index('    private static void CheckRange')]
  for forbidden in ['NewRetain(', 'NewCopyPayload(', '.ToArray(', 'Array.Copy(', 'Action<', 'Func<']:
   self.assertNotIn(forbidden,region)
  for project in ['TransportBuffer','SetupSendLinuxX64']:
   files=list((ROOT/'server/GS'/project).glob('*.csproj'));self.assertEqual(len(files),1)
   before=ROOT/'docs/gs-foundation/buffer-data-alias/before'/files[0].relative_to(ROOT);self.assertEqual(files[0].read_bytes(),before.read_bytes())
if __name__=='__main__':unittest.main()
