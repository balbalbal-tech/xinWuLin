using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
var root=Path.GetFullPath(args[0]);var output=Path.GetFullPath(args[1]);if(Directory.Exists(output))throw new Exception("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Symbols(string dll){using var pe=new PEReader(File.OpenRead(dll));var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView));using var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(dll,"pdb")));Check(new Guid(provider.GetMetadataReader().DebugMetadataHeader!.Id.Take(16).ToArray())==cv.Guid,"matching freshly compiled PDB "+Path.GetFileName(dll));var reader=provider.GetMetadataReader();int verified=0;foreach(var handle in reader.Documents){var doc=reader.GetDocument(handle);string path=reader.GetString(doc.Name);if(!File.Exists(path))continue;byte[] expected=reader.GetBlobBytes(doc.Hash);if(expected.Length==32){Check(SHA256.HashData(File.ReadAllBytes(path)).SequenceEqual(expected),"PDB current source checksum "+Path.GetFileName(path));verified++;}}Check(verified>0,"PDB includes current source documents");}
Symbols(typeof(BusinessStore).Assembly.Location);Symbols(Assembly.GetExecutingAssembly().Location);
var catalog=StarterStoryMobileV2Catalog.Load(Path.Combine(root,"server-business/Online/StarterStory/Resources"),2);
Check(new[]{261,262,263}.All(x=>catalog.Capability(x)==""),"actual pinned 261 262 263 capabilities enabled");
foreach(int blocked in new[]{264,265,266,267})Check(catalog.Capability(blocked)!="","future task remains fail-closed "+blocked+":"+catalog.Capability(blocked));
var reward=catalog.Story.Definitions[262].Actions!.Finish.Single(x=>x.Kind==StarterStoryActionKind.SourceItem);
Check(reward.SourceId==244&&reward.Text=="0,0,10015,1,1,-1,-1,-1,-1,-1,-1","source compiled 262 action244 original eleven arguments");
var cond=catalog.Story.Definitions[263].Conditions!.Finish.Single(x=>x.Kind==StarterStoryConditionKind.SourceEquipment);
Check(cond.SourceId==7000&&cond.Key==2&&cond.Item is {Genre:0,Detail:0,Particular:10015},"263 original7000 nativeSlot2 exact tuple");
Check(catalog.ItemCapabilities.All(x=>!x.CanUse&&!x.CombatStatsAvailable),"equipment-location does not enable use or combat stats");
var nav=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
var map=MobileMapDefinition.Resolve(25,true);var metric=MetricNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),map);
var navs=new Dictionary<uint,MetricNavigation>{{25,metric},{8,MetricNavigation.Load(Path.Combine(root,"server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz"),MobileMapDefinition.Resolve(8,true))}};
string directory=Path.Combine(output,"fresh-world");
BusinessStore Open()=>new(directory,permittedWorlds:Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.All.Append(105).ToHashSet(),freshMobileNavigation:metric,portalNavigations:navs,mobileTaskFlowCatalog:catalog);
string Json(object x)=>JsonSerializer.Serialize(x,BusinessStore.Json);
string originalHistory="";long instance=0;int slot=0;
using(var store=Open())
{
 var cred=PasswordCredentials.Create("temporary-test-only-password");store.State.Accounts.Add("itemtask",new(){Username="itemtask",Salt=cred.Salt,PasswordHash=cred.Hash});store.Save();
 string nonce=AdventureInitialPolicy.Digest("fresh-item-task-recovery");
 uint id=store.CreateAdventurePlayer("itemtask",AdventureInitialPolicy.CreationKey("itemtask",nonce),nonce,AdventureInitialPolicy.RequestDigest("物品任务复验",1011,"male"),"物品任务复验",1011,"male",DateTimeOffset.UtcNow,(_,_)=>()=>{});
 var p=store.State.AdventurePlayers[id];var a=store.State.Gameplay.Actors[id];var caller=new StarterStoryCaller(id,1,"itemtask",100);
 var service=new StarterStoryService(store.State,catalog.Story,nav,_=>null,(next,publish)=>store.CommitStarterStory(next,publish),()=>true,mobileTaskFlow:catalog);
 void At(string key){var n=AdventureNavigation.Npcs.Single(n=>n.Key==key);var r=store.State.MobileMetricRecords[id];var moved=r with{Revision=r.Revision+1,XBits=MobileMetricStorePolicy.Bits((float)n.Position.X),ZBits=MobileMetricStorePolicy.Bits((float)n.Position.Z)};typeof(BusinessStore).GetMethod("CommitMetricRecord",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(store,new object[]{id,moved});}
 void Accepted(Jianxia2.BusinessHost.StarterStory.StarterStoryReply r,string label)=>Check(r.Accepted&&r.Saved,label+":"+r.Code);
 Jianxia2.BusinessHost.StarterStory.StarterStoryReply Finish(int task,string npc)=>service.Finish(caller,npc,task,p.Revision);
 void Fault(Func<Jianxia2.BusinessHost.StarterStory.StarterStoryReply> run,string label){var before=Json(store.State);var disk=File.ReadAllBytes(Path.Combine(directory,"business-world.json"));store.BeforeReplace=()=>throw new IOException("NEW test-only before replacement fault");try{var r=run();Check(!r.Accepted,label+" rejected:"+r.Code);}finally{store.BeforeReplace=null;}Check(before==Json(store.State)&&disk.SequenceEqual(File.ReadAllBytes(Path.Combine(directory,"business-world.json"))),label+" exact memory/disk rollback");}
 Check(p.Tasks.Values.All(x=>x==0)&&p.MobileTaskFlow!.Receipts.Count==0&&p.Inventory.Items.Count==0,"production fresh creation zero tasks history inventory");
 At("yesou");Accepted(service.Accept(caller,"yesou",261,p.Revision),"real accept261");Accepted(Finish(261,"yesou"),"real finish261");Accepted(service.Accept(caller,"yesou",262,p.Revision),"real accept262");At("weapons");
 Fault(()=>Finish(262,"weapons"),"262 finish grant failure");Accepted(Finish(262,"weapons"),"real finish262");
 var item=p.Inventory.Items.Values.Single();instance=item.InstanceId;slot=item.EquipmentSlot;
 Check(item is{Genre:0,Detail:0,Particular:10015,Weight:35,RequiredLevel:1,Name:"侠少护腕"}&&p.Experience==20,"262 original item actual inventory weight35 level1 EXP20");
 Check(p.MobileTaskFlow!.Receipts.Count==4&&p.MobileTaskFlow.Receipts.Last().ItemGrants.Count==1,"real service alone produced original four task receipts");
 Accepted(service.Accept(caller,"weapons",263,p.Revision),"real accept263");Check(!Finish(263,"weapons").Accepted,"263 un-equipped rejected");
 int request=0;Jianxia2.BusinessHost.StarterStory.StarterStoryReply Equip(bool equip)=>service.EquipMobileTask(caller,instance,item.Generation,equip,p.Revision,"new-test-"+(++request));
 Fault(()=>Equip(true),"equipment save failure");Accepted(Equip(true),"real EquipMobileTask equip");Check(p.Inventory.Equipment[slot]==instance,"exact current equipment slot instance");Accepted(Equip(false),"real unequip");Check(!Finish(263,"weapons").Accepted,"263 current unequipped rejects after prior equip");Accepted(Equip(true),"real re-equip");
 Fault(()=>Finish(263,"weapons"),"263 finish EXP cash history failure");Accepted(Finish(263,"weapons"),"real finish263");Check(p.Experience==30&&a.Economy!.Cash==50&&p.MobileTaskFlow.Receipts.Last() is{ExperienceAward:10,CashAward:50,EquipmentProofs.Count:1},"263 atomic EXP10 cash50 source equipment proof");
 string before=Json(store.State);Check(Finish(263,"weapons").Code=="starter_task_completed"&&Json(store.State)==before,"duplicate Finish denied no mutation");originalHistory=Json(p.MobileTaskFlow);BusinessStore.Validate(store.State);
}
using(var store=Open())
{
 var p=store.State.AdventurePlayers.Values.Single();Check(Json(p.MobileTaskFlow!)==originalHistory&&p.Inventory.Equipment[slot]==instance&&p.Experience==30&&store.State.Gameplay.Actors[p.CharacterId].Economy!.Cash==50,"fresh BusinessStore reopen original real history unchanged");
 var service=new StarterStoryService(store.State,catalog.Story,nav,_=>null,(n,publish)=>store.CommitStarterStory(n,publish),()=>true,mobileTaskFlow:catalog);var before=Json(store.State);
 Check(service.Finish(new(p.CharacterId,1,"itemtask",100),"weapons",263,p.Revision).Code=="starter_task_completed"&&before==Json(store.State),"cold duplicate Finish denied no mutation");
}
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,checks,pin="0bc20f8dc69ec9a884c7194096eaa58ce5bdfb32",productionChanges=0,catalog=catalog.Identity,noListeners=true,noOriginalExecutables=true},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("FINALPASS "+checks);
