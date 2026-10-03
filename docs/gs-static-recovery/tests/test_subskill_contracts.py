import sys
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))
from subskill_contracts import (NpcChanceState, choose_subskill,
    remainder100_from_byte, subskill_threshold, unity_effect_script_id)


class SubskillContracts(unittest.TestCase):
    def threshold(self, **changes):
        args = dict(child_id=1, probability=30, factor=20, attr_9f=0,
                    own_rate=0, attr_e3=0, bonus_word=0, npc_13c0=0)
        args.update(changes)
        return subskill_threshold(**args)

    def test_factor_changes_threshold_and_needs_attribute_input(self):
        self.assertEqual(self.threshold(attr_9f=50), 40)
        self.assertEqual(self.threshold(attr_9f=-50), 20)
        self.assertEqual(self.threshold(attr_9f=-4), 30)
        self.assertEqual(self.threshold(attr_9f=100), 50)

    def test_missing_child_and_clamping(self):
        self.assertEqual(self.threshold(child_id=0, own_rate=1000), 0)
        self.assertEqual(self.threshold(child_id=-1), 0)
        self.assertEqual(self.threshold(own_rate=1000), 100)
        self.assertEqual(self.threshold(own_rate=-1000), 0)

    def test_machine_integer_widths(self):
        self.assertEqual(self.threshold(bonus_word=65535), 29)
        self.assertEqual(self.threshold(npc_13c0=255), 100)
        self.assertEqual(self.threshold(npc_13c0=256), 30)
        self.assertEqual(self.threshold(factor=2, attr_9f=2147483647), 30)
        self.assertEqual(self.threshold(probability=2147483647, own_rate=1), 0)

    def test_all_byte_remainders(self):
        for value in range(256):
            self.assertEqual(remainder100_from_byte(value), value % 100)

    def test_generator_golden_sequence_and_wrap(self):
        state = NpcChanceState(3, 7, 1)
        self.assertEqual([state.next_byte() for _ in range(4)], [78, 149, 220, 35])
        self.assertEqual(state.c, 5)
        state = NpcChanceState(3, 7, 255)
        self.assertEqual(state.next_byte(), 192)
        self.assertEqual(state.c, 1)
        self.assertEqual(state.next_byte(), 78)

    def test_zero_threshold_still_advances(self):
        state = NpcChanceState(3, 7, 1)
        self.assertFalse(state.chance(0))
        self.assertEqual(state.draws, 1)
        self.assertEqual(state.c, 2)
        self.assertEqual(choose_subskill(state.chance, 0, 0), 0)
        self.assertEqual(state.draws, 4)

    def test_priority_fallback_and_at_most_one_choice(self):
        state = NpcChanceState(3, 7, 1)
        self.assertEqual(choose_subskill(state.chance, 30, 20), 1)
        self.assertEqual(state.draws, 3)
        state = NpcChanceState(3, 7, 1)
        self.assertEqual(choose_subskill(state.chance, 30, 80), 2)
        self.assertEqual(state.draws, 2)
        state = NpcChanceState(3, 7, 1)
        self.assertEqual(choose_subskill(state.chance, 100, 100), 2)
        self.assertEqual(state.draws, 2)

    def test_priority_threshold_uses_strict_less_than(self):
        state = NpcChanceState(0, 0, 1)
        self.assertFalse(state.chance(50))  # first raw value is exactly 50

    def test_script_213_is_second_effect_argument(self):
        self.assertEqual(unity_effect_script_id(201, '0,213,11027'), 213)
        self.assertEqual(unity_effect_script_id(201, '0,213,1038'), 213)
        self.assertEqual(unity_effect_script_id(200, '12,213,1038'), 12)
        self.assertEqual(unity_effect_script_id(202, '0,1,2,99,4'), 99)


if __name__ == '__main__':
    unittest.main(verbosity=2)
