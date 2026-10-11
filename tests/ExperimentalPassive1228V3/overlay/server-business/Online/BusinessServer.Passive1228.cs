using System.Buffers.Binary;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatSkills;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private Passive1228HostService? _passive1228;
    private CombatSharedFrames? _passive1228Clock;
    private int _passive1228Epoch,_passive1228AcceptedFrame;
    private int? _passive1228PendingFrame;
    private readonly HashSet<uint> _passive1228PreparedTransfers=[];
    private readonly Dictionary<long,(string Ticket,uint Character,int Generation)> _passive1228Capabilities=[];
    private static bool Passive1228Opcode(ushort opcode)=>opcode is CombatTestPassive1228Op.StateRequest or CombatTestPassive1228Op.Select;
    private void InitializePassive1228(BusinessServerOptions options)
    {
        if(!options.Passive1228Enabled)
        {if(_store.State.Passive1228World is not null)throw new InvalidDataException("passive1228_explicit_mode_required");return;}
        if(!options.CombatTestEnabled||_combatTest is null||_combatTestCombat is null||_adventureMaps is null||_adventureMovement is null)
            throw new InvalidDataException("passive1228_host_dependencies_required");
        _passive1228Epoch=_passive1228AcceptedFrame=checked((int)_store.State.Passive1228World!.AcceptedFrame);
        _passive1228Clock=new(_time,_passive1228Epoch);
        _combatTestCombat.Passive1228Navigation=_adventureMaps;
        _passive1228=new(_store,_combatTestCombat,_adventureMaps,(s,id)=>CapturePassive1228(s,id),CombatTestAuthority,CombatTestContact,
            caller=>_combatTest.View(caller),TravelSourcesSaved);
        _combatTest.BeforePassiveCommand=(id,action)=>action=="travel-return"&&_passive1228.ReservedReturn(id)?
            _passive1228.BeforeOrdinaryCommand(id,action,_passive1228PendingFrame??_passive1228AcceptedFrame):
            !PumpPassive1228()?"passive1228_clock_save_pending":_passive1228.BeforeOrdinaryCommand(id,action,_passive1228AcceptedFrame);
        _combatTest.PreparePassiveCommand=PreparePassive1228Command;
        _adventureMovement.Passive1228Owns=id=>_store.State.Passive1228World!.Owners.ContainsKey(id);
        _adventureMovement.PreparePassive1228Commit=batch=>_passive1228.PrepareMovement(batch,_passive1228AcceptedFrame,
            (s,id,m)=>CapturePassive1228(s,id,m),()=>batch.Admissions.Select(x=>(x.CharacterId,x.OwnerToken))
                .Concat(batch.Checkpoints.Select(x=>(x.CharacterId,x.OwnerToken)))
                .Concat(batch.CapacityStops.Select(x=>(x.CharacterId,x.OwnerToken))).All(x=>
                    _selected.GetValueOrDefault(x.CharacterId)==x.OwnerToken&&_peers.TryGetValue(x.OwnerToken,out var p)&&
                    p.Character==x.CharacterId&&HasLiveIdentity(p)));
        foreach(var owner in _store.State.Passive1228World!.Owners.Values.ToArray())
        {
            var before=owner.Source.Records.Count==0?owner.Source.Initial:owner.Source.Records[^1].After;
            if(!before.Context.Online)continue;
            var after=before with{Context=before.Context with{Online=false},Movement=before.Movement with{Moving=false,DestinationX=before.Movement.X,DestinationZ=before.Movement.Z}};
            if(!_passive1228.ObserveLifecycle(owner.CharacterId,PassiveBoundaryKind.Disconnect,after,_passive1228AcceptedFrame,"restart",()=>!_selected.ContainsKey(owner.CharacterId)))
                throw new InvalidDataException("passive1228_restart_boundary_not_committed");
        }
        var original=_combatTest.DecorateState;
        _combatTest.DecorateState=(state,id,view)=>
        {
            view=original?.Invoke(state,id,view)??view;
            if(view.Map!=100)return view;
            var existing=state.Passive1228World!.Owners.GetValueOrDefault(id);
            bool allowed=existing is null&&view.Level==60&&view.Hp>0&&view.MenuToken.Length>0&&
                CombatTestItemPolicy.EquippedStats(state.AdventurePlayers[id]).WeaponType==12&&
                state.CombatTestWorld!.Players[id].Learned.GetValueOrDefault(1228)==1;
            return view with{Menu=[..view.Menu,new(CombatTestPassive1228Contract.MenuAction,
                "选择蝶恋花（1228级1·笛·测试规则）",allowed,allowed?"":"passive1228_flute_level60_learning_and_menu_required")]};
        };
    }
    private bool Passive1228Capability(Peer peer)=>_passive1228 is null||peer.TokenHash is not null&&peer.Character is uint id&&
        _passive1228Capabilities.TryGetValue(peer.Id,out var c)&&c==(peer.TokenHash,id,_store.State.Gameplay.Actors[id].Generation);
    private bool ReconnectPassive1228(Peer peer,uint id)
    {
        if(_passive1228 is null||!_store.State.Passive1228World!.Owners.ContainsKey(id))return true;
        var after=CapturePassive1228(_store.State,id);
        return _passive1228.ObserveLifecycle(id,PassiveBoundaryKind.Reconnect,after,_passive1228AcceptedFrame,"reconnect",
            ()=>peer.Character==id&&_selected.GetValueOrDefault(id)==peer.Id&&HasLiveIdentity(peer));
    }
    private bool DisconnectPassive1228(Peer peer,uint id)
    {
        _passive1228Capabilities.Remove(peer.Id);
        if(_passive1228 is null||!_store.State.Passive1228World!.Owners.TryGetValue(id,out var owner))return true;
        if(_adventureMovement?.IsSaved!=true)return false;
        var before=owner.Source.Records.Count==0?owner.Source.Initial:owner.Source.Records[^1].After;
        var after=before with{Context=before.Context with{Online=false},Movement=before.Movement with{Moving=false,DestinationX=before.Movement.X,DestinationZ=before.Movement.Z}};
        return _passive1228.ObserveLifecycle(id,PassiveBoundaryKind.Disconnect,after,_passive1228PendingFrame??_passive1228AcceptedFrame,"disconnect",
            ()=>peer.Character==id&&_selected.GetValueOrDefault(id)==peer.Id);
    }
    private Passive1228HostCanonical CapturePassive1228(OnlineState snapshot,uint id,AdventureMovementState? movement=null)
    {
        if(!_selected.TryGetValue(id,out long owner)||!_peers.TryGetValue(owner,out var peer)||
            peer.Character!=id||peer.TokenHash is null||!HasLiveIdentity(peer))throw new InvalidOperationException("passive1228_authenticated_owner_required");
        movement??=_adventureMovement!.State(id,owner)??throw new InvalidOperationException("passive1228_movement_owner_required");
        var p=snapshot.AdventurePlayers[id];var a=snapshot.Gameplay.Actors[id];var t=snapshot.CombatTestWorld!.Players[id];
        var point=AdventureMapCatalog.Project(p.Position);
        var context=new PassiveContext(new(id,p.CharacterGeneration),Passive1228HostIndependentSource.MapEpoch(snapshot,id),
            p.Position.Map,a.Level,p.Sect,p.Route,t.Learned.GetValueOrDefault(1228),
            t.Learned.GetValueOrDefault(1223)>=1||t.Learned.GetValueOrDefault(1224)>=1,
            CombatTestItemPolicy.EquippedStats(p).WeaponType,p.Hp,p.MaxHp,a.Revision,p.Revision,t.Receipts.Count,true);
        return new(context,peer.TokenHash,new(movement.Session,movement.LastSequence,movement.Moving,point.X,point.Z,
            movement.Destination.X,movement.Destination.Z,1,movement.Speed));
    }
    private (Action Validate,Action Publish) PreparePassive1228Command(OnlineState held,OnlineState next,uint id,CombatTestActionRequest request)
    {
        if(held.Passive1228World?.Owners.ContainsKey(id)!=true)return(()=>{},()=>{});
        if(!_selected.TryGetValue(id,out long peer))throw new InvalidOperationException("passive1228_command_owner_changed");
        bool transfer=held.AdventurePlayers[id].Position.Map!=next.AdventurePlayers[id].Position.Map;
        if(transfer)
        {
            var prepared=_adventureMovement!.PreparePassive1228MapRebind(id,peer,next.AdventurePlayers[id]);
            _passive1228!.StageOrdinaryCommand(held,next,id,request,_passive1228PendingFrame??_passive1228AcceptedFrame,CapturePassive1228(next,id,prepared.State));
            _passive1228PreparedTransfers.EnsureCapacity(_passive1228PreparedTransfers.Count+1);
            return(prepared.Validate,()=>{prepared.Publish();_passive1228PreparedTransfers.Add(id);});
        }
        _passive1228!.StageOrdinaryCommand(held,next,id,request,_passive1228PendingFrame??_passive1228AcceptedFrame,CapturePassive1228(next,id));
        return(()=>{},()=>{});
    }
    // Read-only existing owner route witness for the real TCP atomic-save tests.
    internal AdventureRouteSnapshot? ReadPassive1228RouteForTest(uint id) =>
        _selected.TryGetValue(id,out long owner)?_adventureMovement?.ReadRoute(id,owner):null;
    internal (int Accepted,int? Pending) ReadPassive1228ClockForTest() =>
        (_passive1228AcceptedFrame,_passive1228PendingFrame);

    private bool PumpPassive1228()
    {
        if(_passive1228 is null)return true;
        if(_passive1228.Faulted||_store.WholeTransitionUnpublished||!TravelSourcesSaved())return false;
        using var readScope=_passive1228.BeginPumpReadScope();
        // Capacity invalidation precedes accepting a new clock frame. It uses
        // the last genuinely accepted frame; never backdates an accepted tick.
        bool StopAtCapacity()
        {
            foreach(uint id in _store.State.Passive1228World!.Owners.Keys.Order().ToArray())
            {
                if(!_selected.TryGetValue(id,out long owner)||!_peers.TryGetValue(owner,out var peer)||!_passive1228.NeedsCapacityStop(id))continue;
                var movement=_adventureMovement!.State(id,owner);
                if(movement?.Moving!=true)continue;
                if(!_adventureMovement.StopForPassive1228Capacity(id,owner))return false;
                State(peer,"");PublishAdventureWorlds();PublishPassive1228(peer);
            }
            return true;
        }
        if(!StopAtCapacity())return false;
        bool Accept(int frame)
        {
            _passive1228PendingFrame=frame;
            // A delayed pump may cross multiple due periods. Recheck after each
            // committed frame, before the next one can exhaust a moving owner.
            // The safety stop still uses the genuinely accepted previous frame.
            if(!StopAtCapacity())return false;
            foreach(uint id in _store.State.Passive1228World!.Owners.Keys.Order().ToArray())
            {
                // Reconnect/disconnect hooks must persist their boundary before
                // this owner is again admitted to the source clock.
                if(!_selected.TryGetValue(id,out long owner)||!_peers.TryGetValue(owner,out var peer))continue;
                var caller=CombatTestCallerFor(peer);if(caller is null||CombatTestAuthority(caller,false) is not null)continue;
                var p=_store.State.AdventurePlayers[id];long beforeRevision=p.Revision;int beforeHp=p.Hp;var position=p.Position;
                if(!_passive1228.AcceptClock(id,_passive1228Epoch,frame,()=>CombatTestAuthority(caller,false) is null))return false;
                if(p.Hp!=beforeHp)
                {
                    if(!_adventureMovement!.ObserveHpRevision(id,owner,p.CharacterGeneration,beforeRevision,p.Revision,position,beforeHp,p.Hp))
                        throw new InvalidOperationException("passive1228_saved_hp_route_handoff_failed");
                    State(peer,"");PublishAdventureWorlds();PublishPassive1228(peer);
                }
            }
            _passive1228AcceptedFrame=frame;_passive1228PendingFrame=null;return true;
        }
        if(_passive1228PendingFrame is int pending&&!Accept(pending))return false;
        _passive1228Clock!.PumpAtEntryTime(Accept);return _passive1228PendingFrame is null;
    }
    private CombatTestPassive1228State? Passive1228View(CombatTestCaller caller)
    {
        var state=_passive1228?.View(caller);return state is null?null:state with{Saved=state.Saved&&AllBusinessSaved};
    }
    private bool ReplayPassive1228(Peer peer,Packet packet,string requestId,Cached cached)
    {
        if(!Passive1228Opcode(packet.Opcode))return false;
        var caller=CombatTestCallerFor(peer);
        if(_passive1228 is null||caller is null||CombatTestAuthority(caller,false) is not null)
        {Result(peer,packet.Opcode,requestId,false,"passive1228_owner_required");return true;}
        var old=cached.Frames.Where(f=>BinaryPrimitives.ReadUInt16LittleEndian(f.AsSpan(2))==CombatTestPassive1228Op.Reply)
            .Select(f=>WireJson.Decode<CombatTestPassive1228Reply>(f.AsSpan(4))).SingleOrDefault();
        // A failed or unknown original request is never re-issued from a transport
        // replay. A successful Select is recognized by its saved selection nonce.
        if(old is null){Result(peer,packet.Opcode,requestId,false,"passive1228_original_reply_missing");return true;}
        if(old.Accepted){HandlePassive1228(peer,packet,requestId);return true;}
        if(peer.TokenHash is null||!_tickets.TryGetValue(peer.TokenHash,out var ticket)||ticket.Revoked||ticket.Expires<=Now)return true;
        peer.AuthorizeQuest283Publication(ticket);
        Send(peer,CombatTestPassive1228Op.Reply,old with{RequestId=requestId,WasReplay=true,Saved=AllBusinessSaved,State=Passive1228View(caller)});
        return true;
    }
    private void PublishPassive1228(Peer peer)
    {
        var caller=CombatTestCallerFor(peer);if(_passive1228 is null||caller is null||!Passive1228Capability(peer)||CombatTestAuthority(caller,false) is not null)return;
        var held=peer.Capture;peer.Capture=null;
        try{Send(peer,CombatTestPassive1228Op.Changed,new CombatTestPassive1228Reply{RequestOpcode=CombatTestPassive1228Op.Changed,
            Accepted=true,Saved=AllBusinessSaved,State=Passive1228View(caller)});}
        finally{peer.Capture=held;}
    }
    private void HandlePassive1228(Peer peer,Packet packet,string requestId)
    {
        var caller=CombatTestCallerFor(peer);
        if(_passive1228 is null||caller is null||CombatTestAuthority(caller,false) is not null)
        {Result(peer,packet.Opcode,requestId,false,"passive1228_explicit_v2_required");return;}
        CombatTestResult result;string previous=_combatTestMovementSession;
        try
        {
            if(packet.Opcode==CombatTestPassive1228Op.StateRequest)
            {
                var request=Read<CombatTestPassive1228StateRequest>(packet);
                if(request.ExpectedWorldPolicy==CombatTestPassive1228Contract.WorldPolicy&&peer.TokenHash is not null)
                    _passive1228Capabilities[peer.Id]=(peer.TokenHash,caller.CharacterId,caller.Generation);
                result=request.ExpectedWorldPolicy==CombatTestPassive1228Contract.WorldPolicy?
                    new(true,_passive1228.IsSaved,""):new(false,true,"passive1228_policy_mismatch");
            }
            else
            {
                var request=Read<CombatTestPassive1228SelectRequest>(packet);_combatTestMovementSession=request.MovementSession;
                if(!Passive1228Capability(peer))result=new(false,true,"passive1228_capability_required");
                else if(!PumpPassive1228())result=new(false,false,"passive1228_clock_save_pending");
                else
                {
                    long before=_store.State.AdventurePlayers[caller.CharacterId].Revision;
                    result=_passive1228.Select(caller,request,_passive1228AcceptedFrame);
                    if(result.Accepted&&!result.WasReplay)
                    {
                        var p=_store.State.AdventurePlayers[caller.CharacterId];
                        if(!_adventureMovement!.ObserveStoppedRevision(caller.CharacterId,peer.Id,caller.Generation,before,p.Revision,p.Position))
                            throw new InvalidOperationException("passive1228_selection_route_handoff_failed");
                        _combatTest!.Open(caller);
                    }
                }
            }
            if(ObserveUnpublishedRecovery()||CombatTestAuthority(caller,false) is not null)return;
            if(peer.TokenHash is null||!_tickets.TryGetValue(peer.TokenHash,out var ticket)||ticket.Revoked||ticket.Expires<=Now)return;
            peer.AuthorizeQuest283Publication(ticket);
            Send(peer,CombatTestPassive1228Op.Reply,new CombatTestPassive1228Reply{RequestId=requestId,RequestOpcode=packet.Opcode,
                Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,WasReplay=result.WasReplay,Code=result.Code,State=Passive1228View(caller)});
            if(result.Accepted&&!result.WasReplay&&packet.Opcode==CombatTestPassive1228Op.Select){State(peer,"");PublishAdventureWorlds();PublishPassive1228(peer);}
        }
        finally{_combatTestMovementSession=previous;}
    }
}
