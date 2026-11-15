using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly bool _quest283Enabled;
    private readonly Quest283Transaction? _quest283;
    private sealed record Quest283HeldMenu(uint CharacterId,int Generation,string MovementSession,string MapEpoch,
        AdventurePosition Position,long Started,Quest283Menu Wire);
    private readonly Dictionary<long,Quest283HeldMenu> _quest283Menus=[];
    // Short-lived same-gate call context, not a persisted authorization token.
    private Quest283CommitRequest? _quest283Intent;
    private sealed record Quest283Rpc(long Peer,ushort Opcode,string RequestId,string OperationId);
    private Quest283Rpc? _quest283Rpc;
    private static bool Quest283Opcode(ushort opcode)=>opcode is Quest283Op.StateRequest or Quest283Op.Open or Quest283Op.Commit;
    private static bool Quest283Hex(string? value,int count)=>value is not null&&value.Length==count&&value.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    private static bool Quest283Epoch(string? value)=>value=="initial"||Quest283Hex(value,64);
    private void CaptureQuest283Rpc(Peer peer,Packet packet,string requestId,JsonElement body)
    {
        _quest283Rpc=null;
        if(!Quest283Opcode(packet.Opcode)||!Quest283Hex(requestId,32))return;
        string operation="";
        if(packet.Opcode==Quest283Op.Commit)
        {
            if(!body.TryGetProperty("operationId",out var value)||value.ValueKind!=JsonValueKind.String||!Quest283Hex(value.GetString(),32))return;
            operation=value.GetString()!;
        }
        _quest283Rpc=new(peer.Id,packet.Opcode,requestId,operation);
    }
    private bool SendQuest283ActorFreeFailure(Peer peer,ushort opcode,string requestId,string code)
    {
        if(_quest283Rpc is not{} rpc||rpc.Peer!=peer.Id||rpc.Opcode!=opcode||rpc.RequestId!=requestId)return false;
        var reply=new Quest283Reply{RequestId=requestId,RequestOpcode=opcode,Code=code,OperationId=rpc.OperationId,Saved=AllBusinessSaved};
        // Auth expiry is checked before the terminal dispatcher. A correlated
        // actor-free refusal remains deliverable on this retired peer, while
        // the global recovery gate still supersedes it inside Enqueue.
        if(peer.TravelTerminal)peer.Enqueue(FrameCodec.EncodeJson(Quest283Op.Reply,reply),travelSafe:true,actorFree:true);
        else Send(peer,Quest283Op.Reply,reply);
        return true;
    }
    private bool Quest283Owner(Peer peer,uint id)=>!_disposed&&!_stop.IsCancellationRequested&&!peer.Stop.IsCancellationRequested&&!peer.TravelTerminal&&HasLiveIdentity(peer)&&
        peer.Character==id&&_selected.TryGetValue(id,out long owner)&&owner==peer.Id&&peer.Account is not null&&
        _store.State.Characters.TryGetValue(id,out var c)&&c.Account==peer.Account&&c.ProvenanceKind==AdventureInitialPolicy.ProvenanceKind&&
        _store.State.AdventurePlayers.TryGetValue(id,out var p)&&_store.State.Gameplay.Actors.TryGetValue(id,out var a)&&
        p.CharacterGeneration==a.Generation&&_travelSelections.TryGetValue(peer.Id,out var selection)&&selection.Generation==p.CharacterGeneration;
    private string? Quest283Authority(Peer peer,uint id,bool full)
    {
        if(!Quest283Owner(peer,id))return "not_selected";
        if(!_quest283Enabled||_quest283 is null)return "quest283_disabled";
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var selection=_travelSelections[peer.Id];
        var movement=_adventureMovement?.State(id,peer.Id);
        if(movement is null||movement.Session!=selection.Session||selection.Epoch!=(FactionTravelPolicy.Last(p)?.Sha256??"initial"))return "quest283_session_stale";
        if(!selection.Enabled)return "quest283_travel_disabled";
        if(!selection.Ready)return "map_loading";
        if(!TravelSourcesSaved())return "quest283_other_save_pending";
        if(!full)return null; // Existing durable receipt: observation only, no mutation.
        if(_adventureMovement!.IsFullyStopped(id,peer.Id)!=true)return "quest283_moving";
        if(_npc.HasOwnedInteraction(new(id,a.Generation))||_ordinaryCrafting?.HasPending(id)==true||
            p.OrdinaryGrowth?.Receipts.Any(r=>!r.Timer.Completed)==true||_activeSkills?.TravelIdle(id)==false)return "quest283_busy";
        if(p.Hp<=0||a.Travel is null||a.Travel.PartyId is not null)return "quest283_actor_unavailable";
        if(_quest283Intent is{} intent)
        {
            string? expected=Quest283Expectations(peer,id,intent.Generation,intent.ExpectedActorRevision,intent.ExpectedPlayerRevision,intent.ExpectedPositionRevision,intent.MovementSession,intent.MapEpoch);
            if(expected is not null)return expected;
            var menu=CurrentQuest283Menu(peer,id);
            if(menu is null||menu.Wire.Token!=intent.MenuToken||menu.Wire.Action!=intent.Action)return "quest283_menu_stale";
        }
        return null;
    }
    private string? Quest283Expectations(Peer peer,uint id,int generation,long actorRevision,long playerRevision,long positionRevision,string session,string epoch)
    {
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var move=_adventureMovement?.State(id,peer.Id);
        if(move is null)return "quest283_session_stale";
        if(generation!=p.CharacterGeneration)return "quest283_generation_stale";
        if(actorRevision!=a.Revision||playerRevision!=p.Revision||positionRevision!=move?.PositionRevision)return "quest283_revision_stale";
        if(session!=move.Session||epoch!=(FactionTravelPolicy.Last(p)?.Sha256??"initial"))return "quest283_session_stale";
        return null;
    }
    private string? Quest283Contact(uint id,Quest283Action action)
    {
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        if(action==Quest283Action.Accept)
            return p.Position.Map==100&&a.Map==100&&a.Travel is{FightState:0}&&_adventureNavigation?.CanContact(p.Position,Quest283Contract.Yesou)==true?null:"quest283_yesou_contact_required";
        return p.Position.Map==204&&a.Map==204&&a.Travel is{FightState:1}&&FactionTravelPolicy.Away(p)&&
            FactionTravelPolicy.CurrentBindingValid(p)&&_adventureMaps?.CanContactXuanci(p.Position)==true?null:"quest283_xuanci_contact_required";
    }
    private Quest283HeldMenu? CurrentQuest283Menu(Peer peer,uint id)
    {
        if(!_quest283Menus.TryGetValue(peer.Id,out var menu))return null;
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var move=_adventureMovement?.State(id,peer.Id);
        double elapsed=_time.GetElapsedTime(menu.Started,_time.GetTimestamp()).TotalMilliseconds;
        bool valid=double.IsFinite(elapsed)&&elapsed>=0&&elapsed<Quest283Contract.MenuLifetimeMilliseconds&&menu.Wire.ExpiresUnixMs>=Now&&
            menu.CharacterId==id&&menu.Generation==p.CharacterGeneration&&menu.Position==p.Position&&menu.Wire.PlayerRevision==p.Revision&&menu.Wire.ActorRevision==a.Revision&&
            move is not null&&menu.Wire.PositionRevision==move.PositionRevision&&menu.MovementSession==move.Session&&menu.MapEpoch==(FactionTravelPolicy.Last(p)?.Sha256??"initial");
        if(valid)return menu;
        _quest283Menus.Remove(peer.Id);return null;
    }
    private string Quest283Eligibility(Peer peer,uint id,Quest283Action action)
    {
        string? authority=Quest283Authority(peer,id,true);if(authority is not null)return authority;
        string? contact=Quest283Contact(id,action);if(contact is not null)return contact;
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
        var request=new Quest283Request(new string('0',32),p.CharacterGeneration,a.Revision,p.Revision);
        if(action==Quest283Action.Accept)
        {
            if(p.Quest283 is not null)return "quest283_already_accepted";
            if(!_factionTravelEnabled)return "quest283_travel_disabled";
            var prepared=Quest283Admission.PrepareAccept(_store,id,request,Now);return prepared.Ready?"":prepared.Code;
        }
        return Quest283Transaction.FinishEligibility(_store.State,p,a,request,Now);
    }
    private Quest283State? Quest283View(Peer peer,uint id,string code,Quest283Menu? menu=null)
    {
        if(!Quest283Owner(peer,id)||_adventureMaps is null||_adventureMovement?.State(id,peer.Id) is not{} move)return null;
        var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var q=p.Quest283;var completed=q?.Completion;
        string phase=q is null?"unaccepted":completed is null?"accepted":"completed";
        bool enabled=_quest283Enabled&&_quest283 is not null&&(q is not null||p.Sect==0);
        string accept=enabled?Quest283Eligibility(peer,id,Quest283Action.Accept):"quest283_disabled";
        string finish=enabled?Quest283Eligibility(peer,id,Quest283Action.Finish):"quest283_disabled";
        var view=new Quest283State{Enabled=enabled,Saved=AllBusinessSaved,CharacterId=id,Generation=p.CharacterGeneration,ActorRevision=a.Revision,PlayerRevision=p.Revision,
            PositionRevision=move.PositionRevision,GsMap=p.Position.Map,ClientMap=_adventureMaps.Descriptor(p.Position.Map).ClientMap,MovementSession=move.Session,
            MapEpoch=FactionTravelPolicy.Last(p)?.Sha256??"initial",Phase=phase,Code=code,Experience=p.Experience,Sect=p.Sect,
            Task=new(283,Quest283Contract.TaskName,Quest283Contract.Yesou,Quest283Contract.XuanCi,phase=="accepted",phase=="completed",q is not null,
                accept.Length==0,finish.Length==0,accept,finish,Quest283HostSource.AcceptDialogue,[]),
            AcceptanceOperationId=q?.Acceptance.Data.Request.RequestId??"",AcceptanceReceiptSha256=q?.Acceptance.Sha256??"",
            CompletionOperationId=completed?.Data.Request.RequestId??"",CompletionReceiptSha256=completed?.Sha256??"",
            CompletionExperience=completed is null?0:completed.Data.ExperienceAfter-completed.Data.ExperienceBefore,Menu=menu};
        // Eligibility callbacks may read time again. Never return an identity
        // snapshot after an ownership failure observed while constructing it.
        return Quest283Owner(peer,id)?view:null;
    }
    private void SendQuest283Reply(Peer peer,uint id,ushort opcode,string requestId,bool accepted,string code,string operation="",bool replay=false,Quest283Menu? menu=null,bool? savedOverride=null)
    {
        var view=Quest283View(peer,id,code,menu);
        if(view is null){accepted=false;code="not_selected";replay=false;}
        else if(savedOverride==false)view=view with{Saved=false};
        Send(peer,Quest283Op.Reply,new Quest283Reply{RequestId=requestId,RequestOpcode=opcode,Accepted=accepted,Saved=view?.Saved??AllBusinessSaved,
            Code=code,OperationId=operation,WasReplay=replay,State=view});
    }
    private void HandleQuest283(Peer peer,uint id,Packet packet,string requestId)
    {
        if(!Quest283Hex(requestId,32))throw new InvalidDataException("quest283_request_id_invalid");
        if(!Quest283Owner(peer,id)) {SendQuest283ActorFreeFailure(peer,packet.Opcode,requestId,"not_selected");return;}
        if(_quest283Intent is not null){SendQuest283ActorFreeFailure(peer,packet.Opcode,requestId,"quest283_reentry");return;}
        if(packet.Opcode==Quest283Op.StateRequest)
        {
            Read<Quest283StateRequest>(packet);
            SendQuest283Reply(peer,id,packet.Opcode,requestId,true,"state");
            // Walking advances actor/player revisions without a Business State tick.
            // Refresh that authority cache for the existing strict journal/open gates.
            State(peer, "");
            return;
        }
        if(packet.Opcode==Quest283Op.Open)
        {
            var q=Read<Quest283OpenRequest>(packet);InvalidateStarterSessions(peer);_ordinaryStorage?.Invalidate(peer.Id);
            if(_travelSelections.TryGetValue(peer.Id,out var travel))travel.Menu=null;
            if(q.NpcKey is not(Quest283Contract.Yesou or Quest283Contract.XuanCi)||q.Generation<1||q.ExpectedActorRevision<1||q.ExpectedPlayerRevision<1||q.ExpectedPositionRevision<1||
                !Quest283Hex(q.MovementSession,32)||!Quest283Epoch(q.MapEpoch))throw new InvalidDataException("quest283_request_invalid");
            var action=q.NpcKey==Quest283Contract.Yesou?Quest283Action.Accept:Quest283Action.Finish;
            string? denied=Quest283Authority(peer,id,true)??Quest283Expectations(peer,id,q.Generation,q.ExpectedActorRevision,q.ExpectedPlayerRevision,q.ExpectedPositionRevision,q.MovementSession,q.MapEpoch);
            if(denied is null){string eligibility=Quest283Eligibility(peer,id,action);if(eligibility.Length>0)denied=eligibility;}
            if(denied is not null){SendQuest283Reply(peer,id,packet.Opcode,requestId,false,denied);return;}
            bool accept=action==Quest283Action.Accept;var menu=new Quest283Menu(TravelToken(),q.NpcKey,accept?"野叟":"玄慈",accept?24849u:15280u,accept?1116u:1252u,
                accept?Quest283Contract.Accept:Quest283Contract.Finish,q.ExpectedActorRevision,q.ExpectedPlayerRevision,q.ExpectedPositionRevision,checked(Now+Quest283Contract.MenuLifetimeMilliseconds));
            _quest283Menus[peer.Id]=new(id,q.Generation,q.MovementSession,q.MapEpoch,_store.State.AdventurePlayers[id].Position,_time.GetTimestamp(),menu);
            SendQuest283Reply(peer,id,packet.Opcode,requestId,true,"menu_opened",menu:menu);return;
        }
        var commit=Read<Quest283CommitRequest>(packet);
        if(!Quest283Hex(commit.OperationId,32)||!Quest283Hex(commit.MenuToken,64)||commit.Action is not(Quest283Contract.Accept or Quest283Contract.Finish)||
            commit.Generation<1||commit.ExpectedActorRevision<1||commit.ExpectedPlayerRevision<1||commit.ExpectedPositionRevision<1||!Quest283Hex(commit.MovementSession,32)||!Quest283Epoch(commit.MapEpoch))
            throw new InvalidDataException("quest283_request_invalid");
        if(!_quest283Enabled||_quest283 is null){SendQuest283Reply(peer,id,packet.Opcode,requestId,false,"quest283_disabled",commit.OperationId);return;}
        var request=new Quest283Request(commit.OperationId,commit.Generation,commit.ExpectedActorRevision,commit.ExpectedPlayerRevision){HostIntentSha256=Quest283HostSource.IntentHash(commit)};
        var previousIntent=_quest283Intent;_quest283Intent=commit;Quest283Result result;
        try{result=_quest283.Apply(new(id,_store.State.AdventurePlayers[id].CharacterGeneration,peer.Account!,peer.Id),commit.Action==Quest283Contract.Accept?Quest283Action.Accept:Quest283Action.Finish,request);}
        finally{_quest283Intent=previousIntent;}
        if(ObserveUnpublishedRecovery())return;
        if(result.Accepted&&!result.WasReplay)
        {
            // A fully durable mutation always retires the old capabilities,
            // even if ownership expires immediately after final publication.
            _quest283Menus.Remove(peer.Id);InvalidateStarterSessions(peer);_ordinaryStorage?.Invalidate(peer.Id);peer.ClearReplies();
            _activeSkills?.RetireIdleTravelContext(id);
        }
        if(result.Accepted&&!result.WasReplay)
        {
            PublishCommittedQuest283(peer,id,packet.Opcode,requestId,commit.OperationId,result);return;
        }
        SendQuest283Reply(peer,id,packet.Opcode,requestId,result.Accepted,result.Code,commit.OperationId,result.WasReplay,savedOverride:result.Saved);
    }
    private void RetireCommittedQuest283Peer(Peer peer)
    {
        peer.TravelTerminalSince=Now;peer.EnterTravelTerminal();DetachTravelPeer(peer);
    }
    private void PublishCommittedQuest283(Peer peer,uint id,ushort opcode,string requestId,string operation,Quest283Result result)
    {
        // Construct this peer's complete bounded publication before enqueueing
        // any of it. Keep existing wire order. Other peers can observe the valid
        // committed canonical world under their own normal authority gates.
        if(peer.Quest283PublicationFrames is not null)throw new InvalidOperationException("quest283_publication_reentry");
        List<byte[]> pending=[];peer.Quest283PublicationFrames=pending;
        try
        {
            SendQuest283Reply(peer,id,opcode,requestId,true,result.Code,operation,savedOverride:result.Saved);
            var capture=peer.Capture;peer.Capture=null;
            try{PublishStarterStoryChanged(peer);State(peer,"");PublishAdventureWorlds();}
            finally{peer.Capture=capture;}
        }
        catch
        {
            // A view failure cannot undo an already durable quest or leave an
            // old peer live. Preserve the exception and close this connection.
            peer.Quest283PublicationFrames=null;RetireCommittedQuest283Peer(peer);peer.Close();throw;
        }
        finally{peer.Quest283PublicationFrames=null;}
        if(ObserveUnpublishedRecovery())return;
        // Final authorization linearization point. No further authority/time
        // reads or snapshot construction occur before this batch is enqueued.
        if(!Quest283Owner(peer,id))
        {
            pending.Clear();RetireCommittedQuest283Peer(peer);
            peer.Enqueue(FrameCodec.EncodeJson(Quest283Op.Reply,new Quest283Reply{RequestId=requestId,RequestOpcode=opcode,
                Accepted=false,Saved=AllBusinessSaved,Code="not_selected",OperationId=operation}),travelSafe:true,actorFree:true);
            PublishAdventureWorlds();return;
        }
        // Bind this exact selected identity and revocable ticket at the existing
        // final socket-write gate. A queued batch is not permission forever.
        peer.AuthorizeQuest283Publication(_tickets[peer.TokenHash!]);
        foreach(byte[] frame in pending)peer.Enqueue(frame);
    }
    private void PublishQuest283Changed(Peer peer,uint id)
    {
        var view=Quest283View(peer,id,"");if(view is null)return;
        Send(peer,Quest283Op.Changed,new Quest283Changed{State=view});
    }
    private bool ReplayQuest283(Peer peer,Packet packet,string requestId,Cached cached)
    {
        if(!Quest283Opcode(packet.Opcode))return false;
        var old=cached.Frames.Where(f=>BinaryPrimitives.ReadUInt16LittleEndian(f.AsSpan(2))==Quest283Op.Reply)
            .Select(f=>WireJson.Decode<Quest283Reply>(f.AsSpan(4))).SingleOrDefault();
        if(peer.Character is not uint id||!Quest283Owner(peer,id)) {SendQuest283ActorFreeFailure(peer,packet.Opcode,requestId,"not_selected");return true;}
        // Definite prior failures stay failures for this exact RPC identity.
        // A new transport ID is needed to retry changed transient conditions.
        if(old is{Accepted:false}){SendQuest283Reply(peer,id,packet.Opcode,requestId,false,old.Code,old.OperationId);return true;}
        if(packet.Opcode==Quest283Op.StateRequest){HandleQuest283(peer,id,packet,requestId);return true;}
        if(packet.Opcode==Quest283Op.Commit){HandleQuest283(peer,id,packet,requestId);return true;}
        var request=Read<Quest283OpenRequest>(packet);var menu=CurrentQuest283Menu(peer,id);
        string? denied=Quest283Authority(peer,id,true);
        if(denied is null&&menu is not null&&old?.State?.Menu?.Token==menu.Wire.Token&&request.NpcKey==menu.Wire.NpcKey)
            SendQuest283Reply(peer,id,packet.Opcode,requestId,true,"menu_opened",menu:menu.Wire);
        else SendQuest283Reply(peer,id,packet.Opcode,requestId,false,denied??"quest283_menu_stale");
        return true;
    }
    private Quest283StoryLink? Quest283StoryLinkFor(StarterStoryView view)
    {
        if(!_store.State.AdventurePlayers.TryGetValue(view.CharacterId,out var p)||p.Quest283 is not{} q||p.Revision!=view.Revision||p.CharacterGeneration!=view.Generation)return null;
        var completed=q.Completion;
        return new(Quest283Contract.Policy,Quest283Contract.SourcePrizeSha256,view.CharacterId,view.Generation,_store.State.Gameplay.Actors[view.CharacterId].Revision,view.Revision,
            completed is null?"accepted":"completed",q.Acceptance.Data.Request.RequestId,q.Acceptance.Sha256,completed?.Data.Request.RequestId??"",completed?.Sha256??"",
            completed is null?0:completed.Data.ExperienceAfter-completed.Data.ExperienceBefore);
    }
}
