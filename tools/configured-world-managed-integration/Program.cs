using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;

if(args.Length!=4)throw new ArgumentException("Expected: repository-root output-directory maps-directory temporary-save-root");
string root=Path.GetFullPath(args[0]);
string output=Path.GetFullPath(args[1]);Directory.CreateDirectory(Path.Combine(output,"results"));
string runRoot=Path.GetFullPath(args[3]);Directory.CreateDirectory(runRoot);
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(root,"config/configured-world/maps.v1.json"),Path.GetFullPath(args[2]));
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(root,"config/new-configured-world/population.packed.v1.json"));
var originals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1)).ToArray();
var travel=new NewConfiguredWorldTravel(catalog,originals,true);
int checks=0,guideEdges=0,directEdges=0,populationRetirements=0,rosterFrames=0,rosterEntities=0,staleDrains=0,movementMaps=0,movementPoseSamples=0;var visited=new HashSet<uint>();
void Check(bool ok,string name){if(!ok)throw new Exception("CHECK_FAILED:"+name);checks++;}
void Reject(Action action,string name){try{action();}catch(Exception){checks++;return;}throw new Exception("NOT_REJECTED:"+name);}
var hostMethod=typeof(NewConfiguredWorldHost).GetMethod("Serve",BindingFlags.NonPublic|BindingFlags.Static)??throw new Exception("actual_host_serve_missing");
Check(catalog.PlayableMaps.Count==29&&travel.Portals.Count(p=>p.Available&&!p.Portal.Key.StartsWith("NEW-guide:"))==37,"actual_input_coverage");

