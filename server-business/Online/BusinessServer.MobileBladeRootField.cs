using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool TumoTargetAllowed(uint uid)=>RegisteredTargetsEnabled?MobileConfiguredSpawnCatalog.IsMonster(uid):MobileBladeRootEnduranceEnabled?MobileBladeEnduranceCampContract.IsTarget(uid):MobileBladeRootFieldEnabled?MobileBladeRootFieldContract.IsTarget(uid):uid==28732;
    private bool BladeRootPeerAccepted(Peer peer)=>MobileBladeRootEnduranceEnabled?peer.BladeRootEnduranceAccepted:MobileBladeRootFieldEnabled?peer.BladeRootFieldAccepted:peer.BladeRootCombatAccepted;
    private uint RootAcceptedTargetUid(StoredMobileTumoCast root)=>MobileBladeRootCombatPolicy.TargetUidFor(_store.State,root);
    private IReadOnlyList<MobileOrdinaryMapEntry> KnownTumoTargets(MobileSelection scope)
    {
        if(RegisteredTargetsEnabled)return MobileConfiguredSpawnCatalog.Monsters.Select(d=>KnownTumoTarget(scope,d.RuntimeUid)).Where(e=>e is not null).Select(e=>e!).ToArray();
        if(MobileBladeRootEnduranceEnabled)return new uint[]{28732}.Concat(MobileBladeEnduranceCampContract.TargetCatalog.Select(d=>d.SpawnId))
            .Select(uid=>KnownTumoTarget(scope,uid)).Where(e=>e is not null).Select(e=>e!).OrderBy(e=>e.Subject.SourceNpcId).ToArray();
        if(!MobileBladeRootFieldEnabled)return KnownTumoTarget(scope) is{} single?[single]:[];
        // Actual scope-known entries only.83 forgets the former creation before
        // replacement; the later original82 sample must establish the new one.
        return MobileBladeRootFieldContract.TargetCatalog.Select(d=>KnownTumoTarget(scope,d.SpawnId))
            .Where(e=>e is not null).Select(e=>e!).ToArray();
    }
}
