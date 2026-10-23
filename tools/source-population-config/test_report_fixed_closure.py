"""Synthetic boundary tests, not production pool or game acceptance."""
import unittest
from report_fixed_closure import resolve_limits
class LimitsTests(unittest.TestCase):
    def test_none_defaults(self):
        self.assertEqual(resolve_limits(None)['maximumFixedRecords'],20)
    def test_explicit_invalid_objects(self):
        for value in ({},[],0,False,True,''):
            with self.subTest(value=value),self.assertRaises(ValueError):resolve_limits(value)
    def test_missing_fields(self):
        defaults=resolve_limits(None)
        for key in defaults:
            value=defaults.copy();del value[key]
            with self.subTest(key=key),self.assertRaises(ValueError):resolve_limits(value)
    def test_bool_and_numeric_boundaries(self):
        defaults=resolve_limits(None)
        for key in defaults:
            for invalid in (True,False,None,1.0,-1):
                value=defaults.copy();value[key]=invalid
                with self.subTest(key=key,invalid=invalid),self.assertRaises(ValueError):resolve_limits(value)
        value=defaults.copy();value['poolAdmissionBudgetBytes']=0
        with self.assertRaises(ValueError):resolve_limits(value)
        self.assertEqual(resolve_limits(defaults),defaults)
        value=defaults.copy();value['maximumFixedRecords']=38
        self.assertEqual(resolve_limits(value)['maximumFixedRecords'],38)
    def test_unknown_fields(self):
        value=resolve_limits(None);value['extra']=1
        with self.assertRaises(ValueError):resolve_limits(value)
if __name__=='__main__':unittest.main()
