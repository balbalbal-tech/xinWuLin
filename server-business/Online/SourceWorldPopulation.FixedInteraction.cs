namespace Jianxia2.BusinessHost;

// Read-only revalidation of the same native membership branch used during formal commit.
internal sealed partial class SourceWorldPopulation
{
    internal void RequireFixedInteractionMembership(MobileOrdinaryMapEntry entry,SourceFixedReceipt receipt)
    {
        if(!committed||!ReferenceEquals(FindFixed(entry),receipt)||!ReferenceEquals(receipt.Entry,entry)||
            receipt.WorldEpoch!=WorldEpoch||!ReferenceEquals(receipt.WorldOwner,entry.LoadedWorld)||
            entry.LoadedWorld is not{IsRetired:false} world)
            throw new InvalidOperationException("fixed_interaction_membership_changed");
        var profile=Startup.FixedPopulation?.MembershipProfile;
        if(fixedSession is not null)
        {
            if(profile!=SourceFixedPopulationPlan.SharedStationaryMembershipProfile)throw new InvalidOperationException("fixed_interaction_membership_profile");
            entry.Creature.RequireFixedSharedMembership(fixedSession,world,WorldEpoch);
        }
        else if(profile is not null)throw new InvalidOperationException("fixed_interaction_membership_profile");
        else if(!ReferenceEquals(entry.Creature.InspectFixedRuntime().PrivateShimOwner,entry.RegionOwner))
            throw new InvalidOperationException("fixed_interaction_private_membership_changed");
    }
}
