using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView:Control
{
    private readonly WorldMapWindowState _state=new();
    private Control? _content;private bool _detail=true;
    private LineEdit? _npcSearch,_coordinateX,_coordinateZ;
    private string _npcQuery="",_coordinateXDraft="",_coordinateZDraft="";private int _npcPage;
    private uint _coordinateDraftMap;private long _coordinateDraftEpoch;
    private readonly List<(Control Row,WorldMapCatalogPortal Portal)> rows=new();
    private ScrollContainer scroll=new();
    public int ResizeRequests;
    public bool IsOpen=>_state.IsOpen;
    private bool Current(long generation)=>IsOpen&&generation==_state.ViewGeneration;
    private void QueuePendingResize(long generation){if(Current(generation))ResizeRequests++;}
    public static WorldMapCatalog Catalog()=>new("same",
        new[]{new WorldMapCatalogMap(1,"泉州"),new WorldMapCatalogMap(25,"少林"),new WorldMapCatalogMap(125,"野外")},
        new[]{new WorldMapCatalogPortal("B",1,10,"入口B",10,20,25),new WorldMapCatalogPortal("C",1,25,"入口C",30,40,125),
            new WorldMapCatalogPortal("D",1,26,"入口B",10,20,25,Available:false),
            new WorldMapCatalogPortal("back",25,20,"返回",0,0,1)},Array.Empty<WorldMapCatalogNpc>());
    public ConfiguredWorldMapView()
    {
        _state.SetCatalog(Catalog());_state.SetLocation(1,0,0,7);_state.Open();BuildControlled();
    }
    public LineEdit Input=>_portalDestinationSearch!;
    public void Write(string value)=>Input.Text=value;
    public void ClickClear(){Find<Button>(_content!,"WorldMapPortalFilterReset")!.Press();}
    private static T? Find<T>(Control c,string name)where T:Control
    {
        if(c is T t&&c.Name==name)return t;
        foreach(var child in c.Children){var found=Find<T>(child,name);if(found is not null)return found;}return null;
    }
    public Action CaptureAction(string kind)
    {
        long generation=_state.ViewGeneration;var catalog=_state.Catalog;
        return ()=>
        {
            if(!Current(generation))return;
            var draft=PreserveExplicitLocalDrafts(generation,catalog,kind is "sort" or "refresh"?1:0);
            if(kind=="sort")_state.RefreshView();
            if(kind=="refresh")_state.SetCatalog(catalog!);
            BuildControlled(draft);
        };
    }
    public void Perform(string kind)=>CaptureAction(kind)();
    public void Lifetime(string kind)
    {
        if(kind=="close")_state.Close();
        else if(kind=="reopen"){_state.Close();_state.Open();}
        else if(kind=="map")_state.Select(25);
        else if(kind=="catalog")_state.SetCatalog(Catalog());
        else if(kind=="epoch"){_state.SetLocation(1,0,0,8);_state.Open();}
        else throw new Exception(kind);
        BuildControlled();
    }
    public void InvalidateControl(string kind)
    {
        if(kind=="hidden")Input.Visible=false;
        else if(kind=="retired")Input.Retire();
        else if(kind=="detached")Input.Parent=null;
        else throw new Exception(kind);
    }
    public void OwnerGate(string kind)
    {
        long generation=_state.ViewGeneration;WorldMapCatalog? catalog=_state.Catalog;
        if(kind=="generation")generation--;
        else if(kind=="catalog")catalog=Catalog();
        else if(kind=="detail")_detail=false;
        else throw new Exception(kind);
        var draft=PreserveExplicitLocalDrafts(generation,catalog);
        BuildControlled(draft);
    }
    // Inject a delayed captured value only to stress retirement; production
    // capture/build is synchronous and never stores a deferred draft.
    public void ReplayCaptured(string kind)
    {
        var draft=PreserveExplicitLocalDrafts(_state.ViewGeneration,_state.Catalog,kind is "map" or "catalog"?1:kind=="invalid-advance"?2:0);
        if(kind=="closed")_state.Close();
        else if(kind=="reopen"){_state.Close();_state.Open();}
        else if(kind=="map")_state.Select(25);
        else if(kind=="catalog")_state.SetCatalog(Catalog());
        else if(kind=="epoch"){_state.SetLocation(1,0,0,8);_state.Open();}
        else if(kind=="generation")_state.RefreshView();
        else if(kind!="invalid-advance")throw new Exception(kind);
        BuildControlled(draft);
    }
    private void BuildControlled(WorldMapPortalFilterDraft? draft=null)
    {
        // Controlled infrastructure only. Exact production generation/reset
        // fragments and the complete real filter/draft methods are source-bound.
        _state.RefreshView();_content?.Retire();_portalDestinationSearch=null;
        _content=new Control();AddChild(_content);rows.Clear();scroll=new();_content.AddChild(scroll);
        _npcSearch=new LineEdit{Text="实体新词"};_content.AddChild(_npcSearch);
        _coordinateX=new LineEdit{Text="11"};_coordinateZ=new LineEdit{Text="22"};
        _content.AddChild(_coordinateX);_content.AddChild(_coordinateZ);
        _coordinateDraftMap=_state.CurrentMapId;_coordinateDraftEpoch=_state.OwnerEpoch;
        foreach(var portal in _state.Catalog!.Portals.Where(p=>p.SourceMapId==_state.SelectedMapId))
        {var row=new Control();scroll.AddChild(row);rows.Add((row,portal));}
        FixtureSignals.Building=true;FixtureSignals.DuringBuild=0;
        AddPortalDestinationFilter(_state.Catalog!,scroll,rows,_state.ViewGeneration,draft);
        FixtureSignals.Building=false;
    }
    public object Snapshot(string id)=>new
    {
        Id=id,Query=Input.Text,VisibleKeys=rows.Where(r=>r.Row.Visible).Select(r=>r.Portal.Key).ToArray(),
        Count=Find<Label>(_content!,"WorldMapPortalFilterCount")!.Text,
        ResetDisabled=Find<Button>(_content!,"WorldMapPortalFilterReset")!.Disabled,
        _state.IsOpen,_state.CurrentMapId,_state.SelectedMapId,_state.OwnerEpoch,
        _state.ViewGeneration,HandlersDuringBuild=FixtureSignals.DuringBuild,RefreshPasses=scroll.RefreshPasses,
        EntityDraft=_npcQuery,EntityPage=_npcPage,CoordinateXDraft=_coordinateXDraft,CoordinateZDraft=_coordinateZDraft
    };
}
