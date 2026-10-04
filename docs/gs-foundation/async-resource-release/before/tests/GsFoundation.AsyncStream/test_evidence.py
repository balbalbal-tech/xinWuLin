#!/usr/bin/env python3
import copy,hashlib,importlib.util,json,os,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('async_verifier',ROOT/'tools/gs_async_stream/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
class Evidence(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.reader=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
        cls.elf=v.reader(cls.reader).Elf(Path(os.environ['GS_ELF']));cls.report=json.loads(v.EVIDENCE.read_text())
    def test_exact_source(self):
        self.assertEqual(v.verify(self.elf,self.report),dict(instructions=42,calls=22,functions=10,virtualSlots=3,fieldWrites=41,nativeExecuted=False))
    def test_negative_primary_byte_cases(self):
        class Mutated:
            def __init__(self,e,a):self.e,self.a=e,a;self.relocations=e.relocations
            def named(self,n):return self.e.named(n)
            def read(self,a,n):
                b=bytearray(self.e.read(a,n))
                if a<=self.a<a+n:b[self.a-a]^=1
                return bytes(b)
        addresses=[int(r['address'],16) for r in self.report['instructions']]+[int(r['address'],16)+1 for r in self.report['calls']]
        addresses += [0x1c20790+int(r['offset'],16) for r in self.report['vtable']['slots']]
        addresses += [int(r['address'],16) for kind in ['constructor','freshCleanup','destructor'] for r in self.report['fieldWriteModel'][kind]]
        for a in addresses:
            with self.subTest(address=hex(a)),self.assertRaises(ValueError):v.verify(Mutated(self.elf,a),self.report)
        self.assertEqual(len(addresses),108)
    def test_each_field_model_value_width_and_offset_is_decoded(self):
        cases=0
        for kind in ['constructor','freshCleanup','destructor']:
            for index in range(len(self.report['fieldWriteModel'][kind])):
                for field in ['offset','length','value']:
                    changed=copy.deepcopy(self.report);changed['fieldWriteModel'][kind][index][field]^=1
                    with self.subTest(kind=kind,index=index,field=field),self.assertRaises(ValueError):v.verify(self.elf,changed)
                    cases+=1
        self.assertEqual(cases,123)
    def test_native_request_equal_zero_and_fresh_skips(self):
        self.assertEqual(self.elf.read(0x4ab627,5).hex(),'bfa0000000')
        self.assertEqual(self.elf.read(0x4aa163,6).hex(),'837dfc007405')
        self.assertEqual(self.elf.read(0x4aa599,2).hex(),'742b') # skips owner-null store too
        self.assertEqual(self.elf.read(0x4aa5fd,2).hex(),'7419') # skips descriptor-reset store too
    def test_identity_order_knownness_and_binding_refusals(self):
        for change in ['identity','order','knownness','binding']:
            r=copy.deepcopy(self.report)
            if change=='identity':r['elfSha256']='0'*64
            elif change=='order':r['fieldWriteModel']['constructor'][0:2]=list(reversed(r['fieldWriteModel']['constructor'][0:2]))
            elif change=='knownness':r['fieldWriteModel']['freshKnownBytes']=160
            else:r['vtableBindings'][0]['symbol']='_ZTV16IKG_SocketStream'
            with self.subTest(change=change),self.assertRaises(ValueError):v.verify(self.elf,r)
    def test_only_exact_shared_reader_dependency(self):
        r=json.loads((ROOT/'docs/gs-foundation/async-stream/dependencies.json').read_text())
        self.assertEqual(r['runtimeDependencies'],[]);self.assertEqual(r['sharedSourceEdits'],0);self.assertEqual(len(r['files']),1)
        self.assertEqual(hashlib.sha256(self.reader.read_bytes()).hexdigest(),r['files'][0]['sha256'])
    def test_exact_resource_type_graph_and_no_native_execution_api(self):
        import xml.etree.ElementTree as ET
        def refs(path): return [n.attrib['Include'] for n in ET.parse(ROOT/path).getroot().iter('ProjectReference')]
        self.assertEqual(refs('server/GS/AsyncStream/GsFoundation.AsyncStream.csproj'), ['../TransportBuffer/GsFoundation.TransportBuffer.csproj'])
        self.assertEqual(refs('server/GS/SetupSendLinuxX64/GsFoundation.SetupSend.LinuxX64.csproj'), ['../AsyncStream/GsFoundation.AsyncStream.csproj', '../SetupPayload/GsFoundation.SetupPayload.csproj', '../SocketStartup/GsFoundation.SocketStartup.csproj'])
        self.assertEqual(refs('server/Jianxia2.Server.csproj'), ['../shared/Jianxia2.Shared.csproj', 'GS/SetupSendLinuxX64/GsFoundation.SetupSend.LinuxX64.csproj'])
        main = ET.parse(ROOT/'server/Jianxia2.Server.csproj').getroot()
        self.assertEqual([n.attrib['Remove'] for n in main.iter('Compile')], ['GS/TransportBuffer/**/*.cs;GS/SetupPayload/**/*.cs;GS/SetupSendLinuxX64/**/*.cs;GS/SocketStartup/**/*.cs;GS/AsyncStream/**/*.cs'])
        self.assertFalse(any(n.text == 'true' for n in main.iter('AllowUnsafeBlocks')))
        code='\n'.join(p.read_text() for p in (ROOT/'server/GS/AsyncStream').glob('*.cs'))
        for token in ['System.Net','DllImport','LibraryImport','NativeLibrary','NewAllocateUnpublishedReceiveStorage','ServerReady','AuthenticationEstablished']:
            self.assertNotIn(token,code)
if __name__=='__main__':unittest.main()
