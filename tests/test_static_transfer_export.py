import copy
import importlib.util
import json
import pathlib
import tempfile
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location('export_static_transfers', ROOT / 'tools/export_static_transfers.py')
exporter = importlib.util.module_from_spec(spec)
spec.loader.exec_module(exporter)
CATALOGUE = ROOT / 'client/assets/data/quanzhou_static_transfers.json'


class StaticTransferExportTests(unittest.TestCase):
    def setUp(self):
        self.catalogue = json.loads(CATALOGUE.read_text())
        self.spawns = [copy.deepcopy(row['spawn']) for row in self.catalogue['objects']]
        self.prototypes = [copy.deepcopy(row['prototype']) for row in self.catalogue['objects']]
        self.destinations = [copy.deepcopy(row['destination']) for row in self.catalogue['objects']]

    def export(self):
        return exporter.export_tables(self.spawns, self.prototypes, self.destinations, self.catalogue['provenance']['inputTables'])

    def reject(self, change):
        change()
        with self.assertRaises(ValueError): self.export()

    def test_reproducible_and_complete(self):
        self.assertEqual(self.export(), self.catalogue)
        self.assertEqual([row['spawn']['spawnId'] for row in self.catalogue['objects']], [281, 282, 283])
        self.assertEqual([row['prototype']['teleportPointID'] for row in self.catalogue['objects']], [221, 119, 115])

    def test_north_source_exact(self):
        row = self.export()['objects'][1]
        self.assertEqual(row['spawn']['entry'], 1166)
        self.assertEqual([row['spawn'][axis] for axis in 'xyz'], [117.9229965209961, 0.0, 77.54789733886719])
        self.assertEqual(row['destination']['map_id'], 9)
        self.assertEqual([row['destination'][axis] for axis in 'xyz'], [16.059999465942383, 0.0, 10.289999961853027])

    def test_model_zero_keeps_object_and_source_fields(self):
        for row in self.export()['objects']:
            self.assertEqual(row['prototype']['modelId'], 0)
            self.assertIsNone(row['prototype']['modelSfx'])
            self.assertEqual(row['prototype']['playScriptIds'], [16])
            self.assertEqual(row['prototype']['playScriptArgs'], [None])
            self.assertEqual(row['prototype']['triggerSpellID'], 0)
            self.assertEqual(row['spawn']['triggerRadius'], 0)
            self.assertEqual(row['prototype']['triggerRadius'], 2)

    def test_nonzero_model_not_an_interaction_gate(self):
        self.prototypes[1]['modelId'] = 123
        self.assertEqual(len(self.export()['objects']), 3)

    def test_nontransfer_filtered_and_not_mistaken_for_npc(self):
        self.prototypes[0]['sobjFlags']['isTransfer'] = False
        self.assertEqual([row['spawn']['spawnId'] for row in self.export()['objects']], [282, 283])

    def test_other_map_excluded(self):
        self.spawns[0]['map_id'] = 7
        self.assertEqual(len(self.export()['objects']), 2)

    def test_no_trigger_or_transport_inference(self):
        value = self.export()['presentation']
        self.assertEqual(value, {'mode': 'new-source-label-only', 'originalFx': 'unresolved', 'originalTriggerMode': 'unresolved', 'transferEnabled': False})
        self.assertNotIn('gsMapId', self.export()['objects'][1]['destination'])

    def test_missing_prototype(self): self.reject(lambda: self.prototypes.pop(1))
    def test_missing_destination(self): self.reject(lambda: self.destinations.pop(1))
    def test_duplicate_spawn(self): self.reject(lambda: self.spawns.append(self.spawns[1]))
    def test_duplicate_proto(self): self.reject(lambda: self.prototypes.append(self.prototypes[1]))
    def test_duplicate_dest(self): self.reject(lambda: self.destinations.append(self.destinations[1]))
    def test_boolean_identity_rejected(self): self.reject(lambda: self.spawns[0].update(spawnId=True))
    def test_nonfinite_rejected(self): self.reject(lambda: self.spawns[0].update(x=float('nan')))
    def test_large_geometry_rejected(self): self.reject(lambda: self.spawns[0].update(x=1e20))
    def test_negative_radius_rejected(self): self.reject(lambda: self.spawns[0].update(triggerRadius=-1))
    def test_string_model_rejected(self): self.reject(lambda: self.prototypes[0].update(modelId='../evil.gltf'))
    def test_source_fields_not_dropped(self): self.reject(lambda: self.spawns[0].update(injected=True))
    def test_script_argument_count(self): self.reject(lambda: self.prototypes[0].update(playScriptArgs=[]))
    def test_large_script_sequence(self): self.reject(lambda: self.prototypes[0].update(playScriptIds=[16] * 65, playScriptArgs=[None] * 65))
    def test_control_text(self): self.reject(lambda: self.prototypes[0].update(sobjRemark='bad\nname'))
    def test_large_text(self): self.reject(lambda: self.prototypes[0].update(sobjRemark='a' * 257))

    def test_duplicate_json_properties_rejected(self):
        with self.assertRaises(ValueError): json.loads('{"spawnId":1,"spawnId":2}', object_pairs_hook=exporter.unique_object)

    def test_bounded_reader_rejects_symlink_and_nonfinite(self):
        with tempfile.TemporaryDirectory() as temp:
            path = pathlib.Path(temp) / 'source.json'; path.write_text('[NaN]')
            with self.assertRaises(ValueError): exporter.load_table(path)
            link = pathlib.Path(temp) / 'link.json'; link.symlink_to(path)
            with self.assertRaises(ValueError): exporter.load_table(link)


if __name__ == '__main__': unittest.main()
