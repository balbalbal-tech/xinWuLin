import dataclasses
import json
from pathlib import Path
import sys
import unittest
sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'components/wanjian-source-plan'))
from source_plan import bind, _rows, _integer
ROOT = Path(__file__).resolve().parents[2]
S = (ROOT/'config/runtime-skill-sources/native/skills.txt').read_bytes()
M = (ROOT/'docs/active-skill/gs35-source/original/settings/skill/missles.txt').read_bytes()

class Tests(unittest.TestCase):
    def test_actual_resource_binding(self):
        p=bind(S,M)
        self.assertEqual([s.skill_id for s in p.stages],[695,696,697,698])
        self.assertEqual([s.missile.id for s in p.stages],[241,242,243,244])
        self.assertEqual([s.source_line for s in p.stages],[657,658,659,660])
        self.assertEqual([s.missile.source_line for s in p.stages],[206,207,208,209])
        self.assertEqual([s.count for s in p.stages],[1,30,30,20])
        self.assertEqual([s.missile.life_time for s in p.stages],[60,3,5,10])
        self.assertEqual([s.missile.z_speed for s in p.stages],[None,-60,-36,-18])
        self.assertEqual([s.missile.move_kind for s in p.stages],[0,1,1,1])
        self.assertTrue(all(s.target_type==1 for s in p.stages))
        self.assertEqual([s.next_id for s in p.stages],[696,697,698,None])
        self.assertIsNone(p.stages[-1].next_wait)
        self.assertFalse(p.runtime_admitted)
    def test_immutable(self):
        p=bind(S,M)
        with self.assertRaises(dataclasses.FrozenInstanceError): p.stages[0].count=99
        with self.assertRaises(dataclasses.FrozenInstanceError): p.stages[0].missile.life_time=99
    def test_identity_rejection(self):
        for s,m in [(S+b'\n',M),(S,M+b'\n'),(M,S)]:
            with self.assertRaises(ValueError): bind(s,m)
    def test_duplicate_or_missing_rows(self):
        for b in [b'ID\tX\n1\t2\n1\t3',b'ID\tX\n2\t3',b'ID\tX\n1']:
            with self.assertRaises(ValueError): _rows(b,[1])
    def test_blank_not_zero(self):
        row=_rows(b'ID\tX\n1\t',[1])[1]
        self.assertIsNone(_integer(row,'X',True))
        with self.assertRaises(ValueError): _integer(row,'X')
    def test_invalid_integer(self):
        for raw in [b' 1',b'1x',b'+1',b'2147483648']:
            with self.assertRaises(ValueError): _integer(_rows(b'ID\tX\n1\t'+raw,[1])[1],'X')
    def test_duplicate_field(self):
        with self.assertRaises(ValueError): _integer(_rows(b'ID\tX\tX\n1\t1\t2',[1])[1],'X')

if __name__=='__main__': unittest.main()
