using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    private WorldMapCatalog? worldMapRuntimeCatalog;
    private Func<WorldMapRuntimeMonsterPosition?>? CaptureWorldMapRuntimeMonster(WorldMapCatalog catalog,WorldMapCatalogNpc row,long epoch)
    {
        if(CurrentOrdinaryPoseOwner is not{} owner||!PlayerHealthAllowsAction)return null;
        bool SourceCurrent()
        {
            if(!PlayerHealthAllowsAction||!ReferenceEquals(catalog,worldMapRuntimeCatalog)||position is null||
                position.ClientMapId!=row.MapId||position.MapEpoch!=epoch||all31MapRegistry is null||
                !all31MapRegistry.Candidates.TryGetValue(row.EntityId,out var registered))return false;
            var live=roster.FirstOrDefault(p=>p.Entity.EntityId==row.EntityId)?.Entity;
            return live is not null&&NewAll31ClientSourceMatch.Matches(live,registered)&&live.IsMonster&&
                live.SourceId==row.SpawnId&&live.ClientMapId==row.MapId&&live.PrototypeId==row.PrototypeId&&
                live.Name==row.Name&&live.SourceRecordSha256==row.SourceRecordSha256&&live.X==row.X&&live.Z==row.Z;
        }
        return NewWorldMapRuntimeMonsterReader.Capture(catalog,row,epoch,owner,ordinaryPose,
            ()=>CurrentOrdinaryPoseOwner,()=>all31Client.Published.TryGetValue(row.EntityId,out var hp)?hp:null,SourceCurrent,()=>FieldAiNow);
    }
}
