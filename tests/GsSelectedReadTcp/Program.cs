using System.Net;using System.Net.Sockets;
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
var creation=GsFreshCreationPolicy.Create("TCP只读",2,"female",10212,AdventureInitialPolicy.FemaleId,2);
string path=Path.Combine(work,"root");
(string Identity,string CharacterId,long Revision,string RootSha256) d;
using(var first=factory.Create(path,position,creation))d=first.Describe();
string credential=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
string digest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(credential))).ToLowerInvariant();
using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(40));
async Task RejectAsync(Func<Task> action,string name){try{await action();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException){Check(true,name);return;}throw new Exception("accepted_"+name);}
foreach(string scenario in new[]{"normal","wrong-opcode","replay","retired","foreign-root"})
{
 using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
 using var client=new TcpClient();var accepted=listener.AcceptTcpClientAsync(timeout.Token);
 await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,timeout.Token);
 using var server=await accepted;listener.Stop();
 var stream=server.GetStream();using var peer=client.GetStream();
 var session=factory.Open(path,creation);using var gate=new GsAuthenticatedReadGate(session,digest);
 // Authentication is real, but local: no credential sent over plaintext TCP.
 var owner=gate.Authenticate(credential,stream);var proof=gate.Select(owner,stream,d.CharacterId,d.RootSha256);
 Reject(()=>new GsSelectedReadFrameRoute(peer,gate,proof),"reject_other_stream_before_claim");
 using var route=new GsSelectedReadFrameRoute(stream,gate,proof);
 Reject(()=>new GsSelectedReadFrameRoute(stream,gate,proof),"one_reader_owner_per_stream");
 NewGsPrerequisiteReadRequest Req(long id,int task=265)=>new(1,NewGsPrerequisiteReadProtocol.Mode,d.Identity,id,d.CharacterId,0,d.RootSha256,task);
 var running=route.ProcessNextAsync(timeout.Token);
 await RejectAsync(async()=>{await route.ProcessNextAsync(timeout.Token);},"concurrent_reader_rejected");
 if(scenario=="retired")gate.Authenticate(credential,stream);
 var request=scenario=="foreign-root"?Req(1) with{CharacterId=new string('f',32)}:Req(1);
 await FrameCodec.WriteAsync(peer,scenario=="wrong-opcode"?(ushort)63134:NewGsReadTransport.Request,NewGsPrerequisiteReadProtocol.Encode(request),timeout.Token);
 if(scenario is "normal" or "replay")
 {
  Check(await running,"tcp_query_processed");
  var packet=await FrameCodec.ReadAsync(peer,timeout.Token);Check(packet?.Opcode==NewGsReadTransport.Reply,"tcp_reply_opcode");
  var reply=NewGsPrerequisiteReadProtocol.DecodeReply(packet!.Payload);
  Check(reply.CharacterId==d.CharacterId&&reply.RootSha256==d.RootSha256&&reply.SourceSex==2&&!reply.ExecutionEnabled&&!reply.CanAccept&&!reply.CanFinish,"tcp_actual_root_no_task_grant");
  if(scenario=="normal")
  {
   for(int task=261;task<=264;task++)
   {
    running=route.ProcessNextAsync(timeout.Token);
    await FrameCodec.WriteAsync(peer,NewGsReadTransport.Request,NewGsPrerequisiteReadProtocol.Encode(Req(task,task)),timeout.Token);
    Check(await running,"next_query_same_reader");packet=await FrameCodec.ReadAsync(peer,timeout.Token);
    Check(NewGsPrerequisiteReadProtocol.DecodeReply(packet!.Payload).TaskId==task,"all_prerequisite_tasks_over_tcp");
   }
   running=route.ProcessNextAsync(timeout.Token);client.Client.Shutdown(SocketShutdown.Send);Check(!await running,"tcp_eof_releases_root");
  }
  else
  {
   running=route.ProcessNextAsync(timeout.Token);await FrameCodec.WriteAsync(peer,NewGsReadTransport.Request,NewGsPrerequisiteReadProtocol.Encode(Req(1)),timeout.Token);
   await RejectAsync(async()=>{await running;},"replayed_request_closes_route");
  }
 }
 else await RejectAsync(async()=>{await running;},"invalid_or_retired_frame_closes_route_"+scenario);
 Reject(()=>session.Describe(),"route_closes_actual_store_session");
 using var cold=factory.Open(path,creation);Check(cold.Describe()==d,"cold_root_unchanged_"+scenario);
}
Console.WriteLine($"GS_SELECTED_READ_TCP {checks} PASS; real loopback frames and authenticated local selection; no credential over wire, default registration or task execution");
