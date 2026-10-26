import hashlib
import io
import json
import os
from pathlib import Path
import struct
import sys
import tempfile
from types import SimpleNamespace as NS
import unittest
import argparse
import uuid

ROOT = Path(__file__).absolute().parent
sys.path.insert(0, str(ROOT))
from typed_reader import LIMITS, preflight, snapshot, safe_write, validate_object, install_parser_guards
from reference_index import REFERENCE_CLASSES, collect_pointers, resolve_pointer
from run_guarded import run_bounded
CATALOG_PATH = EXACT_PATH = TEST_OUTPUT_ROOT = None


def bundle(path='CAB-fixture', expanded=1, unity='2019.4.40f1'):
    info = bytes(16) + struct.pack('>iIIHiqqI', 1, expanded, 1, 0, 1, 0, expanded, 4) + path.encode() + b'\0'
    prefix = b'UnityFS\0' + struct.pack('>I', 7) + b'5.x.x\0' + unity.encode() + b'\0'
    header_length = (len(prefix) + 20 + 15) // 16 * 16
    header = prefix + struct.pack('>qIII', header_length + len(info) + 1, len(info), len(info), 0x40)
    return header + bytes(header_length - len(header)) + info + b'X'


class ReaderTests(unittest.TestCase):
    def test_preflight_synthetic_normal(self):
        result = preflight(bundle())
        self.assertEqual(result['declared_expanded_bytes'], 1)

    def test_preflight_reject_truncated(self):
        with self.assertRaises(ValueError):
            preflight(bundle()[:-1])

    def test_preflight_reject_expansion_budget(self):
        with self.assertRaises(ValueError):
            preflight(bundle(expanded=LIMITS['expansion_bytes'] + 1))

    def test_preflight_reject_internal_traversal(self):
        for path in ('../escape', '/absolute', 'C:/windows', 'a\\b'):
            with self.subTest(path=path), self.assertRaises(ValueError):
                preflight(bundle(path=path))

    def test_preflight_reject_other_version(self):
        with self.assertRaisesRegex(ValueError, 'version'):
            preflight(bundle(unity='2020.3.0f1'))

    def test_input_symlinks_and_traversal_rejected(self):
        with tempfile.TemporaryDirectory(dir=ROOT) as tmp:
            root = Path(tmp)
            (root / 'data').write_bytes(b'x')
            (root / 'link').symlink_to(root / 'data')
            (root / 'dirlink').symlink_to(root, target_is_directory=True)
            for path in (root / 'link', root / 'dirlink/data', root / '../data'):
                with self.subTest(path=path), self.assertRaises((ValueError, OSError)):
                    snapshot(path)

    def test_sparse_oversize_rejected_without_read(self):
        with tempfile.NamedTemporaryFile(dir=ROOT) as f:
            f.truncate(LIMITS['input_bytes'] + 1)
            with self.assertRaisesRegex(ValueError, 'size budget'):
                snapshot(f.name)

    def test_output_path_and_overwrite_rejected(self):
        with tempfile.TemporaryDirectory(dir=ROOT) as tmp:
            fd = os.open(tmp, os.O_RDONLY | os.O_DIRECTORY)
            try:
                for name in ('../evil', '/evil', 'a/b'):
                    with self.assertRaises(ValueError):
                        safe_write(fd, name, b'ok', 100)
                safe_write(fd, 'out.bin', b'ok', 100)
                with self.assertRaises(FileExistsError):
                    safe_write(fd, 'out.bin', b'bad', 100)
                with self.assertRaises(ValueError):
                    safe_write(fd, 'too-big.bin', b'xx', 1)
            finally:
                os.close(fd)

    def test_output_symlink_rejected(self):
        with tempfile.TemporaryDirectory(dir=ROOT) as tmp:
            root = Path(tmp)
            (root / 'target').write_bytes(b'original')
            (root / 'link.bin').symlink_to(root / 'target')
            fd = os.open(tmp, os.O_RDONLY | os.O_DIRECTORY)
            try:
                with self.assertRaises(OSError):
                    safe_write(fd, 'link.bin', b'bad', 100)
                self.assertEqual((root / 'target').read_bytes(), b'original')
            finally:
                os.close(fd)

    def test_object_outside_file_rejected(self):
        header = NS(version=21, data_offset=100, file_size=200)
        asset = NS(unity_version='2019.4.40f1', header=header, types=[1])
        obj = NS(assets_file=asset, type_id=0, reader=NS(Length=200), byte_start=100, byte_size=100)
        validate_object(obj)
        for start, size in ((99, 1), (100, 101), (201, 0), (100, -1)):
            obj.byte_start, obj.byte_size = start, size
            with self.assertRaises(ValueError):
                validate_object(obj)

    def test_reference_local_and_external_no_io(self):
        objects = {2**62: NS(class_id=28, type=NS(name='Texture2D'))}
        externals = [NS(path='archive:/external/CAB-abc')]
        p = resolve_pointer({'m_FileID': 0, 'm_PathID': 2**62}, objects, externals)
        self.assertEqual(p['path_id'], str(2**62))
        self.assertEqual(p['resolution'], 'local_resolved')
        for fid, pid, status in [(0, 0, 'null'), (0, 3, 'local_missing'),
                                  (1, 1, 'external_not_loaded'), (2, 1, 'invalid_external_file_id')]:
            self.assertEqual(resolve_pointer({'m_FileID': fid, 'm_PathID': pid}, objects, externals)['resolution'], status)

    def test_reference_invalid_ids(self):
        for fid, pid in [(-1, 1), (0, 2**63), (True, 1), (0, '1')]:
            with self.assertRaises(ValueError):
                resolve_pointer({'m_FileID': fid, 'm_PathID': pid}, {}, [])

    def test_reference_class_ids_match_locked_parser(self):
        from UnityPy.enums import ClassIDType
        for cid, name in REFERENCE_CLASSES.items():
            self.assertEqual(ClassIDType(cid).name, name)

    def test_game_class_payload_and_schema_mismatch_rejected(self):
        install_parser_guards()
        from UnityPy.files.ObjectReader import ObjectReader
        header = NS(version=21, data_offset=100, file_size=200)
        asset = NS(unity_version='2019.4.40f1', header=header, types=[1])
        obj = NS(assets_file=asset, type_id=0, reader=NS(Length=200), byte_start=100, byte_size=100,
                 class_id=114, type=NS(name='MonoBehaviour'))
        with self.assertRaisesRegex(ValueError, 'class not admitted'):
            ObjectReader.read_typetree(obj)
        obj.class_id, obj.type = 49, NS(name='TextAsset')
        obj.serialized_type = NS(node=NS(m_Type='MonoBehaviour'))
        with self.assertRaisesRegex(ValueError, 'root does not match'):
            ObjectReader.read_typetree(obj)
        obj.serialized_type.node = None
        with self.assertRaisesRegex(ValueError, 'embedded TypeTree required'):
            ObjectReader.read_typetree(obj)

    def test_worker_network_guard(self):
        code = ('import sys; sys.path.insert(0, ' + repr(str(ROOT)) + '); '
                'from typed_reader import prohibit_network_and_subprocess; '
                'prohibit_network_and_subprocess(); import socket; socket.socket()')
        result = run_bounded([sys.executable, '-I', '-B', '-c', code])
        self.assertNotEqual(result['exitcode'], 0)
        self.assertIn('prohibits network/subprocess', result['stderr'])

    def test_reference_traversal_and_depth_budget(self):
        tree = {'m_Texture': {'m_FileID': 0, 'm_PathID': 8}, 'm_Bytes': [1, 2, 3]}
        refs = collect_pointers(tree, {}, [])
        self.assertEqual(len(refs), 1)
        self.assertEqual(refs[0]['field'], '$.m_Texture')
        for _ in range(66):
            tree = {'child': tree}
        with self.assertRaises(ValueError):
            collect_pointers(tree, {}, [])

    def test_subprocess_timeout(self):
        result = run_bounded([sys.executable, '-c', 'import time; time.sleep(5)'], timeout=.15)
        self.assertEqual(result['failure'], 'wall_timeout')

    def test_subprocess_closed_output_timeout(self):
        result = run_bounded([sys.executable, '-c', 'import os,time; os.close(1); os.close(2); time.sleep(5)'], timeout=.15)
        self.assertEqual(result['failure'], 'wall_timeout')

    def test_subprocess_output_cap(self):
        result = run_bounded([sys.executable, '-c', 'print("x"*10000)'], output_cap=256)
        self.assertEqual(result['failure'], 'subprocess_output_budget')
        self.assertLessEqual(len(result['stdout']) + len(result['stderr']), 256)

    def test_genuine_catalog_evidence(self):
        if not CATALOG_PATH or not EXACT_PATH or not TEST_OUTPUT_ROOT:
            self.skipTest('supply --catalog-bundle, --exact-catalog-json and --output-root for the real-input case')
        name = 'test-catalog-' + uuid.uuid4().hex
        result = run_bounded([sys.executable, '-B', str(ROOT / 'run_guarded.py'), str(CATALOG_PATH),
            '--python', sys.executable, '--output-root', str(TEST_OUTPUT_ROOT), '--run-name', name,
            '--input-sha256', 'e03a6e8dd7d5249e4a49d5b9d5b3fba7c4eda7ce064e8f998b9fdcda32276292',
            '--expected-text-sha256', '046a492d443e277835f5acfabad0e7d1a7db40e7885a2ee4252f32fea01100c2',
            '--expected-text-bytes', '8540936', '--expected-git-blob', 'c6cffc8e7a5b98ce440ee0f158b4193b85a336d9',
            '--expected-text-file', str(EXACT_PATH)], timeout=70, output_cap=256*1024)
        self.assertEqual(result['exitcode'], 0, result)
        self.assertIsNone(result['failure'])
        report = json.loads((TEST_OUTPUT_ROOT / name / 'report.json').read_text())
        exact = EXACT_PATH
        extracted = TEST_OUTPUT_ROOT / name / report['text_assets'][0]['output']
        self.assertEqual(extracted.read_bytes(), exact.read_bytes())
        self.assertEqual(report['exact_text_verification']['status'], 'matched')
        self.assertTrue(report['exact_text_verification']['byte_equal_to_expected_file'])
        self.assertEqual(report['class_counts'], {'AssetBundle': 1, 'TextAsset': 1})
        self.assertEqual(report['containers'][0]['asset']['target_class_id'], 49)
        self.assertEqual(report['reference_capabilities']['NavMeshData']['observed_objects'], 0)
        self.assertEqual(report['reference_capabilities']['NavMeshData']['class_id'], 238)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(add_help=False)
    parser.add_argument('--catalog-bundle', type=Path)
    parser.add_argument('--exact-catalog-json', type=Path)
    parser.add_argument('--output-root', type=Path)
    args, remaining = parser.parse_known_args()
    CATALOG_PATH = args.catalog_bundle.absolute() if args.catalog_bundle else None
    EXACT_PATH = args.exact_catalog_json.absolute() if args.exact_catalog_json else None
    TEST_OUTPUT_ROOT = args.output_root.absolute() if args.output_root else None
    unittest.main(argv=[sys.argv[0]] + remaining, verbosity=2)
