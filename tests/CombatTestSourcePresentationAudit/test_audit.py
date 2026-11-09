#!/usr/bin/env python3
"""Negative fixture controls for the offline verifier; no repository edits."""
from pathlib import Path
import json,shutil,subprocess,sys,tempfile,unittest
ROOT=Path(__file__).resolve().parents[2]
VERIFY=Path(__file__).with_name('verify.py')
STATS=Path('client/Business/CombatTestSourceEquipmentStats.cs')
DESC=Path('client/Business/CombatTestSourceItemDescription.cs')
RESOURCE=Path('server-business/Online/CombatTestItems/Resources')
class AuditControls(unittest.TestCase):
    def run_case(self,mutation=None,expected='PASS'):
        with tempfile.TemporaryDirectory(prefix='inventory-source-audit-') as folder:
            root=Path(folder)
            for p in [STATS,DESC,RESOURCE/'catalog.json']+[RESOURCE/'original/settings/item'/n for n in ['weapon.txt','cloth.txt','shoe.txt','cap.txt','ring.txt']]:
                (root/p).parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/p,root/p)
            if mutation:mutation(root)
            result=root/'result.json';proc=subprocess.run([sys.executable,str(VERIFY),str(root),'--output',str(result)],capture_output=True,text=True,timeout=15)
            report=json.loads(result.read_text());self.assertEqual(report['status'],expected)
            self.assertEqual(proc.returncode,0 if expected=='PASS' else 1)
            return report
    def test_pristine(self):self.run_case()
    def test_changed_attribute(self):
        def mutate(root):
            p=root/STATS;p.write_text(p.read_text().replace('外功 20～40','外功 21～40'))
        r=self.run_case(mutate,'FAIL');self.assertIn('3/53 exact original base attributes',r['failures'])
    def test_changed_description(self):
        def mutate(root):
            p=root/DESC;p.write_text(p.read_text().replace('刀形如柳叶般的双刀','伪造说明'))
        r=self.run_case(mutate,'FAIL');self.assertIn('7/1 exact column20 description',r['failures'])
    def test_changed_source_bytes(self):
        def mutate(root):
            p=root/RESOURCE/'original/settings/item/ring.txt';p.write_bytes(p.read_bytes()+b'\r\n')
        r=self.run_case(mutate,'FAIL');self.assertIn('ring.txt byte identity',r['failures']);self.assertIn('ring.txt blob identity',r['failures'])
    def test_missing_row(self):
        def mutate(root):
            p=root/STATS;p.write_text('\n'.join(l for l in p.read_text().splitlines() if '(3, 53) =>' not in l))
        r=self.run_case(mutate,'FAIL');self.assertIn('exactly 24 source stats rows parsed',r['failures'])
if __name__=='__main__':unittest.main(verbosity=2)
