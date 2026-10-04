#!/usr/bin/env python3
import copy, importlib.util, json, os, unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('verify_unpublished',ROOT/'tools/gs_async_unpublished/verify_elf.py'); v=importlib.util.module_from_spec(spec); spec.loader.exec_module(v)
class Evidence(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.e=v.reader(Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))).Elf(Path(os.environ['GS_ELF'])); cls.r=json.loads(v.EVIDENCE.read_text())
    def test_exact(self):
        self.assertEqual(v.verify(self.e,self.r),dict(regions=10,calls=14,bindings=4,functions=3,nativeExecuted=False))
    def test_every_primary_byte_refuses_changed_input(self):
        class Changed:
            def __init__(self,e,a): self.e,self.a=e,a; self.relocations=e.relocations
            def named(self,n): return self.e.named(n)
            def read(self,a,n):
                b=bytearray(self.e.read(a,n))
                if a<=self.a<a+n: b[self.a-a]^=1
                return bytes(b)
        addresses=set()
        for item in self.r['regions']:
            addresses.update(range(int(item['address'],16),int(item['address'],16)+len(bytes.fromhex(item['bytes']))))
        for item in self.r['calls']: addresses.add(int(item['address'],16)+1)
        for item in self.r['functions']: addresses.add(int(item['address'],16))
        for a in sorted(addresses):
            with self.subTest(address=hex(a)),self.assertRaises(ValueError): v.verify(Changed(self.e,a),self.r)
        self.assertGreater(len(addresses),500)
    def test_binding_and_identity_metadata(self):
        for index in range(4):
            r=copy.deepcopy(self.r); r['bindings'][index]['address']='0x0'
            with self.assertRaises(ValueError): v.verify(self.e,r)
        for index in range(2):
            r=copy.deepcopy(self.r); r['allocationAliases'][index]['address']='0x0'
            with self.assertRaises(ValueError): v.verify(self.e,r)
        r=copy.deepcopy(self.r); r['elfSha256']='0'*64
        with self.assertRaises(ValueError): v.verify(self.e,r)
    def test_scope(self):
        baseline=json.loads((ROOT/'docs/gs-foundation/async-unpublished-owner/baseline.json').read_text())
        self.assertEqual(baseline['sharedProductionChanges'],0)
        import hashlib
        for item in baseline['unchangedFiles']:
            self.assertEqual(hashlib.sha256((ROOT/item['path']).read_bytes()).hexdigest(),item['sha256'])
        s=(ROOT/'server/GS/AsyncStream/New_UnpublishedAsyncArena.cs').read_text()
        for bad in ['Recovered_FreshCleanup(', 'Recovered_FinalizeForPostReleaseCount(', 'DllImport', 'LibraryImport', 'System.Net', 'Action<', 'Func<']:
            self.assertNotIn(bad,s)
if __name__=='__main__': unittest.main()
