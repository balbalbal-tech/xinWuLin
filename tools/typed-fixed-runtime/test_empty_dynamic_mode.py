"""Synthetic schema/mode model; not a replacement for the C# reader or pin validation."""
import itertools,unittest

def arrays(version,explicit,counts):
    if explicit and version!=2: return False
    if version not in (1,2): return False
    if not explicit and any(v<1 for v in counts): return False
    if any(v==0 for v in counts) and not(explicit and version==2 and counts==(0,0,0)):return False
    return counts[0]==counts[2]
class EmptyDynamic(unittest.TestCase):
    def test_all_zero_only_explicit_v2(self):
        for version,explicit in itertools.product([1,2],[False,True]):
            self.assertEqual(arrays(version,explicit,(0,0,0)),version==2 and explicit)
    def test_mixed_zero_rejected(self):
        for counts in itertools.product([0,1],repeat=3):
            if counts not in [(0,0,0),(1,1,1)]:self.assertFalse(arrays(2,True,counts))
    def test_nonempty_preserved(self):
        self.assertTrue(arrays(1,False,(1,1,1)));self.assertTrue(arrays(2,True,(1,1,1)))
    def test_fixed_auth_no_silent_downgrade(self):
        def auth(mode,requested,expected): return not mode if requested is None else requested==expected
        self.assertTrue(auth(False,None,'verified'));self.assertFalse(auth(True,None,'verified'))
        self.assertFalse(auth(True,'wrong','verified'));self.assertTrue(auth(True,'verified','verified'))
if __name__=='__main__':unittest.main()
