import hashlib
import importlib.util
import json
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(sys.argv[1]).resolve()
sys.argv = sys.argv[:1]
TOOL = Path(__file__).resolve().parents[2] / 'tools/extract_starter_story.py'
spec = importlib.util.spec_from_file_location('extractor', TOOL)
e = importlib.util.module_from_spec(spec)
spec.loader.exec_module(e)
RESOURCE = ROOT / e.RESOURCE


class ExtractorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.sources, cls.entries = e.verified_sources(RESOURCE)
        cls.published = (RESOURCE / 'first-slice-source-contract.json').read_bytes()

    def changed(self, path, change):
        values = dict(self.sources)
        text = values[path].decode('gbk')
        values[path] = change(text).encode('gbk')
        return values

    def test_exact_published_bytes(self):
        self.assertEqual(e.generate(RESOURCE), self.published)
        self.assertEqual(hashlib.sha256(self.published).hexdigest(), e.CONTRACT_SHA256)

    def test_no_existing_contract_input(self):
        with tempfile.TemporaryDirectory() as t:
            resource = Path(t) / 'resources'
            shutil.copytree(RESOURCE, resource)
            (resource / 'first-slice-source-contract.json').unlink()
            self.assertEqual(e.generate(resource), self.published)

    def test_deterministic_repeated_generation(self):
        self.assertEqual(e.generate(RESOURCE), e.generate(RESOURCE))

    def test_every_original_tamper_rejected(self):
        with tempfile.TemporaryDirectory() as t:
            resource = Path(t) / 'resources'
            shutil.copytree(RESOURCE, resource)
            for path in self.sources:
                target = resource / 'original' / path
                target.write_bytes(self.sources[path] + b'\n')
                with self.subTest(path=path), self.assertRaisesRegex(ValueError, 'starter_source_hash'):
                    e.generate(resource)
                target.write_bytes(self.sources[path])

    def test_forged_manifest_rejected(self):
        with tempfile.TemporaryDirectory() as t:
            resource = Path(t) / 'resources'
            shutil.copytree(RESOURCE, resource)
            p = resource / 'manifest.json'
            data = json.loads(p.read_bytes())
            data['files'][0]['sha256'] = '0' * 64
            p.write_text(json.dumps(data))
            with self.assertRaisesRegex(ValueError, 'starter_manifest_hash'):
                e.generate(resource)

    def test_missing_original_rejected(self):
        with tempfile.TemporaryDirectory() as t:
            resource = Path(t) / 'resources'
            shutil.copytree(RESOURCE, resource)
            (resource / 'original' / next(iter(self.sources))).unlink()
            with self.assertRaises(FileNotFoundError):
                e.generate(resource)

    def test_tasks_and_transitive_references(self):
        d = e.extract(self.sources, self.entries)
        self.assertEqual([r['cells'][1] for r in d['tasks']], ['261', '262', '263'])
        self.assertEqual([r['cells'][0] for r in d['conditions']], ['1', '296', '303', '822', '7000'])
        self.assertEqual([r['cells'][0] for r in d['actionsAndRewards']], ['241', '243', '244', '245', '657', '964'])
        self.assertEqual(d['weapon']['rows'][0]['cells'][1:4], ['0', '0', '10015'])
        self.assertIn('line25 has particular1', d['weapon']['lookalikeWarning'])

    def test_dialogue_empty_and_tail_cells_preserved(self):
        d = e.extract(self.sources, self.entries)
        self.assertEqual(len(d['dialogs']), 6)
        self.assertEqual(d['dialogs'][1]['cells'][2], '')
        self.assertEqual(d['dialogs'][-1]['cells'][2][-11:], ' ' * 11)
        self.assertEqual(len(d['dialogs'][-1]['cells']), 25)

    def test_duplicate_task_rejected(self):
        path = 'settings/gtask/gtask_main.txt'
        values = self.changed(path, lambda s: s + '\n' + next(l for l in s.splitlines() if l.split('\t')[1:2] == ['261']))
        with self.assertRaisesRegex(ValueError, 'row_identity'):
            e.extract(values, self.entries)

    def test_missing_condition_rejected(self):
        path = 'settings/gtask/gtask_condition.txt'
        values = self.changed(path, lambda s: '\n'.join(l for l in s.splitlines() if not l.startswith('296\t')))
        with self.assertRaisesRegex(ValueError, 'row_identity'):
            e.extract(values, self.entries)

    def test_missing_action_rejected(self):
        path = 'settings/gtask/gtask_prize.txt'
        values = self.changed(path, lambda s: '\n'.join(l for l in s.splitlines() if not l.startswith('243\t')))
        with self.assertRaisesRegex(ValueError, 'row_identity'):
            e.extract(values, self.entries)

    def test_duplicate_condition_row_rejected(self):
        values = self.changed('settings/gtask/gtask_condition.txt', lambda s: s + '\n' + next(l for l in s.splitlines() if l.startswith('296\t')))
        with self.assertRaisesRegex(ValueError, 'row_identity'):
            e.extract(values, self.entries)

    def test_duplicate_action_row_rejected(self):
        values = self.changed('settings/gtask/gtask_prize.txt', lambda s: s + '\n' + next(l for l in s.splitlines() if l.startswith('243\t')))
        with self.assertRaisesRegex(ValueError, 'row_identity'):
            e.extract(values, self.entries)

    def test_bad_reference_syntax_rejected(self):
        values = self.changed('settings/gtask/gtask_main.txt', lambda s: s.replace('296&303&822', '296|303|822'))
        with self.assertRaisesRegex(ValueError, 'reference_syntax'):
            e.extract(values, self.entries)

    def test_duplicate_reference_rejected(self):
        values = self.changed('settings/gtask/gtask_main.txt', lambda s: s.replace('296&303&822', '296&296&822'))
        with self.assertRaisesRegex(ValueError, 'reference_syntax'):
            e.extract(values, self.entries)

    def test_duplicate_dialogue_rejected(self):
        values = self.changed('settings/gtask/gtask_dialog.txt', lambda s: s + '\n' + next(l for l in s.splitlines() if l.startswith('261\tget_talk\t')))
        with self.assertRaisesRegex(ValueError, 'dialog_identity'):
            e.extract(values, self.entries)

    def test_duplicate_weapon_descriptor_rejected(self):
        values = self.changed('settings/item/weapon.txt', lambda s: s + '\n' + next(l for l in s.splitlines() if l.split('\t')[1:4] == ['0', '0', '10015']))
        with self.assertRaisesRegex(ValueError, 'weapon_identity'):
            e.extract(values, self.entries)

    def test_lua_layout_and_bit_boundary(self):
        lua = self.sources['script/task/global_task/gtask_head.lua'].decode('gb18030')
        result = e.storage(lua, (31, 32, 261, 262, 263))
        self.assertEqual(result['activeSlots'], list(range(2968, 2978)))
        self.assertEqual(result['completion'][:2], [{'task': 31, 'variable': 3008, 'bit': 31}, {'task': 32, 'variable': 3009, 'bit': 1}])
        self.assertEqual(result['completion'][-1], {'task': 263, 'variable': 3016, 'bit': 15})
        with self.assertRaisesRegex(ValueError, 'completion_formula'):
            e.storage(lua.replace('mod(nTaskID,31)', 'mod(nTaskID,30)'), e.TASK_SCOPE)

    def test_lua_zero_bit_semantics(self):
        lua = self.sources['script/task/global_task/gtask_head.lua'].decode('gb18030')
        with self.assertRaisesRegex(ValueError, 'completion_zero_bit'):
            e.storage(lua.replace('nBit = 31;', 'nBit = 30;'), e.TASK_SCOPE)

    def test_cli_roundtrip_check_and_stale(self):
        with tempfile.TemporaryDirectory() as t:
            output = Path(t) / 'contract.json'
            command = [sys.executable, str(TOOL), '--root', str(ROOT), '--output', str(output)]
            subprocess.run(command, check=True, capture_output=True)
            self.assertEqual(output.read_bytes(), self.published)
            subprocess.run(command + ['--check'], check=True, capture_output=True)
            output.write_bytes(b'not an authority')
            failure = subprocess.run(command + ['--check'], capture_output=True)
            self.assertNotEqual(failure.returncode, 0)
            self.assertEqual(output.read_bytes(), b'not an authority')
            subprocess.run(command, check=True, capture_output=True)
            self.assertEqual(output.read_bytes(), self.published)


if __name__ == '__main__':
    unittest.main(verbosity=2)
