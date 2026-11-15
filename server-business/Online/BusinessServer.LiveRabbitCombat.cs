using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly HashSet<uint> _pendingLegacyWholeLogouts=[];
    private bool RabbitHostEnabled=>_ordinaryCombatEnabled&&NoviceHuntingEnabled;
    private string RabbitHostCastFence(Peer peer,uint id,ActiveSkillCastRequest request)
    {
        if(request.PracticeTarget is{} practice)
        {
            if(request.RabbitTarget is not null||!RabbitHostEnabled||!ActiveSkillService.PracticeSkillOwner(_store.State,id))return "practice_skill_scope_unavailable";
            if(practice.LocalId is <1 or >10)return "practice_skill_target_stale";
            var player=_store.State.AdventurePlayers[id];var point=NoviceContacts.RabbitPosition(practice.LocalId);
            return _adventureNavigation?.Contains(point)==true&&_adventureNavigation.ContainsSegment(player.Position,point)?"":"rabbit_out_of_range";
        }
        if(request.RabbitTarget is null)return "";
        if(!RabbitHostEnabled)return "rabbit_skill_not_enabled";
        if(!ActiveSkillService.RabbitScopeEligible(_store.State,id))return "rabbit_skill_scope_unavailable";
        if(request.RabbitTarget.LocalId is <1 or >10)return "rabbit_target_stale";
        var p=_store.State.AdventurePlayers[id];var pos=NoviceContacts.RabbitPosition(request.RabbitTarget.LocalId);
        if(_adventureNavigation?.Contains(pos)!=true||_adventureNavigation.ContainsSegment(p.Position,pos)!=true)
            return "rabbit_out_of_range";
        return "";
    }
    private void EnsureWholeHostContext(uint id)
    {
        if(_activeSkills is null)return;
        if(!_activeSkills.HasWholeProposalContext(id)){_activeSkills.BeginWholeProposalSession(id);return;}
        var current=_activeSkills.CurrentWholeProposalContext(id);
        if(current.Session==CaptureWholeHostSession(id))return;
        var result=_activeSkills.ApplyWholeTransition(_store,_activeSkills.PrepareWholeLifecycleTransition(current,
            CaptureWholeHostSession(id) is null?WholeLifecycleChange.Logout:WholeLifecycleChange.SessionReplacement,Now));
        if(!result.Applied)throw new IOException(result.Code);
        // Selection binds movement before draining any cold/replacement notice.
    }
    private bool StageHostWholeLifecycle(uint id,WholeLifecycleChange change)
    {
        if(_activeSkills is null)return true;
        if(!_activeSkills.HasWholeProposalContext(id))
        {
            if(!_activeSkills.HasPending(id))return true;
            try
            {
                _activeSkills.InterruptWhole(id,change==WholeLifecycleChange.Movement?"movement":change==WholeLifecycleChange.MapChanged?"map_changed":"logout");
                if(_activeSkills.IsSaved)return true;
            }
            catch(InvalidOperationException){ }
            if(change==WholeLifecycleChange.Logout)_pendingLegacyWholeLogouts.Add(id);
            return false;
        }
        try
        {
            var proposal=_activeSkills.PrepareWholeLifecycleTransition(_activeSkills.CurrentWholeProposalContext(id),change,Now);
            var result=_activeSkills.ApplyWholeTransition(_store,proposal);
            if(result.Applied)PublishActiveSkillMutations();
            return result.Applied;
        }
        catch(InvalidOperationException){return false;}
        catch(IOException){return false;}
    }
    // This retry gate runs before Checkpoint and other state producers. A
    // retained failed impact cannot be checkpointed over, and a revoked session
    // supersedes it with cancellation from the unchanged canonical before state.
    private bool RetryHostWholeProposals()
    {
        if(_activeSkills is null)return true;
        if(_activeSkills.WholeProposalFaulted)return false;
        // A retained global proposal is always reconciled first. An unrelated
        // disconnected owner cannot starve its retry while the store is held.
        var retainedOwner=_activeSkills.HeldWholeOwner;
        var ids=_activeSkills.WholeProposalOwners().OrderBy(id=>retainedOwner==id?0:1).ToArray();
        foreach(uint id in ids)
        {
            var context=_activeSkills.CurrentWholeProposalContext(id);var session=CaptureWholeHostSession(id);
            if(context.Session!=session)
            {
                if(!StageHostWholeLifecycle(id,session is null?WholeLifecycleChange.Logout:WholeLifecycleChange.SessionReplacement))return false;
            }
            if(_activeSkills.HeldWholeOwner==id&&_activeSkills.NeedsWholeLifecycleSeal)
            {
                try{_ = _activeSkills.RetryRetainedWholeLifecycle(Now);}
                catch(InvalidOperationException){return false;}
                catch(IOException){return false;}
            }
            if(_activeSkills.RetainedWholeProposal is {} held&&held.CharacterId==id)
            {
                long before=_store.State.AdventurePlayers[id].Revision;
                var result=_activeSkills.ApplyWholeTransition(_store,held);
                if(!result.Applied)return false;
                PublishCommittedWhole(id,before);
            }
        }
        foreach(uint id in _pendingLegacyWholeLogouts.ToArray())
        {
            if(_activeSkills.RetainedWholeProposal is not null)return false;
            if(_activeSkills.HasPending(id))_activeSkills.InterruptWhole(id,"logout");
            if(!_activeSkills.Checkpoint())return false;
            _pendingLegacyWholeLogouts.Remove(id);PublishActiveSkillMutations();
        }
        return !_activeSkills.WholeProposalFaulted;
    }
    private void TickHostWholeProposals()
    {
        if(_activeSkills is null||!AllBusinessSaved)return;
        foreach(uint id in _activeSkills.WholeProposalOwners())
        {
            if(CaptureWholeHostSession(id) is null)continue;
            // Finite32-cast domain with at most64 expiry+impact actions. The loop
            // re-resolves canonical IDs after each individually durable +1 stage.
            for(int n=0;n<128&&AllBusinessSaved;n++)
            {
                var proposal=_activeSkills.PrepareNextWholeTransition(_activeSkills.CurrentWholeProposalContext(id),Now);
                if(proposal is null)break;
                long before=_store.State.AdventurePlayers[id].Revision;
                var result=_activeSkills.ApplyWholeTransition(_store,proposal);
                if(!result.Applied)break;
                PublishCommittedWhole(id,before);
            }
        }
    }
    private void PublishCommittedWhole(uint id,long beforePlayerRevision)
    {
        if(_activeSkills is null)return;
        if(_selected.TryGetValue(id,out long owner)&&_peers.TryGetValue(owner,out var peer)&&HasLiveIdentity(peer))
        {
            var p=_store.State.AdventurePlayers[id];
            if(p.Revision!=beforePlayerRevision)
            {
                if(p.Revision!=beforePlayerRevision+1)throw new InvalidOperationException("rabbit_player_revision_handoff");
                if(!_adventureMovement!.ObserveStoppedRevision(id,peer.Id,p.CharacterGeneration,beforePlayerRevision,p.Revision,p.Position))
                {_adventureMovement.Unbind(id,peer.Id);_ordinaryCombatFaulted=true;throw new InvalidOperationException("rabbit_movement_handoff_failed");}
                InvalidateStarterSessions(peer);
            }
            // Active live Death precedes the canonical hunting snapshot. Both
            // are already durable; later world reconciliation never replays it.
            PublishActiveSkillMutations();
            if(p.Revision!=beforePlayerRevision)
            {PublishNoviceHuntingChanged(peer);State(peer,"");PublishAdventureWorlds();}
        }
        else PublishActiveSkillMutations();
        // A durable terminal safe cut may release one mature opportunity.
        TickOrdinaryRetaliation();
        TickOrdinaryLethalTraining();
    }
}
