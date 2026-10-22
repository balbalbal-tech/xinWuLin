using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
internal static class ColdHostChecks
{
 internal static void Run(string root,string maps,string save,string expected)
 {
  byte[] before=File.ReadAllBytes(Path.Combine(save,"business-world.json"));var state=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)!;uint id=state.MobileMetricRecords.Single(x=>x.Value.RootMedicine?.Version==2).Key;
  var clock=new TestClock();clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(state,id)+10000));
  string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
  var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",maps,"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])!;
  var host=new BusinessServer(new(business,save,maps,0,AdventureNavigationPath:east,MobileBootstrap:options),clock);
  try{BusinessStore.Validate(host.Store.State);string sha=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(host.Store.State,BusinessStore.Json)));if(sha!=expected||host.Store.State.MobileMetricRecords[id].Resources is not{Hp:65,Mp:68})throw new InvalidDataException("cold-child-mismatch");Console.WriteLine("PASS distinct-process actual Host mixed receipt state identical");}
  finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
  if(!before.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))))throw new InvalidDataException("cold-child-rewrote-history");
 }
}
