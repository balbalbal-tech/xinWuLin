using System.Reflection;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("root maps existing-save");
string root=Path.GetFullPath(args[0]),save=Path.GetFullPath(args[2]);bool v2=true;
int checks=0;void Check(bool ok,string s){if(!ok)throw new Exception(s);checks++;Console.WriteLine("PASS "+s);}
void Reject(Action f,string s){try{f();}catch(Exception e)when(e is InvalidDataException or ArgumentException){Check(true,s);return;}throw new Exception("expected reject:"+s);}
string path=Path.Combine(save,"business-world.json");byte[] before=File.ReadAllBytes(path);
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),growth=Path.Combine(root,"server-business/ModernLua/data/mobile-growth/growth"),experience=Path.Combine(root,"server-business/ModernLua/data/mobile-growth/experience"),starter=Path.Combine(root,"server-business/Online/StarterStory/Resources");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-manual-level-up","true","--mobile-starter-261","true","--mobile-combat-practice","true","--mobile-combat-basic-attack","true","--mobile-gs-npc-health-v2",v2?"true":"false","--ordinary-growth-data",growth,"--ordinary-growth-experience-data",experience,"--starter-story-data",starter];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("actual launch parser");
MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience);

foreach(var conflict in new[]{options with{EnableBladeRootCombat=true},options with{EnableBladeRootEndurance=true},options with{EnableBladeRootField=true},options with{EnableCombatDensity=true},options with{EnableCombatField=true},options with{EnableCombatWander=true},options with{EnableCombatChase=true},options with{EnableCombatFuhu=true},options with{EnableCombatDaxumi=true},options with{EnableCombatWenshu=true},options with{EnableEquipmentCombat=true},options with{EnableCombatSecond=true}})
 Reject(()=>BusinessServer.ValidateMobileGsNpcHealthOptions(conflict),"pool cannot widen root/skill/AI feature combination");
var host=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,OrdinaryGrowthRoot:growth,OrdinaryGrowthExperienceRoot:experience,StarterStoryRoot:starter,MobileBootstrap:options));
try
{
 var maps=(MobileOrdinaryMapEntries)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 Check(host.Store.State.ConfiguredPopulationDigest==MobileConfiguredSpawnCatalog.Digest,"cold exact population header");
 Check(host.Store.State.MobileMetricRecords.Values.Sum(x=>x.BasicAttack?.Casts.Count??0)>2,"cold durable multi-target history accepted");
 foreach(var d in MobileConfiguredSpawnCatalog.Monsters)Check(maps.Find(8,d.RuntimeUid)?.Creature.Capture().ResourceState.Hp==144,"cold fresh instance full HP "+d.RuntimeUid);
 Check(SHA256.HashData(before).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))),"cold open preserves durable file byte for byte");
 var state=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)!;
 state.ConfiguredPopulationDigest=new string('0',64);Reject(()=>NpcLifecyclePersistence.Validate(state),"wrong current layout digest denied");
 state.ConfiguredPopulationDigest=null;Reject(()=>NpcLifecyclePersistence.Validate(state),"missing layout identity denied");
 state.ConfiguredPopulationDigest=MobileConfiguredSpawnCatalog.Digest;state.Mode="gs-business-lua55-online-npc-lifecycle-v1";Reject(()=>NpcLifecyclePersistence.Validate(state),"old mode explicitly not migrated");
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine("PASS cold configured population checks="+checks);
