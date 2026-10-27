using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31Combat.Persistence;
var w=Path.GetFullPath(args[0]);var output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);
var assets=Path.Combine(w,"new-world-quest1201-host-20261026/build/client");
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(w,"experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(assets,"assets/maps"),NewConfiguredWorldNavigationUseParser.Parse("NEW-map168-map170-point-agent-isolated-test-v1"));
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(w,"semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json"));
var npc=NewConfiguredNpcSourceCatalog.Load(Path.Combine(w,"population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz"));
var originals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
var travel=new NewConfiguredWorldTravel(catalog,originals,true);int assertions=0;var results=new List<object>();
void Check(bool b){assertions++;if(!b)throw new Exception("assertion "+assertions);}
NewConfiguredAll31WorldSave Open(string path)=>new(path,catalog,1,Path.Combine(w,"new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json"),Path.Combine(w,"new-world-all31-combat-registry-20261026/config/registry.v1.json"),population.IdentitySha256,npc.IdentitySha256);
foreach(bool resume in new[]{false,true})
foreach(var point in Enum.GetValues<QuestStoreFaultPoint>())
{
 string path=Path.Combine(output,(resume?"Resume-":"Genesis-")+point.ToString());long oldEpoch;bool emittedAfter=false;var seen=new List<ushort>();
 using(var save=Open(path))using(var stop=new CancellationTokenSource(TimeSpan.FromSeconds(20)))
 {
  var host=NewConfiguredWorldHost.RunAsync(19189,catalog,population,travel,save,stop.Token,npc);
  using var client=new TcpClient();await client.ConnectAsync("127.0.0.1",19189,stop.Token);using var stream=client.GetStream();
  await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","fault-test",catalog.IdentitySha256,File.ReadAllText(Path.Combine(path,NewConfiguredAll31WorldSave.TokenFile)).Trim(),npc.IdentitySha256,save.Policy.Sha256,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId),stop.Token);
  NewConfiguredWorldPosition? current=null;
  while(true){var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("early EOF");if(packet.Opcode==NewConfiguredWorldContract.JoinResult){var j=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(packet.Payload,NewConfiguredWorldContract.Json)!;Check(j.Accepted);current=j.Position;}
   if(packet.Opcode==NewConfiguredWorldContract.Roster){var r=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(packet.Payload,NewConfiguredWorldContract.Json)!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(r.MapEpoch,r.Page),stop.Token);}
   if(packet.Opcode==NewConfiguredWorldContract.State)break;
  }
  if(resume){
   foreach(uint map in new uint[]{2,1}){
    await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(current!.MapEpoch,current.Revision,$"NEW-guide:{current.ClientMapId}:{map}"),stop.Token);
    bool health=false;
    while(true){var packet=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("setup EOF");
     if(packet.Opcode==NewConfiguredWorldContract.Roster){var r=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(packet.Payload,NewConfiguredWorldContract.Json)!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(r.MapEpoch,r.Page),stop.Token);}
     if(packet.Opcode==NewConfiguredAll31CombatProtocol.HealthPage){var h=JsonSerializer.Deserialize<NewConfiguredAll31HealthPage>(packet.Payload,NewConfiguredWorldContract.Json)!;health=h.MapId==map&&h.Page==h.Pages-1;}
     if(packet.Opcode==NewConfiguredWorldContract.State){current=JsonSerializer.Deserialize<NewConfiguredWorldState>(packet.Payload,NewConfiguredWorldContract.Json)!.Position;if(health&&current.ClientMapId==map)break;}
    }
   }
  }
  oldEpoch=current!.MapEpoch;var injector=new Inject(point);
  // Test-only reflection selects the real store's existing disk fault hook; no production endpoint or fake journal.
  typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(save.Aggregate,injector);
  await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(current.MapEpoch,current.Revision,"NEW-guide:1:2"),stop.Token);
  while(true){var packet=await FrameCodec.ReadAsync(stream,stop.Token);if(packet is null)break;seen.Add(packet.Opcode);
   if(packet.Opcode==NewConfiguredWorldContract.State){var s=JsonSerializer.Deserialize<NewConfiguredWorldState>(packet.Payload,NewConfiguredWorldContract.Json)!;if(s.Position.ClientMapId==2)emittedAfter=true;}
   if(packet.Opcode==NewConfiguredWorldContract.Roster){var r=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(packet.Payload,NewConfiguredWorldContract.Json)!;if(r.MapEpoch>oldEpoch)emittedAfter=true;}
   if(packet.Opcode==NewConfiguredAll31CombatProtocol.HealthPage){var h=JsonSerializer.Deserialize<NewConfiguredAll31HealthPage>(packet.Payload,NewConfiguredWorldContract.Json)!;if(h.MapId==2)emittedAfter=true;}
  }
  await host;Check(injector.Hits==1);Check(!emittedAfter);Check(save.IsFaulted);
 }
 using(var recovered=Open(path)){
  var snapshot=recovered.Aggregate.Read();bool after=point is QuestStoreFaultPoint.AfterCommitPublish or QuestStoreFaultPoint.AfterCommitDirectorySync;
  Check(snapshot.Position.MapId==(after?2:1));Check(snapshot.Maps.ContainsKey(2)==(resume||after));Check(snapshot.Position.MapEpoch==(after?oldEpoch+1:oldEpoch));
  results.Add(new{entryKind=resume?"Resume":"Genesis",point=point.ToString(),noTargetFrames=!emittedAfter,actualRecoveredMap=snapshot.Position.MapId,actualRecoveredMapEpoch=snapshot.Position.MapEpoch,retainedPartitions=snapshot.Maps.Count,receivedOpcodes=seen});
 }
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",assertions,tests=results,realHostServe=true,realDiskFaultHooks=true,testOnlyReflection=true,engine=false,port=19189}));
sealed class Inject(QuestStoreFaultPoint target):IQuestStoreFaultInjector{public int Hits;public void Hit(QuestStoreFaultPoint p){if(p==target){Hits++;throw new IOException("injected actual travel disk boundary");}}}
