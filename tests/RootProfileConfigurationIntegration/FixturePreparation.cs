using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
internal static class FixturePreparation
{
 internal static OnlineState Prepare(byte[] original,out uint id,out string password)
 {
  var s=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;BusinessStore.Validate(s);
  id=s.MobileMetricRecords.Single(p=>p.Value.RootMedicine?.Uses.Count==2).Key;
  // Explicit NEW synthetic initial condition only. Never migrate a production save.
  s.MobileTumoWorld=s.MobileTumoWorld! with{Version=53,Sha256=MobileBladeRootCombatPolicy.V2EnduranceHash};
  foreach(uint k in s.MobileTumoCasts!.Keys.ToArray())s.MobileTumoCasts[k]=s.MobileTumoCasts[k] with{Version=53};
  foreach(uint k in s.MobileBladeRootCombats!.Keys.ToArray())s.MobileBladeRootCombats[k]=s.MobileBladeRootCombats[k] with{Version=53};
  password=Guid.NewGuid().ToString("N");var credentials=PasswordCredentials.Create(password);var account=s.Accounts[s.Characters[id].Account];account.Salt=credentials.Salt;account.PasswordHash=credentials.Hash;
  var m=s.MobileMetricRecords[id];s.MobileMetricRecords[id]=m with{Resources=m.Resources with{Mp=20}};
  // Build the existing 8/9 entitlement through its real policy, not arbitrary inventory insertion.
  var o=s.MobileTumoWeapons![id];var p=s.AdventurePlayers[id];long high=MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(s,id);
  if(o.RootWeaponExtension is null)
  {
   var r=new MobileRootWeaponGrantRequest(id,p.CharacterGeneration,ConfiguredWeaponCatalog.Hash("NEW-cross-root-legacy-extension"),ConfiguredWeaponCatalog.Hash("NEW-cross-root-legacy-extension-request"),high+1,p.CreatedUtc.ToUnixTimeMilliseconds(),p.Revision,s.Gameplay.Actors[id].Revision,o.Revision,p.Revision,high);
   var identities=MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(s),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(s));
   var grant=MobileRootWeaponExtensionPolicy.StageGrant(o,p.Inventory,r,identities,MobileRootMedicinePolicy.HasMedicine(s,id),MobileRootMedicinePolicy.Items(s,id).Select(i=>i.SourceInstanceId));
   s.MobileTumoWeapons[id]=grant.Owner;p.Inventory=grant.Inventory;p.Revision=grant.PlayerRevision;
  }
  if(p.Inventory.Equipment.GetValueOrDefault(2)!=1)
  {int slot=p.Inventory.BagSlots.IndexOf(1);MobileTumoEquipmentPolicy.StageSwap(s,id,(uint)slot,uint.MaxValue,true);}
  BusinessStore.Validate(s);return s;
 }
 internal static byte[] InstallNewMedicineFixture()
 {
  string dir=MobileMedicineDefinitionRegistry.DirectoryPath,index=Path.Combine(dir,"execution-profiles.v2.json");byte[] prior=File.ReadAllBytes(index);
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var enc=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
  byte[] source=File.ReadAllBytes(Path.Combine(dir,"usable.txt"));var rows=enc.GetString(source).Split('\n');
  foreach(string tuple in new[]{"42","45"})for(int i=0;i<rows.Length;i++)
  {string ending=rows[i].EndsWith('\r')?"\r":"";var c=rows[i].TrimEnd('\r').Split('\t');if(c.Length==30&&c[1]=="1"&&c[2]=="0"&&c[3]==tuple){c[8]=c[12]=tuple=="42"?"61":"62";rows[i]=string.Join('\t',c)+ending;}}
  byte[] changed=enc.GetBytes(string.Join('\n',rows));string sha=Convert.ToHexString(SHA256.HashData(changed)).ToLowerInvariant();
  File.WriteAllBytes(Path.Combine(dir,"NEW-cross-root-percent.txt"),changed);
  File.WriteAllText(index,JsonSerializer.Serialize(new{Version=2,ActiveSourceSha256=sha,Sources=new[]{new{Sha256=MobileMedicineSource.Sha256,File="usable.txt",Kind="GS"},new{Sha256=sha,File="NEW-cross-root-percent.txt",Kind="NEW"}}}));return prior;
 }
 internal static string Canonical(OnlineState state)=>JsonSerializer.Serialize(state,BusinessStore.Json);
 internal static string Hash(OnlineState state)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json)));
 internal static MobileBootstrapOptions Options(string root,string maps,string save)
 {
  string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
  return MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",maps,"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])!;
 }
 internal static BusinessServer Host(string root,string maps,string save,TimeProvider clock)=>new(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:Options(root,maps,save)),clock);
}
