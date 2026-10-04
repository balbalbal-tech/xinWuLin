#!/usr/bin/env python3
import copy, hashlib, importlib.util, json, os, struct, unittest
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('buffer_evidence', ROOT / 'tools/gs_transport_buffer/verify_elf.py')
v = importlib.util.module_from_spec(spec); spec.loader.exec_module(v)

class Evidence(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.reader_path = Path(os.environ.get('GS_NETWORK_VERIFIER', ROOT / 'tools/gs_network/verify_elf.py'))
        cls.elf = v.reader(cls.reader_path).Elf(Path(os.environ['GS_ELF']))
        cls.report = json.loads(v.EVIDENCE.read_text())
    def test_source(self):
        self.assertEqual(v.verify(self.elf, self.report), dict(instructions=50, calls=28, functions=20, slots=5, nativeExecuted=False))
    def test_every_witness_rejects_changed_primary_bytes(self):
        class Changed:
            def __init__(self, original, address): self.original, self.address = original, address; self.relocations = original.relocations
            def named(self, name): return self.original.named(name)
            def read(self, address, n):
                data = bytearray(self.original.read(address, n))
                if address <= self.address < address+n: data[self.address-address] ^= 1
                return bytes(data)
        addresses = [int(r['address'], 16) for r in self.report['instructions']] + [int(r['address'], 16)+1 for r in self.report['calls']]
        addresses += [int(self.report['vtable']['addressPoint'], 16)+int(r['offset'], 16) for r in self.report['vtable']['slots']]
        for address in addresses:
            with self.subTest(address=hex(address)), self.assertRaises(ValueError): v.verify(Changed(self.elf, address), self.report)
        self.assertEqual(len(addresses), 83)
    def test_bad_evidence_identity(self):
        changed = copy.deepcopy(self.report); changed['elfSha256'] = '0'*64
        with self.assertRaises(ValueError): v.verify(self.elf, changed)
    def test_call_target_and_vtable_and_constructor_binding(self):
        for collection, field in [('calls', 'target'), ('boundedFunctions', 'sha256')]:
            changed = copy.deepcopy(self.report); changed[collection][0][field] = '0x1' if field == 'target' else '0'*64
            with self.assertRaises(ValueError): v.verify(self.elf, changed)
        changed = copy.deepcopy(self.report); changed['vtable']['slots'][0]['target'] = '0x4a2dc2'
        with self.assertRaises(ValueError): v.verify(self.elf, changed)
        changed = copy.deepcopy(self.report); changed['constructorVtableGot']['symbol'] = '_ZTV10IKG_Buffer'
        with self.assertRaises(ValueError): v.verify(self.elf, changed)
    def test_return_width_and_cleanup_order_primary_operands(self):
        self.assertEqual(self.elf.read(0x4a39c5, 11).hex(), 'b801000000f00fc101ffc0')
        self.assertEqual(self.elf.read(0x4a39e9, 11).hex(), 'b8fffffffff00fc101ffc8')
        self.assertEqual(self.elf.read(0x4a2e3e, 8).hex(), '8945f88b45fc4898')
        self.assertEqual(self.elf.read(0x4a2e7d, 3).hex(), '83c030')
        self.assertEqual(self.elf.read(0x4a3b31, 3).hex(), '895018')
        self.assertEqual(self.elf.read(0x4a3b3b, 3).hex(), '89501c')
        calls = {int(r['address'], 16): int(r['target'], 16) for r in self.report['calls']}
        self.assertEqual([calls[a] for a in [0x4a2de7, 0x4a2e26, 0x4a2e39]], [0x4a39da, 0x4a3b4c, 0x4a3bdc])
    def test_shared_reader_dependency(self):
        deps = json.loads((ROOT / 'docs/gs-foundation/transport-buffer/dependencies.json').read_text())
        self.assertEqual(len(deps['files']), 1)
        self.assertEqual(hashlib.sha256(self.reader_path.read_bytes()).hexdigest(), deps['files'][0]['sha256'])
    def test_standalone_module_has_no_protocol_or_socket_dependency(self):
        project = (ROOT / 'server/GS/TransportBuffer/GsFoundation.TransportBuffer.csproj').read_text()
        code = (ROOT / 'server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs').read_text()
        self.assertNotIn('ProjectReference', project)
        for token in ['System.Net', 'DllImport', 'LibraryImport', 'NativeLibrary', 'ServerReady', 'AuthenticationEstablished']:
            self.assertNotIn(token, code)

if __name__ == '__main__': unittest.main()
