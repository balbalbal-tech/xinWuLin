"""Guard unit checks; private tiny fixtures, never mutate frozen original inputs."""
import hashlib
from pathlib import Path
import tempfile
import unittest
from unittest.mock import Mock
import audit_map35_exact_payloads as adapter

class Guards(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.path = Path(self.temp.name)/'map.json'
        self.raw = b'unit fixture'
        self.path.write_bytes(self.raw)
        self.pin = {'payload':'mapPayload', 'expectedBytes':len(self.raw), 'sha256':adapter.sha(self.raw), 'gitBlob':hashlib.sha1(b'blob '+str(len(self.raw)).encode()+b'\0'+self.raw).hexdigest(), 'originalCap':4, 'effectiveCap':80}
        self.original = Mock(return_value=self.raw)
        self.events=[]
    def test_wrong_size_before_read(self):
        with self.assertRaisesRegex(ValueError, 'size mismatch'):
            adapter.verified_payload(self.path, dict(self.pin, expectedBytes=99), self.original)
        self.original.assert_not_called()
    def test_wrong_sha_before_parser(self):
        with self.assertRaisesRegex(ValueError, 'SHA256 mismatch'):
            adapter.verified_payload(self.path, dict(self.pin, sha256='0'*64), self.original)
    def test_wrong_git_blob_before_parser(self):
        with self.assertRaisesRegex(ValueError, 'Git blob mismatch'):
            adapter.verified_payload(self.path, dict(self.pin, gitBlob='0'*40), self.original)
    def test_wrong_requested_cap_before_read(self):
        read=adapter.guarded_read(self.original,{self.path.resolve():self.pin},self.events)
        with self.assertRaisesRegex(ValueError, 'requested payload cap'):
            read(self.path, 5)
        self.original.assert_not_called()
        self.assertEqual(self.events,[])
    def test_same_basename_other_path_not_overridden(self):
        other=self.path.parent/'other'/'map.json'
        read=adapter.guarded_read(self.original,{self.path.resolve():self.pin},self.events)
        read(other,4)
        self.original.assert_called_once_with(other,4)
        self.assertEqual(self.events,[])
    def test_exact_target_verified_and_recorded(self):
        read=adapter.guarded_read(self.original,{self.path.resolve():self.pin},self.events)
        self.assertEqual(read(self.path,4),self.raw)
        self.original.assert_called_once_with(self.path.resolve(),80)
        self.assertEqual(len(self.events),1)
    def test_published_cap_constants(self):
        self.assertEqual(adapter.PINS['mapPayload']['originalCap'],64*1024**2)
        self.assertEqual(adapter.PINS['mapPayload']['effectiveCap'],80*1024**2)
        self.assertEqual(adapter.PINS['renderPayload']['originalCap'],4*1024**2)
        self.assertEqual(adapter.PINS['renderPayload']['effectiveCap'],8*1024**2)
if __name__=='__main__':unittest.main()
