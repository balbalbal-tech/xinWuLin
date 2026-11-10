import hashlib
import json
import pathlib
import struct
import tempfile
import unittest

from audit import audit, parse_calibrations, verify_asset

ROW = '        [25] = new(25, 25, "泉州", -1, -2, 10, 20, 1440, 864),\n'

class CalibrationTests(unittest.TestCase):
    def test_valid_authored_logical_size(self):
        self.assertEqual(parse_calibrations(ROW)[25]['logicalSize'], [1440, 864])

    def test_unparsed_row_is_not_silently_skipped(self):
        with self.assertRaisesRegex(ValueError, 'unparsed'):
            parse_calibrations(ROW.replace('new(', 'new ('))

    def test_duplicate_identity(self):
        with self.assertRaisesRegex(ValueError, 'identity'):
            parse_calibrations(ROW+ROW)

    def test_key_identity_disagreement(self):
        with self.assertRaisesRegex(ValueError, 'identity'):
            parse_calibrations(ROW.replace('[25]', '[26]'))

    def test_reversed_bounds(self):
        with self.assertRaisesRegex(ValueError, 'bounds'):
            parse_calibrations(ROW.replace('-1, -2, 10, 20', '10, -2, -1, 20'))

    def test_nonfinite_bounds(self):
        with self.assertRaisesRegex(ValueError, 'bounds'):
            parse_calibrations(ROW.replace('-1,', 'NaN,'))

    def test_zero_logical_dimension(self):
        with self.assertRaisesRegex(ValueError, 'dimensions'):
            parse_calibrations(ROW.replace('1440,', '0,'))

class AssetTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.root = pathlib.Path(self.tmp.name)
        self.destination = 'client/assets/ui/source/worldmap/local/25.png'
        # Header-only synthetic fixture: the audit intentionally does not claim decoding.
        self.data = b'\x89PNG\r\n\x1a\n'+struct.pack('>I',13)+b'IHDR'+struct.pack('>II',1024,512)
        path = self.root/self.destination; path.parent.mkdir(parents=True); path.write_bytes(self.data)
        self.entry = dict(destination=self.destination, sourcePath='Assets/OtherAssets/Texture/mapbound/25.png', bytes=len(self.data),
            sha256=hashlib.sha256(self.data).hexdigest(),
            gitBlob=hashlib.sha1(b'blob '+str(len(self.data)).encode()+b'\0'+self.data).hexdigest(), pixelSize=[1024,512])

    def test_verified_bytes_and_header(self):
        self.assertEqual(verify_asset(self.root,self.entry), [1024,512])

    def test_wrong_source_scene_with_valid_bytes(self):
        self.entry['sourcePath'] = 'Assets/OtherAssets/Texture/mapbound/125.png'
        with self.assertRaisesRegex(ValueError,'source_scene_path'): verify_asset(self.root,self.entry)

    def test_missing_source_scene_path(self):
        del self.entry['sourcePath']
        with self.assertRaisesRegex(ValueError,'source_scene_path'): verify_asset(self.root,self.entry)

    def test_noncanonical_source_scene_path(self):
        for source in ('assets/OtherAssets/Texture/mapbound/25.png',
                       'Assets/OtherAssets/Texture/mapbound/025.png',
                       'Assets/OtherAssets/Texture/mapbound/../mapbound/25.png',
                       '/Assets/OtherAssets/Texture/mapbound/25.png',
                       'Assets/OtherAssets/Texture/uitexture/25.png', None):
            with self.subTest(source=source):
                self.entry['sourcePath'] = source
                with self.assertRaisesRegex(ValueError,'source_scene_path'): verify_asset(self.root,self.entry)

    def test_noncanonical_local_scene_identity(self):
        for name in ('0.png','025.png','-25.png','２５.png','4294967296.png','25.jpg','sub/25.png'):
            with self.subTest(name=name):
                self.entry['destination'] = 'client/assets/ui/source/worldmap/local/'+name
                with self.assertRaisesRegex(ValueError,'local_scene_identity'): verify_asset(self.root,self.entry)

    def test_changed_sha256(self):
        self.entry['sha256'] = '0'*64
        with self.assertRaisesRegex(ValueError,'sha256'): verify_asset(self.root,self.entry)

    def test_changed_git_blob(self):
        self.entry['gitBlob'] = '0'*40
        with self.assertRaisesRegex(ValueError,'git_blob'): verify_asset(self.root,self.entry)

    def test_changed_byte_count(self):
        self.entry['bytes'] += 1
        with self.assertRaisesRegex(ValueError,'byte_count'): verify_asset(self.root,self.entry)

    def test_changed_pixel_dimensions(self):
        self.entry['pixelSize'] = [1440,864]
        with self.assertRaisesRegex(ValueError,'pixel_size'): verify_asset(self.root,self.entry)

    def test_path_escape(self):
        self.entry['destination'] = '../escape.png'
        with self.assertRaisesRegex(ValueError,'destination'): verify_asset(self.root,self.entry)

    def test_wrong_asset_subtree(self):
        self.entry['destination'] = 'client/assets/other/file.png'
        with self.assertRaisesRegex(ValueError,'destination'): verify_asset(self.root,self.entry)

