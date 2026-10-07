using Jianxia2.BusinessHost.WantedQuest;
namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    // The existing server gate is held. The proposal is complete and publish is
    // preallocated. Keep live OnlineState/Gameplay/player/actor object identities.
    internal void CommitStarterStory(OnlineState proposal, Action publish)
    {
        if (PendingWantedMapEntry is not null) throw new InvalidOperationException("starter_map_entry_pending");
        var resolved = WantedMapEntryPersistence.RemoveResolved(proposal);
        Validate(proposal); ValidateHeldDomain(proposal);
        Write(proposal);
        publish();
        foreach (var movement in resolved) State.WantedMapEntries.Remove(movement.CharacterId);
    }
}
