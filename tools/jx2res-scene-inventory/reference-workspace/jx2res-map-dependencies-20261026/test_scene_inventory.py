#!/usr/bin/env python3
import copy
from dataclasses import FrozenInstanceError
from pathlib import Path
import unittest
from unittest.mock import patch
import scene_inventory as si

class SceneInventoryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.good=si.build_inventory()
        cls.extra=next(i for i,r in enumerate(cls.good['rows']) if r['cohort']=='CatalogOnly4')
        cls.old=next(i for i,r in enumerate(cls.good['rows']) if r['cohort']=='ExistingVerified29')
        cls.pending=next(i for i,r in enumerate(cls.good['rows']) if r['cohort']=='ConfiguredAwaitingRecovery10')

    def rejected(self,mutate):
        doc=copy.deepcopy(self.good);mutate(doc)
        with self.assertRaises(si.InventoryError):si.validate_inventory(doc)

    def test_01_exact43_denominator(self):
        self.assertEqual(self.good['denominator']['count'],43)
        self.assertEqual(len(self.good['rows']),43)
        self.assertEqual(self.good['cohorts'],{'ExistingVerified29':29,'ConfiguredAwaitingRecovery10':10,'CatalogOnly4':4})
    def test_02_real_rederived_worlddb(self):
        self.assertEqual(self.good['catalogOnlySourceAudit']['sourceTableCounts'],{'map_info':189,'scene_info':189,'auto_resource_model':1679})
        self.assertEqual(len(self.good['sourceTableReceipts']),3)
        self.assertTrue(all(not any(row.values()) for row in self.good['catalogOnlySourceAudit']['numericIdLookup'].values()))
    def test_03_four_extra_nullable_identity(self):
        rows=[r for r in self.good['rows'] if r['cohort']=='CatalogOnly4']
        self.assertEqual({r['catalogIdentity']['key'] for r in rows},set(si.EXTRA_KEYS))
        for r in rows:
            for key in ('originalMapReference','originalSceneId','originalResourceModelId','originalDisplayName','sourceSceneInfo','retainedBaseline'):
                self.assertIsNone(r[key])
            self.assertFalse(r['admission']['newRuntimeAdmission'])
    def test_04_original29_preserved(self):
        rows=[r for r in self.good['rows'] if r['cohort']=='ExistingVerified29']
        self.assertEqual({r['originalMapReference']['mapId'] for r in rows},set(si.PRIOR_IDS))
        self.assertTrue(all(r['retainedBaseline'] and r['admission']['preserveExistingBaseline'] for r in rows))
    def test_05_ten_pending_not_promoted(self):
        rows=[r for r in self.good['rows'] if r['cohort']=='ConfiguredAwaitingRecovery10']
        self.assertEqual({r['originalMapReference']['mapId'] for r in rows},set(si.PENDING_IDS))
        self.assertTrue(all(r['acceptance']['navigation']['status'].startswith('Blocked_') for r in rows))
    def test_06_four_editor_build_entries_not_callers(self):
        for r in self.good['rows']:
            if r['cohort']!='CatalogOnly4':continue
            b=r['sourceBuildConfiguration']
            self.assertTrue(b['enabled']);self.assertTrue(b['doesNotProveRuntimeCaller'])
            self.assertEqual(b['path'],r['catalogIdentity']['internalId'])
    def test_07_numeric_keys_are_textures(self):
        rows=self.good['catalogOnlySourceAudit']['numericCatalogKeyCounterexamples']
        self.assertEqual({r['key'] for r in rows},{'519','520','521','522'})
        self.assertTrue(all(r['entries'][0]['resourceType']=='UnityEngine.Texture2D' and not r['isNavigationProof'] for r in rows))
    def test_08_one_wuling_bundle_two_paths(self):
        r=next(r for r in self.good['rows'] if r['catalogIdentity']['key']=='10001_wulingmeng')
        paths=r['repositorySceneBundle']['repositoryPaths'];self.assertEqual(len(paths),2)
        self.assertEqual(len({x['gitBlob'] for x in paths}),1)
    def test_09_saved_inventory_valid(self):
        saved=si.parse_json((Path(__file__).parent/'scene-inventory.v1.json').read_bytes())
        self.assertEqual(si.validate_inventory(saved)['status'],'PASS')
    def test_10_invented_mapid_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra].update(originalMapReference={'mapId':519}))
    def test_11_name_number_sceneid_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra].update(originalSceneId=519))
    def test_12_zero_as_unknown_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra].update(originalResourceModelId=0))
    def test_13_borrowed_display_name_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra].update(originalDisplayName='胭脂小筑'))
    def test_14_new_admission_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra]['admission'].update(newRuntimeAdmission=True))
    def test_15_new_alias_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra]['admission'].update(testAlias='NEW519'))
    def test_16_npc_injection_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra]['admission'].update(defaultNpcInjection=True))
    def test_17_save_mutation_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra]['admission'].update(saveMutation=True))
    def test_18_claimed_nav_rejected(self):
        self.rejected(lambda d:d['rows'][self.pending]['acceptance']['navigation'].update(status='Verified'))
    def test_19_claimed_payload_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra]['repositorySceneBundle'].update(actualPayloadVerifiedByThisTool=True))
    def test_20_pointer_bytes_as_payload_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra]['repositorySceneBundle'].update(catalogDeclaredBytes=130))
    def test_21_missing_old29_row_rejected(self):
        self.rejected(lambda d:d['rows'].pop(self.old))
    def test_22_duplicate_row_rejected(self):
        self.rejected(lambda d:d['rows'].append(copy.deepcopy(d['rows'][0])))
    def test_23_wrong_denominator_rejected(self):
        self.rejected(lambda d:d['denominator'].update(count=189))
    def test_24_unknown_exit_fields_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra].update(pop_map_id=29,pop_pos_x=59.8))
    def test_25_bool_integer_confusion_rejected(self):
        self.rejected(lambda d:d['rows'][self.extra]['admission'].update(newRuntimeAdmission=0))
    def test_26_duplicate_json_field_rejected(self):
        with self.assertRaises(si.InventoryError):si.parse_json('{"rows":[],"rows":[]}')
    def test_27_nonfinite_json_rejected(self):
        with self.assertRaises(si.InventoryError):si.parse_json('{"x":NaN}')
    def test_28_input_pin_tamper_rejected(self):
        original=si.read_bytes
        def altered(path,*args,**kwargs):
            b=original(path,*args,**kwargs)
            return b+b' ' if str(path).endswith('jx2res-intake-20261026/tree.json') else b
        with patch.object(si,'read_bytes',altered):
            with self.assertRaisesRegex(si.InventoryError,'input_pin:'):si.build_inventory()
    def test_29_worlddb_tamper_rejected(self):
        original=si.read_bytes
        def altered(path,*args,**kwargs):
            b=original(path,*args,**kwargs)
            return b[:-1] if str(path).endswith('inputs/worlddb.bin') else b
        with patch.object(si,'read_bytes',altered):
            with self.assertRaisesRegex(si.InventoryError,'worlddb_pin'):si.build_inventory()
    def test_30_frozen_original_reference(self):
        r=si.OriginalMapReference(1,1,1,'x',1,'WorldMap')
        with self.assertRaises(FrozenInstanceError):r.mapId=519
    def test_31_public_validator_rebuilds_sources(self):
        self.assertEqual(si.validate_inventory(copy.deepcopy(self.good))['sceneCount'],43)
    def test_32_input_files_unchanged(self):
        si.build_inventory()
        for relative,pin in si.PINS.items():self.assertEqual(si.sha(si.read_bytes(si.BASE/relative)),pin)
    def test_33_caller_cannot_supply_forged_expected_model(self):
        forged=copy.deepcopy(self.good)
        forged['rows'][self.extra]['admission']['newRuntimeAdmission']=True
        with self.assertRaises(TypeError):si.validate_inventory(forged,forged)
        with self.assertRaises(TypeError):si.validate_inventory(forged,expected=forged)
        with self.assertRaises(si.InventoryError):si.validate_inventory(forged)

if __name__=='__main__':unittest.main(verbosity=2)
