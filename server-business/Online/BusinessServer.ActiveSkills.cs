using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using System.Buffers.Binary;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly ActiveSkillService? _activeSkills;
    internal ActiveSkillService? ActiveSkills=>_activeSkills;
    private static bool ActiveSkillOpcode(ushort op)=>op is ActiveSkillOp.StateRequest or ActiveSkillOp.Cast;
    private void HandleActiveSkill(Peer peer,uint id,Packet packet,string requestId)
    {
        if(packet.Opcode==ActiveSkillOp.StateRequest)
        {
            Read<EmptyRequest>(packet);
            var view=ActiveSkillView(peer,id);
            Send(peer,ActiveSkillOp.State,view with{RequestId=requestId,Saved=view.Saved&&AllBusinessSaved});return;
        }
        var request=Read<ActiveSkillCastRequest>(packet);
        _ = RetryHostWholeProposals();
        bool retry=_activeSkills?.HasCastSequence(id,request.CastSequence)==true;
        string code=_activeSkills is null?"active_skill_not_enabled":!HasLiveIdentity(peer)?"active_owner_required":
            retry?"":!_activeSkills.Checkpoint()?"active_save_pending":!AllBusinessSaved?"active_other_source_save_pending":
            !_store.State.AdventurePlayers.ContainsKey(id)?"active_adventure_required":
            _adventureMovement?.State(id,peer.Id)?.Moving==true?"active_movement_active":
            _npc.HasOwnedInteraction(new(id,_store.State.Gameplay.Actors[id].Generation))?"active_other_interaction_active":OrdinaryCastFence(peer,id,request);
        if(code.Length==0&&!retry)code=RabbitHostCastFence(peer,id,request);
        if(code.Length==0&&!retry&&(request.RabbitTarget is not null||request.PracticeTarget is not null||_store.State.AdventurePlayers[id].OrdinaryPractice?.Rounds.Any(r=>r.SkillTimeline is not null)==true||_store.State.AdventurePlayers[id].NoviceHunting?.Combat is not null))
        {try{EnsureWholeHostContext(id);}catch(IOException){code="whole_proposal_save_pending";}}
        var reply=code.Length>0?new ActiveSkillReply{Accepted=false,Saved=AllBusinessSaved,Code=code,State=_activeSkills?.Snapshot(id)}:
            _activeSkills!.Cast(id,request);
        if(reply.Accepted&&!reply.WasReplay&&ActiveSkillService.IsOrdinaryOwner(_store.State,id))
        {var player=_store.State.AdventurePlayers[id];_adventureMovement!.ObserveStoppedRevision(id,peer.Id,player.CharacterGeneration,player.Revision-1,player.Revision,player.Position);}
        bool saved=reply.Saved&&AllBusinessSaved;
        Send(peer,ActiveSkillOp.Reply,reply with{RequestId=requestId,RequestOpcode=packet.Opcode,Saved=saved,
            State=reply.State is not null?ActiveSkillView(peer,id) with{Saved=saved}:null});
        if(reply.Accepted&&!reply.WasReplay){State(peer,"");PublishAdventureWorlds();}
    }
    private bool ReplayActiveSkill(Peer peer,Packet packet,string requestId,Cached cached)
    {
        if(packet.Opcode!=ActiveSkillOp.Cast)return false;
        if(peer.Character is not uint id||!_selected.TryGetValue(id,out long owner)||owner!=peer.Id||!HasLiveIdentity(peer))
        {Result(peer,packet.Opcode,requestId,false,"active_owner_required");return true;}
        var frame=cached.Frames.FirstOrDefault(f=>BinaryPrimitives.ReadUInt16LittleEndian(f.AsSpan(2))==ActiveSkillOp.Reply);
        if(frame is null)return false;
        var original=WireJson.Decode<ActiveSkillReply>(frame.AsSpan(4));
        if(!original.Accepted)
        {
            var current=_activeSkills is null?null:ActiveSkillView(peer,id);
            Send(peer,ActiveSkillOp.Reply,original with{WasReplay=true,Saved=AllBusinessSaved,Events=[],
                State=current is null?null:current with{Saved=AllBusinessSaved}});
            return true;
        }
        // Rebuild only this receipt response against actual save/recovery state;
        // unlike cached transport bytes it cannot keep claiming Saved=false after
        // a successful checkpoint, or rerun resource/HP/random mutations.
        HandleActiveSkill(peer,id,packet,requestId);return true;
    }
    private void TickActiveSkills()
    {
        if(_activeSkills is null)return;
        TickHostWholeProposals();
        var changed=_activeSkills.Tick().ToHashSet();
        if(AllBusinessSaved)changed.UnionWith(_activeSkills.TakeRecoveryNotices());
        PublishActiveSkillChanged(changed);
    }
    // Publication is read-only and must precede the lifecycle checkpoint gate,
    // so a failed save still exposes the already-accepted terminal prefix once.
    private void PublishActiveSkillMutations()
    {if(_activeSkills is not null)PublishActiveSkillChanged(_activeSkills.TakeWholeMutationNotices());}
    private void PublishActiveSkillChanged(IEnumerable<uint> changed)
    {
        foreach(uint id in changed)
        {
            if(!_selected.TryGetValue(id,out long owner)||!_peers.TryGetValue(owner,out var peer)||!HasLiveIdentity(peer))continue;
            var capture=peer.Capture;peer.Capture=null;
            try{Send(peer,ActiveSkillOp.Changed,ActiveSkillView(peer,id));}
            finally{peer.Capture=capture;}
        }
    }
}
