#!/usr/bin/env python3
"""Exact native item-icon joins, source hashes, padding and frozen-data isolation."""
import hashlib
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from decode_unity_worlddb import DecodeError
from export_unity_item_icons import SPRITE_FIELDS, export_icons, parse_atlas_sprites, sprite_layout


def sample_sprite():
    result = dict.fromkeys(SPRITE_FIELDS, 0)
    result.update(name='test', x=5, y=6, width=20, height=30, paddingLeft=1,
                  paddingRight=2, paddingTop=3, paddingBottom=4)
    return result


def sample_yaml():
    sprite = sample_sprite()
    return '\n  mSprites:\n  - name: test\n' + ''.join(f'    {key}: {sprite[key]}\n' for key in SPRITE_FIELDS)


class IconUnitTests(unittest.TestCase):
    def test_exact_sprite_field_parse(self):
        self.assertEqual(parse_atlas_sprites(sample_yaml()), {'test': sample_sprite()})
        self.assertEqual(parse_atlas_sprites('not an atlas'), {})

    def test_missing_field_and_duplicates_rejected(self):
        for content in [sample_yaml().replace('    paddingBottom: 4\n', ''),
                        sample_yaml() + sample_yaml().split('  mSprites:\n')[1]]:
            with self.assertRaises(DecodeError):
                parse_atlas_sprites(content)

    def test_padding_preserves_logical_size(self):
        layout = sprite_layout(sample_sprite(), 128, 128)
        self.assertEqual(layout['rect'], [5, 6, 20, 30])
        self.assertEqual(layout['logicalSize'], {'width': 23, 'height': 37})
        self.assertEqual(layout['padding'], {'left': 1, 'top': 3, 'right': 2, 'bottom': 4})

    def test_out_of_bounds_or_negative_rejected(self):
        for change in [{'width': 200}, {'paddingLeft': -1}, {'borderLeft': 21}, {'height': 0}]:
            with self.assertRaises(DecodeError):
                sprite_layout({**sample_sprite(), **change}, 128, 128)


@unittest.skipUnless(os.environ.get('UNITY_SOURCE_ROOT') and os.environ.get('UNITY_RUNTIME_DB'),
                     'set UNITY_SOURCE_ROOT and UNITY_RUNTIME_DB for original-data icon checks')
class IconOriginalInputTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = Path(os.environ['UNITY_SOURCE_ROOT'])
        cls.world = Path(os.environ['UNITY_RUNTIME_DB'], 'worlddb.bin').read_bytes()
        cls.output = export_icons(cls.source, cls.world)
        cls.records = {r['itemTypeID']: r for r in cls.output['records']}
        cls.target = Path(__file__).resolve().parents[2]

    def test_scope_is_all_initial_items(self):
        native = json.loads((self.target / 'server/data/unity_items.json').read_text())
        self.assertEqual(set(self.records), {r['native']['itemTypeID'] for r in native['items']})
        self.assertEqual(len(self.records), 23)
        self.assertEqual(len({r['itemIconId'] for r in self.records.values()}), 22)
        self.assertEqual(sorted({r['iconAtlas']['name'] for r in self.records.values()}),
                         ['UI_Item', 'UI_Item_1', 'UI_Item_2', 'UI_Item_3', 'UI_Item_4'])

    def test_item1001_exact_mapping(self):
        row = self.records[1001]
        self.assertEqual(row['itemIconId'], 10001)
        self.assertEqual(row['iconResource'], {'Id': 10001, 'strFile': 'wea_bla_003a0'})
        atlas = row['iconAtlas']
        self.assertEqual(atlas['name'], 'UI_Item')
        self.assertEqual(atlas['prefab']['guid'], '148a32e1a2a1c014e842682d0cac9170')
        self.assertEqual(atlas['material']['guid'], 'c0dd52073d56b004abbfce7860075b87')
        self.assertEqual(atlas['texture']['guid'], 'fd8bc3c4cd6c80740b9947b560f468d5')
        self.assertEqual(atlas['texture']['sha256'], 'd6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3')
        self.assertEqual(atlas['rect'], [1523, 2, 104, 112])
        self.assertEqual(atlas['padding'], {'left': 9, 'top': 4, 'right': 7, 'bottom': 4})
        self.assertEqual(atlas['logicalSize'], {'width': 120, 'height': 120})
        self.assertEqual((atlas['texture']['width'], atlas['texture']['height']), (2048, 2048))

    def test_all_source_file_and_meta_hashes(self):
        checked = set()
        for row in self.records.values():
            for kind in ['prefab', 'material', 'texture']:
                entry = row['iconAtlas'][kind]
                if entry['source'] in checked:
                    continue
                checked.add(entry['source'])
                path = self.source / entry['source']
                self.assertEqual(hashlib.sha256(path.read_bytes()).hexdigest(), entry['sha256'])
                self.assertEqual(hashlib.sha256(Path(str(path) + '.meta').read_bytes()).hexdigest(), entry['metaSha256'])
            self.assertEqual(row['iconResource']['strFile'], row['iconAtlas']['sprite']['name'])

    def test_deterministic_and_saved_data_match(self):
        self.assertEqual(export_icons(self.source, self.world), self.output)
        actual = json.loads((self.target / 'server/data/unity_item_icons.json').read_text())
        self.assertEqual(actual, self.output)

    def test_original_eight_exports_remain_unchanged(self):
        report = json.loads((self.target / 'docs/runtime-data/native-export-report.json').read_text())
        self.assertEqual(len(report['outputs']), 8)
        for entry in report['outputs']:
            path = self.target / 'server/data' / entry['name']
            self.assertEqual(hashlib.sha256(path.read_bytes()).hexdigest(), entry['sha256'])
            self.assertEqual(path.stat().st_size, entry['bytes'])


if __name__ == '__main__':
    unittest.main()
