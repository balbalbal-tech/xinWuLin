using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[1]);if(Directory.Exists(output))throw new Exception("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){try{action();}catch(InvalidDataException){Check(true,label);return;}throw new Exception("accepted:"+label);}
string Json(object x)=>JsonSerializer.Serialize(x,BusinessStore.Json);
T Clone<T>(T x)=>JsonSerializer.Deserialize<T>(Json(x!),BusinessStore.Json)!;
object Symbols(string dll){using var pe=new PEReader(File.OpenRead(dll));var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView));using var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(dll,"pdb")));var reader=provider.GetMetadataReader();if(new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray())!=cv.Guid)throw new Exception("PDB GUID mismatch");int documents=0;foreach(var handle in reader.Documents){var d=reader.GetDocument(handle);var path=reader.GetString(d.Name);if(!File.Exists(path))throw new Exception("PDB source missing:"+path);var hash=reader.GetBlobBytes(d.Hash);if(hash.Length!=32||!hash.SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))))throw new Exception("PDB source checksum:"+path);documents++;}return new{assembly=Path.GetFileName(dll),documents,dllSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(dll))).ToLowerInvariant(),pdbSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.ChangeExtension(dll,"pdb")))).ToLowerInvariant()};}
var symbols=new[]{Symbols(typeof(BusinessStore).Assembly.Location),Symbols(Assembly.GetExecutingAssembly().Location)};
File.WriteAllText(Path.Combine(output,"symbols.json"),JsonSerializer.Serialize(symbols,new JsonSerializerOptions{WriteIndented=true}));
var original=StarterStoryMobileV2Catalog.Load(Path.Combine(root,"server-business/Online/StarterStory/Resources"),2);
Check(original.Identity=="4e7995a5029db3bbea5cd1b47b4b2c851c59f502e205d39bd71cd2a4d1b795f1","shipping catalog identity binds the explicit bundle policy; historical identity causality is verified by SourceBundleGrant");
Check(original.Story.Definitions.Keys.Where(x=>original.Capability(x)=="").Order().SequenceEqual(new[]{261,262,263}),"original enabled tasks unchanged exactly261 262 263");
foreach(int id in new[]{264,265,266,267})Check(original.Capability(id)!="","original future task still denied "+id);
Check(StarterStoryConditionRules.MatchesPlayerSex(1,"male")&&StarterStoryConditionRules.MatchesPlayerSex(2,"female"),"canonical source Sex1 male Sex2 female");
foreach(var gender in new string?[]{null,"","unknown","Male","Female","1","2","男","女","male "," female"})Check(!StarterStoryConditionRules.MatchesPlayerSex(1,gender)&&!StarterStoryConditionRules.MatchesPlayerSex(2,gender),"unknown alias missing gender fail closed:"+(gender??"null"));
Check(!StarterStoryConditionRules.MatchesPlayerSex(1,"female")&&!StarterStoryConditionRules.MatchesPlayerSex(2,"male")&&!StarterStoryConditionRules.MatchesPlayerSex(0,"male")&&!StarterStoryConditionRules.MatchesPlayerSex(3,"female"),"mismatched and invalid source sex denied");
string[] Row(string type,string key,string value="")=>["90001",type,key,value,"","","","","",""];
StarterStoryConditionRules Compile(string[] row){using var doc=JsonDocument.Parse(JsonSerializer.Serialize(new[]{new{cells=row}}));return StarterStoryConditionRules.Compile("90001","",doc.RootElement);}
Check(Compile(Row("TaskID","263","1")).Accept.Single() is{Kind:StarterStoryConditionKind.SpecifiedTaskComplete,Key:263},"TaskID compiles explicit ID not previous");
foreach(var row in new[]{Row("TaskID","263","0"),Row("TaskID","263","2"),Row("TaskID","0","1"),Row("TaskID","1241","1"),Row("TaskID","0263","1"),Row("Sex","0"),Row("Sex","3"),Row("Sex","01"),Row("Mystery","1")})Reject(()=>Compile(row),"malformed unsupported condition rejected:"+string.Join(',',row));
var tail=Row("Sex","1");tail[3]="extra";Reject(()=>Compile(tail),"Sex unexpected argument rejected");tail=Row("TaskID","263","1");tail[4]="extra";Reject(()=>Compile(tail),"TaskID unexpected argument rejected");
var resources=Path.Combine(output,"new-test-config");Directory.CreateDirectory(resources);
foreach(string file in Directory.EnumerateFiles(Path.Combine(root,"server-business/Online/StarterStory/Resources"),"*",SearchOption.AllDirectories)){var dest=Path.Combine(resources,Path.GetRelativePath(Path.Combine(root,"server-business/Online/StarterStory/Resources"),file));Directory.CreateDirectory(Path.GetDirectoryName(dest)!);File.Copy(file,dest);}
var template=original.Story.SourceAdmission!.Tables["main"].Single(x=>x.Id==261).Cells.ToArray();
string[] Main(int id,string accept){var c=template.ToArray();c[0]="NEW TEST condition reuse "+id;c[1]=id.ToString();c[5]=accept;c[6]="";c[7]="241";c[8]="243";return c;}
string[] C(int id,string type,string key,string value=""){var r=Row(type,key,value);r[0]=id.ToString();return r;}
File.WriteAllText(Path.Combine(resources,"task-content-overrides.json"),JsonSerializer.Serialize(new{schemaVersion=1,classification="NEW-reconstruction-content-not-original-GS",tables=new{main=new[]{Main(250,"90001&90002"),Main(251,"90001&90002"),Main(252,"90001&90003"),Main(253,"90004&90002")},condition=new[]{C(90001,"TaskID","261","1"),C(90002,"Sex","1"),C(90003,"Sex","2"),C(90004,"TaskID","250","1")}}}));
var catalog=StarterStoryMobileV2Catalog.Load(resources,2);
Check(new[]{250,251,252,253}.All(x=>catalog.Capability(x)==""),"four NEW tasks share generic conditions through configuration");
var nav=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));var metric=MetricNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileMapDefinition.Resolve(25,true));
var navs=new Dictionary<uint,MetricNavigation>{{25,metric},{8,MetricNavigation.Load(Path.Combine(root,"server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz"),MobileMapDefinition.Resolve(8,true))}};
BusinessStore Open(string path)=>new(path,permittedWorlds:Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.All.Append(105).ToHashSet(),freshMobileNavigation:metric,portalNavigations:navs,mobileTaskFlowCatalog:catalog);
string world=Path.Combine(output,"world");OnlineState completed;string history;
using(var store=Open(world))
{
 var credential=PasswordCredentials.Create("temporary-condition-test-only");store.State.Accounts.Add("condition",new(){Username="condition",Salt=credential.Salt,PasswordHash=credential.Hash});store.Save();string nonce=AdventureInitialPolicy.Digest("fresh-conditions");uint id=store.CreateAdventurePlayer("condition",AdventureInitialPolicy.CreationKey("condition",nonce),nonce,AdventureInitialPolicy.RequestDigest("条件复验",1011,"male"),"条件复验",1011,"male",DateTimeOffset.UtcNow,(_,_)=>()=>{});
 var p=store.State.AdventurePlayers[id];var caller=new StarterStoryCaller(id,1,"condition",1);var service=new StarterStoryService(store.State,catalog.Story,nav,_=>null,(n,publish)=>store.CommitStarterStory(n,publish),()=>true,mobileTaskFlow:catalog);
 var npc=AdventureNavigation.Npcs.Single(x=>x.Key=="yesou");var r=store.State.MobileMetricRecords[id];typeof(BusinessStore).GetMethod("CommitMetricRecord",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(store,new object[]{id,r with{Revision=r.Revision+1,XBits=MobileMetricStorePolicy.Bits((float)npc.Position.X),ZBits=MobileMetricStorePolicy.Bits((float)npc.Position.Z)}});
 Jianxia2.BusinessHost.StarterStory.StarterStoryReply Accept(int task)=>service.Accept(caller,"yesou",task,p.Revision);
 Jianxia2.BusinessHost.StarterStory.StarterStoryReply Finish(int task)=>service.Finish(caller,"yesou",task,p.Revision);
 void Denied(int task,string label){string before=Json(store.State);Check(Accept(task).Code is "starter_prerequisite" or "mobile_task_v2_active_task_exists" && before==Json(store.State),label);}
 void Complete(int task){Check(Accept(task) is{Accepted:true,Saved:true},"real accept "+task);Check(Finish(task) is{Accepted:true,Saved:true},"real finish "+task);}
 Denied(251,"specified261 missing cannot accept251");Check(Accept(261).Accepted,"real accept261");Check(!(bool)typeof(StarterStoryService).GetMethod("MobileV2Conditions",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(service,new object[]{catalog.Story.Definitions[251].Conditions!.Accept,p,store.State.Gameplay.Actors[id],251})!,"condition consumer rejects accepted but unfinished261");Denied(251,"acceptance of261 alone is not completion");Check(Finish(261).Accepted,"real finish261");
 Denied(253,"completed261 does not satisfy explicit250");Denied(252,"canonical male rejects source Sex2");
 // 251 has not completed its previous ID250. It depends on real261 instead.
 Complete(251);Check(!MobileTaskFlowPolicy.Complete(p,250)&&MobileTaskFlowPolicy.Complete(p,251),"specified261 permits251 without previous250");
 Denied(253,"completed previous252 absent and explicit250 still absent");
 Complete(250);Complete(253);Check(!MobileTaskFlowPolicy.Complete(p,252)&&MobileTaskFlowPolicy.Complete(p,253),"specified250 permits253 without previous252");
 Check(p.Experience==40&&p.MobileTaskFlow!.Receipts.Count==8,"four real completions correct rewards and history");
 completed=Clone(store.State);history=Json(p.MobileTaskFlow!);
}
using(var store=Open(world))Check(history==Json(store.State.AdventurePlayers.Values.Single().MobileTaskFlow!),"cold real ordered history unchanged");
void ColdReject(OnlineState bad,string name,string? requiredReason=null){string dir=Path.Combine(output,name);Directory.CreateDirectory(dir);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(bad,BusinessStore.Json);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),bytes);try{using var denied=Open(dir);throw new Exception("cold accepted:"+name);}catch(InvalidDataException e){Check(requiredReason is null||e.Message==requiredReason,name+":"+e.Message);}Check(bytes.SequenceEqual(File.ReadAllBytes(Path.Combine(dir,"business-world.json"))),name+" denied without rewriting save");}
var swapped=Clone(completed);var h=swapped.AdventurePlayers.Values.Single().MobileTaskFlow!;var old=h.Receipts.ToArray();int[] order=[2,3,0,1,4,5,6,7];h.Receipts=order.Select((source,index)=>old[source] with{Sequence=index+1,PlayerRevision=old[index].PlayerRevision,AcceptedMs=old[index].AcceptedMs}).ToList();ColdReject(swapped,"future-completion-cannot-prove-earlier-prerequisite","mobile_task_v2_receipt_prerequisite");
var sexTamper=Clone(completed);sexTamper.AdventurePlayers.Values.Single().Gender="female";ColdReject(sexTamper,"gender-tamper-disagrees-with-creation-identity");
var bitOnly=Clone(completed);var player=bitOnly.AdventurePlayers.Values.Single();player.MobileTaskFlow!.Receipts.RemoveRange(0,2);ColdReject(bitOnly,"completion-bit-without-real-task-history");
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,behaviorAndParserChecks=checks,productionLeaves=4,originalTasks264To267Enabled=false,femaleFreshProfileEnabled=false},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("FINALPASS "+checks);
