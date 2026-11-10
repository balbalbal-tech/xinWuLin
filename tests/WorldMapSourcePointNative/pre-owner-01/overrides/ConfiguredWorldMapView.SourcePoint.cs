using Godot;
namespace Jianxia2.Client.UI;

// A local display intent, never a capability or a gameplay request.
public sealed record WorldMapSourcePointIntent(WorldMapCatalog Catalog,long OwnerEpoch,
    uint MapId,uint SpawnId,uint EntityId,uint PrototypeId,string SourceRecordSha256);

public partial class ConfiguredWorldMapView
{
    private bool TryResolveSourcePoint(WorldMapSourcePointIntent? intent,out WorldMapCatalogNpc? row)
    {
        row=null;
        if(intent is null||!ReferenceEquals(intent.Catalog,_state.Catalog)||intent.OwnerEpoch!=_state.OwnerEpoch||
            intent.MapId==0||intent.SpawnId==0||intent.EntityId==0||intent.PrototypeId==0||
            intent.SourceRecordSha256 is not{Length:64}||!intent.SourceRecordSha256.All(char.IsAsciiHexDigit)||
            !ExperimentalMapAllowed(intent.MapId))return false;
        var matches=intent.Catalog.Npcs.Where(n=>n.MapId==intent.MapId&&n.SpawnId==intent.SpawnId&&
            n.EntityId==intent.EntityId&&n.PrototypeId==intent.PrototypeId&&
            string.Equals(n.SourceRecordSha256,intent.SourceRecordSha256,StringComparison.Ordinal)).Take(2).ToArray();
        if(matches.Length!=1)return false;
        row=matches[0];
        return WorldMapLocalZoom.TryLocateEntity(intent.Catalog,intent.MapId,row,
            OriginalWorldMapLocalMap.Resolve(intent.MapId),1,1,1,1,_experimentalMapSet,out _);
    }

    // true means the read-only intent was accepted, not that deferred layout has
    // finished or that any interaction/path/teleport permission was granted.
    public bool TryOpenSourcePoint(WorldMapSourcePointIntent intent)
    {
        if(!TryResolveSourcePoint(intent,out var row)||row is null)return false;
        uint current=_state.CurrentMapId;
        if(!Open()||!TryResolveSourcePoint(intent,out var afterOpen)||!ReferenceEquals(row,afterOpen))return false;
        SelectDetail(intent.MapId,"#"+intent.SpawnId);
        long generation=_state.ViewGeneration,rows=_npcRowsGeneration;
        var scroll=_detailImageScroll;
        if(!Current(generation)||!_detail||_state.SelectedMapId!=intent.MapId||scroll is null||_content is null)return false;
        var notice=Ui.Wrap("来源点定位待布局确认；仅查看配置点，不走近、交互、接取或传送。",14,Ui.Muted);
        notice.Name="WorldMapSourcePointNotice";_content.AddChild(notice);_content.MoveChild(notice,0);
        Callable.From(()=>
        {
            if(!Current(generation)||rows!=_npcRowsGeneration||_state.CurrentMapId!=current||
                !_detail||_state.SelectedMapId!=intent.MapId||!ReferenceEquals(scroll,_detailImageScroll)||
                !GodotObject.IsInstanceValid(scroll)||!scroll.IsInsideTree()||
                !TryResolveSourcePoint(intent,out var currentRow)||!ReferenceEquals(row,currentRow))return;
            bool located=LocateEntityPoint(row,generation,rows);
            notice.Text=located?DescribeEntityPointPreview(row)+"\n来源指引只读定位，不走近、交互、接取或传送。":
                "当前布局或来源点不可定位；没有执行角色操作。";
            if(located)for(Node? p=scroll.GetParent();p is not null;p=p.GetParent())
                if(p is ScrollContainer outer)outer.EnsureControlVisible(scroll);
        }).CallDeferred();
        return true;
    }
}
