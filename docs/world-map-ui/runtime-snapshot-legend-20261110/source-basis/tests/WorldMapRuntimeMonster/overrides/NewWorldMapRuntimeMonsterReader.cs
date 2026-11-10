using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public static class NewWorldMapRuntimeMonsterReader
{
    public static Func<WorldMapRuntimeMonsterPosition?>? Capture(WorldMapCatalog catalog,WorldMapCatalogNpc source,long epoch,
        NewOrdinaryMonsterPoseOwner owner,NewOrdinaryMonsterPoseClientState poses,
        Func<NewOrdinaryMonsterPoseOwner?> currentOwner,Func<NewConfiguredAll31HealthRow?> currentHealth,
        Func<bool> sourceCurrent,Func<double> now)
    {
        if(!source.Monster||source.SourceNpc||source.EntityId==0||source.MapId!=owner.MapId||epoch!=owner.MapEpoch||
            !catalog.Npcs.Any(p=>ReferenceEquals(p,source))||!sourceCurrent()||
            !NewOrdinaryMonsterPoseClientState.SameOwner(owner,currentOwner()))return null;
        var captured=currentHealth();if(captured is null||captured.EntityId!=source.EntityId||captured.Hp<=0)return null;
        long life=captured.Generation;bool retired=false;
        return ()=>
        {
            if(retired)return null;
            var health=currentHealth();
            if(!sourceCurrent()||!NewOrdinaryMonsterPoseClientState.SameOwner(owner,currentOwner())||health is null||
                health.EntityId!=source.EntityId||health.Generation!=life||health.Hp<=0)
            {retired=true;return null;}
            if(!poses.TryPose(owner,source.EntityId,life,health.TargetRevision,now(),out var pose,out long revision)||pose is null)return null;
            return new(pose.X,pose.Z,revision);
        };
    }
}
