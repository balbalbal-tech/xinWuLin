#!/usr/bin/env python3
"""Offline data/parser tests. Explicit fixture env paths are required for full coverage."""
import copy
import gzip
import json
import os
from pathlib import Path
import shutil
import tempfile
import unittest

from source_facts import (UNITY, INPUT_NAME, INPUT_PIN, SHADER_PATH, SHADER_SHA, FALSE_BOUNDARIES,
    TEXTURES, canonical, check_receipt, compress, derive, expand, inputs, json_bytes,
    parse_material, parse_shader, pinned_json, read, relative, sha, strict_yaml)
from query_configuration import MaterialSourceFacts, CATALOG_NAME, CATALOG_PIN

CONFIG = Path(__file__).resolve().parents[2] / 'config'
SOURCE = os.environ.get('MATERIAL_CONTRACT_SOURCE_ROOT')
RENDER = os.environ.get('MATERIAL_CONTRACT_RENDERING')
GUID = '0b12f9a1aac6dde4cafd6f5166fc07e4'


class CatalogTests(unittest.TestCase):
    def setUp(self):
        self.reader = MaterialSourceFacts(CONFIG)

    def test_summary(self):
        self.assertEqual((17, 20), (self.reader.summary()['materialCount'], self.reader.summary()['sourceDrawCount']))

    def test_all_seventeen_queries(self):
        identity = inputs(CONFIG)
        for row in identity['materials']:
            result = self.reader.query(UNITY + ':' + row['guid'])
            self.assertEqual(row['sourcePath'], result['material']['sourceIdentity']['path'])
            for key in FALSE_BOUNDARIES:
                self.assertIs(result[key], False)
                self.assertIs(result['material'][key], False)

    def test_null_default_runtime_are_distinct(self):
        result = self.reader.query(UNITY + ':' + GUID)['material']
        self.assertEqual(result['savedTextureBindingState'], 'BothSerializedSlotsNull')
        self.assertEqual(result['shaderMainTextureDefaultLiteral'], 'white')
        self.assertEqual(result['runtimeMainTextureBinding'], 'Unproven')

    def test_exported_texture_separate(self):
        result = self.reader.query(UNITY + ':' + GUID)['material']
        self.assertTrue(all(d['exportedSpriteTextureGuid'] in TEXTURES for d in result['draws']))
        self.assertIs(result['runtimeMainTextureBindingProven'], False)

    def test_unspecified_not_defaulted(self):
        shader = self.reader.query(UNITY + ':' + GUID)['shaderSourceFacts']
        self.assertIn('ZTest', shader['unspecifiedInText'])
        self.assertNotIn('ZTest', shader['explicitSubShaderStates'])
        self.assertFalse(shader['engineDefaultValuesResolved'])

    def test_unknown_is_not_guessed(self):
        value = self.reader.query(UNITY + ':' + '0' * 32)
        self.assertEqual(value['status'], 'UnknownMaterialInPinnedScope')
        self.assertIsNone(value['material'])

    def test_key_validation(self):
        for key in (GUID, 'main:' + GUID, '0' * 40 + ':' + GUID, UNITY + ':' + GUID.upper(),
                    UNITY + ':' + GUID + '\n', UNITY + ':' + GUID + ':0', None):
            with self.subTest(key=key), self.assertRaises(ValueError):
                self.reader.query(key)

    def test_detached_results(self):
        one = self.reader.query(UNITY + ':' + GUID)
        one['material']['sourceSavedMaterial']['m_CustomRenderQueue'] = 1
        one['shaderSourceFacts']['properties'].clear()
        two = self.reader.query(UNITY + ':' + GUID)
        self.assertEqual(two['material']['sourceSavedMaterial']['m_CustomRenderQueue'], 3000)
        self.assertEqual(len(two['shaderSourceFacts']['properties']), 2)

    def test_optional_whole_absence(self):
        with tempfile.TemporaryDirectory() as folder:
            value = MaterialSourceFacts(folder)
            self.assertEqual(value.summary()['status'], 'MaterialCatalogUnavailable')
            self.assertEqual(value.query(UNITY + ':' + GUID)['status'], 'MaterialCatalogUnavailable')

    def copied(self, folder):
        target = Path(folder) / 'source-material-contract'
        shutil.copytree(CONFIG / 'source-material-contract', target)
        return target

    def test_partial_empty_directory_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            (Path(folder) / 'source-material-contract').mkdir()
            with self.assertRaises(FileNotFoundError): MaterialSourceFacts(folder)

    def test_broken_bundle_symlink_not_optional(self):
        with tempfile.TemporaryDirectory() as folder:
            (Path(folder) / 'source-material-contract').symlink_to('missing')
            with self.assertRaises(FileNotFoundError): MaterialSourceFacts(folder)

    def test_missing_catalog_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            target = self.copied(folder)
            (target / CATALOG_NAME).unlink()
            with self.assertRaises(FileNotFoundError): MaterialSourceFacts(folder)

    def test_missing_inputs_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            target = self.copied(folder)
            (target / INPUT_NAME).unlink()
            with self.assertRaises(FileNotFoundError): MaterialSourceFacts(folder)

    def test_tamper_both_files_rejected(self):
        for name in (INPUT_NAME, CATALOG_NAME):
            with self.subTest(name=name), tempfile.TemporaryDirectory() as folder:
                target = self.copied(folder) / name
                target.write_bytes(target.read_bytes() + b'\n')
                with self.assertRaisesRegex(ValueError, 'pin_mismatch'): MaterialSourceFacts(folder)

    def test_false_to_true_catalog_tamper_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            target = self.copied(folder) / CATALOG_NAME
            value = json.loads(gzip.decompress(target.read_bytes()))
            value['renderReady'] = True
            target.write_bytes(compress(value))
            with self.assertRaisesRegex(ValueError, 'pin_mismatch'): MaterialSourceFacts(folder)

    def test_input_duplicate_membership_tamper_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            target = self.copied(folder) / INPUT_NAME
            value = json.loads(gzip.decompress(target.read_bytes()))
            value['supplementalWitnesses'][1] = value['supplementalWitnesses'][0]
            target.write_bytes(compress(value))
            with self.assertRaisesRegex(ValueError, 'pin_mismatch'): MaterialSourceFacts(folder)


