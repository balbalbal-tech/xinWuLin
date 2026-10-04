#!/usr/bin/env python3
import importlib.util, json, os, tempfile, unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('ingress_evidence',ROOT/'tools/gs_raw_ingress/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
PARSER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
class Altered:
    def __init__(self,elf,offset):self.elf=elf;self.offset=offset
    def named(self,name):return self.elf.named(name)
    def read(self,address,length):
        data=bytearray(self.elf.read(address,length))
        if address<=self.offset<address+length:data[self.offset-address]^=1
        return bytes(data)
class Evidence(unittest.TestCase):
    @classmethod
    def setUpClass(cls):cls.reader=v.reader(PARSER);cls.elf=cls.reader.Elf(Path(os.environ['GS_ELF']))
    def test_exact_source(self):self.assertEqual(v.verify(self.elf)['instructionSites'],32)
    def test_mutated_instruction_and_calls(self):
        for address in set(v.CHECKS)|set(v.CALLS):
            with self.subTest(address=hex(address)),self.assertRaises(ValueError):v.verify(Altered(self.elf,address))
    def test_mutated_vtable(self):
        for offset in v.SLOTS:
            with self.subTest(offset=offset),self.assertRaises(ValueError):v.verify(Altered(self.elf,0x1c20790+offset))
    def test_mutated_function_boundary(self):
        for start,end,_ in v.RANGES:
            with self.subTest(start=hex(start)),self.assertRaises(ValueError):v.verify(Altered(self.elf,end-1))
    def test_wrong_input(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/'wrong.elf';p.write_bytes(b'not a native program')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF'):self.reader.Elf(p)
    def test_dependency_pins(self):
        import hashlib
        pins=json.loads((ROOT/'docs/gs-foundation/raw-ingress/dependencies.json').read_text())
        for row in pins:
            with self.subTest(path=row['path']):self.assertEqual(hashlib.sha256((ROOT/row['path']).read_bytes()).hexdigest(),row['sha256'])
    def test_no_application_reference(self):
        project=(ROOT/'server/GS/Ingress/GsFoundation.RawIngress.csproj').read_text()
        self.assertIn('../Connections/',project);self.assertIn('../Transport/',project)
        for name in ('Network','GameServer','ProtocolProcess','Player','NativeLibrary','DllImport','Assembly.Load'):self.assertNotIn(name,project)
        code='\n'.join(p.read_text() for p in (ROOT/'server/GS/Ingress').glob('*.cs'))
        for name in ('KProtocolProcess','Recovered_ApplicationFrameValidator','DllImport','NativeLibrary','Assembly.Load','Recovered_SetRawState','Recovered_SetRawPlayerIndex'):self.assertNotIn(name,code)
if __name__=='__main__':unittest.main(verbosity=2)
