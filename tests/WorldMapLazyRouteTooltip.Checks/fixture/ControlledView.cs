using Godot;
namespace Jianxia2.Client.UI;

// This exact enum declaration is extracted from the current production source.
public enum WorldMapEntityKind { All=0, SourceNpc=1, Monster=2, Other=3, Curated=4 }

// Only the bound methods below and full Catalog/WindowState/RouteButton are real.
// BuildWindow/lifecycle/control construction and marker/context side effects are doubles.
public partial class ConfiguredWorldMapView
{
    private readonly WorldMapWindowState _state=new();
    private VBoxContainer? _mapRows;
    private long _mapRowsGeneration;
    private LineEdit? _search;
    private Action? _submitUniqueMapSearch;
    private bool _detail,_routesOnly;
    private HashSet<uint>? _experimentalMapSet;
    private bool _experimentalPortalWalk=true;
    private string _experimentalMapReason="fixture scope";
    private int _npcPage,_localZoomStep;
    private string _npcQuery="";
    private WorldMapEntityKind _npcKind=WorldMapEntityKind.All;
    private int _captureCalls,_markerResets;
    public bool IsOpen=>_state.IsOpen;
    private bool Current(long generation) => IsOpen && generation == _state.ViewGeneration;
    private bool ExperimentalMapAllowed(uint id)=>_experimentalMapSet is null||_experimentalMapSet.Contains(id);
    private void FillMapList()
    {
        _submitUniqueMapSearch=null;
        if (_mapRows is null || _state.Catalog is not { } catalog) return;
        int resultCount=0;Action? unique=null;
        Ui.Clear(_mapRows); long generation = _state.ViewGeneration;
        // Search replaces only these rows, not the entire map window. Retire
        // queued callbacks from removed rows without invalidating other controls.
        long rowsGeneration = ++_mapRowsGeneration;
        string? search = _search?.Text;
        string? detailQuery = WorldMapCatalog.TryGetEntityQuery(search, out string entityQuery) ? entityQuery : null;
        foreach (var map in catalog.Search(search))
        {
            // Display-only filter composes with search and current scope. It
            // does not promote a route preview into a movement/travel intent.
            if (_routesOnly && (!ExperimentalMapAllowed(map.Id) || map.Id != _state.CurrentMapId &&
                (!_experimentalPortalWalk || catalog.PreviewPortalRoute(_state.CurrentMapId, map.Id, _experimentalMapSet) is not { Count: > 0 }))) continue;
            var button = WorldMapRouteButton.Create(WorldMapDirectoryLabel.Format(map.Id,map.Name,_state.CurrentMapId,_state.SelectedMapId,_detail),
                () => { if (Current(generation) && rowsGeneration == _mapRowsGeneration) SelectDetail(map.Id, detailQuery); }, new(214, 40));
            button.Disabled=!ExperimentalMapAllowed(map.Id);
            button.Name = "WorldMapSelect_" + map.Id; button.Alignment = HorizontalAlignment.Left;
            button.ClipText = true; button.TooltipText = button.Disabled?_experimentalMapReason:map.Name + " · " + Availability(map.Availability); button.AddThemeFontSizeOverride("font_size", 18);
            // NEW read-only route text only; retain the existing item, input and layout.
            if(!button.Disabled&&map.Id!=_state.CurrentMapId)
                button.RouteTooltip=()=>Current(generation)&&rowsGeneration==_mapRowsGeneration&&ReferenceEquals(catalog,_state.Catalog)
                    ? button.TooltipText+"\n\n"+catalog.DescribePortalRoute(_state.CurrentMapId,map.Id,_experimentalPortalWalk,_experimentalMapSet,_state.X,_state.Z)
                    : button.TooltipText;
            resultCount++;
            unique=button.Disabled?null:()=>{if(Current(generation)&&rowsGeneration==_mapRowsGeneration)SelectDetail(map.Id,detailQuery);};
            _mapRows.AddChild(button);
        }
        _submitUniqueMapSearch=resultCount==1?unique:null;
        if (_mapRows.GetChildCount() == 0) _mapRows.AddChild(Ui.Label(_routesOnly ? "未找到可规划路线地图" : "未找到匹配地图", 17, Ui.Muted));
    }
    private void Select(uint id) => SelectDetail(id, null);
    private void SelectDetail(uint id, string? detailQuery)
    {
        if(!ExperimentalMapAllowed(id)||_state.Catalog?.Find(id) is null)return;
        if(id!=_state.CurrentMapId)CaptureCurrentMapContext();
        if (!_state.Select(id)) return;
        ResetNpcMarkerLayer();
        _detail = true; _npcPage = 0; _localZoomStep = 0; _npcQuery = detailQuery ?? ""; _npcKind = WorldMapEntityKind.All; BuildWindow();
    }
    private static string Availability(string value) => value switch
    {
        "NativeNavigationAvailable" => "原始导航已准备",
        "NotConverted" => "当前资源集尚未接入；配置参考",
        "SourceReferenceConversionFailed" => "当前资源集引用未匹配；配置参考",
        _ => value
    };

