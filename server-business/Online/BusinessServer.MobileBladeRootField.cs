using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool TumoTargetAllowed(uint uid)=>MobileBladeRootFieldEnabled?MobileBladeRootFieldContract.IsTarget(uid):uid==28732;
    private bool BladeRootPeerAccepted(Peer peer)=>MobileBladeRootEnduranceEnabled?peer.BladeRootEnduranceAccepted:MobileBladeRootFieldEnabled?peer.BladeRootFieldAccepted:peer.BladeRootCombatAccepted;
    private uint RootAcceptedTargetUid(StoredMobileTumoCast root)=>MobileBladeRootCombatPolicy.TargetUidFor(_store.State,root);
    private IReadOnlyList<MobileOrdinaryMapEntry> KnownTumoTargets(MobileSelection scope)
    {
        if(!MobileBladeRootFieldEnabled)return KnownTumoTarget(scope) is{} single?[single]:[];
        // Actual scope-known entries only.83 forgets the former creation before
        // replacement; the later original82 sample must establish the new one.
        return MobileBladeRootFieldContract.TargetCatalog.Select(d=>KnownTumoTarget(scope,d.SpawnId))
            .Where(e=>e is not null).Select(e=>e!).ToArray();
    }
}
