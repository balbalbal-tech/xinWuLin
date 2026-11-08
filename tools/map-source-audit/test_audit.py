import hashlib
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
        self.entry = dict(destination=self.destination, bytes=len(self.data),
            sha256=hashlib.sha256(self.data).hexdigest(),
            gitBlob=hashlib.sha1(b'blob '+str(len(self.data)).encode()+b'\0'+self.data).hexdigest(), pixelSize=[1024,512])

    def test_verified_bytes_and_header(self):
        self.assertEqual(verify_asset(self.root,self.entry), [1024,512])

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
    def test_actual_committed_source_coverage(self):
        result = audit(pathlib.Path(__file__).resolve().parents[2])
        self.assertEqual(result['status'], 'PASS_STATIC_SOURCE_COVERAGE')
        self.assertEqual(result['assetCount'],31)
        self.assertEqual(result['localImageCount'],29)
        self.assertEqual(result['profiles']['maps.NEW168-170.v1.json']['experimentalMapsMissingSourceImage'],[168,170])
        self.assertEqual(len(result['logicalPixelSizeDifferenceMapIds']),25)
        self.assertEqual(len(result['profiles']['maps.v1.json']['mapsWithoutCalibration']),16)

if __name__ == '__main__': unittest.main(verbosity=2)
