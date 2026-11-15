using System.Security.Cryptography;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly AdventureMapCatalog? _adventureMaps;
    private readonly bool _factionTravelEnabled;
    private readonly FactionTravelTransaction? _factionTravel;
    private sealed class TravelSelection(int generation,string session,string epoch,string token,AdventurePosition position,bool enabled)
    {
        internal int Generation=generation;internal string Session=session,Epoch=epoch,Token=token;
        internal AdventurePosition LoadPosition=position;internal bool Enabled=enabled,Ready=!enabled;
        internal FactionTravelMenu? Menu;
    }
    private readonly Dictionary<long,TravelSelection> _travelSelections=[];
    private static bool TravelOpcode(ushort op)=>op is FactionTravelOp.StateRequest or FactionTravelOp.Open or FactionTravelOp.Commit or FactionTravelOp.Ready;
    private static string TravelToken()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    private bool TravelEnabledFor(Adventure.StoredAdventurePlayer p)=>_combatTest?.Enabled==true||_factionTravelEnabled||FactionTravelPolicy.Away(p);
    private void BindTravelSelection(Peer peer,uint id)
    {
        peer.WorldSyncScope = null; // Map retirement does not retire the independent skill stream.
        if(!_store.State.AdventurePlayers.TryGetValue(id,out var p)||_adventureMovement?.State(id,peer.Id) is not{} movement)return;
        bool enabled=TravelEnabledFor(p);
        _travelSelections[peer.Id]=new(p.CharacterGeneration,movement.Session,(_combatTest?.Enabled==true?CombatTestTravelEpoch(p):FactionTravelPolicy.Last(p)?.Sha256??"initial"),enabled?TravelToken():"",p.Position,enabled);
    }
    private FactionTravelState TravelState(Peer peer,uint id,string code="",string query="")
    {
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var d=_adventureMaps!.Descriptor(p.Position.Map);
        var selection=_travelSelections[peer.Id];var last=FactionTravelPolicy.Last(p);
        var receipt=p.FactionTravel?.Receipts.FirstOrDefault(r=>r.Data.Request.OperationId==query);
        bool recovery=AllBusinessSaved&&!peer.TravelTerminal&&selection.Enabled&&!selection.Ready&&FactionTravelPolicy.Away(p)&&p.Position==selection.LoadPosition&&
            _adventureMovement?.IsFullyStopped(id,peer.Id)==true;
        return new(){CharacterId=id,Generation=p.CharacterGeneration,PlayerRevision=p.Revision,ActorRevision=a.Revision,
            Enabled=selection.Enabled,Saved=AllBusinessSaved,Phase=peer.TravelTerminal?"reconnect":!selection.Enabled?"disabled":selection.Ready?"ready":"loading",Code=code,
            GsMap=d.GsMap,ClientMap=d.ClientMap,ProfileId=d.PolicyId,ProfileRevision=d.PolicyRevision,ProfileSemanticSha256=d.SemanticSha256,
            NavigationSha256=d.NavigationSha256,MapEpoch=_combatTest?.Enabled==true?CombatTestTravelEpoch(p):last?.Sha256??"initial",MovementSession=_adventureMovement!.State(id,peer.Id)!.Session,
            MapLoadToken=selection.Token,Away=FactionTravelPolicy.Away(p),RecoveryReturnAllowed=recovery,
            JourneyId=last?.Data.JourneyId??"",LastOperationId=last?.Data.Request.OperationId??"",LastReceiptSha256=_combatTest?.Enabled==true?(CombatTestTravelEpoch(p)=="initial"?"":CombatTestTravelEpoch(p)):last?.Sha256??"",
            QueriedOperationId=query,QueriedOperationCommitted=receipt is not null,QueriedOperationAction=receipt?.Data.Request.Action??"",
            QueriedReceiptSha256=receipt?.Sha256??"",Menu=AllBusinessSaved&&selection.Menu is{} menu&&menu.ExpiresUnixMs>=Now?menu:null};
    }
    private void HandleFactionTravel(Peer peer,uint id,Packet packet,string requestId)
    {
        if(_adventureMaps is null||!_store.State.AdventurePlayers.TryGetValue(id,out var p)||!_travelSelections.TryGetValue(peer.Id,out var selection))
        {Send(peer,FactionTravelOp.Reply,new FactionTravelReply{RequestId=requestId,RequestOpcode=packet.Opcode,Code="not_selected",Saved=AllBusinessSaved});return;}
        void Reply(bool accepted,string code,string query="",bool replay=false)=>Send(peer,FactionTravelOp.Reply,new FactionTravelReply
            {RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,Saved=AllBusinessSaved,Code=code,WasReplay=replay,State=TravelState(peer,id,code,query)});
        switch(packet.Opcode)
        {
            case FactionTravelOp.StateRequest:
                var stateRequest=Read<FactionTravelStateRequest>(packet);
                if(stateRequest.OperationId is null||stateRequest.OperationId.Length!=0&&!FactionTravelPolicy.IdValid(stateRequest.OperationId)){Reply(false,"invalid_request");return;}
                Reply(true,"state",stateRequest.OperationId);return;
            case FactionTravelOp.Ready:
                var ready=Read<FactionTravelReadyRequest>(packet);var expected=TravelState(peer,id);
                if(!selection.Enabled){Reply(false,"travel_disabled");return;}
                if(selection.Generation!=p.CharacterGeneration||selection.Epoch!=expected.MapEpoch||selection.Session!=expected.MovementSession||
                    ready.Generation!=p.CharacterGeneration||ready.MapLoadToken!=selection.Token||ready.MapEpoch!=expected.MapEpoch||
                    ready.MovementSession!=expected.MovementSession||ready.GsMap!=expected.GsMap||ready.ClientMap!=expected.ClientMap||
                    ready.ProfileId!=expected.ProfileId||ready.ProfileRevision!=expected.ProfileRevision||
                    ready.ProfileSemanticSha256!=expected.ProfileSemanticSha256||ready.NavigationSha256!=expected.NavigationSha256)
                {Reply(false,"invalid_request");return;}
                if(!AllBusinessSaved){Reply(false,"not_saved");return;}
                selection.Ready=true;Reply(true,"ready");PublishAdventureWorlds();return;
            case FactionTravelOp.Open:
                var open=Read<FactionTravelOpenRequest>(packet);
                if(!selection.Enabled){Reply(false,"travel_disabled");return;}
                if(!selection.Ready){Reply(false,"map_loading");return;}
                string action=p.Position.Map==100?FactionTravelContract.Depart:FactionTravelContract.Return;
                if(open.NpcKey!=(p.Position.Map==100?FactionTravelContract.Guide:FactionTravelContract.JingYuan)) {Reply(false,"invalid_request");return;}
                var request=new FactionTravelRequest(new string('0',32),action,open.Generation,_store.State.Gameplay.Actors[id].Revision,open.ExpectedPlayerRevision,open.MovementSession);
                string? denied=TravelAuthority(peer,id,request,false);
                if(denied is not null){Reply(false,denied);return;}
                if(action==FactionTravelContract.Depart?!_adventureMaps.CanContactGuide(p.Position):!_adventureMaps.CanContactJingYuan(p.Position))
                {Reply(false,"not_in_range");return;}
                selection.Menu=new(TravelToken(),open.NpcKey,action,checked(Now+30000));Reply(true,"menu_opened");return;
            case FactionTravelOp.Commit:
                var commit=Read<FactionTravelCommitRequest>(packet);
                if(!selection.Enabled||_factionTravel is null){Reply(false,"travel_disabled");return;}
                var q=new FactionTravelRequest(commit.OperationId,commit.Action,commit.Generation,commit.ExpectedActorRevision,commit.ExpectedPlayerRevision,commit.MovementSession);
                _travelCommitToken=commit.MenuToken;
                FactionTravelResult result;
                try{result=_factionTravel.Apply(new(id,p.CharacterGeneration,peer.Account!,peer.Id),q);}finally{_travelCommitToken=null;}
                if(ObserveUnpublishedRecovery())return;
                bool committed=result.Accepted&&!result.WasReplay;
                if(committed)
                {
                    // Durable success must retire the old physical peer even if
                    // its ticket expires or transport cancels after the final fence.
                    // No authority-dependent early return may skip these handles.
                    _ordinaryRetaliation?.Retire(peer.Id,id);_ordinaryLethalTraining?.Retire(peer.Id,id);_ordinaryLoafDiscard?.Retire(peer.Id,id);
                    peer.TravelTerminalSince=Now;peer.EnterTravelTerminal();
                    _activeSkills?.RetireIdleTravelContext(id);
                    _adventurePath?.Forget(id,peer.Id);_adventureMovement!.Unbind(id,peer.Id);
                    InvalidateStarterSessions(peer);_ordinaryStorage?.Invalidate(peer.Id);_combatLessonContacts.Remove(peer.Id);
                    selection.Menu=null;selection.Ready=false;selection.Token="";
                }
                if(!HasLiveIdentity(peer)||peer.Stop.IsCancellationRequested||peer.Character!=id||
                    !_selected.TryGetValue(id,out long currentOwner)||currentOwner!=peer.Id)
                {
                    var ownerDenied=new FactionTravelReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=false,Saved=AllBusinessSaved,Code="not_selected"};
                    if(committed)
                    {
                        DetachTravelPeer(peer);
                        peer.Enqueue(FrameCodec.EncodeJson(FactionTravelOp.Reply,ownerDenied),travelSafe:true,actorFree:true);
                        PublishAdventureWorlds();
                    }
                    else Send(peer,FactionTravelOp.Reply,ownerDenied);
                    return;
                }
                if(committed)
                {
                    _adventureMovement!.Bind(id,peer.Id);
                    selection.Menu=null;selection.Ready=false;selection.Token=TravelToken();selection.LoadPosition=p.Position;
                    selection.Epoch=FactionTravelPolicy.Last(p)!.Sha256;selection.Session=_adventureMovement.State(id,peer.Id)!.Session;
                    var ack=new FactionTravelReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=true,Saved=true,Code="committed",State=TravelState(peer,id,"committed",commit.OperationId)};
                    peer.Enqueue(FrameCodec.EncodeJson(FactionTravelOp.Reply,ack),travelSafe:true);PublishAdventureWorlds();return;
                }
                Reply(result.Accepted,result.Code,commit.OperationId,result.WasReplay);return;
        }
    }
    private string? _travelCommitToken;
    private string? TravelAuthority(Peer peer,uint id,FactionTravelRequest request,bool requireMenu)
    {
        if(peer.TravelTerminal||peer.Stop.IsCancellationRequested||!HasLiveIdentity(peer)||peer.Character!=id||
            !_selected.TryGetValue(id,out long owner)||owner!=peer.Id||!_travelSelections.TryGetValue(peer.Id,out var selection))return "not_selected";
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(request.Generation!=p.CharacterGeneration)return "stale_generation";
        if(request.ExpectedPlayerRevision!=p.Revision)return "stale_player_revision";
        if(request.ExpectedActorRevision!=a.Revision)return "stale_actor_revision";
        if(_adventureMovement?.State(id,peer.Id)?.Session!=request.MovementSession)return "stale_movement_session";
        if(!TravelSourcesSaved())return "not_saved";
        if(_adventureMovement.IsFullyStopped(id,peer.Id)!=true||_npc.HasOwnedInteraction(new(id,a.Generation))||
            _ordinaryCrafting?.HasPending(id)==true||p.OrdinaryGrowth?.Receipts.Any(r=>!r.Timer.Completed)==true||
            _activeSkills?.TravelIdle(id)==false||a.Travel is null||p.Hp<=0)return "busy";
        if(a.Travel.PartyId is not null)return "party_not_supported";
        if(request.Action==FactionTravelContract.Depart&&!_factionTravelEnabled)return "travel_disabled";
        bool recovery=request.Action==FactionTravelContract.Return&&!selection.Ready&&FactionTravelPolicy.Away(p)&&p.Position==selection.LoadPosition;
        if(!selection.Ready&&!recovery)return "map_loading";
        if(!requireMenu)return null;
        if(recovery)return _travelCommitToken==selection.Token?null:"invalid_menu";
        if(selection.Menu is not{} menu||menu.Action!=request.Action||menu.Token!=_travelCommitToken)return "invalid_menu";
        if(menu.ExpiresUnixMs<Now)return "menu_expired";
        return request.Action==FactionTravelContract.Depart?
            _adventureMaps!.CanContactGuide(p.Position)?null:"not_in_range":
            _adventureMaps!.CanContactJingYuan(p.Position)?null:"not_in_range";
    }
    // Deliberately excludes the store's OWN inline whole hold/unpublished marker.
    // The transaction handles those outside the before/after publication callbacks.
    private bool TravelSourcesSaved()=>!_unpublishedRecoveryRequired&&NonMovementBusinessSaved&&(_adventureMovement?.IsSaved??true)&&
        _activeSkills?.WholeProposalFaulted!=true&&_ordinaryCrafting?.Faulted!=true&&_ordinaryGrowth?.Faulted!=true;
    private bool HandleTravelTerminal(Peer peer,Packet packet,string requestId)
    {
        if(!peer.TravelTerminal)return false;
        bool allowed=packet.Opcode is Op.Ping or Op.Logout or Op.CharacterLeave;
        if(allowed)Read<EmptyRequest>(packet);
        if(packet.Opcode is Op.Logout or Op.CharacterLeave)
        {
            DetachTravelPeer(peer);
            if(packet.Opcode==Op.Logout){if(peer.TokenHash is not null)RevokeTicket(peer.TokenHash);peer.TokenHash=null;peer.Account=null;}
        }
        var reply=new ActionResult{RequestId=requestId,RequestOpcode=packet.Opcode,Success=allowed,Error=allowed?"":"reconnect_required"};
        peer.Enqueue(FrameCodec.EncodeJson(packet.Opcode==Op.Ping?Op.Pong:Op.Result,reply),travelSafe:true);return true;
    }
    private void DetachTravelPeer(Peer peer)
    {
        if(peer.Character is uint retiringCharacter){_ordinaryRetaliation?.Retire(peer.Id,retiringCharacter);_ordinaryLethalTraining?.Retire(peer.Id,retiringCharacter);_ordinaryLoafDiscard?.Retire(peer.Id,retiringCharacter);}
        peer.RevokeQuest283PublicationAuthority();
        if(peer.Character is uint id&&_selected.TryGetValue(id,out long owner)&&owner==peer.Id)
        {_selected.Remove(id);_adventurePath?.Forget(id,peer.Id);_adventureMovement?.Unbind(id,peer.Id);}
        _quest283Menus.Remove(peer.Id);_travelSelections.Remove(peer.Id);peer.Character=null;peer.TravelMap=0;peer.ClearReplies();
    }
    private bool TravelAllowsBusiness(Peer peer,uint id,ushort op)
    {
        // Missing selection is denied by chat admission, not this legacy caller
        // (its refusal message indexes an existing travel selection).
        if(op==OrdinaryMapChatOp.Send)return !_travelSelections.ContainsKey(peer.Id)||TryOrdinaryMapChatScope(peer,out _);
        if(!_travelSelections.TryGetValue(peer.Id,out var selection)||!selection.Enabled)return true;
        if(CombatTestOpcode(op)||TravelOpcode(op)||Quest283Opcode(op)||Quest293Opcode(op)||Quest294Opcode(op)||op is AdventureMovementOp.StateRequest or AdventureOp.WorldRequest or BusinessOp.StateRequest)return true;
        if(!selection.Ready)return false;
        if(op is OrdinaryLoafDiscardOp.Read or OrdinaryLoafDiscardOp.Discard or OrdinaryLoafDiscardOp.Check)
            return _store.State.AdventurePlayers[id].Position.Map is 100 or 204;
        if(op is OrdinaryEarlyGasOp.Read or OrdinaryEarlyGasOp.Check)
            return _store.State.AdventurePlayers[id].Position.Map is 100 or 204;
        if(op==OrdinaryEarlyGasOp.Recover)return _store.State.AdventurePlayers[id].Position.Map==100;
        if(OrdinaryBandagePocketDiscardOpcode(op))return _store.State.AdventurePlayers[id].Position.Map is 100 or 204;
        if(op is OrdinaryRetaliationOp.Read or OrdinaryRetaliationOp.Start or OrdinaryRetaliationOp.Pause or OrdinaryRetaliationOp.Resume or OrdinaryRetaliationOp.Close or OrdinaryRetaliationOp.Check)
            return _store.State.AdventurePlayers[id].Position.Map is 100 or 204;
        if(op is OrdinaryLethalTrainingOp.Read or OrdinaryLethalTrainingOp.Begin or OrdinaryLethalTrainingOp.Pause or OrdinaryLethalTrainingOp.Resume or OrdinaryLethalTrainingOp.End or OrdinaryLethalTrainingOp.Revive or OrdinaryLethalTrainingOp.Check)
            return _store.State.AdventurePlayers[id].Position.Map is 100 or 204;
        if(_store.State.AdventurePlayers[id].Position.Map==100)return true;
        return op is AdventureMovementOp.Move or AdventureMovementOp.Stop; // finite Shaolin capability
    }
    private bool TravelAllowsMovement(uint id)
    {
        if(!_selected.TryGetValue(id,out long owner)||!_peers.TryGetValue(owner,out var peer)||peer.TravelTerminal)return false;
        return !_travelSelections.TryGetValue(owner,out var selection)||!selection.Enabled||selection.Ready;
    }
    private IReadOnlyList<AdventureVisibleNpc> AdventureMapNpcs(StoredAdventurePlayer p)
    {
        if(p.Position.Map==105)return [];
        if(p.Position.Map==204)return AdventureMapCatalog.ShaolinNpcs.Select(n=>new AdventureVisibleNpc(n.Key,n.Name,n.ModelResource,n.Position,n.Heading,
            n.Key==FactionTravelContract.JingYuan?_adventureMaps!.CanContactJingYuan(p.Position):_adventureMaps!.CanContactXuanci(p.Position),
            n.Key==FactionTravelContract.JingYuan||n.Key==FactionTravelContract.XuanCi&&_quest283Enabled))
            .Append(XuanmingPresence.Visible with
            {
                CanContact=_quest293Enabled&&p.Quest293Birth is not null&&_adventureMaps!.CanContactXuanming(p.Position),
                InteractionImplemented=_quest293Enabled&&p.Quest293Birth is not null
            }).Concat(_quest294Enabled&&p.Quest293Birth is not null ? new[] { HuogongPresence.Visible with
            {
                CanContact=_adventureMaps!.CanContactHuogong(p.Position),
                InteractionImplemented=true
            } } : Array.Empty<AdventureVisibleNpc>()).ToArray();
        var npcs=(_starterStory?.NpcBindingsFor(p.Gender)??AdventureNavigation.Npcs).Select(n=>new AdventureVisibleNpc(n.Key,n.Name,n.ModelResource,n.Position,n.Heading,
            _starterStory?.CanContact(p.Position,n.Key)??_adventureNavigation!.CanContact(p.Position,n.Key),_starterStoryEnabled&&_starterStory?.CanOpenNpc(n.Key)==true));
        if(_factionTravelEnabled)
        {var guide=AdventureMapCatalog.Guide;npcs=npcs.Append(new(guide.Key,guide.Name,guide.ModelResource,guide.Position,guide.Heading,_adventureMaps!.CanContactGuide(p.Position),true));}
        if(_combatTest?.Enabled==true)npcs=npcs.Append(CombatTestVisibleNpc(p));
        return npcs.ToArray();
    }

}
