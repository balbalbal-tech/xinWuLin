using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    internal Action? AfterSecondLessonReplace{get;set;}
    private bool secondLessonUnpublished;
    // Compatibility safety signal: all existing transaction/recovery readers
    // must also stop on a third-lesson uncertain durable write. The old setter
    // controls only its own latch and can never clear the third-lesson latch.
    internal bool SecondLessonUnpublished{get=>secondLessonUnpublished||ThirdLessonUnpublished;private set=>secondLessonUnpublished=value;}
    private bool secondLessonWriting,secondLessonReplacementAttempted;
    internal void CommitSecondCombatLesson(OnlineState proposal,Action publish,Action validateContext)
    {
        if(PendingWantedMapEntry is not null||SecondLessonUnpublished||secondLessonWriting||thirdLessonWriting)throw new InvalidOperationException("second_lesson_transition_pending");
        string before=PreparedWholeTransition.Fingerprint(State);
        void Fence(){if(PreparedWholeTransition.Fingerprint(State)!=before)throw new InvalidOperationException("second_lesson_stale_snapshot");validateContext();}
        var resolved=WantedMapEntryPersistence.RemoveResolved(proposal);Validate(proposal);ValidateHeldDomain(proposal);Fence();
        secondLessonReplacementAttempted=false;secondLessonWriting=true;
        try
        {
            Write(proposal,validateWholeContext:Fence);SecondLessonUnpublished=true;AfterSecondLessonReplace?.Invoke();Fence();
            publish();SecondLessonUnpublished=false;
            foreach(var movement in resolved)State.WantedMapEntries.Remove(movement.CharacterId);
        }
        catch{if(secondLessonReplacementAttempted)SecondLessonUnpublished=true;throw;}
        finally{secondLessonWriting=false;}
    }
}