class ParserTests(unittest.TestCase):
    def test_duplicate_json_rejected(self):
        with self.assertRaises(ValueError): json_bytes(b'{"a":1,"a":2}')

    def test_nonfinite_json_rejected(self):
        for value in (b'NaN', b'Infinity', b'-Infinity', b'1e999'):
            with self.assertRaises(ValueError): json_bytes(value)

    def test_duplicate_yaml_rejected(self):
        with self.assertRaises(ValueError): strict_yaml('a: 1\na: 2\n')

    def test_yaml_alias_rejected(self):
        with self.assertRaises(ValueError): strict_yaml('a: &x [1]\nb: *x\n')

    def test_explicit_yaml_tags_rejected(self):
        with self.assertRaises(ValueError): strict_yaml('a: !!str 1\n')

    def test_gzip_budget(self):
        with self.assertRaises(ValueError): expand(gzip.compress(b'x' * 100), 99)

    def test_raw_budget(self):
        with tempfile.NamedTemporaryFile() as file:
            file.write(b'xxxx'); file.flush()
            with self.assertRaises(ValueError): read(file.name, 3)

    def test_path_validation(self):
        with tempfile.TemporaryDirectory() as folder:
            for name in ('../x', '/x', 'Assets/../x', 'Assets\\x', 'Assets//x', ''):
                with self.subTest(name=name), self.assertRaises(ValueError): relative(folder, name)

    def test_symlink_escape_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            (Path(folder) / 'x').symlink_to('/tmp')
            with self.assertRaises(ValueError): relative(folder, 'x/a')

    def test_receipt_tamper_rejected(self):
        row = {'bytes': 0, 'sha256': '0' * 64, 'gitBlob': '0' * 40}
        with self.assertRaises(ValueError): check_receipt(b'', row)

    def test_unrecognized_shader_rejected(self):
        with self.assertRaises(ValueError): parse_shader(b'Shader "Unlit/Transparent" {}')

    def test_unrecognized_material_rejected(self):
        with self.assertRaises(ValueError): parse_material(b'Material: {}')

    def test_config_pin_precedes_decode(self):
        with tempfile.NamedTemporaryFile() as file:
            file.write(b'not gzip'); file.flush()
            with self.assertRaisesRegex(ValueError, 'pin_mismatch'): pinned_json(file.name, INPUT_PIN)


