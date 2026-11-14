namespace Jianxia2.BusinessHost.Quest294Transactions;

// Observation only. This class never inserts an XP event or changes a balance.
internal sealed class Quest294BalanceCheckpoint
{
    private readonly (long Revision,long Before,long After)? observation;
    private bool verified;
    internal Quest294BalanceCheckpoint((long Revision,long Before,long After)? observation,long afterRevision,long throughRevision)
    {
        this.observation=observation;
        verified=observation is not { } o||o.Revision<afterRevision||o.Revision>throughRevision;
    }
    internal void Before(long nextEventRevision,long actualBalance)
    {
        if(verified)return;
        var o=observation!.Value;
        if(o.Revision==nextEventRevision)throw new InvalidDataException("quest294_acceptance_experience_revision_collision");
        if(o.Revision>nextEventRevision)return;
        if(o.Before!=actualBalance||o.After!=actualBalance)
            throw new InvalidDataException("quest294_acceptance_experience_checkpoint");
        verified=true;
    }
    internal void Complete(long actualBalance)
    {Before(long.MaxValue,actualBalance);if(!verified)throw new InvalidDataException("quest294_acceptance_experience_checkpoint_missing");}
}
