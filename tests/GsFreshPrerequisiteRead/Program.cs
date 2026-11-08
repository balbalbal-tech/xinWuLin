using System.Text;using System.Text.Json;using System.Text.Json.Nodes;using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.BusinessHost.Adventure;
using XinWuLin.All31ManualLevel.Persistence;using XinWuLin.All31SourceMonsters;using XinWuLin.NewQuest1201;using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
using Jianxia2.BusinessHost.StarterStory;using Jianxia2.Shared;
string repo=Path.GetFullPath(args[0]),work=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]),config=Path.Combine(repo,"config/new-configured-world");if(Directory.Exists(work))throw new Exception("fresh_test_directory");Directory.CreateDirectory(work);
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}void Reject(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException or JsonException){Check(true,n);return;}throw new Exception("accepted_"+n);}
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var normal=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var raw=File.ReadAllBytes(Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json"));var reviewed=G.Deployment.Load(raw,G.Policy.HashText(Encoding.UTF8.GetString(raw)),G.ReviewedGuide1267Admission.RegistryIdentity);
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repo,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var position=NewConfiguredQuest1201Save.Stored(catalog.Entry(25));
var main=File.ReadAllBytes(Path.Combine(repo,"server-business/ModernLua/data/player-events/gtask/gtask_main.txt"));var conditions=File.ReadAllBytes(Path.Combine(repo,"server-business/ModernLua/data/player-events/gtask/gtask_condition.txt"));
foreach(string gender in new[]{"male","female"})
{
 var c=GsFreshCreationPolicy.Create("只读新角色",3,gender,gender=="male"?1011u:10212u,gender=="male"?AdventureInitialPolicy.Id:AdventureInitialPolicy.FemaleId,gender=="male"?1:2);string path=Path.Combine(work,gender);
 using(var created=FreshCombatQuestStore.CreateGsFreshBootstrap(path,policy,position,registry,normal,reviewed,c))Check(created.Read().StoreRevision==0,"real_fresh_genesis_"+gender);
 using var store=FreshCombatQuestStore.OpenGsFreshBootstrap(path,policy,registry,normal,reviewed,c);byte[] before=store.ReadCommittedBytes();var root=store.Read();var service=new GsFreshPrerequisiteReadService(store,main,conditions);
 foreach(int task in Enumerable.Range(261,5))
 {
  var request=new NewGsPrerequisiteReadRequest(1,NewGsPrerequisiteReadProtocol.Mode,service.Identity,task,root.CharacterId,0,root.AggregateSha256,task);var encoded=NewGsPrerequisiteReadProtocol.Encode(request);var wire=service.Query(encoded);var reply=NewGsPrerequisiteReadProtocol.DecodeReply(wire);
  Check(reply.RequestId==task&&reply.TaskId==task&&reply.CharacterId==root.CharacterId&&reply.RootSha256==root.AggregateSha256,"real_root_reply_binding_"+gender+task);
  Check(reply.Admission=="disabled"&&!reply.CanAccept&&!reply.CanFinish&&!reply.ExecutionEnabled,"never_grants_task_"+gender+task);
  int needed=task==264?1:task==265?2:0;Check(reply.SourceSex==c.SourceSex&&reply.RequiredSourceSex==needed&&reply.SexMatches==(needed==0||needed==c.SourceSex),"source_sex_from_store_not_request_"+gender+task);
  Check(reply.PrerequisiteTaskId==(task>=264?263:0)&&reply.PrerequisiteStatus==(task>=264?"known-incomplete":"not-evaluated"),"real_bitmap263_known_incomplete_"+gender+task);
  Check(service.Query(encoded).SequenceEqual(wire),"read_replay_identical_no_mutation_"+gender+task);
  Reject(()=>NewGsPrerequisiteReadProtocol.Encode(reply with{CanAccept=true}),"cannot_encode_accept_grant");Reject(()=>NewGsPrerequisiteReadProtocol.Encode(reply with{CanFinish=true}),"cannot_encode_finish_grant");
 }
 var r=new NewGsPrerequisiteReadRequest(1,NewGsPrerequisiteReadProtocol.Mode,service.Identity,1,root.CharacterId,0,root.AggregateSha256,264);
 foreach(var changed in new[]{r with{CharacterId=new('a',32)},r with{RootSha256=new('b',64)},r with{Identity=new('c',64)}})Reject(()=>service.Query(NewGsPrerequisiteReadProtocol.Encode(changed)),"different_actual_root_identity");
 foreach(var changed in new[]{r with{RootRevision=1},r with{TaskId=266},r with{TaskId=1267},r with{RequestId=0},r with{Mode="NEW-combined-owned-claim-movement-v2"},r with{CharacterId=new('a',64)}})Reject(()=>NewGsPrerequisiteReadProtocol.Encode(changed),"strict_request_scope");
 string text=Encoding.UTF8.GetString(NewGsPrerequisiteReadProtocol.Encode(r));foreach(string bad in new[]{text+" ",text.Insert(1,"\"SourceSex\":1,"),text.Insert(1,"\"Completed\":true,"),text.Insert(1,"\"TaskId\":264,"),text.Replace("\"Version\":1,","")})Reject(()=>service.Query(Encoding.UTF8.GetBytes(bad)),"reject_client_qualifications_or_alias_payload");
 Reject(()=>NewGsPrerequisiteReadProtocol.DecodeRequest(new byte[4097]),"bounded_request");Reject(()=>NewGsPrerequisiteReadProtocol.DecodeReply(new byte[4097]),"bounded_reply");
 var badSource=(byte[])conditions.Clone();badSource[0]^=1;Reject(()=>new GsFreshPrerequisiteReadService(store,main,badSource),"source_pin_before_query");
 Check(store.ReadCommittedBytes().SequenceEqual(before)&&store.Read().StoreRevision==0,"all_queries_leave_root_unchanged_"+gender);Reject(()=>store.BindAuthenticatedOwner(root.CharacterId),"read_query_does_not_open_runtime_capability_"+gender);
}
var oldCreation=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("旧根",3);using(var old=FreshCombatQuestStore.CreateCombinedGuideEquipment(Path.Combine(work,"old16"),policy,position,registry,normal,reviewed,oldCreation))Reject(()=>new GsFreshPrerequisiteReadService(old,main,conditions),"schema16_cannot_be_read_as_gs");
Check(GsTaskCompletionBitmap.Observe(263,new Dictionary<int,long>()).Completed is null,"missing_bitmap_is_unknown_not_incomplete");
Console.WriteLine($"GS_PREREQUISITE_READ {checks} PASS; actual cold roots and strict codecs, no auth/TCP/runtime admission");
