using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business.ConfiguredWorld;
// A static body is a receipt/pose anchor, never an animated motion target.
internal static class NewConfiguredStaticTargetPolicy
{
    internal static bool Allows(NewConfiguredEntityPresentation row,NewConfiguredMeshChoice mesh,MonsterRow source,uint mapId,string actorModelPath)
    {
        if(!row.CombatEnabled||!NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(row)||row.Role!="Monster"||row.ClientMapId!=mapId||
            row.EntityId!=source.EntityId||row.SourceId!=source.SpawnId||row.PrototypeId!=source.PrototypeId||row.ModelId!=source.ModelId||
            row.X!=source.X||row.Z!=source.Z||source.MapId!=mapId||source.RuntimeMapId!=1_000_000UL+mapId||
            source.EntityId!=100_000_000UL+source.SpawnId||source.Role!="Monster"||source.SourceTable!="creature_spawn"||!source.SourceJoinCombat||source.SourceUndead)return false;
        return !mesh.IsFallback&&mesh.ModelPath==NewConfiguredPresentationPolicy.StaticWoodstakeModelPath&&
            actorModelPath==mesh.ModelPath&&mesh.ResourceName==row.ResourceName;
    }
}
