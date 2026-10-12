#!/usr/bin/env python3
"""Source/provenance and code-wiring checks; not a substitute for the C# runtime suite."""
from pathlib import Path
import argparse
import hashlib
import json
import re
import unittest

P = argparse.ArgumentParser()
P.add_argument('--base-root', type=Path, default=Path(__file__).resolve().parents[2])
P.add_argument('--overlay-root', type=Path, default=Path(__file__).resolve().parents[2])
ARGS, _ = P.parse_known_args()
LEGACY_HASH = '206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649'
RESOURCE = Path('server-business/Online/CombatTestItems/Resources')

def read(path):
    candidate = ARGS.overlay_root / path
    return (candidate if candidate.exists() else ARGS.base_root / path).read_bytes()

def text(path):
    return read(Path(path)).decode('utf-8')

class SourceContractTests(unittest.TestCase):
    def setUp(self):
        self.manifest_bytes = read(RESOURCE / 'appearance-weapons.catalog.json')
        self.m = json.loads(self.manifest_bytes)
        self.raw = read(RESOURCE / 'original/settings/item/weapon.txt')
        self.lines = self.raw.decode('gbk').replace('\r\n', '\n').split('\n')
        self.code = text('server-business/Online/CombatTestItems/CombatTestAppearanceWeaponCatalog.cs')

    def test_legacy_catalog_remains_exact(self):
        raw = read(RESOURCE / 'catalog.json')
        self.assertEqual(hashlib.sha256(raw).hexdigest(), LEGACY_HASH)
        self.assertEqual(len(json.loads(raw)['items']), 22)
        self.assertEqual(self.m['legacyCatalogSha256'], LEGACY_HASH)
        old_pins = text('server-business/Online/CombatTestItems/CombatTestItemPins.cs')
        self.assertIn(LEGACY_HASH, old_pins)
        self.assertEqual(len(re.findall(r'new\("', old_pins)), 22)
        self.assertNotIn('"戒刀"', old_pins)
        self.assertNotIn('"锡杖"', old_pins)

    def test_independent_catalog_and_original_byte_identity(self):
        self.assertIn(hashlib.sha256(self.manifest_bytes).hexdigest(), self.code)
        self.assertEqual(self.m['sourceCommit'], '5988037fa7f800370581c30c23d3b12a37655a9c')
        self.assertIs(self.m['originalExecuted'], False)
        self.assertEqual(self.m['action'], 'grant-appearance-weapons')
        self.assertEqual(len(self.m['files']), 1)
        f = self.m['files'][0]
        self.assertEqual(f['bytes'], len(self.raw))
        self.assertEqual(f['sha256'], hashlib.sha256(self.raw).hexdigest())
        self.assertEqual(f['gitBlob'], hashlib.sha1(f'blob {len(self.raw)}\0'.encode() + self.raw).hexdigest())

    def test_exact_gs_rows_and_source_stats(self):
        self.assertEqual([(i['genre'],i['detail'],i['particular']) for i in self.m['items']], [(0,3,53),(0,8,86)])
        expected = [(98,'戒刀','20;40',''),(140,'锡杖','13;27','22;44')]
        for i, (line,name,physical,magic) in zip(self.m['items'], expected):
            cells = self.lines[line-1].split('\t')
            self.assertEqual(i['line'], line)
            self.assertEqual(i['sourceCells'], cells)
            self.assertEqual(len(cells), 30)
            self.assertEqual((cells[0],cells[9],cells[10]), (name,physical,magic))
            self.assertEqual((i['weight'],i['requiredLevel'],i['maxStack'],i['equipmentSlot']), (30,1,1,2))
            self.assertEqual((int(cells[4]),int(cells[14])), (30,1))
        self.assertEqual(self.m['items'][0]['sourceCells'][17], '新手禁用')
        self.assertEqual(self.m['items'][1]['sourceCells'][17], '少林禅宗弟子配用')
        self.assertEqual(len(self.m['newGameplayDifferences']), 4)

    def test_compiled_pins_are_derived_from_rows(self):
        rows = re.findall(r'new\("weapon.txt", (\d+), (\d+), (\d+), (\d+), "([^"]+)", (\d+), (\d+), 1, 2, WeaponSha256, (\d+), (\d+), (\d+), (\d+), 0, 0, 0, 0, 0, 0, "([^"]*)", "([^"]*)", "([^"]*)", "([^"]*)"\)', self.code)
        self.assertEqual(len(rows),2)
        for row in rows:
            line,g,d,p,name,weight,level,lo,hi,mlo,mhi,sex,body,faction,route = row
            c = self.lines[int(line)-1].split('\t')
            physical = c[9].split(';'); magic = c[10].split(';') if c[10] else ['0','0']
            self.assertEqual([g,d,p,name,weight,level,lo,hi,mlo,mhi,sex,body,faction,route],
                             c[1:4]+[c[0],c[4],c[14]]+physical+magic+[c[15],c[16],c[17],c[27]])

    def test_grant_is_separate_once_only_and_capacity_gated(self):
        p = text('server-business/Online/CombatTestItems/CombatTestItemPolicy.cs')
        self.assertIn('appearance&&t.Grants.Any(g=>g.Action==action)',p)
        self.assertIn('CatalogSha256=appearance?CombatTestAppearanceWeaponCatalog.CatalogSha256:null',p)
        self.assertIn('!allowedKeys.Contains(d.Key)',p)
        self.assertIn('if(appearance)appearanceGranted=true;else if(equipment)equipmentGranted=true;',p)
        self.assertLess(p.index('if(cells>i.FreeCells)'),p.index('var grant=new StoredCombatTestItemGrant'))
        self.assertLess(p.index('if(i.CurrentWeight+addedWeight>MaximumWeight)'),p.index('var grant=new StoredCombatTestItemGrant'))
        self.assertIn('if(action=="grant-equipment")CompleteDefaultLoadoutIfReady',p)
        self.assertIn('internal static CombatTestItemDefinition? Definition(string key)',p)
        self.assertIn('CombatTestItemPins.Items.Concat(CombatTestAppearanceWeaponCatalog.Pins)',p)
        m = text('server-business/Online/CombatTestItems/CombatTestItemModels.cs')
        self.assertIn('[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CatalogSha256',m)

    def test_npc_menu_action_and_replay_fences(self):
        service = text('server-business/Online/CombatTest/CombatTestService.cs')
        actions = re.findall(r'new\("([a-z0-9-]+)", "',service[service.index('Menu = ['):service.index('InventoryFreeCells =')])
        self.assertEqual(actions,['level-60','learn-all-skills','grant-equipment','grant-potions','grant-appearance-weapons','travel-out'])
        self.assertIn('"领取外观测试武器"',service)
        for method in ['RequiresNpc','KnownAction']:
            signature = next(line for line in service.splitlines() if f'bool {method}(' in line)
            self.assertIn('"grant-appearance-weapons"',signature)
        self.assertIn('request.Action == "grant-appearance-weapons" && (request.TargetMap != 0', service)
        self.assertLess(service.index('var prior ='),service.index('MutationCapacityCode(state,'))
        self.assertIn('prior.IntentSha256 == digest ? new(true, IsSaved && otherSaved(), "", true)',service)
        self.assertIn('store.CommitCombatTest(next, publish, Fence)',service)

if __name__ == '__main__':
    unittest.main(argv=['verify_source.py'], verbosity=2)
