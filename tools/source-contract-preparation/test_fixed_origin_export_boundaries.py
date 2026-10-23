"""Static wiring assertions, not C# or game execution."""
from pathlib import Path
import unittest
root=Path(__file__).resolve().parents[2]
s=(root/'server-business/Online/SourceWorldContractPreparation.cs').read_text()
p=Path(__file__).with_name('Program.cs').read_text()
class Boundaries(unittest.TestCase):
 def test_opt_in(self):
  self.assertIn('bool exportFixedOrigins=false',s);self.assertIn('if(exportFixedOrigins)',s)
  self.assertIn('exportValue!="true"',p)
 def test_real_plan_not_hash_model(self):
  self.assertIn('population.Entries.Select',s);self.assertIn('e.Plan?.OriginIdentitySha256',s)
  self.assertIn('e.Plan?.ScriptRawHex',s);self.assertIn('population.MissingRegions.ToArray()',s)
  self.assertNotIn('source-fixed-origin-v1',s)
 def test_no_filtering_blocked(self):
  self.assertNotIn('population.Entries.Where',s)
  self.assertIn('e.ReadyForAllocation,e.Blocker',s)
 def test_budget_before_stage(self):
  self.assertLess(s.index('files.Values.Any'),s.index('Directory.CreateDirectory(stage)'))
  self.assertIn('Directory.Move(stage,target)',s)
if __name__=='__main__':unittest.main()
