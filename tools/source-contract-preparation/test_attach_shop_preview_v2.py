"""Explicit version/profile selection, with the unchanged v1 boundary fixtures."""
import copy, unittest
import test_attach_shop_preview_input as fixtures
m=fixtures.m

class VersionTests(fixtures.Tests):
 def test_explicit_v2_pair(self):
  s=copy.deepcopy(self.input);s.update(version=2,nativeSemantics=m.TERMINAL_RETURN_PROFILE)
  e,r=self.run_prepare(s=s)
  self.assertEqual(e['inputs']['shopPreview']['version'],2)
  self.assertEqual(e['inputs']['shopPreview']['nativeSemantics'],m.TERMINAL_RETURN_PROFILE)
  self.assertFalse(r['capabilityReady']);self.assertFalse(r['canTransact'])
 def test_mismatched_profile_pairs(self):
  for version,profile in [(1,m.TERMINAL_RETURN_PROFILE),(2,m.PROFILE),(3,m.TERMINAL_RETURN_PROFILE),(True,m.PROFILE),(2,'unknown')]:
   s=copy.deepcopy(self.input);s.update(version=version,nativeSemantics=profile)
   with self.assertRaisesRegex(ValueError,'source_profile'):self.run_prepare(s=s)
 def test_v2_does_not_relax_hashes_or_origins(self):
  s=copy.deepcopy(self.input);s.update(version=2,nativeSemantics=m.TERMINAL_RETURN_PROFILE)
  s['bindings']*=2
  with self.assertRaisesRegex(ValueError,'duplicate_origin'):self.run_prepare(s=s)
  s['bindings']=s['bindings'][:1];s['bindings'][0]['script']['sha256']='f'*64
  with self.assertRaisesRegex(ValueError,'source_bytes_changed'):self.run_prepare(s=s)
if __name__=='__main__':unittest.main()
