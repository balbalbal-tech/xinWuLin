using Jianxia2.BusinessHost.CombatSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly CombatSkillService? _combatSkills;
    internal CombatSkillService? CombatSkills=>_combatSkills;
    private static bool CombatSkillOpcode(ushort op)=>op is CombatSkillOp.StateRequest or CombatSkillOp.LearnOrUpgrade or CombatSkillOp.Remove or CombatSkillOp.Suspend or CombatSkillOp.Resume;
    private void HandleCombatSkill(Peer peer,uint id,Packet packet,string requestId)
    {
        if(packet.Opcode==CombatSkillOp.StateRequest)
        {
            Read<EmptyRequest>(packet);
            var view=_combatSkills?.Snapshot(id)??new CombatSkillState{CharacterId=id,Generation=_store.State.Gameplay.Actors[id].Generation,Saved=AllBusinessSaved,Code="combat_skills_not_enabled"};
            Send(peer,CombatSkillOp.State,view with{RequestId=requestId,Saved=view.Saved&&AllBusinessSaved});return;
        }
        var request=Read<CombatSkillRequest>(packet);
        string code=_combatSkills is null?"combat_skills_not_enabled":!_combatSkills.Checkpoint()?"combat_save_pending":
            !AllBusinessSaved?"combat_other_source_save_pending":!HasLiveIdentity(peer)?"combat_owner_required":
            !_store.State.AdventurePlayers.ContainsKey(id)?"combat_adventure_required":
            _adventureMovement?.State(id,peer.Id)?.Moving==true?"combat_movement_active":
            _npc.HasOwnedInteraction(new(id,_store.State.Gameplay.Actors[id].Generation))?"combat_other_interaction_active":"";
        CombatSkillReply result=code.Length>0?new(){Accepted=false,Saved=AllBusinessSaved,Code=code,State=_combatSkills?.Snapshot(id)}:
            _combatSkills!.Command(id,packet.Opcode,request);
        bool globallySaved=result.Saved&&AllBusinessSaved;
        Send(peer,CombatSkillOp.Reply,result with{RequestId=requestId,RequestOpcode=packet.Opcode,Saved=globallySaved,
            State=result.State is { } currentState?currentState with{Saved=globallySaved}:null});
        if(result.Accepted){State(peer,"");PublishAdventureWorlds();}
    }
    private void TickCombatSkills(IReadOnlySet<uint> owners)
    {
        if(_combatSkills is null)return;
        var changed=_combatSkills.Tick(owners).ToHashSet();
        // A different producer can become dirty after the lifecycle's earlier
        // barrier. Retain recovery notices until the actual published state
        // can truthfully say globally Saved=true; a Saved=false push must not
        // consume the only notification that unlocks the client's controls.
        if(AllBusinessSaved)changed.UnionWith(_combatSkills.TakeRecoveredCheckpointActors());
        foreach(uint id in changed)
        {
            if(!_selected.TryGetValue(id,out long peerId)||!_peers.TryGetValue(peerId,out var peer)||!HasLiveIdentity(peer))continue;
            var capture=peer.Capture;peer.Capture=null;
            try{Send(peer,CombatSkillOp.Changed,_combatSkills.Snapshot(id) with{Saved=AllBusinessSaved});State(peer,"");}
            finally{peer.Capture=capture;}
        }
        if(changed.Count>0)PublishAdventureWorlds();
    }
    private void ObserveCombatHpRevision(CombatHpRevision change)
    {
        if(!_selected.TryGetValue(change.CharacterId,out long owner)||!_peers.TryGetValue(owner,out var peer)||
            peer.Character!=change.CharacterId||!HasLiveIdentity(peer))return;
        _adventureMovement?.ObserveHpRevision(change.CharacterId,owner,change.Generation,
            change.BeforeRevision,change.AfterRevision,change.Position,change.BeforeHp,change.AfterHp);
    }
}
