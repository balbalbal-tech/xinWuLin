"""Pure configuration tests only. Does not start the game, Host, networking or Godot."""
from pathlib import Path
import copy, gzip, hashlib, importlib.util, json, sys, tempfile, unittest
from unittest.mock import patch

spec = importlib.util.spec_from_file_location('population_compile', Path(__file__).with_name('compile.py'))
c = importlib.util.module_from_spec(spec); spec.loader.exec_module(c)
launch_spec = importlib.util.spec_from_file_location('population_launch', Path(__file__).with_name('prepare_launch.py'))
launch = importlib.util.module_from_spec(launch_spec); launch_spec.loader.exec_module(launch)
ROOT = Path(sys.argv.pop(1)).resolve()
BINDING = ROOT / 'new-source-runtime-map-bindings-v1.json'

class CatalogTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = c.compile_catalog(ROOT, BINDING)
        cls.maps = {m['gsMapId']: m for m in cls.data['maps']}

    def test_default_runtime_policy_preserves_source(self):
        self.assertTrue(all(m['runtimePolicy']['initialAttemptOverrides'] == [] for m in self.maps.values()))
    def test_runtime_overrides_do_not_rewrite_original_rows(self):
        data = copy.deepcopy(self.data); before = copy.deepcopy(data['maps'])
        c.apply_runtime_policies(data, {'policyId': c.POLICY_ID, 'maps': [{'gsMapId': 105,
            'initialAttemptOverrides': [{'iniSort': 0, 'requestedAttempts': 0, 'reason': 'NEW development policy'}]}]})
        updated = next(m for m in data['maps'] if m['gsMapId'] == 105)
        self.assertEqual(updated['runtimePolicy']['initialAttemptOverrides'][0]['requestedAttempts'], 0)
        for original, modified in zip(before, data['maps']):
            original.pop('runtimePolicy'); modified.pop('runtimePolicy'); self.assertEqual(original, modified)
    def test_runtime_policy_rejects_unknown_duplicate_and_bad_count(self):
        good = {'iniSort': 0, 'requestedAttempts': 0, 'reason': 'NEW development policy'}
        for entries in [[{**good, 'iniSort': 99}], [good, good], [{**good, 'requestedAttempts': -1}],
                        [{**good, 'requestedAttempts': 10001}], [{**good, 'requestedAttempts': True}], [{**good, 'reason': ' '}]]:
            with self.assertRaises(ValueError):
                c.apply_runtime_policies(copy.deepcopy(self.data), {'policyId': c.POLICY_ID, 'maps': [{'gsMapId': 105, 'initialAttemptOverrides': entries}]})
    def test_runtime_policy_rejects_unknown_map(self):
        with self.assertRaises(ValueError): c.apply_runtime_policies(copy.deepcopy(self.data), {'policyId': c.POLICY_ID, 'maps': [{'gsMapId': 99999, 'initialAttemptOverrides': []}]})
    def test_all_map_ids_preserved(self):
        self.assertEqual(len(self.maps), 693)
        self.assertEqual(sum(x['sourceEntry']['selectedByServer1'] for x in self.maps.values()), 318)
    def test_full_dynamic_record_and_point_counts(self):
        self.assertEqual(self.data['coverage']['dynamicDeclarations'], 547)
        self.assertEqual(self.data['coverage']['dynamicRecords'], 461)
        self.assertEqual(self.data['coverage']['dynamicCandidatePoints'], 32933)
    def test_missing_joins_not_discarded(self):
        rows = [r for m in self.maps.values() for r in m['dynamicDeclarations']]
        self.assertEqual(sum(r['selectedDatSort'] is None for r in rows), 88)
        self.assertEqual(sum(r['selectedDatSort'] is not None and r['selectedDatSort'] != r['iniSort'] for r in rows), 20)
    def test_fixed_materialization_is_not_source_coverage(self):
        self.assertEqual(self.data['coverage']['fixedRecordsMaterialized'], 48)
        self.assertEqual(self.data['coverage']['fixedRecordsReportedBySource'], 3814)
        self.assertEqual(self.data['coverage']['unresolvedRegionsReportedBySource'], 8692)
        self.assertEqual(len(self.maps[100]['fixedRecords']), 38)
        self.assertEqual(len(self.maps[105]['fixedRecords']), 10)
    def test_duplicate_template_rows_remain_visible(self):
        rows = self.data['sourceTemplateCatalog']['templates']
        self.assertEqual(len(rows), 399)
        self.assertEqual(sum(len(r['sourceTemplateRows']) > 1 for r in rows), 3)
        self.assertTrue(all(r['mobileTemplateId'] is None for r in rows))
    def test_map100_is_not_cloned_map105(self):
        self.assertEqual(len(self.maps[100]['dynamicDeclarations']), 0)
        self.assertEqual(len(self.maps[105]['dynamicDeclarations']), 5)
        self.assertEqual(sum(r['initialAttemptLimit'] for r in self.maps[105]['dynamicDeclarations']), 351)
        self.assertEqual(self.maps[100]['runtimeBinding']['mobileMapId'], 25)
        self.assertEqual(self.maps[105]['runtimeBinding']['mobileMapId'], 8)
    def test_no_native_direction_or_runtime_uid_invented(self):
        for m in self.maps.values():
            self.assertFalse(m['activatesWorld'])
            for row in m['fixedRecords']:
                self.assertNotIn('runtimeUid', row['record'])
                self.assertNotIn('direction', row['record'])
    def test_unknown_map_not_assigned_mobile_binding(self):
        self.assertEqual(sum(m['runtimeBinding'] is not None for m in self.maps.values()), 2)
        for m in self.maps.values():
            if m['runtimeBinding'] is None: self.assertIn('client_map_binding_missing', m['activationBlockers'])
    def test_source_bytes_rejected_when_changed(self):
        with tempfile.TemporaryDirectory() as d:
            p = Path(d) / 'effective-map-catalog.json'; p.write_text('{}')
            with self.assertRaisesRegex(ValueError, 'input_blob'): c.read_pinned(Path(d), p.name, [])
    def test_duplicate_json_rejected(self):
        with self.assertRaisesRegex(ValueError, 'duplicate_json'): c.decode('{"id":1,"id":2}')
    def test_nonfinite_json_rejected(self):
        with self.assertRaisesRegex(ValueError, 'nonfinite_json'): c.decode('{"x":NaN}')
    def test_full_region_input_is_required_when_requested(self):
        import shutil
        with tempfile.TemporaryDirectory() as d:
            for name in c.PINS:
                if name != 'region-catalog.json.gz': shutil.copyfile(ROOT / name, Path(d) / name)
            with self.assertRaises(FileNotFoundError): c.compile_catalog(Path(d), BINDING, True)
    def test_output_deterministic_and_never_overwritten(self):
        with tempfile.TemporaryDirectory() as d:
            first = Path(d) / 'one'; second = Path(d) / 'two'
            a = c.write_catalog(self.data, first); b = c.write_catalog(self.data, second)
            self.assertEqual(a['sha256'], b['sha256'])
            manifest = json.loads((first / a['configurationFile']).read_bytes())
            maps = []; templates = []
            for group, values in [('mapShards', maps), ('templateShards', templates)]:
                for row in manifest[group]:
                    raw = (first / row['path']).read_bytes()
                    self.assertLessEqual(len(raw), 128 * 1024)
                    self.assertEqual(hashlib.sha256(raw).hexdigest(), row['sha256'])
                    values.extend(json.loads(raw))
            rebuilt = {**manifest['metadata'], 'maps': maps, 'sourceTemplateCatalog': {**manifest['templateMetadata'], 'templates': templates}}
            self.assertEqual(rebuilt, self.data)
            with self.assertRaises(FileExistsError): c.write_catalog(self.data, first)
    def test_launch_reference_preserves_existing_fields(self):
        with tempfile.TemporaryDirectory() as d:
            root = Path(d); output = root / 'catalog'; receipt = c.write_catalog(self.data, output)
            original = {'version': 1, 'profile': 'NEW-GS105-source-display-v1', 'launchSchemaVersion': 2,
                        'runtimeMapBinding': {'configurationSha256': self.data['runtimeBindingConfigurationSha256']}, 'kept': 'unchanged'}
            source = root / 'original.json'; source.write_text(json.dumps(original))
            result = launch.prepare(source, output / receipt['configurationFile'], root / 'next.json')
            self.assertEqual({k:v for k,v in result.items() if k != 'populationCatalog'}, original)
            self.assertEqual(result['populationCatalog']['configurationSha256'], receipt['sha256'])
            with self.assertRaises(FileExistsError): launch.prepare(source, output / receipt['configurationFile'], root / 'next.json')
    def test_launch_rejects_different_binding(self):
        with tempfile.TemporaryDirectory() as d:
            root = Path(d); output = root / 'catalog'; receipt = c.write_catalog(self.data, output)
            original = {'version': 1, 'profile': 'NEW-GS105-source-display-v1', 'launchSchemaVersion': 2,
                        'runtimeMapBinding': {'configurationSha256': '0' * 64}}
            source = root / 'original.json'; source.write_text(json.dumps(original))
            with self.assertRaisesRegex(ValueError, 'different runtime binding'): launch.prepare(source, output / receipt['configurationFile'], root / 'next.json')
    def test_launch_rejects_tampered_shard(self):
        with tempfile.TemporaryDirectory() as d:
            root = Path(d); output = root / 'catalog'; receipt = c.write_catalog(self.data, output)
            original = {'version': 1, 'profile': 'NEW-GS105-source-display-v1', 'launchSchemaVersion': 2,
                        'runtimeMapBinding': {'configurationSha256': self.data['runtimeBindingConfigurationSha256']}}
            source = root / 'original.json'; source.write_text(json.dumps(original)); (output / 'maps-000.json').write_text('[]')
            with self.assertRaisesRegex(ValueError, 'shard bytes'): launch.prepare(source, output / receipt['configurationFile'], root / 'next.json')

if __name__ == '__main__': unittest.main()
