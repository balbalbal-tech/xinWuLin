using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.WantedQuest;
namespace Jianxia2.BusinessHost;
internal sealed partial class OnlineState
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<uint,StoredOrdinaryThirdLesson>? OrdinaryThirdLessons {get;set;}
}
internal sealed partial class BusinessStore
{
    internal bool ThirdLessonUnpublished {get;private set;}
    private bool thirdLessonWriting,thirdLessonReplacementAttempted;
    // No caller-supplied publication callback: publication is one dictionary assignment.
    internal void CommitThirdCombatLesson(OnlineState proposal,Action validateContext)
    {
        if(PendingWantedMapEntry is not null || SecondLessonUnpublished || WholeTransitionUnpublished ||
            ThirdLessonUnpublished || thirdLessonWriting || secondLessonWriting || HasUnpublishedDurableSnapshot?.Invoke()==true)
            throw new InvalidOperationException("third_lesson_transition_pending");
        var canonical=State;
        string before=PreparedWholeTransition.Fingerprint(canonical);
        var held=canonical.OrdinaryThirdLessons;
        OrdinaryThirdLessonPolicy.RequireRetained(canonical,proposal);
        var resolved=WantedMapEntryPersistence.RemoveResolved(proposal);
        Validate(proposal);ValidateHeldDomain(proposal);
        if(proposal.OrdinaryThirdLessons is not{} next || next.Count!=(held?.Count??0)+1)
            throw new InvalidDataException("third_lesson_proposal_shape");
        // Apart from the existing resolved map-entry cleanup, all other serialized
        // domains must remain byte-equivalent. No resource,
        // revision, RNG, lesson35/36 or target changes can ride this transaction.
        var only=SecondCombatLessonPolicy.Copy(canonical);only.OrdinaryThirdLessons=SecondCombatLessonPolicy.Copy(next);
        WantedMapEntryPersistence.RemoveResolved(only);
        if(PreparedWholeTransition.Fingerprint(only)!=PreparedWholeTransition.Fingerprint(proposal) ||
            !OnlineSnapshotCapacity.CanCommitStaged(proposal,OnlineSnapshotCapacity.ProtectedBytes(canonical)))
            throw new InvalidDataException("third_lesson_proposal_or_capacity");
        void Fence()
        {
            if(!ReferenceEquals(State,canonical) || !ReferenceEquals(canonical.OrdinaryThirdLessons,held) ||
                PreparedWholeTransition.Fingerprint(canonical)!=before)
                throw new InvalidOperationException("third_lesson_stale_snapshot");
            validateContext();
        }
        Fence();thirdLessonReplacementAttempted=false;thirdLessonWriting=true;
        try
        {
            Write(proposal,validateWholeContext:Fence,thirdLessonCommit:true);
            ThirdLessonUnpublished=true;
            Fence();
            canonical.OrdinaryThirdLessons=only.OrdinaryThirdLessons;
            foreach(var movement in resolved)canonical.WantedMapEntries.Remove(movement.CharacterId);
            ThirdLessonUnpublished=false;
        }
        catch { if(thirdLessonReplacementAttempted)ThirdLessonUnpublished=true;throw; }
        finally { thirdLessonWriting=false; }
    }
}
