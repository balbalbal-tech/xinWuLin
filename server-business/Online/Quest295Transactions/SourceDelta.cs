using System.Collections.Immutable;
using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.BusinessHost.StarterStory;

namespace Jianxia2.BusinessHost.Quest295Transactions;

internal sealed record Quest295Delta(ImmutableSortedDictionary<int,long> Tasks,
    int ActiveSlot,long CounterBefore,long CounterAfter,long ExperienceBefore,long ExperienceAfter);

// Pure source transformation used only AFTER the runtime transaction validates
// the persisted 294 completion receipt, birth identity, current owner/contact and capacity.
// It cannot write a store and never invokes the isolated readonly planner.
internal static class Quest295SourceDelta
{
    internal static Quest295Delta Accept(IReadOnlyDictionary<int,long> tasks,long experience,
        int freeCells,long remainingWeight)
    {
        RequireReserve(freeCells,remainingWeight);
        RequireShape(tasks,experience);
        if(!Quest295SourceCatalog.SourceCompletionPredicate(tasks[3017]))
            throw new InvalidDataException("quest295_completed294_required");
        if((tasks[3017]&Quest295SourceCatalog.CompletionMask)!=0)
            throw new InvalidDataException("quest295_already_completed");
        if(Enumerable.Range(2968,40).Any(i=>tasks[i]!=0))
            throw new InvalidDataException("quest295_active_or_auxiliary_conflict");
        long before=tasks.GetValueOrDefault(3360);
        // Finite fresh policy supports the finite two origin only. The
        // applied operation remains checked addition, never assignment/reset.
        if(before!=2)throw new InvalidDataException("quest295_counter_origin_unsupported");
        var next=tasks.ToImmutableSortedDictionary().ToBuilder();
        next[2968]=295;
        next[3017]=tasks[3017]&~Quest295SourceCatalog.CompletionMask;
        next[3360]=checked(before+1);
        return new(next.ToImmutable(),2968,before,next[3360],experience,experience);
    }

    internal static Quest295Delta Finish(IReadOnlyDictionary<int,long> tasks,long experience,
        int acceptedSlot,long acceptedCounter,int freeCells,long remainingWeight)
    {
        RequireReserve(freeCells,remainingWeight);
        RequireShape(tasks,experience);
        if(acceptedSlot is <2968 or >2977 || acceptedCounter!=3 || tasks.GetValueOrDefault(3360)!=acceptedCounter ||
            tasks[acceptedSlot]!=295 || Enumerable.Range(2968,10).Count(i=>tasks[i]==295)!=1 ||
            (tasks[3017]&Quest295SourceCatalog.CompletionMask)!=0 ||
            !Quest295SourceCatalog.SourceCompletionPredicate(tasks[3017]))
            throw new InvalidDataException("quest295_acceptance_state_mismatch");
        var next=tasks.ToImmutableSortedDictionary().ToBuilder();
        for(int offset=0;offset<=30;offset+=10)next[acceptedSlot+offset]=0;
        next[3017]=tasks[3017]|Quest295SourceCatalog.CompletionMask;
        return new(next.ToImmutable(),acceptedSlot,acceptedCounter,acceptedCounter,experience,
            StarterStoryPolicy.AwardExperience(experience,Quest295SourceCatalog.RequestedExperience));
    }

    private static void RequireReserve(int cells,long weight)
    {
        if(!Quest295SourceCatalog.SourceReserveSatisfied(cells,weight))
            throw new InvalidDataException("quest295_inventory_reserve");
    }
    private static void RequireShape(IReadOnlyDictionary<int,long> tasks,long experience)
    {
        if(tasks is null || !tasks.ContainsKey(3017) || Enumerable.Range(2968,40).Any(i=>!tasks.ContainsKey(i)) ||
            experience is <0 or >StarterStoryPolicy.ExperienceCap)
            throw new InvalidDataException("quest295_source_state_invalid");
    }
}
