#!/usr/bin/env python3
"""Pure transport tests: no Unity/importer/runtime or network execution."""
import gzip
import json
import pathlib
import tempfile
import unittest
import chunked_evidence as c

class Transport(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.path = pathlib.Path(self.tmp.name) / 'evidence.json'
        self.manifest = pathlib.Path(str(self.path) + c.SUFFIX)

    def fixture(self, raw=b'original evidence bytes', encoding='identity'):
        transport = gzip.compress(raw, mtime=0) if encoding == 'gzip' else raw
        rows = []
        for i, off in enumerate(range(0, len(transport), c.CHUNK)):
            part = transport[off:off+c.CHUNK]
            name = self.path.name + '.part%03d' % i
            (self.path.parent / name).write_bytes(part)
            rows.append({'path': name, 'bytes': len(part), 'sha256': c.digest(part)})
        m = dict(format='bounded-evidence-chunks-v1', logicalName=self.path.name,
                 logicalBytes=len(raw), logicalSha256=c.digest(raw), encoding=encoding,
                 transportBytes=len(transport), transportSha256=c.digest(transport), chunks=rows)
        self.save(m)
        return m

    def save(self, m):
        self.manifest.write_text(json.dumps(m))

    def reject(self, m=None, limit=c.MAX):
        if m is not None: self.save(m)
        with self.assertRaises(ValueError): c.read_logical(self.path, limit)

    def test_valid_identity_and_gzip(self):
        raw = b'bounded original evidence' * 12000
        for encoding in ('identity', 'gzip'):
            self.fixture(raw, encoding)
            self.assertEqual(c.read_logical(self.path), raw)

    def test_mutated_part(self):
        m = self.fixture(); p = self.path.parent / m['chunks'][0]['path']
        p.write_bytes(b'X' + p.read_bytes()[1:]); self.reject()

    def test_missing_part(self):
        m = self.fixture(); (self.path.parent / m['chunks'][0]['path']).unlink(); self.reject()

    def test_reordered_parts(self):
        m = self.fixture(b'a' * c.CHUNK + b'b' * 10)
        m['chunks'].reverse(); self.reject(m)

    def test_chunk_length(self):
        m = self.fixture(); m['chunks'][0]['bytes'] += 1; self.reject(m)

    def test_transport_length(self):
        m = self.fixture(); m['transportBytes'] += 1; self.reject(m)

    def test_logical_length(self):
        m = self.fixture(); m['logicalBytes'] += 1; self.reject(m)

    def test_boolean_length(self):
        m = self.fixture(); m['logicalBytes'] = True; self.reject(m)

    def test_path_traversal(self):
        for path in ('../evidence.json.part000', '/tmp/evidence.json.part000', 'sub/evidence.json.part000', 'sub\\evidence.json.part000'):
            with self.subTest(path=path):
                m = self.fixture(); m['chunks'][0]['path'] = path; self.reject(m)

    def test_identity_fields(self):
        for field, value in [('logicalName', 'different.json'), ('format', 'other'), ('encoding', 'other'), ('logicalSha256', '0'*64), ('transportSha256', '0'*64)]:
            with self.subTest(field=field):
                m = self.fixture(); m[field] = value; self.reject(m)

    def test_chunk_digest(self):
        m = self.fixture(); m['chunks'][0]['sha256'] = '0'*64; self.reject(m)

    def test_gzip_expanded_budget(self):
        m = self.fixture(b'x' * (c.MAX + 1), 'gzip')
        # Lie about declared length to test actual bounded decompression, not only metadata.
        m['logicalBytes'] = c.MAX; self.reject(m)

    def test_gzip_truncation(self):
        m = self.fixture(b'x'*100, 'gzip'); p = self.path.parent / m['chunks'][0]['path']
        raw = p.read_bytes()[:-5]; p.write_bytes(raw)
        m['chunks'][0].update(bytes=len(raw), sha256=c.digest(raw))
        m.update(transportBytes=len(raw), transportSha256=c.digest(raw)); self.reject(m)

    def test_caller_limit(self):
        self.fixture(b'x'*101, 'gzip'); self.reject(limit=100)

    def test_duplicate_properties(self):
        self.fixture(); text = self.manifest.read_text()
        self.manifest.write_text(text[:-1] + ', "logicalBytes": 1}'); self.reject()

    def test_missing_manifest_orphan(self):
        self.fixture(); self.manifest.unlink(); self.reject()

    def test_ambiguous_raw_and_chunks(self):
        self.fixture(); self.path.write_bytes(b'raw'); self.reject()

    def test_direct_legacy_file(self):
        self.path.write_bytes(b'legacy'); self.assertEqual(c.read_logical(self.path), b'legacy')
        self.reject(limit=5)

    def test_too_many_chunks(self):
        m = self.fixture(); m['chunks'] *= c.MAX // c.CHUNK + 1; self.reject(m)

    def test_empty_chunks(self):
        m = self.fixture(); m['chunks'] = []; self.reject(m)

    def test_three_packaged_logical_hashes(self):
        root = pathlib.Path(__file__).resolve().parents[2]
        data = root / 'config/source-map-render-closure'
        # Derive sibling original overlay from the shared workspace, not process cwd.
        original = root.parents[1] / 'map-full-render-closure-20261025/overlay/config/source-map-render-closure'
        expected = {
            'closure.v1.json.gz': 'cd0947e1e0edc6142f79794dbbac24ddf7a082e362dcab57a8b3a90988b3bc0f',
            'source-witnesses.v1.json.gz': 'fe6c7c7609b86735244661ff7aa65374876ee7ced717d3424ce1224284a353c0',
            'converted-texture-witnesses.v1.json': '2060fbf92ca1fd4ed11d4f98736c38cc7f0324ee038e6c02f875d5500895c995',
        }
        for name, pin in expected.items():
            with self.subTest(name=name):
                raw = c.read_logical(data / name)
                self.assertEqual(c.digest(raw), pin)
                if (original / name).is_file(): self.assertEqual(raw, (original / name).read_bytes())

if __name__ == '__main__': unittest.main()
