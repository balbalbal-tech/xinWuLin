using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.Server.GS.WalkStep;

// NEW immutable deployment choice. This is not the original server's observer state.
public enum NewRegionObserverDomain
{
    Unbound=0,
    DisabledForFiniteAvatarDeployment=1,
    ObserverProducerEnabled=2
}

// Original Region constructor 6cdbfc constructs its +F8 dual sentinel list via
// 4b9cfa. Original KObserver producer 4cb6da/6d0f62 can make it nonempty.
// This NEW owner has no observer producer or append API. Enabling observers
// requires a different provider; the enabled mode is rejected before binding.
internal sealed class NewFiniteObserverEmptyDomain
{
    private readonly object owner;
    private readonly Recovered_DualSentinelList[] chains;
    internal NewFiniteObserverEmptyDomain(object owner,int count)
    {
        this.owner=owner;
        chains=new Recovered_DualSentinelList[count];
        for(int i=0;i<count;i++)chains[i]=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(1);
    }
    // Called only under the actual Registry gate, after owner/world/region Live checks.
    internal object? First(object expectedOwner,int region)
    {
        if(!ReferenceEquals(owner,expectedOwner))throw new InvalidOperationException("foreign_observer_domain_owner");
        var list=chains[region];
        if(list.ManagedCopyMembers().Length!=0)throw new InvalidOperationException("disabled_observer_domain_not_empty");
        return list.Recovered_FirstAt4f23a8();
    }
}