async Task<Session> Start(string label,NewConfiguredWorldPosition initial,bool wrongAccess=false)
{
    string dir=Path.Combine(runRoot,label);
    using(var seed=new NewConfiguredWorldSave(dir,catalog,initial.ClientMapId)){seed.Commit(initial);}
    var statePath=Path.Combine(dir,NewConfiguredWorldSave.StateFile);
    var seeded=JsonSerializer.Deserialize<NewConfiguredWorldSavedCharacter>(File.ReadAllBytes(statePath),NewConfiguredWorldContract.Json)!;
    seeded=seeded with{Name="managed-regression-owner",Inventory=new(){["managed-test-item"]=7,["retained-test-counter"]=123}};
    File.WriteAllBytes(statePath,JsonSerializer.SerializeToUtf8Bytes(seeded,NewConfiguredWorldContract.Json));
    var save=new NewConfiguredWorldSave(dir,catalog,initial.ClientMapId);var endpoints=MemoryDuplex.Pair();var stop=new CancellationTokenSource(TimeSpan.FromMinutes(5));
    var task=(Task)hostMethod.Invoke(null,new object[]{endpoints.Server,catalog,population,travel,save,stop.Token})!;
    var session=new Session(endpoints.Client,endpoints.Server,save,stop,task,dir);
    await session.Send(NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","ignored",catalog.IdentitySha256,wrongAccess?new string('0',64):save.AccessToken));
    var join=Session.Decode<NewConfiguredWorldJoinResult>(await session.Read(NewConfiguredWorldContract.JoinResult));
    if(wrongAccess){Check(!join.Accepted&&save.Position==initial,"unauthorized_join_preserves_position");await task.WaitAsync(TimeSpan.FromSeconds(5));return session;}
    Check(join.Accepted&&join.Position is not null,"join_accepted");session.Current=join.Position!;
    Check(session.Current.MapEpoch==initial.MapEpoch+1&&session.Current.Revision==initial.Revision+1,"join_epoch_revoked");
    await DrainRoster(session,session.Current.ClientMapId,session.Current.MapEpoch);return session;
}
async Task DrainRoster(Session s,uint expectedMap,long epoch)
{
    int next=0,total=-1;var ids=new HashSet<uint>();var keys=new HashSet<string>(StringComparer.Ordinal);int count=0;
    while(total<0||next<total)
    {
        var page=Session.Decode<NewConfiguredWorldRosterPage>(await s.Read(NewConfiguredWorldContract.Roster));
        Check(page.MapEpoch==epoch&&page.Page==next&&(total<0||page.Pages==total),"roster_epoch_page");
        total=page.Pages;Check(page.Entities.Length<=24&&page.Portals.Length<=24,"roster_bounded");
        if(next==0)Check(page.PopulationSha256==population.IdentitySha256&&page.PlayableMapIds.ToHashSet().SetEquals(catalog.PlayableMaps.Select(m=>m.ClientMapId)),"roster_catalog_identity");
        else Check(page.PopulationSha256==""&&page.PlayableMapIds.Length==0,"roster_no_repeated_prefix");
        foreach(var e in page.Entities)Check(e.Entity.ClientMapId==expectedMap&&ids.Add(e.Entity.EntityId)&&e.Generation>=1,"entity_owned_once");
        foreach(var p in page.Portals)Check(p.Portal.SourceClientMapId==expectedMap&&keys.Add(p.Portal.Key),"portal_owned_once");
        count+=page.Entities.Length;rosterFrames++;rosterEntities+=page.Entities.Length;
        await s.Send(NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(epoch,next));next++;
    }
    var ready=Session.Decode<NewConfiguredWorldState>(await s.Read(NewConfiguredWorldContract.State));s.Current=ready.Position;
    Check(s.Current.MapEpoch==epoch&&s.Current.ClientMapId==expectedMap,"ready_scope");
    Check(count==population.GetMap(expectedMap).Count&&keys.Count==travel.ForMap(expectedMap).Count,"complete_current_map_roster");
    visited.Add(expectedMap);
}
void Inventory(Session s)
{
    var durable=JsonSerializer.Deserialize<NewConfiguredWorldSavedCharacter>(File.ReadAllBytes(Path.Combine(s.Directory,NewConfiguredWorldSave.StateFile)),NewConfiguredWorldContract.Json)!;
    Check(durable.Name=="managed-regression-owner"&&durable.Inventory.Count==2&&durable.Inventory["managed-test-item"]==7&&durable.Inventory["retained-test-counter"]==123,"whole_inventory_name_preserved");
    Check(durable.Position==s.Current&&s.Save.Position==s.Current,"durable_position_published");
}
async Task Travel(Session s,NewConfiguredPortal portal,bool queuedStale=false)
{
    var before=s.Current;var old=s.ActivePopulation();
    Check(old.ClientMapId==before.ClientMapId&&old.MapEpoch==before.MapEpoch&&!old.IsClosed,"old_population_owned");
    var monster=old.Snapshot().Entities.FirstOrDefault(e=>e.Entity.IsMonster&&e.Entity.Respawn);
    if(monster is not null)Check(old.TryMarkDead(before.MapEpoch,monster.Entity.EntityId,monster.Generation),"old_owner_death_pending_respawn");
    await s.Send(NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(before.MapEpoch,before.Revision,portal.Key));
    if(queuedStale){await s.Send(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(before.MapEpoch,before.Revision,before.X,before.Z));staleDrains++;}
    var loading=Session.Decode<NewConfiguredWorldState>(await s.Read(NewConfiguredWorldContract.State));s.Current=loading.Position;
    Check(s.Current.ClientMapId==portal.TargetClientMapId&&s.Current.RuntimeMapId==NewConfiguredWorldContract.RuntimeMapId(portal.TargetClientMapId)&&s.Current.MapEpoch==before.MapEpoch+1&&s.Current.Revision==before.Revision+1,"travel_destination_epoch");
    Check(s.Current.X==portal.TargetX&&s.Current.Z==portal.TargetZ&&catalog.Contains(s.Current.ClientMapId,s.Current.X,s.Current.Z),"server_validated_arrival");
    await DrainRoster(s,portal.TargetClientMapId,before.MapEpoch+1);
    Check(old.IsClosed&&old.Count==0&&old.Tick(before.MapEpoch)==0,"old_population_retired_respawn_cancelled");
    Reject(()=>old.Snapshot(),"old_population_snapshot");
    if(monster is not null)Check(!old.TryMarkDead(before.MapEpoch,monster.Entity.EntityId,monster.Generation),"old_entity_callbacks_revoked");
    var current=s.ActivePopulation();Check(!ReferenceEquals(old,current)&&!current.IsClosed&&current.MapEpoch==s.Current.MapEpoch,"new_population_owner");
    populationRetirements++;Inventory(s);
}
async Task Rejected(Session s,ushort opcode,object request,string expected)
{
    var before=s.Current;string saved=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(s.Directory,NewConfiguredWorldSave.StateFile))));var actors=s.ActivePopulation();
    await s.Send(opcode,request);var rejected=Session.Decode<NewConfiguredWorldRejected>(await s.Read(NewConfiguredWorldContract.Rejected));
    Check(rejected.Code.Contains(expected,StringComparison.Ordinal),"expected_rejection");
    var state=Session.Decode<NewConfiguredWorldState>(await s.Read(NewConfiguredWorldContract.State));s.Current=state.Position;
    Check(s.Current==before&&s.Save.Position==before&&ReferenceEquals(actors,s.ActivePopulation())&&!actors.IsClosed,"failure_keeps_position_population");
    Check(saved==Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(s.Directory,NewConfiguredWorldSave.StateFile)))),"failure_keeps_save_bytes");
}

