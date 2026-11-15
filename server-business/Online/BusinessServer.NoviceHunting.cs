using System.Buffers.Binary;
using Jianxia2.BusinessHost.OrdinaryPractice;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly Dictionary<long, NoviceHuntingSession> _noviceHuntingSessions = [];
    private sealed record NoviceHuntingSession(string Token, uint CharacterId, int Generation, long Revision,
        AdventurePosition Position, string MovementSession, long Started, long ExpiresUnixMs);
    private static bool NoviceHuntingOpcode(ushort op) => op is NoviceHuntingOp.StateRequest or NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup or OrdinaryPracticeOp.Begin or OrdinaryPracticeOp.ClaimGrant;
    private bool NoviceHuntingEnabled => _starterStoryEnabled && _starterStory?.NoviceHuntingEnabled == true;
    private string? NoviceHuntingAdmission(StarterStoryCaller caller)
    {
        if (!NoviceHuntingEnabled) return "novice_hunting_not_enabled";
        string? code = StarterStoryAdmission(caller);
        if (code is not null) return code;
        return _adventureMovement?.IsFullyStopped(caller.CharacterId, caller.OwnerToken) == true ? null : "starter_movement_active";
    }
    private void HandleNoviceHunting(Peer peer, Packet packet, string requestId)
    {
        object request = packet.Opcode == NoviceHuntingOp.StateRequest ? Read<EmptyRequest>(packet) : Read<NoviceHuntingAttackRequest>(packet);
        var caller = StarterCaller(peer);
        string? code = caller is null ? "adventure_character_required" : NoviceHuntingAdmission(caller);
        if (code is not null)
        {
            _noviceHuntingSessions.Remove(peer.Id);
            SendNoviceHuntingReply(peer, packet.Opcode, requestId, false, code, caller); return;
        }
        if (request is EmptyRequest)
        {
            SendNoviceHuntingReply(peer, packet.Opcode, requestId, true, "", caller); return;
        }
        var command = (NoviceHuntingAttackRequest)request;
        if((packet.Opcode==OrdinaryPracticeOp.Begin||_store.State.AdventurePlayers[caller!.CharacterId].OrdinaryPractice is not null)&&(command.Version is not (1 or 2)||!OrdinaryPracticePolicy.RequestValid(requestId)))
        {SendNoviceHuntingReply(peer,packet.Opcode,requestId,false,"ordinary_practice_command_invalid",caller);return;}
        // Durable receipt lookup precedes session expiry. A reconnect never creates a second life for the same accepted command.
        if(TryReplayPractice(peer,caller!,packet.Opcode,requestId,command))return;
        code = NoviceHuntingSessionCode(peer, caller!, command.Session, command.ExpectedRevision);
        if (code is not null) { SendNoviceHuntingReply(peer, packet.Opcode, requestId, false, code, caller); return; }
        var player = _store.State.AdventurePlayers[caller!.CharacterId];
        long beforeRevision = player.Revision; var position = player.Position;
        StarterStory.StarterStoryReply result;NoviceHuntingRecovery? recovery=null;
        if((packet.Opcode==NoviceHuntingOp.Attack||packet.Opcode==OrdinaryPracticeOp.Begin)&&_activeSkills?.HasPending(caller.CharacterId)==true)
            result=new(false,AllBusinessSaved,"active_cast_pending",null,[]);
        else if(packet.Opcode==OrdinaryPracticeOp.ClaimGrant)
            result=_starterStory!.ClaimPracticeGrant(caller,requestId,command,_adventureMovement!.State(caller.CharacterId,peer.Id)!.Session);
        else if(packet.Opcode==OrdinaryPracticeOp.Begin&&command.Version==2&&!RabbitHostEnabled)
            result=new(false,AllBusinessSaved,"practice_skill_scope_unavailable",null,[]);
        else if(packet.Opcode==OrdinaryPracticeOp.Begin)
            result=_starterStory!.BeginPractice(caller,requestId,command,_adventureMovement!.State(caller.CharacterId,peer.Id)!.Session);
        else if(player.OrdinaryPractice is not null)
            result=packet.Opcode==NoviceHuntingOp.Pickup?new(false,AllBusinessSaved,"ordinary_practice_no_loot",null,[]):
                _starterStory!.AttackPractice(caller,requestId,command,_adventureMovement!.State(caller.CharacterId,peer.Id)!.Session);
        else if(packet.Opcode==NoviceHuntingOp.Attack&&player.NoviceHunting?.Combat is not null)
            (result,recovery)=AttackLiveRabbit(peer,caller,command);
        else result = packet.Opcode==NoviceHuntingOp.Pickup ? _starterStory!.PickupRabbit(caller,command.TargetId,command.TargetGeneration,command.ExpectedRevision) : _starterStory!.AttackRabbit(caller, command.TargetId, command.TargetGeneration, command.ExpectedRevision);
        if (result.Accepted&&result.Saved)
        {
            InvalidateStarterSessions(peer);
            // The command required an actually stopped movement session. Updating
            // this observed revision preserves no route or movement budget.
            _adventureMovement!.ObserveStoppedRevision(caller.CharacterId, peer.Id, caller.Generation, beforeRevision, player.Revision, position);
        }
        SendNoviceHuntingReply(peer, packet.Opcode, requestId, result.Accepted, result.Code, caller, result.Saved,recovery);
        if (result.Accepted&&result.Saved)
        {
            var capture = peer.Capture; peer.Capture = null;
            try { if(player.OrdinaryPractice?.Rounds.Any(r=>r.SkillTimeline is not null)==true&&_store.State.ActiveSkills.ContainsKey(caller.CharacterId))Send(peer,ActiveSkillOp.Changed,ActiveSkillView(peer,caller.CharacterId));
                else if(player.NoviceHunting?.Combat is not null){if(packet.Opcode==NoviceHuntingOp.Attack)PublishActiveSkillMutations();else Send(peer,ActiveSkillOp.Changed,ActiveSkillView(peer,caller.CharacterId));} PublishStarterStoryChanged(peer); PublishNoviceHuntingChanged(peer); State(peer, ""); PublishAdventureWorlds(); }
            finally { peer.Capture = capture; }
        }
    }
    private (StarterStory.StarterStoryReply Result,NoviceHuntingRecovery? Recovery) AttackLiveRabbit(Peer peer,StarterStoryCaller caller,NoviceHuntingAttackRequest command)
    {
        if(!RabbitHostEnabled||_activeSkills is null)return(new(false,AllBusinessSaved,"rabbit_skill_not_enabled",null,[]),null);
        if(command.TargetId is <1 or >10||command.TargetGeneration!=1)return(new(false,AllBusinessSaved,"rabbit_target_stale",null,[]),null);
        var p=_store.State.AdventurePlayers[caller.CharacterId];var target=p.NoviceHunting!.Rabbits.Single(r=>r.Id==command.TargetId);
        var position=NoviceContacts.RabbitPosition(command.TargetId);
        string code=target.Hp<=0?"rabbit_dead":Now<p.NoviceHunting.NextAttackUnixMs?"rabbit_cooldown":
            _adventureNavigation?.Contains(position)!=true||_adventureNavigation.ContainsSegment(p.Position,position)!=true||
            AdventureNavigation.Distance(AdventureNavigation.Project(p.Position),AdventureNavigation.Project(position))>1.5?"rabbit_out_of_range":"";
        if(code.Length>0)return(new(false,AllBusinessSaved,code,null,[]),null);
        try
        {
            EnsureWholeHostContext(caller.CharacterId);
            var proposal=_activeSkills.PrepareRabbitBasic(_activeSkills.CurrentWholeProposalContext(caller.CharacterId),command.TargetId,Now);
            var applied=_activeSkills.ApplyWholeTransition(_store,proposal);
            if(applied.Applied)return(new(true,true,"",null,[]),null);
            if(_activeSkills.DiscardRejectedRabbitBasic(_store,proposal))
                return(new(false,false,applied.Code=="whole_proposal_save_failed"?"rabbit_save_failed":applied.Code,null,[]),null);
            _activeSkills.RequireRabbitBasicColdRecovery(_store,proposal);
            return(new(true,false,"rabbit_commit_recovery_required",null,[]),
                new(2,NoviceHuntingRecovery.ContractPolicy,LiveRabbitPolicy.Reference(p,command.TargetId),command.ExpectedRevision));
        }
        catch(InvalidOperationException e){return(new(false,AllBusinessSaved,e.Message,null,[]),null);}
        catch(InvalidDataException e){return(new(false,AllBusinessSaved,e.Message,null,[]),null);}
        catch(IOException){return(new(false,false,"rabbit_save_pending",null,[]),null);}
    }
    private string? NoviceHuntingSessionCode(Peer peer, StarterStoryCaller caller, string token, long revision)
    {
        if (!_noviceHuntingSessions.TryGetValue(peer.Id, out var held) || token != held.Token) return "novice_hunting_session_stale";
        double elapsed = _time.GetElapsedTime(held.Started, _time.GetTimestamp()).TotalSeconds;
        if (!double.IsFinite(elapsed) || elapsed < 0 || elapsed >= StarterMenuLifetimeSeconds)
        { _noviceHuntingSessions.Remove(peer.Id); return "novice_hunting_session_expired"; }
        var movement = _adventureMovement?.State(caller.CharacterId, peer.Id);
        if (held.CharacterId != caller.CharacterId || held.Generation != caller.Generation ||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) || player.CharacterGeneration != held.Generation ||
            player.Revision != held.Revision || player.Position != held.Position || movement is null || movement.Session != held.MovementSession ||
            !movement.Saved || !_adventureMovement!.IsFullyStopped(caller.CharacterId, peer.Id))
        { _noviceHuntingSessions.Remove(peer.Id); return "novice_hunting_session_stale"; }
        return revision == held.Revision ? null : "starter_revision_stale";
    }
    private NoviceHuntingState? CurrentNoviceHunting(Peer peer, StarterStoryCaller? caller)
    {
        if (caller is null || NoviceHuntingAdmission(caller) is not null) return null;
        var view = _starterStory!.HuntingView(caller); if (view is null) return null;
        if(view.Practice is{} practice&&!RabbitHostEnabled)view=view with{Practice=practice with{CanBeginSkills=false,SkillCode="practice_skill_scope_unavailable"}};
        var player = _store.State.AdventurePlayers[caller.CharacterId];
        var movement = _adventureMovement!.State(caller.CharacterId, peer.Id)!;
        // Before adoption/after turn-in the state is readable but has no mutation token.
        if (!view.Adopted) return view with { MovementSession = movement.Session };
        if (!_noviceHuntingSessions.TryGetValue(peer.Id, out var held) ||
            NoviceHuntingSessionCode(peer, caller, held.Token, held.Revision) is not null)
        {
            held = new(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), caller.CharacterId, caller.Generation, player.Revision,
                player.Position, movement.Session, _time.GetTimestamp(), checked(Now + StarterMenuLifetimeSeconds * 1000));
            _noviceHuntingSessions[peer.Id] = held;
        }
        return view with { Session = held.Token, SessionExpiresUnixMs = held.ExpiresUnixMs, MovementSession = movement.Session };
    }
    private void SendNoviceHuntingReply(Peer peer, ushort opcode, string requestId, bool accepted, string code,
        StarterStoryCaller? caller, bool saved = true,NoviceHuntingRecovery? recovery=null)
    {
        var view = recovery is null?CurrentNoviceHunting(peer, caller):null;
        Send(peer, NoviceHuntingOp.Reply, new NoviceHuntingReply
        {
            RequestId = requestId, RequestOpcode = opcode, Enabled = NoviceHuntingEnabled, Accepted = accepted && (view is not null||recovery is not null), Saved = saved && AllBusinessSaved,
            Code = accepted && view is null&&recovery is null ? "starter_actor_unavailable" : code, State = view,Recovery=recovery
        });
    }
    private void PublishNoviceHuntingChanged(Peer peer)
    {
        if (!NoviceHuntingEnabled || !HasLiveIdentity(peer)) return;
        var view = CurrentNoviceHunting(peer, StarterCaller(peer));
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, NoviceHuntingOp.Changed, new NoviceHuntingReply { RequestOpcode = NoviceHuntingOp.Changed,
            Enabled = true, Accepted = view is not null, Saved = AllBusinessSaved, State = view }); }
        finally { peer.Capture = capture; }
    }
    private bool ReplayNoviceHunting(Peer peer, Cached cached)
    {
        if (!NoviceHuntingOpcode(cached.Op)) return false;
        foreach (byte[] frame in cached.Frames)
        {
            if (BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)) != NoviceHuntingOp.Reply) { peer.Enqueue(frame); continue; }
            var reply = WireJson.Decode<NoviceHuntingReply>(frame.AsSpan(4));
            if(reply.Recovery is {} recovery)
            {
                var session=CaptureWholeHostSession(recovery.Target.CharacterId);
                if(session is null||session.PeerId!=peer.Id||session.Generation!=recovery.Target.CharacterGeneration)
                    reply=reply with{Recovery=null,Accepted=false,Code="starter_owner_required",State=null};
            }
            var view = CurrentNoviceHunting(peer, StarterCaller(peer));
            Send(peer, NoviceHuntingOp.Reply, reply with { WasReplay = true, Saved = AllBusinessSaved,
                Accepted = reply.Accepted && (view is not null||reply.Recovery is not null), Code = reply.Accepted && view is null&&reply.Recovery is null ? "starter_actor_unavailable" : reply.Code, State = reply.Recovery is null?view:null });
        }
        return true;
    }
    private void ExpireNoviceHuntingSessions()
    {
        foreach (long owner in _noviceHuntingSessions.Keys.ToArray())
        {
            if (!_peers.TryGetValue(owner, out var peer)) { _noviceHuntingSessions.Remove(owner); continue; }
            var caller = StarterCaller(peer); var held = _noviceHuntingSessions[owner];
            if (caller is null || NoviceHuntingAdmission(caller) is not null || NoviceHuntingSessionCode(peer, caller, held.Token, held.Revision) is not null)
            { _noviceHuntingSessions.Remove(owner); PublishNoviceHuntingChanged(peer); }
        }
    }
}
