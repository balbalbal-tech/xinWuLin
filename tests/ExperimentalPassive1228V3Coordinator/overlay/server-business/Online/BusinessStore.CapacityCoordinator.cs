namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    // One process-local owner of the internal v3 coordinator. This is not a
    // persisted proof and cannot release an unknown transaction recovery latch.
    private object? capacityCoordinatorOwner;
    internal void ClaimCapacityCoordinator(object owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if(capacityCoordinatorOwner is not null||State.Version!=3||State.Capacity1228World is null||
            CapacityWriteAttemptEpoch!=0||CapacityWriteEpochExhausted||CapacityWriteInProgress||
            WholeTransitionUnpublished||SecondLessonUnpublished||HasPreparedWholeHold)
            throw new InvalidOperationException("capacity_coordinator_fresh_loaded_store_required");
        capacityCoordinatorOwner=owner;
    }
    internal bool OwnsCapacityCoordinator(object owner)=>ReferenceEquals(capacityCoordinatorOwner,owner);
}
