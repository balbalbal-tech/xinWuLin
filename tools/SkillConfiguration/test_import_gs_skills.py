import importlib.util
import json
import unittest
from pathlib import Path

HERE = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location('importer', HERE / 'import_gs_skills.py')
importer = importlib.util.module_from_spec(spec)
spec.loader.exec_module(importer)

class ImportTests(unittest.TestCase):
    def row(self, skill_id='1', level='1'):
        cells = [''] * 61
        cells[:3] = [skill_id, '测试', level]
        return '\t'.join(cells).encode('gb18030')

    def test_unique_rows(self):
        rows = importer.parse_rows([self.row(), self.row('2', '')], [''] * 61)
        self.assertEqual([r['sourceSkillId'] for r in rows], [1, 2])
        self.assertIsNone(rows[1]['maxLevel'])
        self.assertEqual(rows[1]['sourceLine'], 3)

    def test_duplicate_id_refused(self):
        with self.assertRaises(ValueError):
            importer.parse_rows([self.row(), self.row()], [''] * 61)

    def test_bad_width_refused(self):
        with self.assertRaises(ValueError):
            importer.parse_rows([b'1\tname'], [''] * 61)

    def test_invalid_id_and_level_refused(self):
        for sid, level in [('0', '1'), ('-1', '1'), ('abc', '1'), ('1', '-1'), ('1', '0')]:
            with self.subTest(sid=sid, level=level), self.assertRaises(ValueError):
                importer.parse_rows([self.row(sid, level)], [''] * 61)

    def test_unpinned_source_refused(self):
        with self.assertRaises(ValueError):
            importer.generate(self.row())

    def test_reference_gaps_retained_not_granted(self):
        columns = [''] * 61
        columns[19] = 'FormerSkillID'
        rows = importer.parse_rows([self.row()], columns)
        rows[0]['cells'][19] = '35876'
        source = importer.source_manifest()
        cost = json.dumps({'originalGsCommit': source['commit'], 'table': {'sha256': source['sha256']}, 'rows': []}).encode()
        report = importer.capabilities({'columns': columns, 'skills': rows, 'source': source}, cost)
        item = report['skills'][0]
        self.assertEqual(item['unresolvedReferences'][0]['value'], '35876')
        self.assertEqual(item['costConfiguredLevels'], [])
        self.assertEqual(report['common']['executionAdmission'], 'unchanged-existing-owners-no-new-cast-permission')

if __name__ == '__main__':
    unittest.main()
