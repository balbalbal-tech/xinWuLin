using Godot;
namespace Jianxia2.Client.UI;

// View-issued local display intent, not an interaction capability. Callers cannot
// mint the lease or substitute coordinates; the immutable catalog row is captured.
public sealed class WorldMapSourcePointIntent
{
    internal ConfiguredWorldMapView View {get;}
    internal WorldMapCatalog Catalog {get;}
    internal WorldMapCatalogNpc Row {get;}
    internal long Epoch {get;}
    internal long Lease {get;}
    internal Func<bool> OwnerCurrent {get;}
    internal WorldMapSourcePointIntent(ConfiguredWorldMapView view,WorldMapCatalog catalog,
        WorldMapCatalogNpc row,long epoch,long lease,Func<bool> ownerCurrent)
    {View=view;Catalog=catalog;Row=row;Epoch=epoch;Lease=lease;OwnerCurrent=ownerCurrent;}
}
public partial class ConfiguredWorldMapView
{
    private long _sourcePointLease;
    private bool _sourcePointOwnerBound,_sourcePointBindingPending;
    private void RetireSourcePointIntents()=>_sourcePointLease++;
    // ClearWorld calls this even if Close already ran. Only a subsequent complete
    // SetCatalog -> SetLocation pair can issue intents again; movement alone cannot.
    public void RetireSourcePointOwner()
    {RetireSourcePointIntents();_sourcePointOwnerBound=false;_sourcePointBindingPending=false;}
    private void ChangeSourcePointLocationOwner()
    {RetireSourcePointIntents();_sourcePointOwnerBound=false;}
    private void BeginSourcePointCatalogBinding()
    {RetireSourcePointOwner();_sourcePointBindingPending=true;}
    private void CompleteSourcePointCatalogBinding()
    {
        if(!_sourcePointBindingPending)return;
        _sourcePointBindingPending=false;
        _sourcePointOwnerBound=_state.Catalog?.Find(_state.CurrentMapId) is not null;
    }
    private static bool SourceOwnerCurrent(Func<bool> predicate)
    {try{return predicate();}catch(Exception){return false;}}
    private bool ResolveSourcePoint(WorldMapCatalog catalog,long epoch,uint map,uint spawn,uint entity,uint prototype,
        string hash,out WorldMapCatalogNpc? row)
    {
        row=null;
        if(!_sourcePointOwnerBound||!ReferenceEquals(catalog,_state.Catalog)||epoch!=_state.OwnerEpoch||
            map==0||spawn==0||entity==0||prototype==0||hash is not{Length:64}||
            !hash.All(char.IsAsciiHexDigit)||!ExperimentalMapAllowed(map))return false;
        var matches=catalog.Npcs.Where(n=>n.MapId==map&&n.SpawnId==spawn&&n.EntityId==entity&&n.PrototypeId==prototype&&
            string.Equals(n.SourceRecordSha256,hash,StringComparison.Ordinal)).Take(2).ToArray();
        if(matches.Length!=1)return false;
        row=matches[0];
        return WorldMapLocalZoom.TryLocateEntity(catalog,map,row,OriginalWorldMapLocalMap.Resolve(map),
            1,1,1,1,_experimentalMapSet,out _);
    }
    public bool TryCaptureSourcePointIntent(WorldMapCatalog catalog,long ownerEpoch,uint mapId,uint spawnId,
        uint entityId,uint prototypeId,string sourceRecordSha256,Func<bool> ownerCurrent,out WorldMapSourcePointIntent? intent)
    {
        intent=null;
        if(ownerCurrent is null||!SourceOwnerCurrent(ownerCurrent)||
            !ResolveSourcePoint(catalog,ownerEpoch,mapId,spawnId,entityId,prototypeId,sourceRecordSha256,out var row)||row is null)return false;
        intent=new(this,catalog,row,ownerEpoch,_sourcePointLease,ownerCurrent);return true;
    }
    private bool SourcePointIntentCurrent(WorldMapSourcePointIntent? intent)
    {
        if(intent is null||!ReferenceEquals(intent.View,this)||intent.Lease!=_sourcePointLease||
            !SourceOwnerCurrent(intent.OwnerCurrent))return false;
        var row=intent.Row;
        return ResolveSourcePoint(intent.Catalog,intent.Epoch,row.MapId,row.SpawnId,row.EntityId,row.PrototypeId,
            row.SourceRecordSha256,out var resolved)&&ReferenceEquals(row,resolved)&&intent.Lease==_sourcePointLease;
    }
    // false is a preflight rejection with no UI mutation. true means accepted UI
    // flow, not successful deferred positioning or gameplay authority.
    public bool TryOpenSourcePoint(WorldMapSourcePointIntent intent)
    {
        if(!SourcePointIntentCurrent(intent)||_state.Catalog?.Find(_state.CurrentMapId) is null)return false;
        uint current=_state.CurrentMapId;var row=intent.Row;
        // OpenChanged can synchronously replace/close/retire the owner. Once the
        // accepted flow starts, stop on reentrancy without claiming nothing changed.
        if(!Open()||!SourcePointIntentCurrent(intent))return true;
        SelectDetail(row.MapId,"#"+row.SpawnId);
        long generation=_state.ViewGeneration,rows=_npcRowsGeneration;
        var scroll=_detailImageScroll;
        if(!SourcePointIntentCurrent(intent)||!Current(generation)||!_detail||
            _state.SelectedMapId!=row.MapId||scroll is null||_content is null)return true;
        var notice=Ui.Wrap("来源点定位待布局确认；仅查看配置点，不走近、交互、接取或传送。",14,Ui.Muted);
        notice.Name="WorldMapSourcePointNotice";_content.AddChild(notice);_content.MoveChild(notice,0);
        Callable.From(()=>
        {
            if(!Current(generation)||rows!=_npcRowsGeneration||_state.CurrentMapId!=current||
                !_detail||_state.SelectedMapId!=row.MapId||!ReferenceEquals(scroll,_detailImageScroll)||
                !GodotObject.IsInstanceValid(scroll)||!scroll.IsInsideTree()||!SourcePointIntentCurrent(intent))return;
            bool located=LocateEntityPoint(row,generation,rows);
            notice.Text=located?DescribeEntityPointPreview(row)+"\n来源指引只读定位，不走近、交互、接取或传送。":
                "当前布局或来源点不可定位；没有执行角色操作。";
            if(located)for(Node? p=scroll.GetParent();p is not null;p=p.GetParent())
                if(p is ScrollContainer outer)outer.EnsureControlVisible(scroll);
        }).CallDeferred();
        return true;
    }
}
