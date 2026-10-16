import importlib.util
import json
from pathlib import Path
import tempfile
import unittest

file = Path(__file__).resolve().parents[2] / 'tools/modern_lua_business/preflight_dependencies.py'
spec = importlib.util.spec_from_file_location('dependency_preflight', file)
m = importlib.util.module_from_spec(spec); spec.loader.exec_module(m)


class PreflightTests(unittest.TestCase):
    def test_comments_strings_and_multiline(self):
        data = b'''-- Include("fake.lua")
local s="Import('fake2.lua') -- still string"
--[[ Include("fake3.lua") ]]
Include(
 "\\\\script\\\\real.lua"
); Import('script/other.lua')
'''
        self.assertEqual([x['target'] for x in m.dependencies(data,'cp936')], ['script/real.lua','script/other.lua'])

    def test_function_body_is_potential_edge(self):
        self.assertEqual(list(m.dependencies(b'function later() Include("script/a.lua") end','cp936'))[0]['target'],'script/a.lua')

    def test_dynamic_and_concatenation(self):
        rows=list(m.dependencies(b'Include(path); Import("script/"..x); obj.Include("skip"); function Import(x) end','cp936'))
        self.assertEqual(len(rows),2)
        self.assertTrue(all(x['reason']=='nonliteral_arguments' for x in rows))

    def test_long_literal(self):
        self.assertEqual(list(m.dependencies(b'Import([[script/a.lua]])','cp936'))[0]['target'],'script/a.lua')

    def test_escaped_quote_comment_marker(self):
        self.assertEqual(list(m.dependencies(b'''local a="\\\" -- Include('fake')"; Include("script/ok.lua")''','cp936'))[0]['target'],'script/ok.lua')

    def test_unsafe_or_undecodable(self):
        rows=list(m.dependencies(b'Include("../private"); Import("\xff.lua")','utf-8'))
        self.assertTrue(all('reason' in x for x in rows))

    def test_cycle_oid_and_reader_coverage(self):
        with tempfile.TemporaryDirectory() as temp:
            root=Path(temp); (root/'script').mkdir()
            a=b'Include("script/b.lua")';b=b'Import("script/a.lua")'
            (root/'script/a.lua').write_bytes(a);(root/'script/b.lua').write_bytes(b)
            index=[dict(path='script/a.lua',blob=m.oid(a)),dict(path='script/b.lua',blob=m.oid(b))]
            result=m.scan(root,index,['script/a.lua'],reader_paths=['\\script\\a.lua'])
            self.assertEqual(len(result['nodes']),2)
            self.assertEqual(result['reader_coverage']['missing'],['script/b.lua'])
            self.assertFalse(result['complete'])
            self.assertTrue(m.scan(root,index,['script/a.lua'])['complete'])
            (root/'script/b.lua').write_bytes(b+b' ')
            self.assertEqual(m.scan(root,index,['script/a.lua'])['missing'][0]['reason'],'git_blob_mismatch')
            (root/'script/b.lua').unlink()
            self.assertEqual(m.scan(root,index,['script/a.lua'])['missing'][0]['reason'],'source_file_missing')

    def test_index_and_disk_safety(self):
        with tempfile.TemporaryDirectory() as root:
            with self.assertRaises(ValueError): m.scan(root,[dict(path='script/a.lua',blob='0'*40,file='../private')],['script/a.lua'])
            result=m.scan(root,[],['script/a.lua'])
            self.assertEqual(result['missing'][0]['reason'],'not_in_fixed_index')

    def test_fixed_folder_schema_does_not_follow_source_field(self):
        with tempfile.TemporaryDirectory() as root:
            b=b'function ready() end';Path(root,'a.lua').write_bytes(b)
            result=m.scan(root,[dict(gs_path='a.lua',git_blob=m.oid(b),source='/do/not/read')],['a.lua'])
            self.assertTrue(result['complete'])

    def test_cli_exports_actual_reader_path_format(self):
        import subprocess
        import sys
        with tempfile.TemporaryDirectory() as temp:
            root=Path(temp);b=b'Include(dynamicPath)';(root/'a.lua').write_bytes(b)
            (root/'index.json').write_text(json.dumps([dict(path='a.lua',blob=m.oid(b))]))
            run=subprocess.run([sys.executable,str(file),'--source-root',temp,'--index',str(root/'index.json'),
                '--root','a.lua','--output',str(root/'report.json'),'--paths-output',str(root/'paths.json')],capture_output=True)
            self.assertEqual(run.returncode,2)
            self.assertEqual(json.loads((root/'paths.json').read_text()),['\\a.lua'])
            self.assertNotIn(temp,(root/'report.json').read_text())

    def test_truncated_lexer_is_not_complete(self):
        with tempfile.TemporaryDirectory() as root:
            b=b'Include("unfinished';Path(root,'a.lua').write_bytes(b)
            result=m.scan(root,[dict(path='a.lua',blob=m.oid(b))],['a.lua'])
            self.assertFalse(result['complete']);self.assertEqual(result['dynamic'][0]['reason'],'lexical_scan_incomplete')


if __name__=='__main__': unittest.main()
