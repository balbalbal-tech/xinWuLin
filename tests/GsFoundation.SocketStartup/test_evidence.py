#!/usr/bin/env python3
import copy,hashlib,importlib.util,json,os,tempfile,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('listener_proof',ROOT/'tools/gs_listener_startup/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
class ChangedRead:
    def __init__(self,elf,address):self.elf=elf;self.address=address;self.relocations=elf.relocations
    def read(self,address,count):
        b=bytearray(self.elf.read(address,count))
        if address<=self.address<address+count:b[self.address-address]^=1
        return bytes(b)
class Evidence(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.reader=v.load_reader(Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py')));cls.elf=cls.reader.Elf(Path(os.environ['GS_ELF']));cls.proof=json.loads(v.EVIDENCE.read_text())
    def test_exact_primary_input(self):self.assertEqual(v.verify(self.elf,self.proof)['imports'],10)
    def test_each_instruction_and_call(self):
        for row in self.proof['instructions']+self.proof['calls']:
            with self.subTest(address=row['address']),self.assertRaises(ValueError):v.verify(ChangedRead(self.elf,int(row['address'],16)),self.proof)
    def test_each_import(self):
        for row in self.proof['verifiedImportBindings']:
            with self.subTest(importName=row['symbol']),self.assertRaises(ValueError):v.verify(ChangedRead(self.elf,int(row['plt'],16)),self.proof)
    def test_each_function(self):
        for row in self.proof['boundedFunctions']:
            with self.subTest(start=row['start']),self.assertRaises(ValueError):v.verify(ChangedRead(self.elf,int(row['endExclusive'],16)-1),self.proof)
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/'wrong';p.write_bytes(b'wrong input')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF'):self.reader.Elf(p)
    def test_probe_exact_two_file_delta(self):
        old=json.loads((ROOT/'docs/gs-foundation/listener-startup/probe-before-hashes.json').read_text())
        p='tools/GsRawIngressInspect/Program.cs';current=(ROOT/p).read_text()
        current=current.replace('using var listenerOwner=Recovered_LinuxX64LoopbackListener.Recovered_Create("127.0.0.1",0);\n    var listener=listenerOwner.NewBorrowedSocket;','var listener=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);')
        current=current.replace('        var endpoint=(IPEndPoint)listener.LocalEndPoint!;','        listener.Bind(new IPEndPoint(IPAddress.Loopback,0));listener.Listen(count);\n        var endpoint=(IPEndPoint)listener.LocalEndPoint!;')
        current=current.replace('owner.Dispose();listenerOwner.Dispose();','owner.Dispose();listener.Dispose();')
        self.assertEqual(hashlib.sha256(current.encode()).hexdigest(),old[p])
        p='tools/GsRawIngressInspect/GsRawIngressInspect.csproj';current=(ROOT/p).read_text().replace('<ProjectReference Include="../../server/GS/SocketStartup/GsFoundation.SocketStartup.csproj" />','')
        self.assertEqual(hashlib.sha256(current.encode()).hexdigest(),old[p])
    def test_unchanged_dependencies(self):
        for row in json.loads((ROOT/'docs/gs-foundation/listener-startup/dependencies.json').read_text()):
            with self.subTest(path=row['path']):self.assertEqual(hashlib.sha256((ROOT/row['path']).read_bytes()).hexdigest(),row['sha256'])
    def test_scope_and_explicit_linux_options(self):
        code=(ROOT/'server/GS/SocketStartup/Recovered_LinuxX64LoopbackListener.cs').read_text()
        self.assertIn('owned.SetRawSocketOption(1, 2, [1, 0, 0, 0])',code)
        self.assertIn('socket.SetRawSocketOption(1, 13, [1, 0, 0, 0, 0, 0, 0, 0])',code)
        self.assertIn('RuntimeInformation.ProcessArchitecture != Architecture.X64',code)
        self.assertIn('owned.Listen(SourceListenBacklogArgument)',code)
        self.assertIn('SourceListenBacklogArgument = 8',code)
        for forbidden in ['KProtocolProcess','Recovered_ApplicationFrameValidator','Dns.','NativeLibrary','DllImport','SetRawSocketOption(1, 15','SocketOptionName.ReuseAddress','IPAdress.Any','IPAddress.Any','ServerReady =>','SetupSucceeded']:
            self.assertNotIn(forbidden,code)
if __name__=='__main__':unittest.main(verbosity=2)
