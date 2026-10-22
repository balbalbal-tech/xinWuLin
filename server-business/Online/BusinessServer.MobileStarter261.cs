using System.Buffers.Binary;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet = Jianxia2.Shared.Packet;
using StoryReply = Jianxia2.Shared.StarterStoryReply;
using StoryEffect = Jianxia2.Shared.StarterStoryEffect;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed record MobileStarter261Proof(MobilePlayerSenderLease Lease, object Selection,
        object Creation, object Root, MetricPoint Position, long ActorRevision, string Tasks,string NpcKey="yesou");
    private sealed record MobileStarter261Menu(string Token,long IssuedRevision,long Started,long Expires,
        MobileStarter261Proof Proof);
    private readonly Dictionary<long,MobileStarter261Menu> _mobileStarter261Menus=[];
    private readonly Dictionary<long,MobileStarter261Menu> _mobileStarter261StateReceipts=[];

    // NEW bounded contact adapter for the existing original-task transaction.
    // No NPC script, AOI command, or legacy AuthorizedBusinessNpcs grant is implied.
    private MobileStarter261Proof ResolveMobileStarter261(Peer peer,string npcKey="yesou")
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_starter_gate_required");
        if(!MobileBoundedPortalLifetimeEnabled ||
            peer.MobileWorld is not {Ready:true,SpeedReady:true,Runtime:{} runtime,PlayerConnection:{} lease} scope ||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||!scope.Registry.IsLive(runtime))
            throw new InvalidOperationException("mobile_starter_player_scope");
        var role=HasMobileTaskFlow(peer)?_mobileTaskFlowV2Catalog!.Role(npcKey):null;
        if(HasMobileTaskFlow(peer)&&role is null||!HasMobileTaskFlow(peer)&&npcKey!="yesou")throw new InvalidOperationException("mobile_task_role_unsupported");
        uint sourceSpawn=role?.SourceSpawnId??24849;
        var entry=_mobileOrdinaryMaps?.FindSource(sourceSpawn)
            ??throw new InvalidOperationException("mobile_starter_npc_missing");
        var npc=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
        if(!npc.Live||npc.IsDead||!root.Live||root.IsDead||!root.PoolResolvesSame||
            entry.LoadedWorld is not {IsRetired:false} world||world.Descriptor.MapId!=100||
            !ReferenceEquals(entry.PlayerRegistry,scope.Registry)||entry.Instance!=scope.Instance||
            npc.Instance!=scope.Instance||npc.Guid!=ObjGuid.Create(sourceSpawn,10)||
            !scope.OrdinaryEntries.Contains(entry)||!scope.Knows(sourceSpawn,entry.CreationIdentity)||
            !ReferenceEquals(npc.CreationIdentity,entry.CreationIdentity))
            throw new InvalidOperationException("mobile_starter_npc_identity");
        if(role is not null&&(npc.Configuration.PrototypeId!=role.EntryId||npc.Configuration.ModelId!=role.ModelId||npc.Instance.MapId!=role.MapId||
            Math.Abs(npc.Position.X-role.X)>0.00001||Math.Abs(npc.Position.Z-role.Z)>0.00001||
            entry.Creature.CombatTargetHealth is not null||entry.Creature.GsHealthDomain is not null))
            throw new InvalidOperationException("mobile_task_role_identity");
        var metric=scope.Registry.CaptureMetric(runtime);var queue=scope.Registry.InspectMetricQueue(runtime);
        if(metric.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null||metric.Resources.Hp<=0)
            throw new InvalidOperationException("mobile_starter_player_not_idle");
        var point=metric.State.Position;double dx=point.X-npc.Position.X,dz=point.Z-npc.Position.Z;
        if(!double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4)
            throw new InvalidOperationException("mobile_starter_out_of_range");
        var player=_store.State.AdventurePlayers[scope.Character];
        var actor=_npc.ActorSnapshot(new(scope.Character,player.CharacterGeneration));
        var mirror=MobileMetricStorePolicy.Mirror(point,scope.Map);
        if(player.Position!=mirror||actor.Map!=mirror.Map||actor.X!=mirror.ScriptX||actor.Y!=mirror.ScriptY||
            _mobileStarter261?.CanContact(player.Position,npcKey)!=true)
            throw new InvalidOperationException("mobile_starter_position_mismatch");
        string tasks=string.Join(";",player.Tasks.OrderBy(p=>p.Key).Select(p=>$"{p.Key}:{p.Value}"));
        return new(lease,scope,entry.CreationIdentity,root.RootLifetime,point,actor.Revision,tasks,npcKey);
    }
    private static bool SameMobileStarter261(MobileStarter261Proof a,MobileStarter261Proof b)=>
        ReferenceEquals(a.Lease,b.Lease)&&ReferenceEquals(a.Selection,b.Selection)&&
        ReferenceEquals(a.Creation,b.Creation)&&ReferenceEquals(a.Root,b.Root)&&a.Position==b.Position&&
        a.ActorRevision==b.ActorRevision&&a.Tasks==b.Tasks&&a.NpcKey==b.NpcKey;
    private bool ValidateMobileStarter261Menu(Peer peer,MobileStarter261Menu menu)
    {
        double age=_time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalSeconds;
        if(!double.IsFinite(age)||age<0||age>=StarterMenuLifetimeSeconds)return false;
        try{return SameMobileStarter261(menu.Proof,ResolveMobileStarter261(peer,menu.Proof.NpcKey));}
        catch(InvalidOperationException){return false;}
    }
    private void CreateMobileStarter261Menu(Peer peer,StarterStoryCaller caller,string npcKey="yesou")
    {
        var proof=ResolveMobileStarter261(peer,npcKey);
        _mobileStarter261Menus[peer.Id]=new(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
            _store.State.AdventurePlayers[caller.CharacterId].Revision,_time.GetTimestamp(),
            checked(Now+StarterMenuLifetimeSeconds*1000),proof);
    }
    private StarterStoryMenu? CurrentMobileStarter261Menu(Peer peer,StarterStoryCaller caller)
    {
        if(!_mobileStarter261Menus.TryGetValue(peer.Id,out var menu))return null;
        if(!ValidateMobileStarter261Menu(peer,menu)){_mobileStarter261Menus.Remove(peer.Id);return null;}
        var view=_mobileStarter261!.View(caller,"yesou");
        var npc=_mobileStarter261.NpcBindings.Single(n=>n.Key=="yesou");
        return view is null?null:new(menu.Token,caller.CharacterId,caller.Generation,menu.IssuedRevision,
            npc.Key,npc.Name,npc.UnitySpawnId,npc.UnityEntryId,menu.Expires,
            _mobileStarter261!.ProjectMobileTasks(view.Tasks).Select(ProjectStarterTask).ToArray());
    }
    private void SendMobileStarter261(Peer peer,ushort opcode,string requestId,bool accepted,string code,
        StarterStoryCaller? caller,bool saved=true,IReadOnlyList<StoryEffect>? effects=null,bool replay=false)
    {
        var view=caller is null?null:_mobileStarter261?.View(caller);
        Send(peer,StarterStoryOp.Reply,new StoryReply{RequestId=requestId,RequestOpcode=opcode,
            Enabled=_mobileStarter261 is not null,SwitchPolicy="new-mobile-task261-earned10-v1",
            Accepted=accepted,Code=code,Saved=saved&&AllBusinessSaved,WasReplay=replay,
            State=view is null?null:ProjectStarterState(view with{Tasks=_mobileStarter261!.ProjectMobileTasks(view.Tasks).ToArray()}),
            Menu=caller is null?null:CurrentMobileStarter261Menu(peer,caller),Effects=effects??[]});
    }
    private void IssueMobileStarter261StateReceipt(Peer peer,StarterStoryCaller caller,string npcKey="yesou")
    {
            _mobileStarter261StateReceipts.Remove(peer.Id);
            try {
                var proof=ResolveMobileStarter261(peer,npcKey);
                _mobileStarter261StateReceipts[peer.Id]=new("",_store.State.AdventurePlayers[caller!.CharacterId].Revision,
                    _time.GetTimestamp(),checked(Now+StarterMenuLifetimeSeconds*1000),proof);
            } catch(InvalidOperationException) { /* State remains readable away from the NPC; it grants no contact. */ }
    }
    private void HandleMobileStarter261(Peer peer,Packet packet,string requestId)
    {
        object request=packet.Opcode switch{
            StarterStoryOp.StateRequest=>Read<EmptyRequest>(packet),
            StarterStoryOp.Open=>Read<StarterStoryOpenRequest>(packet),
            StarterStoryOp.Accept or StarterStoryOp.Finish=>Read<StarterStoryTaskRequest>(packet),
            StarterStoryOp.Close=>Read<StarterStoryCloseRequest>(packet),
            _=>throw new InvalidOperationException("mobile_starter_opcode")};
        var caller=StarterCaller(peer);
        string? code=caller is null?"starter_owner_required":MobileStarter261Admission(caller);
        if(code is not null){_mobileStarter261Menus.Remove(peer.Id);_mobileStarter261StateReceipts.Remove(peer.Id);SendMobileStarter261(peer,packet.Opcode,requestId,false,code,caller);return;}
        if(request is EmptyRequest){
            IssueMobileStarter261StateReceipt(peer,caller!);
            SendMobileStarter261(peer,packet.Opcode,requestId,true,"",caller);return;
        }
        if(request is StarterStoryCloseRequest close){_mobileStarter261StateReceipts.Remove(peer.Id);bool ok=_mobileStarter261Menus.TryGetValue(peer.Id,out var held)&&held.Token==close.Session;
            if(ok)_mobileStarter261Menus.Remove(peer.Id);SendMobileStarter261(peer,packet.Opcode,requestId,ok,ok?"":"starter_session_stale",caller);return;}
        if(request is StarterStoryOpenRequest open){
            _mobileStarter261Menus.Remove(peer.Id);
            code=open.NpcKey!="yesou"?"starter_npc_unsupported":
                !_mobileStarter261StateReceipts.Remove(peer.Id,out var issued)||open.ExpectedRevision!=issued.IssuedRevision||
                !ValidateMobileStarter261Menu(peer,issued)?"starter_revision_stale":null;
            if(code is null)try{CreateMobileStarter261Menu(peer,caller!);}catch(InvalidOperationException){code="starter_npc_contact_required";}
            SendMobileStarter261(peer,packet.Opcode,requestId,code is null,code??"",caller);return;
        }
        var task=(StarterStoryTaskRequest)request;
        code=_mobileStarter261!.MobileTaskCapability(task.TaskId,out var capability);
        if(code.Length==0)code=null;
        if(code is null && (!_mobileStarter261Menus.TryGetValue(peer.Id,out var menu)||task.Session!=menu.Token||
            task.ExpectedRevision!=menu.IssuedRevision||!ValidateMobileStarter261Menu(peer,menu)))code="starter_session_stale";
        if(code is not null){_mobileStarter261Menus.Remove(peer.Id);_mobileStarter261StateReceipts.Remove(peer.Id);SendMobileStarter261(peer,packet.Opcode,requestId,false,code,caller);return;}
        // Receipt revision is client-facing. Only unchanged exact lease, NPC creation,
        // canonical position, actor revision and complete tasks permit fresh bookkeeping revision.
        long revision=_store.State.AdventurePlayers[caller!.CharacterId].Revision;
        var result=ExecuteMobileStarter261Mutation(peer,capability!,packet.Opcode==StarterStoryOp.Finish,()=>packet.Opcode==StarterStoryOp.Accept?
            _mobileStarter261!.Accept(caller,capability!.NpcKey,task.TaskId,revision):_mobileStarter261!.Finish(caller,capability!.NpcKey,task.TaskId,revision));
        if(result.Accepted){_mobileStarter261Menus.Remove(peer.Id);CreateMobileStarter261Menu(peer,caller);}
        SendMobileStarter261(peer,packet.Opcode,requestId,result.Accepted,result.Code,caller,result.Saved,
            result.Effects.Select(e=>new StoryEffect(e.Kind,e.SourceId,e.Before,e.After,e.Detail)).ToArray());
    }
    private bool ReplayMobileStarter261(Peer peer,Cached cached)
    {
        if(cached.Op is not (StarterStoryOp.StateRequest or StarterStoryOp.Open or StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Close))return false;
        var caller=StarterCaller(peer);
        var code=caller is null?"starter_owner_required":MobileStarter261Admission(caller);
        foreach(var frame in cached.Frames){
            if(BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))!=StarterStoryOp.Reply)continue;
            var old=WireJson.Decode<StoryReply>(frame.AsSpan(4));
            if(code is null&&cached.Op==StarterStoryOp.StateRequest)IssueMobileStarter261StateReceipt(peer,caller!);
            SendMobileStarter261(peer,cached.Op,old.RequestId,code is null&&old.Accepted,code??old.Code,caller,replay:true);
        }
        return true;
    }
}
