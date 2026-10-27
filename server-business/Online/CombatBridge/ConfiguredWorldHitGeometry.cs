using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewWorldCombat;
namespace XinWuLin.NewWorldCombatHostBridge;

// Supply current only from the serialized Host's accepted world state, never from client JSON.
public sealed class ConfiguredWorldHitGeometry(NewConfiguredWorldCatalog catalog,Func<NewConfiguredWorldPosition?> current):IServerHitGeometry
{
    public bool Admits(HitSegment segment)
    {
        var p=current();
        if(p is null||p.ClientMapId!=NewCombatPolicy.MapId||p.RuntimeMapId!=NewCombatPolicy.RuntimeMapId||segment.MapId!=p.ClientMapId||segment.MapEpoch!=p.MapEpoch||segment.OwnerX!=p.X||segment.OwnerZ!=p.Z)return false;
        return catalog.ContainsSegment(p.ClientMapId,p.X,p.Z,segment.TargetX,segment.TargetZ);
    }
}