@unittest.skipUnless(SOURCE is not None or RENDER is not None, 'Full source tests require both MATERIAL_CONTRACT_SOURCE_ROOT and MATERIAL_CONTRACT_RENDERING')
class ActualSourceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.identity = inputs(CONFIG)
        if not SOURCE or not RENDER:
            raise ValueError('both_source_fixture_paths_required')
        cls.root = Path(SOURCE)
        # Explicit paths must exist. A mistaken path fails rather than skipping.
        if not cls.root.is_dir() or not Path(RENDER).is_file():
            raise ValueError('explicit_source_fixture_missing')

    def test_all43_receipts(self):
        self.assertEqual(len(self.identity['supplementalWitnesses']), 43)
        for row in self.identity['supplementalWitnesses']:
            check_receipt((self.root / row['path']).read_bytes(), row)

    def test_all17_material_shapes(self):
        for row in self.identity['materials']:
            material = parse_material((self.root / row['sourcePath']).read_bytes())
            self.assertEqual(material['m_CustomRenderQueue'], 3000)

    def test_exact_shader(self):
        raw = (self.root / SHADER_PATH).read_bytes()
        self.assertEqual(sha(raw), SHADER_SHA)
        self.assertEqual(parse_shader(raw)['passCount'], 1)

    def test_shader_unknown_or_duplicate_syntax(self):
        raw = (self.root / SHADER_PATH).read_bytes()
        for bad in (raw + b'Fallback "Diffuse"', raw.replace(b'ZWrite Off', b'ZWrite Off\n ZWrite Off'),
                    raw.replace(b'Cull Off', b'Cull Back'), raw.replace(b'\n', b' ')):
            with self.assertRaises(ValueError): parse_shader(bad)

    def test_material_unknown_duplicate_and_saved_change(self):
        row = self.identity['materials'][0]
        raw = (self.root / row['sourcePath']).read_bytes()
        for bad in (raw + b'  unknown: 1\n', raw.replace(b'  m_CustomRenderQueue: 3000',
            b'  m_CustomRenderQueue: 3000\n  m_CustomRenderQueue: 3000'),
            raw.replace(b'    - PixelSnap: 0', b'    - PixelSnap: 1'),
            raw.replace(b'    - _MainTex:', b'    - _AlphaTex:')):
            with self.assertRaises(ValueError): parse_material(bad)

    def test_full_rederive_catalog_byte_identity(self):
        value = derive(CONFIG, SOURCE, RENDER)
        self.assertEqual(sha(compress(value)), CATALOG_PIN)
        self.assertEqual(compress(value), (CONFIG / 'source-material-contract' / CATALOG_NAME).read_bytes())
        self.assertEqual(len({d['sourceRendererFileId'] for m in value['materials'] for d in m['draws']}), 20)

    def test_missing_source_fails(self):
        with tempfile.TemporaryDirectory() as folder:
            with self.assertRaises(FileNotFoundError): derive(CONFIG, folder, RENDER)

    def test_render_tamper_fails(self):
        with tempfile.NamedTemporaryFile() as file:
            raw = Path(RENDER).read_bytes()
            file.write(raw[:-1] + bytes([raw[-1] ^ 1])); file.flush()
            with self.assertRaisesRegex(ValueError, 'identity_mismatch'): derive(CONFIG, SOURCE, file.name)


if __name__ == '__main__':
    unittest.main()