class RepositoryTests(unittest.TestCase):
    def test_experimental_images_retain_exact_upstream_pins(self):
        root = pathlib.Path(__file__).resolve().parents[2]
        manifest = json.loads((root/'client/assets/ui/source/worldmap/provenance.json').read_text())
        self.assertEqual(manifest['sourceRevision'],'10997606fbcb870f23762487239e6a5fa9f7db72')
        expected = {168:('db6608d0e41d54a8149050c3113a9996cadf6db9',[256,256]),
                    170:('5cc4e50fd80b2fa3a62adc0498c24796c39a9858',[512,256])}
        for ident, (blob, dimensions) in expected.items():
            rows = [row for row in manifest['assets'] if row['destination']==f'client/assets/ui/source/worldmap/local/{ident}.png']
            self.assertEqual(len(rows),1)
            self.assertEqual(rows[0]['gitBlob'],blob)
            self.assertEqual(rows[0]['sourcePath'],f'Assets/OtherAssets/Texture/mapbound/{ident}.png')
            self.assertEqual(verify_asset(root,rows[0]),dimensions)

    def test_chengdu_surroundings_exact_source_and_no_navigation_claim(self):
        root = pathlib.Path(__file__).resolve().parents[2]
        manifest = json.loads((root/'client/assets/ui/source/worldmap/provenance.json').read_text())
        expected = {10:('6b6d7a25502bfd503d53f5e5e9f5e6e2d47286c2',[480,480]),
                    11:('65855e23db3d8abeb1cddc3b487a8a7167afa756',[480,352])}
        for ident, (blob, dimensions) in expected.items():
            entries = [r for r in manifest['assets'] if r['destination']==f'client/assets/ui/source/worldmap/local/{ident}.png']
            self.assertEqual(len(entries),1)
            self.assertEqual(entries[0]['gitBlob'],blob)
            self.assertEqual(entries[0]['sourcePath'],f'Assets/OtherAssets/Texture/mapbound/{ident}.png')
            self.assertEqual(verify_asset(root,entries[0]),dimensions)
            for config in (root/'config/configured-world').glob('maps*.json'):
                row = next(r for r in json.loads(config.read_text())['maps'] if r['clientMapId']==ident)
                self.assertEqual(row['availability'],'NotConverted')
        result = audit(root)
        for profile in result['profiles'].values():
            self.assertNotIn(10,profile['mapsMissingSourceImage'])
            self.assertNotIn(11,profile['mapsMissingSourceImage'])
            self.assertEqual(profile['nativeMaps'],29)

    def test_shudao_original_image_pins_and_unopened_status(self):
        root = pathlib.Path(__file__).resolve().parents[2]
        manifest = json.loads((root/'client/assets/ui/source/worldmap/provenance.json').read_text())
        expected = {6:('bd476cfdabfbaedd8246783ce095c8bc5d3d7a43',[1120,512]),
                    17:('be6147fd92238865868bcd71a528850746c4338f',[1024,512])}
        for ident, (blob, dimensions) in expected.items():
            entries = [r for r in manifest['assets'] if r['destination']==f'client/assets/ui/source/worldmap/local/{ident}.png']
            self.assertEqual(len(entries),1)
            self.assertEqual(entries[0]['gitBlob'],blob)
            self.assertEqual(entries[0]['sourcePath'],f'Assets/OtherAssets/Texture/mapbound/{ident}.png')
            self.assertEqual(verify_asset(root,entries[0]),dimensions)
            for config in (root/'config/configured-world').glob('maps*.json'):
                row = next(r for r in json.loads(config.read_text())['maps'] if r['clientMapId']==ident)
                self.assertEqual(row['availability'],'NotConverted')
                self.assertIsNone(row['navigationSha256'])
                self.assertIsNone(row['entryX'])
                self.assertIsNone(row['entryZ'])
        result = audit(root)
        for profile in result['profiles'].values():
            self.assertNotIn(6,profile['mapsMissingSourceImage'])
            self.assertNotIn(17,profile['mapsMissingSourceImage'])

    def test_actual_committed_source_coverage(self):
        result = audit(pathlib.Path(__file__).resolve().parents[2])
        self.assertEqual(result['status'], 'PASS_STATIC_SOURCE_COVERAGE')
        self.assertEqual(result['assetCount'],37)
        self.assertEqual(result['localImageCount'],35)
        self.assertEqual(result['profiles']['maps.NEW168-170.v1.json']['experimentalMapsMissingSourceImage'],[])
        self.assertEqual(len(result['logicalPixelSizeDifferenceMapIds']),30)
        self.assertEqual(len(result['profiles']['maps.v1.json']['mapsWithoutCalibration']),16)

if __name__ == '__main__': unittest.main(verbosity=2)
