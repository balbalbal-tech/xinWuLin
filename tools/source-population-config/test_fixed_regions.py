"""Synthetic format/priority tests, NOT a replay of the 8692 source gaps."""
import importlib.util, json, struct, tempfile, unittest, hashlib, sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).parent))
s = importlib.util.spec_from_file_location('fixed', Path(__file__).with_name('import_fixed_regions.py'))
f = importlib.util.module_from_spec(s); s.loader.exec_module(f)

def region(script=b'', x=512, y=1024):
    record = struct.pack('<32s32sii4H', b'template', b'display', x, y, 7, 8, 9, len(script)) + script
    head = bytearray(52); struct.pack_into('<I', head, 0, 6); struct.pack_into('<II', head, 20, 0, 12 + len(record))
    return bytes(head) + struct.pack('<III', 1, 0, 0) + record

class FixedTests(unittest.TestCase):
    def test_structured_record_keeps_unknown_fields(self):
        raw = region(b'path.lua\0'); row = f.parse_fixed(raw)[0]
        self.assertEqual((row['offset'], row['x'], row['y'], row['raw72'], row['raw74'], row['raw76']), (64, 512, 1024, 7, 8, 9))
        self.assertEqual(row['script'], 'path.lua')
    def test_empty_section(self):
        raw = bytearray(52); struct.pack_into('<I', raw, 0, 6); self.assertEqual(f.parse_fixed(raw), [])
    def test_truncated_region_is_not_empty(self):
        for raw in [b'', b'\0'*2, region()[:-1]]:
            with self.assertRaises(ValueError): f.parse_fixed(raw)
    def test_bad_script_length(self):
        raw = bytearray(region()); struct.pack_into('<H', raw, 64+78, 99)
        with self.assertRaisesRegex(ValueError, 'script'): f.parse_fixed(raw)
    def test_trailing_bytes_rejected(self):
        raw = bytearray(region()+b'x'); struct.pack_into('<I', raw, 24, len(raw)-52)
        with self.assertRaisesRegex(ValueError, 'trailing'): f.parse_fixed(raw)
    def test_bad_gbk_rejected(self):
        raw = bytearray(region()); raw[64] = 0x81; raw[65] = 0
        with self.assertRaises(UnicodeError): f.parse_fixed(raw)
    def manifest(self, rows): return {'schemaVersion': 1, 'sourceRevisionSha1': '1'*40, 'looseFiles': rows}
    def test_loose_wins_and_missing_does_not_fall_back(self):
        class Fake:
            def read(self, path): raise AssertionError('package must not be used')
        with tempfile.TemporaryDirectory() as d:
            root = Path(d); (root/'maps').mkdir(); raw = region(); (root/'maps/a.dat').write_bytes(raw)
            r = f.Resolver(root, self.manifest([{'path': 'maps/a.dat', 'gitBlob': f.blob(raw)}]), Fake())
            self.assertEqual(r.read('\\maps\\a.dat')[0], raw)
            (root/'maps/a.dat').rename(root/'maps/moved.dat')
            self.assertEqual(r.read('\\maps\\a.dat')[1]['status'], 'LooseFileMissing')
    def test_corrupt_loose_does_not_fall_back(self):
        with tempfile.TemporaryDirectory() as d:
            root = Path(d); (root/'maps').mkdir(); (root/'maps/a.dat').write_bytes(b'wrong')
            r = f.Resolver(root, self.manifest([{'path': 'maps/a.dat', 'gitBlob': f.blob(region())}]))
            self.assertEqual(r.read('\\maps\\a.dat')[1]['status'], 'LooseFileRejected')
    def test_unlisted_loose_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            root = Path(d); (root/'maps').mkdir(); (root/'maps/a.dat').write_bytes(region())
            self.assertEqual(f.Resolver(root, self.manifest([])).read('maps/a.dat')[1]['status'], 'UnmanifestedLooseFile')
    def test_traversal_and_symlink(self):
        for path in ['maps/../a', 'C:/a', 'maps//a']:
            with self.assertRaises(ValueError): f.relative(path)
        with tempfile.TemporaryDirectory() as d:
            root = Path(d); (root/'maps').symlink_to(root, target_is_directory=True)
            with self.assertRaises(ValueError): f.under(root, 'maps/a')
    def test_duplicate_casefold_paths(self):
        with self.assertRaises(ValueError): f.Resolver(Path('.'), self.manifest([{'path': 'maps/a', 'gitBlob': '1'*40}, {'path': 'maps/A', 'gitBlob': '2'*40}]))
    def test_coordinate_mismatch_is_decode_rejected(self):
        class Fake:
            def read(self, path): return region(x=0), {'status': 'Resolved'}
        maps, records = f.scan_maps({'maps': [{'mapId': 1, 'stem': 'test', 'rect': '1,1,1,1'}]}, Fake())
        self.assertEqual(maps[0]['fixedRecords'], 0); self.assertEqual(records[0]['source']['status'], 'DecodeRejected')
    def test_negative_coordinate_truncation(self): self.assertEqual(f.trunc_div(-1,512), 0)
    def test_text_shards_restore_records_and_status(self):
        class Fake:
            def read(self, path): return region(), {'status': 'Resolved', 'path': path, 'sha256': '0'*64}
        maps, records = f.scan_maps({'maps': [{'mapId': 1, 'stem': 'test', 'rect': '1,1,1,1'}]}, Fake())
        with tempfile.TemporaryDirectory() as d:
            root = Path(d)/'output'; m = f.write_output(root,maps,records,{'synthetic':True})
            self.assertEqual(m['coverage']['uniqueDecodedFixedRecords'],1)
            self.assertTrue(all((root/e['path']).stat().st_size <= f.MAX_SHARD for e in m['regionShards']))
            rows = json.loads((root/m['regionShards'][0]['path']).read_bytes()); self.assertEqual(rows[0]['record']['x'],512)
    def test_unknown_compression_rejected(self):
        with self.assertRaises(ValueError): f.decode(b'abc',3,0x30000000)

