"""Run with python3 -m unittest discover -s tests/StaticSkillCosts -v."""
from pathlib import Path
import sys
import hashlib
import tempfile
import unittest
sys.path.insert(0, str(Path(__file__).resolve().parents[2] / 'tools'))
from static_skill_costs import Blocked, level_cost, points_from_script, pinned, reviewed_manifest, GS_COMMIT, HELPER_SHA

PREFIX = r'Include("\\script\\skill\\skillfunctions.lua") SKILL = {'
def script(points, tail=''):
    return (PREFIX + 'SKILL_LEVEL_COST_ATTRIB={{"cost_mana_point",' + points + '}}}' + tail).encode('ascii')

class StaticCostTests(unittest.TestCase):
    def test_floor_and_every_endpoint(self):
        p = points_from_script(script('{{1,2},{5,4}}'))
        self.assertEqual([level_cost(p,n,5) for n in range(1,6)], [2,2,3,3,4])
    def test_piecewise_boundary(self):
        p = [[1,8],[5,24],[6,35],[7,45]]
        self.assertEqual([level_cost(p,n,7) for n in range(1,8)], [8,12,16,20,24,35,45])
    def test_extrapolation_like_helper(self):
        self.assertEqual(level_cost([[2,4],[4,8]],1,5),2)
        self.assertEqual(level_cost([[2,4],[4,8]],5,5),10)
    def test_decreasing_curve_floor(self):
        self.assertEqual(level_cost([[1,9],[4,4]],2,4),7)
    def test_constant_duplicate_before_division(self):
        self.assertEqual(level_cost(points_from_script(script('{{1,10},{1,10}}')),1,1),10)
    def test_maxlevel_is_hard_bound(self):
        for n in [0,2,-1,True,1.0]:
            with self.subTest(n=n), self.assertRaises(Blocked):
                level_cost([[1,1],[1,1]],n,1)
    def test_unsupported_syntax_is_blocked(self):
        bad = ['{{1,2}}','{{1,2},{5,4,Line}}','{{1,2},{5,4,Conic}}',
               '{{1,2},{5,2+2}}','{{1,2},{5,f()}}','{{1,2},{5,nil}}',
               '{{1,2},{1,4}}','{{5,2},{1,4}}','{{1,2},{5,-4}}',
               '{{1,2},{5,1.5}}','{{0,2},{5,4}}','{{1,2},{5,1000001}}']
        for points in bad:
            with self.subTest(points=points), self.assertRaises(Blocked):
                points_from_script(script(points))
    def test_script_mutation_and_cost_ambiguity_blocked(self):
        valid = script('{{1,2},{5,4}}')
        bad = [valid+b' SKILL={}', valid+b' function evil() end',
               valid.replace(b'cost_mana_point',b'cost_gas_point'),
               valid.replace(b'SKILL_LEVEL_COST_ATTRIB=',b'SKILL_LEVEL_COST_ATTRIB={}, SKILL_LEVEL_COST_ATTRIB='),
               valid.replace(b'skillfunctions.lua',b'other.lua'),
               valid.replace(b'{{"cost_mana_point",',b'{{"cost_mana_point",{{1,2},{5,4}}},{"cost_mana_point",'),
               valid.replace(b'Include(',b'os.execute(')]
        for value in bad:
            with self.subTest(value=value), self.assertRaises(Blocked):
                points_from_script(value)
        self.assertEqual(points_from_script(valid), [[1,2],[5,4]])
    def test_block_comment_not_silently_accepted(self):
        for opening in (b'--[[', b'--[=[', b'--[==['):
            with self.subTest(opening=opening), self.assertRaisesRegex(Blocked, 'block comments unsupported'):
                points_from_script(opening + b' ignored ]]\n' + script('{{1,2},{5,4}}'))
    def test_self_consistent_forged_manifest_is_not_source_authority(self):
        data = script('{{1,200},{5,400}}')
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            (root / 'forged.lua').write_bytes(data)
            pin = {'localPath': 'forged.lua', 'bytes': len(data),
                   'sha256': hashlib.sha256(data).hexdigest(),
                   'gitBlob': hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()}
            self.assertEqual(pinned(root, pin), data)  # internally consistent is not authentic
            forged = {'originalGsCommit': GS_COMMIT, 'helper': {'sha256': HELPER_SHA},
                      'table': pin, 'rows': [{'sourceSkillId': n, 'level': 1, 'source': pin} for n in range(26)]}
            with self.assertRaisesRegex(Blocked, 'unreviewed manifest identity'):
                reviewed_manifest(forged)

    def test_comments_trailing_commas_and_negative_non_cost_literals(self):
        data = script('{{1,2},{5,4},}').decode().replace('SKILL = {','SKILL = { BASE={factor=-1,}, -- comment\n')
        self.assertEqual(points_from_script(data.encode()),[[1,2],[5,4]])

if __name__ == '__main__':
    unittest.main()
