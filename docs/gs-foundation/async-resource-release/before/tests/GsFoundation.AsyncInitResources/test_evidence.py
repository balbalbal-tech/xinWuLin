#!/usr/bin/env python3
import hashlib,importlib.util,json,os,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('v',ROOT/'tools/gs_async_init_resources/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
class Evidence(unittest.TestCase):
 @classmethod
 def setUpClass(cls):cls.e=v.load(Path(os.environ['GS_NETWORK_VERIFIER'])).Elf(Path(os.environ['GS_ELF']));cls.r=json.loads(v.EVIDENCE.read_text())
 def test_real_source(self):self.assertEqual(v.verify(self.e,self.r),dict(regions=9,functions=4,calls=11,symbols=3,originalGsExecuted=False))
 def test_every_saved_instruction_byte(self):
  class Changed:
   def __init__(self,e,a):self.e,self.a=e,a;self.relocations=e.relocations
   def read(self,a,n):
    b=bytearray(self.e.read(a,n))
    if a<=self.a<a+n:b[self.a-a]^=1
    return bytes(b)
  addresses={int(x['address'],16)+i for x in self.r['regions'] for i in range(len(bytes.fromhex(x['bytes'])))}
  for a in addresses:
   with self.subTest(address=hex(a)),self.assertRaises(ValueError):v.verify(Changed(self.e,a),self.r)
 def test_fixed_shared_scope(self):
  b=json.loads((ROOT/'docs/gs-foundation/async-init-resources/baseline.json').read_text());changed=[]
  for r in b['files']:
   self.assertEqual(hashlib.sha256((ROOT/'docs/gs-foundation/async-init-resources/before'/r['path']).read_bytes()).hexdigest(),r['sha256'])
   if hashlib.sha256((ROOT/r['path']).read_bytes()).hexdigest()!=r['sha256']:changed.append(r['path'])
  self.assertEqual(sorted(changed),sorted(b['permittedProductionEdits']+b['permittedTestEdits']))
 def test_no_test_getter_or_callback_shortcut_in_real_core(self):
  core=(ROOT/'server/GS/SetupSendLinuxX64/New_LinuxAsyncResourceCore.cs').read_text()
  region=core[core.index('    private static int Init'):core.index('    private static void Inject')]
  for x in ['ForTest','NewBodyForTest','NewBackingForTest','GetField(','Action<','Func<','epoll_ctl']:
   self.assertNotIn(x,region)
  native=(ROOT/'server/GS/SetupSendLinuxX64/New_AsyncCandidateAccess.cs').read_text();self.assertNotIn('ForTest',native)
  self.assertIn('new(low, peer.Zero,',native)
  candidate=(ROOT/'server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs').read_text();self.assertIn('owned.sourcePeer = address;',candidate)
  state=(ROOT/'server/GS/AsyncStream/New_AsyncResourceSession.cs').read_text().split('// Observation only.')[0]
  for x in ['NewBodyForTest','NewBackingForTest','NewCopyPayload','Delegate','Action<','Func<']:
   self.assertNotIn(x,state)
  self.assertIn('body.NewStoreBuffer(buffers.NewAllocate(bytes))',state);self.assertIn('buffers.Recovered_GetSize',state);self.assertIn('buffers.NewGetDataIdentity',state);self.assertIn('allocator.NewRelease(NewOwnedReceiveBuffer)',state)
 def test_one_type_graph(self):
  import xml.etree.ElementTree as ET
  def refs(path):return [n.attrib['Include'] for n in ET.parse(ROOT/path).getroot().iter('ProjectReference')]
  self.assertEqual(refs('server/GS/AsyncStream/GsFoundation.AsyncStream.csproj'),['../TransportBuffer/GsFoundation.TransportBuffer.csproj'])
  self.assertEqual(refs('server/GS/SetupSendLinuxX64/GsFoundation.SetupSend.LinuxX64.csproj'),['../AsyncStream/GsFoundation.AsyncStream.csproj','../SetupPayload/GsFoundation.SetupPayload.csproj','../SocketStartup/GsFoundation.SocketStartup.csproj'])
  self.assertEqual(refs('server/Jianxia2.Server.csproj'),['../shared/Jianxia2.Shared.csproj','GS/SetupSendLinuxX64/GsFoundation.SetupSend.LinuxX64.csproj'])
  main=ET.parse(ROOT/'server/Jianxia2.Server.csproj').getroot()
  self.assertEqual([n.attrib['Remove'] for n in main.iter('Compile')],['GS/TransportBuffer/**/*.cs;GS/SetupPayload/**/*.cs;GS/SetupSendLinuxX64/**/*.cs;GS/SocketStartup/**/*.cs;GS/AsyncStream/**/*.cs'])
  self.assertFalse(any(n.text=='true' for n in main.iter('AllowUnsafeBlocks')))
if __name__=='__main__':unittest.main()
