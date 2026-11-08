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

var factory=new GsFreshReadSessionFactory(policy,registry,normal,reviewed,main,conditions);
var corrupted=(byte[])main.Clone();corrupted[0]^=1;
Reject(()=>new GsFreshReadSessionFactory(policy,registry,normal,reviewed,corrupted,conditions),"bad_source_rejected_before_creation");
// Mutating caller-owned bytes cannot alter a constructed factory.
main[0]^=1;conditions[0]^=1;
foreach(string gender in new[]{"male","female"})
{
 var creation=GsFreshCreationPolicy.Create("会话新角色",3,gender,gender=="male"?1011u:10212u,gender=="male"?AdventureInitialPolicy.Id:AdventureInitialPolicy.FemaleId,gender=="male"?1:2);
 string path=Path.Combine(work,gender);
 Reject(()=>factory.Open(path,creation),"missing_open_rejected");Check(!Directory.Exists(path),"open_never_creates");
 Reject(()=>factory.Create("relative",position,creation),"relative_create_rejected");
 var session=factory.Create(path,position,creation);var d=session.Describe();
 var request=new NewGsPrerequisiteReadRequest(1,NewGsPrerequisiteReadProtocol.Mode,d.Identity,1,d.CharacterId,d.Revision,d.RootSha256,264);
 byte[] wire=NewGsPrerequisiteReadProtocol.Encode(request),reply=session.Query(wire);
 Check(NewGsPrerequisiteReadProtocol.DecodeReply(reply).SourceSex==creation.SourceSex,"created_session_actual_sex");
 Reject(()=>factory.Create(path,position,creation),"create_never_overwrites");
 Reject(()=>factory.Open(path,creation),"exclusive_store_session");
 session.Dispose();session.Dispose();
 Reject(()=>session.Describe(),"closed_descriptor_rejected");Reject(()=>session.Query(wire),"closed_read_revoked");
 using(var reopened=factory.Open(path,creation))
 {Check(reopened.Describe()==d,"cold_identity_unchanged");Check(reopened.Query(wire).SequenceEqual(reply),"cold_query_identical");
 var other=request with {CharacterId=new string('f',32)};Reject(()=>reopened.Query(NewGsPrerequisiteReadProtocol.Encode(other)),"foreign_root_request_rejected");}
 var wrong=GsFreshCreationPolicy.Create("会话新角色",3,gender=="male"?"female":"male",gender=="male"?10212u:1011u,gender=="male"?AdventureInitialPolicy.FemaleId:AdventureInitialPolicy.Id,gender=="male"?2:1);
 Reject(()=>factory.Open(path,wrong),"wrong_creation_identity_rejected");
 using var after=factory.Open(path,creation);Check(after.Describe()==d,"failed_open_does_not_poison_lease_or_root");
}
Console.WriteLine($"GS_FRESH_READ_SESSION {checks} PASS; no authentication, runtime owner, task admission or reward");
