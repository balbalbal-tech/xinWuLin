import unittest
from recovered_formulas import *

class RecoveredFormulaTests(unittest.TestCase):
    def test_rng_and_threshold(self):
        self.assertEqual(rng_step(0,100),(29573,73))
        self.assertEqual(rng_step(1,100),(33450,50))
        self.assertEqual(rng_step(123,0),(123,0))
        self.assertFalse(percentage_gate(0,73)[1])
        self.assertTrue(percentage_gate(0,74)[1])
        self.assertFalse(percentage_gate(0,0)[1])
        self.assertTrue(percentage_gate(0,100)[1])

    def test_hit_paths_and_actual_float_order(self):
        self.assertEqual(hit_rate(100,100,pvp=True),95)
        self.assertEqual(hit_rate(50,100,pvp=True),50)
        self.assertEqual(hit_rate(0,100),5)
        self.assertEqual(hit_rate(100,0),95)
        self.assertEqual(hit_rate(8,20,pvp=True),35)
        self.assertEqual(hit_rate(8,20,pvp=False),40)
        self.assertEqual(hit_rate(50,100,7,3,pvp=True),46)

    def test_critical_and_destiny(self):
        self.assertEqual(critical_rate(30,5,2),27)
        self.assertEqual(critical_rate(90,0),50)
        self.assertEqual(critical_rate(0,90),0)
        self.assertEqual(critical_extra_percent(0,0),10)
        self.assertEqual(critical_extra_percent(500,0),300)
        self.assertEqual(apply_critical_stage(101,10),111)
        self.assertEqual(apply_critical_stage(100,300),400)
        self.assertEqual(destiny_permille(2000,0),1150)
        self.assertEqual(destiny_permille(0,2000),600)
        self.assertEqual(apply_destiny_stage(100,1150),115)
        self.assertEqual(apply_destiny_stage(0,600),1)

    def test_magic_rounding_and_cap(self):
        self.assertEqual(raw_magic_value(24,0,1,[0]*5,DamageFactors(x=180)),43)
        self.assertEqual(raw_magic_value(24,0,1,[0]*5,DamageFactors(x=180,m=30)),30)
        self.assertEqual(raw_magic_value(24,0,1,[0]*5,DamageFactors(x=180,m=-1)),43)
        self.assertEqual(raw_magic_value(0,0,0,[55,55,0,0,0],DamageFactors(a=50,b=50)),54)
        self.assertEqual(raw_magic_value(0,0,1,[55,55,0,0,0],DamageFactors(a=50,b=50,y=50)),81)
        self.assertEqual(raw_magic_value(0,0,0,[-55,0,0,0,0],DamageFactors(a=50)),-27)
        self.assertEqual(raw_magic_value(100,0,1,[0]*5,DamageFactors(x=100,m=50),lambda v:skill_modifier(v,3,20)),63)

    def test_probability_uses_base_and_unscaled_b(self):
        self.assertEqual(ordinary_magic_probability(24,3,10,9,a=100,b=20,c=100,x=0),47)
        self.assertEqual(ordinary_magic_probability(24,1,10,20,b=20,x=100,lower_level_grace=5),0)
        self.assertEqual(ordinary_magic_probability(24,1,10,20,b=20,x=100,lower_level_grace=20),100)

    def test_defense_stage_bounded_scope(self):
        self.assertEqual(single_component_defense_stage(1000,100,20),700)
        self.assertEqual(single_component_defense_stage(1000,100,20,50),750)
        self.assertEqual(single_component_defense_stage(1000,10000,0),0)
        self.assertEqual(single_component_defense_stage(1000,10000,0,actor_kind5_pair=True),150)
        self.assertEqual(single_component_defense_stage(1000,100,20,pvp_flag_pair=True,actor_kind5_pair=True,attacker_level=80,defender_level=75),766)
        self.assertEqual(single_component_defense_stage(1000,100,20,ignore_defense_percent=10,pvp_flag_pair=False),700)

if __name__=='__main__':unittest.main(verbosity=2)