class ReaderTests(unittest.TestCase):
    def sample(self, root):
        class Fake:
            def read(self, path): return region(), {'status':'Resolved','path':path,'sha256':'0'*64}
        maps, rows = f.scan_maps({'maps':[{'mapId':1,'stem':'test','rect':'1,1,1,1'}]}, Fake())
        f.write_output(root,maps,rows,{'sourceRevisionSha1':'1'*40,'mapCatalogSha256':'2'*64})
        return root/'fixed-regions.manifest.json'
    def test_reader_reconstructs_fixed_rows(self):
        from read_fixed_input import read_input
        with tempfile.TemporaryDirectory() as d:
            path=self.sample(Path(d)/'out'); maps,receipt=read_input(path,'1'*40,'2'*64)
            self.assertEqual(maps[1]['records'][0]['record']['x'],512)
            self.assertEqual(maps[1]['summary']['fixedRecords'],1)
    def test_reader_rejects_wrong_source(self):
        from read_fixed_input import read_input
        with tempfile.TemporaryDirectory() as d:
            path=self.sample(Path(d)/'out')
            with self.assertRaisesRegex(ValueError,'source_pin'): read_input(path,'3'*40,'2'*64)
    def test_reader_rejects_tampered_shard(self):
        from read_fixed_input import read_input
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)/'out';path=self.sample(root);(root/'regions-0000.json').write_text('[]')
            with self.assertRaisesRegex(ValueError,'shard'): read_input(path,'1'*40,'2'*64)
    def test_package_stored_member(self):
        raw=region();index=20+len(raw);entry=struct.pack('<4I',f.path_hash('\\maps\\a.dat'),20,len(raw),len(raw))
        packed=b'KAPK'+struct.pack('<4I',1,index,20,__import__('zlib').crc32(entry))+raw+entry
        self.assertEqual(f.Pak(packed).read('\\maps\\a.dat'),raw)
    def test_reader_does_not_cap_new_actual_to_historical_lower_bound(self):
        with tempfile.TemporaryDirectory() as d:
            maps,_=__import__('read_fixed_input').read_input(self.sample(Path(d)/'out'),'1'*40,'2'*64)
            self.assertGreater(maps[1]['summary']['fixedRecords'],0)

if __name__ == '__main__': unittest.main()
