"""Static negative wiring assertions, not C# execution."""
from pathlib import Path
import unittest
R=Path(__file__).resolve().parents[2]/'server-business/Online'
class Boundaries(unittest.TestCase):
 def test_runtime_load_always_pinned(self):
  s=(R/'SourceWorldStartup.cs').read_text()
  self.assertIn('=>LoadCore(configPath,mapsPath,navigationPath,false)',s)
  self.assertIn('if(!preparationOnly&&expectedIdentity!=c.ExpectedPlanSha256)',s)
  self.assertIn('source_world_preparation_envelope_not_runnable',s)
  self.assertNotIn('SkipExpected',s)
 def test_preparation_requires_separate_kind(self):
  s=(R/'SourceWorldStartup.cs').read_text()
  self.assertIn('envelope.Kind!=SourceWorldContractPreparation.Kind',s)
  self.assertIn('source_preparation_derived_pins_must_be_omitted',s)
 def test_fixed_runtime_keeps_pin(self):
  s=(R/'SourceFixedPopulationPlan.cs').read_text()
  self.assertIn('reservedFixedCapacity,true)',s)
  self.assertIn('if(validateExpected&&result.IdentitySha256!=config.ExpectedPlanSha256)',s)
  self.assertIn('private static SourceFixedPopulationPlan CompileCore',s)
 def test_same_snapshot(self):
  s=(R/'SourceWorldStartup.cs').read_text()
  self.assertIn('MetricNavigation.LoadSnapshot(navBytes,',s)
  self.assertIn('RequireHash(navBytes,c.NavigationSha256)',s)
  self.assertIn('if(map.IdentitySha256!=c.SourceInventorySha256)',s)
 def test_public_export_has_no_runtime_return(self):
  s=(R/'SourceWorldContractPreparation.cs').read_text()
  self.assertIn('public static void PrepareBundle',s)
  self.assertIn('internal sealed record SourceWorldPreparedContracts',s)
  self.assertNotIn('public static SourceWorldStartup',s)
 def test_atomic_no_overwrite(self):
  s=(R/'SourceWorldContractPreparation.cs').read_text()
  for x in ('Directory.Exists(target)||File.Exists(target)','FileMode.CreateNew','Directory.Move(stage,target)','Directory.Delete(stage,false)','new AggregateException'):
   self.assertIn(x,s)
 def test_cli_never_enters_server(self):
  s=(Path(__file__).parent/'Program.cs').read_text()
  self.assertNotIn('BusinessEntry',s)
  self.assertIn('PrepareBundle',s)
if __name__=='__main__':unittest.main()
