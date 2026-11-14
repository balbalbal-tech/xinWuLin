using System.Collections.Immutable;
using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.BusinessHost.StarterStory;

namespace Jianxia2.BusinessHost.Quest294Transactions;

internal sealed record Quest294Delta(ImmutableSortedDictionary<int,long> Tasks,
    int ActiveSlot,long CounterBefore,long CounterAfter,long ExperienceBefore,long ExperienceAfter);

// Pure source transformation used only AFTER the runtime transaction validates
// the persisted 293 completion receipt, birth identity, current owner/contact and capacity.
// It cannot write a store and never invokes the isolated readonly planner.
internal static class Quest294SourceDelta
{
    internal static Quest294Delta Accept(IReadOnlyDictionary<int,long> tasks,long experience,
        int freeCells,long remainingWeight)
    {
        RequireReserve(freeCells,remainingWeight);
        RequireShape(tasks,experience);
        if(!Quest294SourceCatalog.SourceCompletionPredicate(tasks[3017]))
            throw new InvalidDataException("quest294_completed293_required");
        if((tasks[3017]&Quest294SourceCatalog.CompletionMask)!=0)
            throw new InvalidDataException("quest294_already_completed");
        if(Enumerable.Range(2968,40).Any(i=>tasks[i]!=0))
            throw new InvalidDataException("quest294_active_or_auxiliary_conflict");
        long before=tasks.GetValueOrDefault(3360);
        // Finite fresh policy supports the original one origin only. The
        // applied operation remains checked addition, never assignment/reset.
        if(before!=1)throw new InvalidDataException("quest294_counter_origin_unsupported");
        var next=tasks.ToImmutableSortedDictionary().ToBuilder();
        next[2968]=294;
        next[3017]=tasks[3017]&~Quest294SourceCatalog.CompletionMask;
        next[3360]=checked(before+1);
        return new(next.ToImmutable(),2968,before,next[3360],experience,experience);
    }

    internal static Quest294Delta Finish(IReadOnlyDictionary<int,long> tasks,long experience,
        int acceptedSlot,long acceptedCounter,int freeCells,long remainingWeight)
    {
        RequireReserve(freeCells,remainingWeight);
        RequireShape(tasks,experience);
        if(acceptedSlot is <2968 or >2977 || acceptedCounter!=2 || tasks.GetValueOrDefault(3360)!=acceptedCounter ||
            tasks[acceptedSlot]!=294 || Enumerable.Range(2968,10).Count(i=>tasks[i]==294)!=1 ||
            (tasks[3017]&Quest294SourceCatalog.CompletionMask)!=0 ||
            !Quest294SourceCatalog.SourceCompletionPredicate(tasks[3017]))
            throw new InvalidDataException("quest294_acceptance_state_mismatch");
        var next=tasks.ToImmutableSortedDictionary().ToBuilder();
        for(int offset=0;offset<=30;offset+=10)next[acceptedSlot+offset]=0;
        next[3017]=tasks[3017]|Quest294SourceCatalog.CompletionMask;
        return new(next.ToImmutable(),acceptedSlot,acceptedCounter,acceptedCounter,experience,
            StarterStoryPolicy.AwardExperience(experience,Quest294SourceCatalog.RequestedExperience));
    }

    private static void RequireReserve(int cells,long weight)
    {
        if(!Quest294SourceCatalog.SourceReserveSatisfied(cells,weight))
            throw new InvalidDataException("quest294_inventory_reserve");
    }
    private static void RequireShape(IReadOnlyDictionary<int,long> tasks,long experience)
    {
        if(tasks is null || !tasks.ContainsKey(3017) || Enumerable.Range(2968,40).Any(i=>!tasks.ContainsKey(i)) ||
            experience is <0 or >StarterStoryPolicy.ExperienceCap)
            throw new InvalidDataException("quest294_source_state_invalid");
    }
}
