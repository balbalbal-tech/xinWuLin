using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One authenticated local owner, one serialized authoritative session; no GS/maps_s/Lua entry.
public static class NewConfiguredWorldHost
{
    public static async Task RunAsync(int port,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,
        NewConfiguredWorldTravel travel,NewConfiguredWorldSave save,CancellationToken stop,NewConfiguredNpcSourceCatalog? npcSource=null)
    {
        var listener=new TcpListener(IPAddress.Loopback,port);listener.Start(1);
        Console.WriteLine($"NEW configured world listening 127.0.0.1:{port}; local access-token file required; no legacy account or save migration.");
        try
        {
            while(!stop.IsCancellationRequested&&!save.IsFaulted)
            {
                using var socket=await listener.AcceptTcpClientAsync(stop);socket.NoDelay=true;
                try{await Serve(socket.GetStream(),catalog,population,travel,save,stop,npcSource);}
                catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or InvalidDataException or JsonException or InvalidOperationException)
                {if(!stop.IsCancellationRequested)Console.WriteLine("CONFIGURED_WORLD_SESSION_CLOSED "+e.GetType().Name+":"+e.Message);}
            }
        }
        catch(OperationCanceledException)when(stop.IsCancellationRequested){}
        finally{listener.Stop();}
    }
    private static T Read<T>(Packet packet)
    {
        using var doc=JsonDocument.Parse(packet.Payload,new JsonDocumentOptions{MaxDepth=16});
        static void Unique(JsonElement value)
        {
            if(value.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in value.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("configured_world_duplicate_field");Unique(p.Value);}}
            else if(value.ValueKind==JsonValueKind.Array)foreach(var v in value.EnumerateArray())Unique(v);
        }
        Unique(doc.RootElement);
        return JsonSerializer.Deserialize<T>(packet.Payload,NewConfiguredWorldContract.Json)??throw new InvalidDataException("configured_world_empty_request");
    }
    private static async Task Serve(Stream stream,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,
        NewConfiguredWorldTravel travel,NewConfiguredWorldSave save,CancellationToken stop,NewConfiguredNpcSourceCatalog? npcSource)
    {
        using var joinDeadline=CancellationTokenSource.CreateLinkedTokenSource(stop);joinDeadline.CancelAfter(TimeSpan.FromSeconds(15));
        var first=await FrameCodec.ReadAsync(stream,joinDeadline.Token);
        if(first?.Opcode!=NewConfiguredWorldContract.JoinRequest)throw new InvalidDataException("configured_world_join_required");
        var join=Read<NewConfiguredWorldJoinRequest>(first);
        if(join.Version!=1||join.Profile!=NewConfiguredWorldContract.Profile||join.CatalogSha256!=catalog.IdentitySha256||!save.Authorize(join.AccessToken)||(join.NpcSourceSha256??"")!=(npcSource?.IdentitySha256??""))
        {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,"profile_or_access_rejected",catalog.IdentitySha256,null),stop);return;}
        // Reconnecting invalidates every previous map epoch, pending path and portal choice.
        var current=save.Position with{MapEpoch=checked(save.Position.MapEpoch+1),Revision=checked(save.Position.Revision+1)};save.Commit(current);
        using var lifetime=CancellationTokenSource.CreateLinkedTokenSource(stop);
        NewConfiguredPopulationSession? actors=null;
        using var npc=npcSource is null?null:new NewConfiguredNpcReadSession(npcSource);
        // Revision advances for accepted commands/transitions, not interpolation ticks; TCP orders pose samples.
        var path=new Queue<NewConfiguredWorldPathPoint>();Task<Packet?>? pending=null;double previous=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
        async Task Roster()
        {
            npc?.Invalidate();actors?.Dispose();actors=NewConfiguredPopulationSession.Create(population,current.ClientMapId,current.MapEpoch);
            var entities=actors.Snapshot().Entities;var portals=travel.ForMap(current.ClientMapId).ToArray();
            // Every page is acknowledged before the next, so a slow scene load cannot overflow GameConnection's bounded queue.
            int pages=Math.Max(1,(Math.Max(entities.Length,portals.Length)+NewConfiguredWorldEntryProtocol.EntitiesPerPage-1)/NewConfiguredWorldEntryProtocol.EntitiesPerPage);
            if(pages>NewConfiguredWorldEntryProtocol.MaximumRosterPages)throw new InvalidDataException("configured_world_roster_budget");
            for(int page=0;page<pages;page++)
            {
                var payload=new NewConfiguredWorldRosterPage(current.MapEpoch,page,pages,
                    entities.Skip(page*NewConfiguredWorldEntryProtocol.EntitiesPerPage).Take(NewConfiguredWorldEntryProtocol.EntitiesPerPage).ToArray(),
                    portals.Skip(page*NewConfiguredWorldEntryProtocol.EntitiesPerPage).Take(NewConfiguredWorldEntryProtocol.EntitiesPerPage).ToArray(),page==0?catalog.PlayableMaps.Select(m=>m.ClientMapId).ToArray():[],page==0?population.IdentitySha256:"");
                await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.Roster,payload,stop);
                using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop);timeout.CancelAfter(TimeSpan.FromSeconds(120));
                Packet? reply=null;
                for(int stale=0;stale<65;stale++)
                {
                    reply=await FrameCodec.ReadAsync(stream,timeout.Token);
                    if(reply?.Opcode==NewConfiguredWorldEntryProtocol.RosterAck)break;
                    long epoch=reply?.Opcode switch
                    {
                        NewConfiguredWorldContract.MoveRequest=>Read<NewConfiguredWorldMoveRequest>(reply).MapEpoch,
                        NewConfiguredWorldContract.TravelRequest=>Read<NewConfiguredWorldTravelRequest>(reply).MapEpoch,
                        NewConfiguredNpcReadProtocol.Open or NewConfiguredNpcReadProtocol.Read when npc is not null=>Read<NewConfiguredNpcReadRequest>(reply).MapEpoch,
                        _=>throw new InvalidDataException("configured_world_roster_ack_required")
                    };
                    if(epoch>=current.MapEpoch||stale==64)throw new InvalidDataException("configured_world_roster_command_scope");
                    // Input queued before target State was received is stale, not a reason to destroy the new map owner.
                }
                if(reply?.Opcode!=NewConfiguredWorldEntryProtocol.RosterAck)throw new InvalidDataException("configured_world_roster_ack_required");
                var ack=Read<NewConfiguredWorldRosterAck>(reply);
                if(ack.MapEpoch!=current.MapEpoch||ack.Page!=page)throw new InvalidDataException("configured_world_roster_ack_scope");
            }
        }
        async Task State()=>await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.State,new NewConfiguredWorldState(current),stop);
        async Task Reject(string code)=>await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.Rejected,new NewConfiguredWorldRejected(code,current.MapEpoch,current.Revision),stop);
        try
        {
            await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(true,"",catalog.IdentitySha256,current,npcSource?.IdentitySha256),stop);
            await Roster();await State();pending=FrameCodec.ReadAsync(stream,lifetime.Token);
            while(!stop.IsCancellationRequested)
            {
                var ready=await Task.WhenAny(pending,Task.Delay(50,stop));
                if(ready==pending)
                {
                    var packet=await pending;if(packet is null)break;
                    // Never leave a concurrent receive when map transfer enters stop-and-wait roster delivery.
                    pending=null;
                    try
                    {
                        if(packet.Opcode==NewConfiguredWorldContract.MoveRequest)
                        {
                            var move=Read<NewConfiguredWorldMoveRequest>(packet);
                            if(move.MapEpoch!=current.MapEpoch||move.Revision!=current.Revision)throw new InvalidOperationException("configured_world_stale_scope");
                            var route=catalog.FindAuthoritativePath(current.ClientMapId,current.X,current.Z,move.TargetX,move.TargetZ)??throw new InvalidOperationException("configured_world_no_path");
                            npc?.Invalidate();path.Clear();foreach(var point in route)path.Enqueue(point);
                            current=current with{Revision=checked(current.Revision+1)};await State();
                        }
                        else if(packet.Opcode==NewConfiguredWorldContract.TravelRequest)
                        {
                            var request=Read<NewConfiguredWorldTravelRequest>(packet);
                            var proposal=travel.Prepare(current,request.PortalKey,request.MapEpoch,request.Revision);travel.ValidateCommit(current,proposal);
                            npc?.Invalidate();save.Commit(proposal.After);path.Clear();current=proposal.After;
                            await State();await Roster();await State();
                        }
                        else if(packet.Opcode is NewConfiguredNpcReadProtocol.Open or NewConfiguredNpcReadProtocol.Read && npc is not null && actors is not null)
                        {
                            var request=Read<NewConfiguredNpcReadRequest>(packet);
                            try
                            {
                                var result=packet.Opcode==NewConfiguredNpcReadProtocol.Open?npc.Open(request,current,actors.Snapshot()):npc.Read(request,current,actors.Snapshot());
                                // Reading freezes pending walking, but does not accept/complete a quest or write a reward.
                                path.Clear();
                                await FrameCodec.WriteJsonAsync(stream,NewConfiguredNpcReadProtocol.Result,result,stop);
                            }
                            catch(InvalidOperationException error)
                            {await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.Rejected,new NewConfiguredWorldRejected(error.Message,current.MapEpoch,current.Revision,request.RequestId),stop);}
                            await State();
                        }
                        else throw new InvalidOperationException("configured_world_opcode_rejected");
                    }
                    catch(InvalidOperationException e){await Reject(e.Message);await State();}
                    pending=FrameCodec.ReadAsync(stream,lifetime.Token);
                }
                double now=Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency,remaining=Math.Min(.25,Math.Max(0,now-previous))*NewConfiguredWorldContract.Speed;previous=now;
                bool changed=false;
                while(path.TryPeek(out var target)&&remaining>0)
                {
                    double dx=target.X-current.X,dz=target.Z-current.Z,d=Math.Sqrt(dx*dx+dz*dz);
                    if(!catalog.TryResolveMovementStep(current.ClientMapId,current.X,current.Z,target.X,target.Z,out var resolved)){path.Clear();break;}
                    if(d<=remaining){current=current with{X=resolved.X,Z=resolved.Z};remaining-=d;path.Dequeue();changed=true;}
                    else{double x=current.X+dx/d*remaining,z=current.Z+dz/d*remaining;if(!catalog.TryResolveMovementStep(current.ClientMapId,current.X,current.Z,x,z,out var step)){path.Clear();break;}current=current with{X=step.X,Z=step.Z};remaining=0;changed=true;}
                }
                if(changed){if(path.Count==0)save.Commit(current);await State();}
            }
        }
        finally
        {
            lifetime.Cancel();actors?.Dispose();if(!save.IsFaulted)save.Commit(current);
            if(pending is not null)try{await pending;}catch(Exception e)when(e is IOException or OperationCanceledException or ObjectDisposedException){}
        }
    }
}
