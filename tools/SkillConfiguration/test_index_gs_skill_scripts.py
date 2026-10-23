import copy
import hashlib
import json
import unittest
import tempfile
from pathlib import Path
from unittest.mock import patch
from index_gs_skill_scripts import generate, write_output_atomic

class IndexTests(unittest.TestCase):
    def setUp(self):
        self.tree={'sha':'a'*40,'truncated':False,'tree':[{'path':'目录/a.lua','type':'blob','sha':'b'*40,'size':12}]}
        self.catalog={'source':{'repository':'repo','commit':'c'*40},'skills':[{'sourceSkillId':1,'maxLevel':7,'cells':['']*46+[r'\script\skill\目录\a.lua']}]}
    def run_index(self):
        raw=json.dumps(self.tree).encode()
        pin={'repository':'repo','commit':'c'*40,'treeGitBlob':'a'*40,'snapshotSha256':hashlib.sha256(raw).hexdigest()}
        return generate(self.catalog,raw,pin)
    def test_exact_match(self):
        j=self.run_index();self.assertEqual(j['counts']['uniqueScripts'],1)
        self.assertEqual(j['references'][0]['maxLevel'],7)
        self.assertEqual(j['references'][0]['status'],'indexed-not-downloaded-not-executed')
    def test_no_case_alias(self):
        self.catalog['skills'][0]['cells'][46]=r'\script\skill\目录\A.lua'
        self.assertEqual(self.run_index()['counts']['missingExactPaths'],1)
    def test_duplicate_skill(self):
        self.catalog['skills']*=2
        with self.assertRaises(ValueError):self.run_index()
    def test_duplicate_tree_path(self):
        self.tree['tree']*=2
        with self.assertRaises(ValueError):self.run_index()
    def test_truncated_tree(self):
        self.tree['truncated']=True
        with self.assertRaises(ValueError):self.run_index()
    def test_no_script_is_not_missing(self):
        self.catalog['skills'][0]['cells'][46]=''
        j=self.run_index();self.assertEqual(j['references'][0]['status'],'no-level-script')
        self.assertEqual(j['counts']['missingExactPaths'],0)
    def test_snapshot_pin(self):
        with self.assertRaises(ValueError):generate(self.catalog,b'{}',{'snapshotSha256':'0'*64})
    def test_path_traversal(self):
        self.tree['tree'][0]['path']='../a.lua'
        with self.assertRaises(ValueError):self.run_index()

class OutputTests(unittest.TestCase):
    def test_atomic_success(self):
        with tempfile.TemporaryDirectory() as directory:
            target=Path(directory)/'index.json'
            write_output_atomic(target,b'complete\n')
            self.assertEqual(target.read_bytes(),b'complete\n')
            self.assertEqual(list(Path(directory).iterdir()),[target])
    def test_existing_output_unchanged(self):
        with tempfile.TemporaryDirectory() as directory:
            target=Path(directory)/'index.json';target.write_bytes(b'user data')
            with self.assertRaises(FileExistsError):write_output_atomic(target,b'new data')
            self.assertEqual(target.read_bytes(),b'user data')
            self.assertEqual(list(Path(directory).iterdir()),[target])
    def test_publish_failure_leaves_no_partial_output(self):
        with tempfile.TemporaryDirectory() as directory:
            target=Path(directory)/'index.json'
            with patch('index_gs_skill_scripts.os.link',side_effect=OSError('publish failure')):
                with self.assertRaises(OSError):write_output_atomic(target,b'complete')
            self.assertFalse(target.exists())
            self.assertEqual(list(Path(directory).iterdir()),[])
    def test_flush_failure_preserves_existing_output(self):
        with tempfile.TemporaryDirectory() as directory:
            target=Path(directory)/'index.json';target.write_bytes(b'user data')
            with patch('index_gs_skill_scripts.os.fsync',side_effect=OSError('flush failure')):
                with self.assertRaises(OSError):write_output_atomic(target,b'new data')
            self.assertEqual(target.read_bytes(),b'user data')
            self.assertEqual(list(Path(directory).iterdir()),[target])

if __name__=='__main__':unittest.main()