// One real host session traverses every directed guide edge using an Euler circuit, never a direct state reassignment.
var nodes=catalog.PlayableMaps.Select(m=>m.ClientMapId).ToArray();var adjacency=nodes.ToDictionary(n=>n,n=>new Stack<uint>(nodes.Where(t=>t!=n).Reverse()));
var stack=new Stack<uint>();var reverseTour=new List<uint>();stack.Push(25);
while(stack.Count>0){uint top=stack.Peek();if(adjacency[top].TryPop(out uint next))stack.Push(next);else reverseTour.Add(stack.Pop());}
reverseTour.Reverse();Check(reverseTour.Count==813,"euler_circuit_812_edges");
await using(var s=await Start("guide-tour",catalog.Entry(25)))
{
    var scope=s.Current;
    await Rejected(s,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(scope.MapEpoch-1,scope.Revision,scope.X,scope.Z),"stale_scope");
    await Rejected(s,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(scope.MapEpoch,scope.Revision,99999,99999),"no_path");
    await Rejected(s,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(scope.MapEpoch,scope.Revision,"forged"),"portal_unavailable");
    for(int i=1;i<reverseTour.Count;i++)
    {
        Check(s.Current.ClientMapId==reverseTour[i-1],"tour_continuity");
        var portal=travel.ForMap(s.Current.ClientMapId).Single(p=>p.Portal.Key==$"NEW-guide:{s.Current.ClientMapId}:{reverseTour[i]}").Portal;
        await Travel(s,portal,queuedStale:i<=29);guideEdges++;
        if(i%100==0)Console.WriteLine($"guide_edges={i}");
    }
    scope=s.Current;
    await Rejected(s,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(scope.MapEpoch-1,scope.Revision-1,scope.X,scope.Z),"stale_scope");
    await Rejected(s,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(scope.MapEpoch-1,scope.Revision-1,"NEW-guide:25:8"),"stale_scope");
    Inventory(s);
}
foreach(var p in travel.Portals.Where(p=>p.Available&&!p.Portal.Key.StartsWith("NEW-guide:")).Select(p=>p.Portal))
{
    var initial=catalog.Entry(p.SourceClientMapId) with{X=p.X,Z=p.Z};
    await using var s=await Start("direct-"+p.SpawnId,initial);
    await Travel(s,p,queuedStale:directEdges==0);directEdges++;
}
// Valid movement is processed by the actual host loop, not by a duplicate route implementation.
foreach(var map in catalog.PlayableMaps)
{
    await using var moving=await Start("movement-"+map.ClientMapId,catalog.Entry(map.ClientMapId));
    var before=moving.Current;double tx=0,tz=0;bool found=false;
    foreach(var offset in new[]{(2d,0d),(-2d,0d),(0d,2d),(0d,-2d),(.25,0d),(-.25,0d),(0d,.25),(0d,-.25)})
    {
        tx=(float)(before.X+offset.Item1);tz=(float)(before.Z+offset.Item2);
        if(catalog.ContainsSegment(before.ClientMapId,before.X,before.Z,tx,tz)&&catalog.FindPath(before.ClientMapId,before.X,before.Z,tx,tz) is not null){found=true;break;}
    }
    Check(found,"movement_test_has_native_segment");
    await moving.Send(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(before.MapEpoch,before.Revision,tx,tz));
    var accepted=Session.Decode<NewConfiguredWorldState>(await moving.Read(NewConfiguredWorldContract.State)).Position;
    Check(accepted.MapEpoch==before.MapEpoch&&accepted.Revision==before.Revision+1&&accepted.X==before.X&&accepted.Z==before.Z,"movement_command_admitted_before_pose");
    var prior=accepted;
    for(int sample=0;sample<100;sample++)
    {
        var pose=Session.Decode<NewConfiguredWorldState>(await moving.Read(NewConfiguredWorldContract.State)).Position;
        double dx=pose.X-prior.X,dz=pose.Z-prior.Z;
        Check(pose.MapEpoch==before.MapEpoch&&pose.Revision==accepted.Revision&&pose.ClientMapId==before.ClientMapId,"movement_keeps_scope");
        Check(Math.Sqrt(dx*dx+dz*dz)<=NewConfiguredWorldContract.Speed*.25+.000001&&catalog.ContainsSegment(pose.ClientMapId,prior.X,prior.Z,pose.X,pose.Z),"movement_bounded_native_segment");
        moving.Current=pose;prior=pose;movementPoseSamples++;
        if(pose.X==tx&&pose.Z==tz)break;
    }
    Check(moving.Current.X==tx&&moving.Current.Z==tz,"movement_reaches_authoritative_route_endpoint");Inventory(moving);
    await Rejected(moving,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(before.MapEpoch,before.Revision,before.X,before.Z),"stale_scope");
    movementMaps++;
}
// Reconnect the actual saved owner; old epoch is revoked and inventory is retained.
string reconnectDir=Path.Combine(runRoot,"reconnect");NewConfiguredWorldPosition priorPosition;
await using(var first=await Start("reconnect",catalog.Entry(25))){priorPosition=first.Current;Inventory(first);}
{
    var save=new NewConfiguredWorldSave(reconnectDir,catalog,25);var ends=MemoryDuplex.Pair();var cancel=new CancellationTokenSource(TimeSpan.FromMinutes(1));
    var task=(Task)hostMethod.Invoke(null,new object[]{ends.Server,catalog,population,travel,save,cancel.Token})!;
    await using var resumed=new Session(ends.Client,ends.Server,save,cancel,task,reconnectDir);
    await resumed.Send(NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","ignored",catalog.IdentitySha256,save.AccessToken));
    var join=Session.Decode<NewConfiguredWorldJoinResult>(await resumed.Read(NewConfiguredWorldContract.JoinResult));resumed.Current=join.Position!;
    Check(resumed.Current.MapEpoch==priorPosition.MapEpoch+1&&resumed.Current.Revision==priorPosition.Revision+1,"reconnect_revokes_prior_epoch");
    await DrainRoster(resumed,25,resumed.Current.MapEpoch);Inventory(resumed);
    await Rejected(resumed,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(priorPosition.MapEpoch,priorPosition.Revision,priorPosition.X,priorPosition.Z),"stale_scope");
}
// Definite filesystem replacement failure: only this newly-created fixture is disturbed.
// A destination directory makes File.Move fail, so the production save latch must prohibit retries.
{
    var failing=await Start("io-failure",catalog.Entry(25));var before=failing.Current;var old=failing.ActivePopulation();
    string destination=Path.Combine(failing.Directory,NewConfiguredWorldSave.StateFile),backup=destination+".owned-test-backup";
    byte[] beforeBytes=File.ReadAllBytes(destination);File.Move(destination,backup);Directory.CreateDirectory(destination);
    await failing.Send(NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(before.MapEpoch,before.Revision,"NEW-guide:25:8"));
    bool fault=false;try{await failing.Host.WaitAsync(TimeSpan.FromSeconds(5));}catch(IOException){fault=true;}
    Check(fault&&failing.Save.IsFaulted&&failing.Save.Position==before,"io_failure_latches_without_position_change");
    Check(old.IsClosed&&old.Count==0,"io_failure_retires_population");
    Check(Directory.Exists(destination)&&File.ReadAllBytes(backup).SequenceEqual(beforeBytes),"io_failure_no_finally_overwrite");
    Reject(()=>failing.Save.Commit(before),"faulted_store_retry");
    failing.Stop.Cancel();failing.Client.Dispose();failing.Server.Dispose();failing.Save.Dispose();failing.Stop.Dispose();
    Directory.Delete(destination);File.Move(backup,destination);
    using var cold=new NewConfiguredWorldSave(failing.Directory,catalog,25);Check(cold.Position==before&&!cold.IsFaulted,"io_failure_cold_reload_authority");
}
// Original retained routes are also audited for reachability from/to the configured guide entry.
var connectivity=travel.Portals.Where(p=>p.Available&&!p.Portal.Key.StartsWith("NEW-guide:")).Select(status=>
{
    var p=status.Portal;var source=catalog.Entry(p.SourceClientMapId);var target=catalog.Entry(p.TargetClientMapId);
    return new{p.Key,p.SourceClientMapId,p.TargetClientMapId,sourceGuideToPortalHasBoundedPath=catalog.FindPath(source.ClientMapId,source.X,source.Z,p.X,p.Z) is not null,arrivalToTargetGuideHasBoundedPath=catalog.FindPath(target.ClientMapId,p.TargetX,p.TargetZ,target.X,target.Z) is not null};
}).ToArray();
File.WriteAllText(Path.Combine(output,"results","retained-route-connectivity.json"),JsonSerializer.Serialize(connectivity,new JsonSerializerOptions{WriteIndented=true}));
// Auth refusal exercises actual host admission without creating a selection or advancing its save epoch.
await using(var s=await Start("bad-auth",catalog.Entry(25),wrongAccess:true)){}
// Lifecycle time advancement is tested on actual population owners with a deterministic managed TimeProvider.
var fake=new FakeTime();var aliveMap=catalog.PlayableMaps.First(m=>population.GetMap(m.ClientMapId).Any(e=>e.IsMonster&&e.Respawn));
using(var active=NewConfiguredPopulationSession.Create(population,aliveMap.ClientMapId,900,fake))
{
    var e=active.Snapshot().Entities.First(e=>e.Entity.IsMonster&&e.Entity.Respawn);Check(active.TryMarkDead(900,e.Entity.EntityId,1),"lifecycle_mark_dead");
    fake.Advance(29);Check(active.Tick(900)==0&&!active.Snapshot().Entities.Single(x=>x.Entity.EntityId==e.Entity.EntityId).Alive,"no_early_respawn");
    fake.Advance(1);Check(active.Tick(899)==0,"old_epoch_tick_no_respawn");Check(active.Tick(900)==1,"active_respawn_once");
    var resumed=active.Snapshot().Entities.Single(x=>x.Entity.EntityId==e.Entity.EntityId);Check(resumed.Alive&&resumed.Generation==2&&!active.TryMarkDead(900,e.Entity.EntityId,1),"generation_revocation");
    Check(active.TryMarkDead(900,e.Entity.EntityId,2),"second_death");active.Dispose();fake.Advance(60);Check(active.Tick(900)==0&&active.IsClosed&&active.Count==0,"unload_cancels_future_respawn");
}
Check(guideEdges==812&&directEdges==37&&visited.SetEquals(nodes)&&populationRetirements==849,"complete_integration_coverage");
var result=new{status="PASS",checks,host="actual private Serve over managed duplex Stream",guideEdges,directEdges,visitedMaps=visited.Count,populationRetirements,queuedStaleCommandsDrained=staleDrains,movementMaps,movementPoseSamples,reconnectPassed=true,ioFailureLatchPassed=true,retainedRoutesWithoutSourceGuidePath=connectivity.Count(c=>!c.sourceGuideToPortalHasBoundedPath),retainedRoutesWithoutTargetGuidePath=connectivity.Count(c=>!c.arrivalToTargetGuideHasBoundedPath),rosterFrames,rosterEntities,inventoryPreserved=true,listenersOpened=0,engineExecuted=false,gsLuaExecuted=false,authority="NEW temporary independent world; original GS authority is not restored"};
File.WriteAllText(Path.Combine(output,"results","integration.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));

sealed class FakeTime:TimeProvider
{private long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(int seconds)=>now+=seconds*1000;}
sealed class Session: IAsyncDisposable
{
    public readonly MemoryDuplex Client,Server;public readonly NewConfiguredWorldSave Save;public readonly CancellationTokenSource Stop;public readonly Task Host;public readonly string Directory;
    public NewConfiguredWorldPosition Current=null!;
    public Session(MemoryDuplex client,MemoryDuplex server,NewConfiguredWorldSave save,CancellationTokenSource stop,Task host,string directory)
    {Client=client;Server=server;Save=save;Stop=stop;Host=host;Directory=directory;}
    public Task Send<T>(ushort opcode,T value)=>FrameCodec.WriteJsonAsync(Client,opcode,value,Stop.Token);
    public async Task<Packet> Read(ushort opcode)
    {using var timeout=CancellationTokenSource.CreateLinkedTokenSource(Stop.Token);timeout.CancelAfter(TimeSpan.FromSeconds(10));var p=await FrameCodec.ReadAsync(Client,timeout.Token)??throw new IOException("host_eof");if(p.Opcode!=opcode)throw new Exception($"unexpected_opcode:{p.Opcode}:wanted:{opcode}:body:{System.Text.Encoding.UTF8.GetString(p.Payload)}");return p;}
    public static T Decode<T>(Packet packet)=>JsonSerializer.Deserialize<T>(packet.Payload,NewConfiguredWorldContract.Json)??throw new Exception("null_packet");
    public NewConfiguredPopulationSession ActivePopulation()
    {
        var queue=new Queue<(object Value,int Depth)>();var seen=new HashSet<object>(ReferenceEqualityComparer.Instance);queue.Enqueue((Host,0));
        while(queue.TryDequeue(out var item))
        {
            if(!seen.Add(item.Value)||item.Depth>5)continue;
            if(item.Value is NewConfiguredPopulationSession population)return population;
            var type=item.Value.GetType();
            foreach(var field in type.GetFields(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance))
            {
                object? value=field.GetValue(item.Value);if(value is null)continue;var t=value.GetType();
                if(value is NewConfiguredPopulationSession||t.Name.Contains("Serve",StringComparison.Ordinal)||t.Name.Contains("DisplayClass",StringComparison.Ordinal)||field.Name=="StateMachine")queue.Enqueue((value,item.Depth+1));
            }
        }
        throw new Exception("actual_host_population_owner_not_found");
    }
    public async ValueTask DisposeAsync()
    {
        Client.CompleteOutput();
        try{await Host.WaitAsync(TimeSpan.FromSeconds(10));}
        finally{Stop.Cancel();Client.Dispose();Server.Dispose();Save.Dispose();Stop.Dispose();}
    }
}