    private void CaptureCurrentMapContext()=>_captureCalls++;
    private void ResetNpcMarkerLayer()=>_markerResets++;
    private void BuildWindow()
    {
        if(_state.Catalog is null)return;
        string query=_search?.Text??"";
        _state.RefreshView();
        _mapRows=new();_search=new(){Text=query};_submitUniqueMapSearch=null;
        FillMapList();
    }
    private void ClearControlled()
    {_mapRows=null;_search=null;_submitUniqueMapSearch=null;}
    public void SetCatalogControlled(WorldMapCatalog catalog)
    {
        _state.SetCatalog(catalog);
        if(!_state.IsOpen)ClearControlled();else BuildWindow();
    }
    public void SetLocationControlled(uint map,double x,double z,long owner)
    {
        _state.SetLocation(map,x,z,owner);
        if(!_state.IsOpen)ClearControlled();
    }
    public bool OpenControlled()
    {
        if(IsOpen)return true;
        if(!_state.Open())return false;
        _detail=false;_routesOnly=false;_npcPage=0;_localZoomStep=0;_npcQuery="";_npcKind=WorldMapEntityKind.All;
        BuildWindow();return true;
    }
    public void CloseControlled(){_state.Close();ClearControlled();}
    public void ScopeBeforeOpen(params uint[] maps)=>_experimentalMapSet=maps.ToHashSet();
    public WorldMapRouteButton Button(uint id)=>_mapRows!.Children.OfType<WorldMapRouteButton>().Single(b=>b.Name=="WorldMapSelect_"+id);
    public void Click(uint id)=>Button(id).EmitPressed();
    public void Search(string text){_search!.Text=text;FillMapList();}
    public void Routes(bool enabled){_routesOnly=enabled;FillMapList();}
    public void Rebuild()=>BuildWindow();
    public void Overview()
    {
        CaptureCurrentMapContext();_detail=false;_state.Select(_state.SelectedMapId);BuildWindow();
    }
    public bool ContainsButton(WorldMapRouteButton button)=>_mapRows?.Children.Any(b=>ReferenceEquals(b,button))??false;
    public string Signature()=>System.Text.Json.JsonSerializer.Serialize(Snapshot(""));
    public object Snapshot(string id)=>new
    {
        Case=id,Open=IsOpen,Detail=_detail,Current=_state.CurrentMapId,Selected=_state.SelectedMapId,
        Query=_search?.Text,RoutesOnly=_routesOnly,UniqueResultAction=_submitUniqueMapSearch is not null,
        Rows=(_mapRows?.Children.OfType<WorldMapRouteButton>()??Enumerable.Empty<WorldMapRouteButton>()).Select(b=>new
        {Id=uint.Parse(b.Name["WorldMapSelect_".Length..]),b.Text,b.Disabled,b.TooltipText,HasRouteTooltip=b.RouteTooltip is not null}).ToArray(),
        EmptyText=_mapRows?.Children.OfType<Label>().Where(c=>c is not WorldMapRouteButton).Select(c=>c.Text).SingleOrDefault(),
        NpcQuery=_npcQuery,NpcKind=(int)_npcKind,NpcPage=_npcPage,Zoom=_localZoomStep,
        ContextCaptures=_captureCalls,MarkerResets=_markerResets,
        ViewGeneration=_state.ViewGeneration,RowsGeneration=_mapRowsGeneration,OwnerEpoch=_state.OwnerEpoch,X=_state.X,Z=_state.Z,CatalogRevision=_state.Catalog?.Revision
    };
}
