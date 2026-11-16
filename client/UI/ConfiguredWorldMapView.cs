using Godot;
using System.Globalization;

namespace Jianxia2.Client.UI;

/// <summary>
/// Actual Godot world-map window, adapted from original WorldMapWindow and
/// RoleMapForm. Region/list selection opens information, never teleports.
/// NEW: all runtime-configured maps are listed instead of the original type1
/// filter; server portal walking/contact remains outside this presentation.
/// </summary>
public partial class ConfiguredWorldMapView : Control
{
    public event Action<WorldMapPortalSelection>? PortalWalkRequested;
    public event Action<WorldMapNpcWalkSelection>? NpcWalkRequested;
    public bool CurrentNpcRequest(WorldMapNpcWalkSelection request)=>_state.CurrentNpcRequest(request);
    public event Action<bool>? OpenChanged;
    public bool IsOpen => _state.IsOpen;
    private readonly WorldMapWindowState _state = new();
    private Control? _window;
    private Label? _location;
    private VBoxContainer? _content;
    private VBoxContainer? _mapRows;
    private long _mapRowsGeneration;
    private LineEdit? _search;
    private LineEdit? _npcSearch;
    private Action? _submitUniqueMapSearch;
    private OptionButton? _npcKindControl;
    private OptionButton? _npcPointPicker;
    private long? _pendingResizeGeneration;
    private bool _pendingResizeQueued;
    private MouseButtonMask _resizeButtons;
    private readonly HashSet<int> _resizeTouches=[];
    private readonly HashSet<Key> _resizeKeys=[];
    private TextureRect? _currentMarker;
    private Label? _currentPosition;
    private OriginalWorldMapLocalMap? _detailImageMap;
    private Vector2 _detailImageSize;
    private ScrollContainer? _detailImageScroll;
    private Control? _detailEntityPreview;
    private Vector2? _detailEntityPointRatio;
    private readonly List<ImageTexture> _ownedTextures = [];
    private readonly List<AtlasTexture> _ownedAtlasTextures = [];
    private readonly Dictionary<string, Texture2D?> _images = new(StringComparer.Ordinal);
    private bool _detail;
    // One-step display breadcrumb, not a travel intent or saved viewport.
    private (WorldMapCatalog Catalog,uint Origin,uint Destination,uint CurrentMap,long Epoch)? _portalDetailOrigin;
    private bool _routesOnly;
    private (uint Map,long Epoch,double X,double Z)? _portalNearOrigin;
    private double _zoom = .5;
    private int _npcPage;
    private int _localZoomStep;
    private string _npcQuery = "";
    private WorldMapEntityKind _npcKind = WorldMapEntityKind.All;
    private long _npcRowsGeneration;
    private const int NpcPageSize = 60;
    private const string WorldTexturePath = "res://assets/ui/source/worldmap/world.png";

    private HashSet<uint>? _experimentalMapSet;
    private bool _experimentalPortalWalk=true;
    private string _experimentalMapReason="";
    public void SetExperimentalMapLock(uint? allowedMap,string reason)
    {
        if(allowedMap is not null&&allowedMap is not (3 or 93))throw new InvalidDataException("world_map_experimental_scope");
        SetExperimentalMapScope(allowedMap is uint id?new uint[]{id}:null,false,reason);
    }
    // Display restriction only. Main/server still validate current member and actual portal identity.
    public void SetExperimentalMapScope(IReadOnlyCollection<uint>? allowedMaps,bool allowPortalWalk,string reason)
    {
        var owned=allowedMaps?.Take(32).ToArray();
        if(owned is not null&&(owned.Length is <1 or >31||owned.Any(id=>id is <1 or >65535)||owned.Distinct().Count()!=owned.Length))throw new InvalidDataException("world_map_experimental_scope_set");
        if(reason is null||reason.Length>256||owned is not null&&string.IsNullOrWhiteSpace(reason))throw new InvalidDataException("world_map_experimental_reason");
        bool browseScopeChanged=(_experimentalMapSet is null)!=(owned is null)||
            _experimentalMapSet is{} oldMaps&&owned is not null&&!oldMaps.SetEquals(owned)||
            _experimentalPortalWalk!=(owned is null||allowPortalWalk);
        ResetNpcMarkerLayer();_currentMapContext=null;_portalDetailOrigin=null;ClearPointWalkFeedback();_experimentalMapSet=owned?.ToHashSet();_experimentalPortalWalk=owned is null||allowPortalWalk;_experimentalMapReason=reason;
        if(IsOpen){if(_experimentalMapSet is{} maps&&!maps.Contains(_state.SelectedMapId)){_state.Select(maps.Contains(_state.CurrentMapId)?_state.CurrentMapId:maps.Min());_detail=false;}if(browseScopeChanged)_state.ResetBrowseHistory();BuildWindow();}
    }
    private bool ExperimentalMapAllowed(uint id)=>_experimentalMapSet is null||_experimentalMapSet.Contains(id);
    private bool ExperimentalPortalAllowed(WorldMapCatalogPortal portal)=>_experimentalPortalWalk&&ExperimentalMapAllowed(portal.SourceMapId)&&ExperimentalMapAllowed(portal.TargetMapId);
    public override void _Ready()
    {
        Name = "ConfiguredWorldMap"; Ui.Fill(this); MouseFilter = MouseFilterEnum.Stop;
        Theme = Ui.MakeTheme(); Visible = false;
        Resized += () =>
        {
            // Keep either current search control alive during passive resize,
            // in overview or detail. Recheck focus before a queued rebuild.
            if(!IsOpen)return;
            if(SearchHasFocus()){_pendingResizeGeneration=_state.ViewGeneration;return;}
            long generation = _state.ViewGeneration;
            Callable.From(() =>
            {
                if(!Current(generation)||!IsInsideTree())return;
                if(SearchHasFocus()){_pendingResizeGeneration=generation;return;}
                BuildWindow();
            }).CallDeferred();
        };
    }
    // Track release only; never consume inputs or issue gameplay requests.
    public override void _Input(InputEvent @event)
    {
        if(!IsOpen)return;
        TrackPointPointer(@event);TrackCoordinateActivation(@event);_mapPanPointer?.Invoke(@event);
        bool released=false;
        const MouseButtonMask buttons=MouseButtonMask.Left|MouseButtonMask.Right|MouseButtonMask.Middle;
        if(@event is InputEventMouseButton mouse){_resizeButtons=mouse.ButtonMask&buttons;released=!mouse.Pressed;}
        else if(@event is InputEventMouseMotion motion){_resizeButtons=motion.ButtonMask&buttons;released=_resizeButtons==0;}
        else if(@event is InputEventScreenTouch touch){if(touch.Pressed)_resizeTouches.Add(touch.Index);else _resizeTouches.Remove(touch.Index);released=!touch.Pressed;}
        else if(@event is InputEventKey key&&key.Keycode is Key.Enter or Key.KpEnter or Key.Space or Key.Tab)
        {if(key.Pressed)_resizeKeys.Add(key.Keycode);else _resizeKeys.Remove(key.Keycode);released=!key.Pressed;}
        if(released&&_pendingResizeGeneration is long generation)QueuePendingResize(generation);
    }
    private void QueuePendingResize(long generation)
    {
        if(_pendingResizeGeneration!=generation||!Current(generation)||!IsInsideTree()||_pendingResizeQueued)return;
        _pendingResizeQueued=true;
        Callable.From(() =>
        {
            // A newer window owns its own queued flag; an old callback must not clear it.
            if(_pendingResizeGeneration!=generation||!Current(generation)||!IsInsideTree())return;
            _pendingResizeQueued=false;
            if(SearchHasFocus()||_resizeButtons!=0||_resizeTouches.Count!=0||_resizeKeys.Count!=0||_npcKindControl?.GetPopup().Visible==true||_npcPointPicker?.GetPopup().Visible==true)return;
            if(_npcSearch is{} input)_npcQuery=input.Text;
            BuildWindow();
        }).CallDeferred();
    }
    public override void _ExitTree() { ClearPlaceNotes(); ClearCoordinateInspectDraft(); _portalIntentRead=null; _currentMapContext=null;_portalDetailOrigin=null;_walkRequest=null; _state.Close(); ClearWindow(); PortalWalkRequested = null; NpcWalkRequested = null; PointWalkRequested = null; OpenChanged = null; }
    public void SetCatalog(WorldMapCatalog catalog)
    {
        if(!ReferenceEquals(catalog,_state.Catalog))ClearPlaceNotes();
        ClearCoordinateInspectDraft();
        ResetNpcMarkerLayer();BeginSourcePointCatalogBinding();
        bool wasOpen = IsOpen;
        _currentMapContext=null;_portalDetailOrigin=null;RetireMapFacingOwner();ClearPointWalkFeedback();ResetCoordinateDraft();
        _state.SetCatalog(catalog);
        if (wasOpen && !IsOpen) { Visible = false; ClearWindow(); OpenChanged?.Invoke(false); }
        else if (IsOpen) BuildWindow();
    }
    public void SetLocation(uint mapId, double x, double z, long ownerEpoch)
    {
        bool wasOpen = IsOpen;
        if(mapId!=_state.CurrentMapId||ownerEpoch!=_state.OwnerEpoch){ClearPlaceNotes();ClearCoordinateInspectDraft();ResetNpcMarkerLayer();_currentMapContext=null;_portalDetailOrigin=null;RetireMapFacingOwner();}
        if(mapId!=_state.CurrentMapId||ownerEpoch!=_state.OwnerEpoch)ChangeSourcePointLocationOwner();
        RetireInvalidPointLocation(mapId, x, z, ownerEpoch);
        _state.SetLocation(mapId, x, z, ownerEpoch);
        CompleteSourcePointCatalogBinding();
        if (wasOpen && !IsOpen) { Visible = false; ClearWindow(); OpenChanged?.Invoke(false); }
        else if (IsOpen) UpdateLocation();
    }
    public bool Open()
    {
        if (IsOpen) return true;
        if (!_state.Open()) return false;
        ClearPlaceNotes();
        ClearCoordinateInspectDraft();
        ResetNpcMarkerLayer();_currentMapContext=null;_portalDetailOrigin=null;_detail = false; _routesOnly = false; _portalNearOrigin=null; _npcPage = 0; _localZoomStep = 0; _npcQuery = ""; _npcKind = WorldMapEntityKind.All; Visible = true; BuildWindow(); OpenChanged?.Invoke(true); return true;
    }
    public void Close()
    {
        ClearPlaceNotes();
        ClearCoordinateInspectDraft();
        RetireSourcePointIntents();
        bool wasOpen = IsOpen; ResetNpcMarkerLayer();_currentMapContext=null;_portalDetailOrigin=null;_walkRequest=null;ResetCoordinateDraft(); _state.Close(); Visible = false; ClearWindow();
        if (wasOpen) OpenChanged?.Invoke(false);
    }
    public void Toggle() { if (IsOpen) Close(); else Open(); }
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        // NEW unhandled-only search shortcut; native controls/modal UI get first refusal.
        if(IsOpen&&IsVisibleInTree()&&@event is InputEventKey {Pressed:true,Echo:false,Keycode:Key.F,CtrlPressed:true,AltPressed:false,MetaPressed:false,ShiftPressed:false})
        {
            var focus=GetViewport().GuiGetFocusOwner();
            if(focus is not null&&!IsAncestorOf(focus))return;
            if(_npcKindControl?.GetPopup().Visible==true||_npcPointPicker?.GetPopup().Visible==true)return;
            var target=_detail?_npcSearch:_search;
            if(target is null||!GodotObject.IsInstanceValid(target)||!target.IsInsideTree()||!target.IsVisibleInTree())return;
            for(Node? parent=target.GetParent();parent is not null;parent=parent.GetParent())
                if(parent is ScrollContainer scroll)scroll.EnsureControlVisible(target);
            target.GrabFocus();target.Edit();GetViewport().SetInputAsHandled();return;
        }
        if (!IsOpen || @event is not InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape }) return;
        Close(); GetViewport().SetInputAsHandled();
    }
    private void ClearWindow()
    {
        _captureZoomWaypoints=null;_restoreZoomWaypoints=null;
        ClearRuntimeMonsterSelection();_runtimeMonsterNotice=null;_portalIntentNotice=null;_runtimeSnapshotPoint=null;_runtimeSnapshotActions=null;
        _submitUniqueMapSearch=null;
        _pointPointer=null;_mapPanPointer=null;_dispatchingPoint=null;_walkRequestMarker=null;_mapFacingIndicator=null;
        _coordinateX=null;_coordinateZ=null;_coordinateRefresh=null;_coordinateDoubleDown=false;_portalDestinationSearch=null;
        _pendingResizeGeneration=null;_pendingResizeQueued=false;_resizeButtons=0;_resizeTouches.Clear();_resizeKeys.Clear();
        _npcRowsGeneration++; // Retire removed row callbacks before native cleanup.
        if (_window is { } window && GodotObject.IsInstanceValid(window))
        {
            // Release native texture references before disposing this window's
            // owned decodes. Never dispose SourceIcons/shared imported textures.
            foreach (var image in SourcePrefabView.Descendants(window).OfType<TextureRect>()) image.Texture = null;
            RemoveChild(window); window.QueueFree();
        }
        _coordinateInspectFill=null;
        _itineraryBrowseRefresh=null;
        _coordinateInspectFocus=null;
        _window = null; _content = null; _mapRows = null; _search = null; _npcSearch = null;_npcKindControl=null;_npcPointPicker=null;
        _location = null; _currentMarker = null; _currentPosition = null; _detailImageMap = null; _detailImageSize = Vector2.Zero; _detailImageScroll = null; _detailEntityPreview = null; _detailEntityPointRatio = null;
        foreach (var atlas in _ownedAtlasTextures) if (GodotObject.IsInstanceValid(atlas)) { atlas.Atlas = null; atlas.Dispose(); }
        _ownedAtlasTextures.Clear();
        foreach (var texture in _ownedTextures) if (GodotObject.IsInstanceValid(texture)) texture.Dispose();
        _ownedTextures.Clear(); _images.Clear();
    }
    private bool SearchHasFocus() => _search?.HasFocus() == true || _npcSearch?.HasFocus() == true ||
        _portalDestinationSearch?.HasFocus()==true ||
        _coordinateX?.HasFocus()==true || _coordinateZ?.HasFocus()==true || CoordinateInspectHasFocus() || PlaceNoteNameHasFocus();
    private bool Current(long generation) => IsOpen && generation == _state.ViewGeneration;
    // NEW single-column navigation at narrow logical viewport widths.
    private bool CompactLayout => GetViewportRect().Size.X < 720;
    private void BuildWindow() => BuildWindow(null);
    private void BuildWindow(WorldMapPortalFilterDraft? portalFilterDraft)
    {
        RetireInvalidCoordinateInspectDraft();
        if (_state.Catalog is not { } catalog) return;
        if(_portalDetailOrigin is{} origin&&(!ReferenceEquals(origin.Catalog,catalog)||origin.Destination!=_state.SelectedMapId||
            origin.CurrentMap!=_state.CurrentMapId||origin.Epoch!=_state.OwnerEpoch||!ExperimentalMapAllowed(origin.Origin)))
            _portalDetailOrigin=null;
        string search = _search?.Text ?? ""; bool compact=CompactLayout; _state.RefreshView(); ClearWindow();
        var blocker = new Control { Name = "WorldMapWindow", MouseFilter = MouseFilterEnum.Stop }; AddChild(blocker); Ui.Fill(blocker); _window = blocker;
        var dim = new ColorRect { Color = new Color(0, 0, 0, .75f), MouseFilter = MouseFilterEnum.Stop }; blocker.AddChild(dim); Ui.Fill(dim);
        var margin = new MarginContainer(); blocker.AddChild(margin); Ui.Fill(margin);
        foreach (string side in new[] { "left", "right", "top", "bottom" }) margin.AddThemeConstantOverride("margin_" + side, 20);
        var panel = new PanelContainer { Name = "WorldMapPanel" }; margin.AddChild(panel);
        var column = Ui.Column(panel, 8); column.AddThemeConstantOverride("separation", 8);
        var titleBand = new Control { Name = "OriginalWorldMapTitleBand", CustomMinimumSize = new(0, compact?104:56) }; column.AddChild(titleBand);
        if (LoadOriginal("res://assets/ui/source/worldmap/form_tbg2.png") is { } titleTexture)
        {
            var art = new TextureRect { Texture = titleTexture, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = MouseFilterEnum.Ignore }; titleBand.AddChild(art); Ui.Fill(art);
        }
        var header = new HBoxContainer(); HBoxContainer actions=header;
        if(compact)
        {
            var stack=new VBoxContainer();titleBand.AddChild(stack);Ui.Fill(stack);stack.AddChild(header);
            actions=new HBoxContainer();stack.AddChild(actions);
        }
        else {titleBand.AddChild(header);Ui.Fill(header);}
        var heading=Ui.Label(_experimentalMapSet is null?"世界地图":"NEW 配置野外范围 · 世界地图",compact?22:28,Ui.Gold);
        if(compact){heading.ClipText=true;heading.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;heading.SizeFlagsHorizontal=SizeFlags.ExpandFill;}
        header.AddChild(heading);
        _location = Ui.Label("", compact?16:18); _location.SizeFlagsHorizontal = SizeFlags.ExpandFill; _location.ClipText = true; _location.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis; header.AddChild(_location);
        long generation = _state.ViewGeneration;
        actions.AddChild(Ui.Button("当前位置", () => { if (!Current(generation)) return; Select(_state.CurrentMapId); }));
        actions.AddChild(Ui.Button("刷新", () => { if (!Current(generation)) return; _currentMapContext=null; var refreshDraft=PreserveExplicitLocalDrafts(generation,catalog,1); ClearCoordinateInspectDraft(); _state.SetCatalog(catalog); BuildWindow(refreshDraft); }));
        var close = Ui.Button("关闭 ×", () => { if (Current(generation)) Close(); }); close.Name = "WorldMapClose"; actions.AddChild(close);
        if(_currentMapContext is not null&&(!_detail||_state.SelectedMapId!=_state.CurrentMapId))
        {
            var returnRow=new HFlowContainer();column.AddChild(returnRow);
            var returnCurrent=Ui.Button("返回本图视图",()=>{if(Current(generation))ReturnCurrentMapContext();});
            returnCurrent.Name="WorldMapReturnCurrentContext";
            returnCurrent.TooltipText="NEW：恢复本次窗口内当前地图的查看视野、缩放和实体筛选，不是定位自己；不移动或传送。角色、目录或范围变化后不恢复旧视图。";
            returnRow.AddChild(returnCurrent);
        }
        BuildBrowseHistory(column,generation,catalog);
        BuildPlaceNotes(column,generation,catalog);
        CreatePortalIntentNotice(column);
        BuildReadOnlyItinerary(column,generation,catalog);
        var body = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill, SizeFlagsHorizontal = SizeFlags.ExpandFill }; column.AddChild(body);
        var left = new VBoxContainer {Name="WorldMapDirectoryColumn",CustomMinimumSize=new(compact?0:224,0),
            SizeFlagsHorizontal=compact?SizeFlags.ExpandFill:SizeFlags.Fill,Visible=!compact||!_detail};body.AddChild(left);
        _search = Ui.Input("地图名/编号，或 实体:名称"); _search.Name = "WorldMapSearch"; _search.ClearButtonEnabled = true; _search.MaxLength = 64; _search.Text = search; left.AddChild(_search);
        _search.TooltipText = "NEW：地图名/编号默认包含匹配；地图:25、map:25 或 #25 精确查地图编号；实体:#123 精确查出生点编号。输入实体:名称或出生点ID，查找所在地图；也支持 entity:；实体:原型:4379 精确查原型（不是出生点）。实体含 NPC、怪物和传送配置，仅作只读查询。";
        var routesOnly = new CheckBox { Name = "WorldMapRoutesOnly", Text = "仅看可规划路线", ButtonPressed = _routesOnly };
        routesOnly.TooltipText = "NEW：仅筛目录，在搜索结果中保留当前图及首段已可用的路线目的地。后续连接可能尚未验证；不是服务器通行许可，不会发起移动或传送。";
        routesOnly.Toggled += enabled => { if (!Current(generation)) return; _routesOnly = enabled; FillMapList(); };
        left.AddChild(routesOnly);
        left.AddChild(Ui.Label($"配置目录 {catalog.Maps.Count} 条", 17, Ui.Muted));
        var listScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        left.AddChild(listScroll); _mapRows = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; listScroll.AddChild(_mapRows);
        _search.TextChanged += _ => { if (Current(generation)) FillMapList(); };
        // NEW Enter opens only one unambiguous read-only directory result.
        _search.TextSubmitted += text =>
        {
            if(Current(generation)&&_search?.Text==text&&!string.IsNullOrWhiteSpace(text))
            {
                // Native TextSubmitted may precede the deferred TextChanged signal.
                // Recompute using the submitted current query and existing scope filters.
                FillMapList();
                _submitUniqueMapSearch?.Invoke();
            }
        };
        _search.FocusExited += () => QueuePendingResize(generation);
        FillMapList();
        _content = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill,Visible=!compact||_detail };
        if(_detail)
        {
            // NEW bounded detail viewport keeps lower lists reachable at short
            // window heights while the title and map directory stay outside it.
            var details=new ScrollContainer {Name="WorldMapDetailsScroll",SizeFlagsHorizontal=SizeFlags.ExpandFill,
                SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,
                VerticalScrollMode=ScrollContainer.ScrollMode.Auto,MouseFilter=MouseFilterEnum.Stop,MouseForcePassScrollEvents=false};
            body.AddChild(details);details.AddChild(_content);
        }
        else body.AddChild(_content);
        if (_detail) BuildDetail(portalFilterDraft); else if(!compact) BuildWorld();
        var note = Ui.Wrap(_experimentalMapSet is not null?_experimentalMapReason:"选择条目查看详情，不会直接传送。NEW：配置目录条数并非原游戏实装地图总数；未接入条目仅作配置参考。跨图仍需到本图传送NPC并由服务器校验。", 16, Ui.Muted);
        column.AddChild(note); UpdateLocation();
    }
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
    private void SelectDetail(uint id, string? detailQuery,uint? portalOrigin=null)
    {
        if(!ExperimentalMapAllowed(id)||_state.Catalog?.Find(id) is null)return;
        uint previousMap=_state.SelectedMapId;
        if(id!=_state.CurrentMapId)CaptureCurrentMapContext();
        if (!_state.Select(id)) return;
        _portalDetailOrigin=portalOrigin is uint source&&source==previousMap&&source!=id&&
            _state.Catalog is{} sourceCatalog&&sourceCatalog.Find(source) is not null&&ExperimentalMapAllowed(source)
            ?(sourceCatalog,source,id,_state.CurrentMapId,_state.OwnerEpoch):null;
        // Ordinary selection starts a new detail view, not a stale distance-sort snapshot.
        _portalNearOrigin=null;
        ResetNpcMarkerLayer();
        _detail = true; _npcPage = 0; _localZoomStep = 0; _npcQuery = detailQuery ?? ""; _npcKind = WorldMapEntityKind.All; BuildWindow();
    }
    private void BuildWorld()
    {
        if (_content is null || _state.Catalog is not { } catalog) return;
        var bar = Ui.Row(_content); bar.AddChild(Ui.Label("原版世界地图 · 点击地区查看", 20, Ui.Gold));
        long generation = _state.ViewGeneration;
        bar.AddChild(Ui.Button("−", () => { if (!Current(generation)) return; _zoom = Math.Max(.35, _zoom - .15); BuildWindow(); }));
        bar.AddChild(Ui.Button("＋", () => { if (!Current(generation)) return; _zoom = Math.Min(1, _zoom + .15); BuildWindow(); }));
        var scroll = new ScrollContainer { Name = "WorldMapRegionScroll", SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill }; _content.AddChild(scroll);
        var size = new Vector2((float)(OriginalWorldMapRegions.Width * _zoom), (float)(OriginalWorldMapRegions.Height * _zoom));
        var canvas = new Control { Name = "OriginalWorldRegionCanvas", CustomMinimumSize = size, MouseFilter = MouseFilterEnum.Pass }; scroll.AddChild(canvas);
        var texture = LoadOriginal(WorldTexturePath);
        if (texture is not null) canvas.AddChild(new TextureRect { Name = "OriginalWorldTexture", Texture = texture, Size = size,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = MouseFilterEnum.Ignore });
        else _content.AddChild(Ui.Wrap("当前资源集未匹配原版世界底图（Addressables: world）。当前仅显示原Prefab的真实地区位置；不使用重绘或伪造地图。", 16, Ui.Muted));
        foreach (var region in OriginalWorldMapRegions.All)
        {
            if (catalog.Find(region.MapId) is not { } map) continue;
            var position = new Vector2((float)(region.X * _zoom), (float)(region.Y * _zoom));
            var button = Ui.Button(map.Name, () => { if (Current(generation)) Select(map.Id); }, Vector2.Zero);
            button.Disabled=!ExperimentalMapAllowed(map.Id);
            button.Name = "WorldRegion_" + map.Id; button.Position = position - new Vector2(58, 15); button.Size = new(116, 30);
            button.ClipText = true; button.AddThemeFontSizeOverride("font_size", 16); button.TooltipText = button.Disabled?_experimentalMapReason:map.Name + " [" + map.Id + "]：查看地图详情";
            canvas.AddChild(button);
            if (map.Id == _state.CurrentMapId)
            {
                _currentMarker = OriginalCurrentMapFlag(); _currentMarker.Position = position - new Vector2(13, 42); canvas.AddChild(_currentMarker);
                // The original waits a frame before centering. Wait for Godot's
                // deferred container layout too, and fence this exact window.
                Callable.From(() =>
                {
                    if (!Current(generation) || !GodotObject.IsInstanceValid(scroll) || !scroll.IsInsideTree()) return;
                    scroll.ScrollHorizontal = (int)Math.Max(0, position.X - scroll.Size.X / 2);
                    scroll.ScrollVertical = (int)Math.Max(0, position.Y - scroll.Size.Y / 2);
                }).CallDeferred();
            }
        }
    }
    private void BuildDetail() => BuildDetail(null);
    private void BuildDetail(WorldMapPortalFilterDraft? portalFilterDraft)
    {
        if (_content is null || _state.Catalog is not { } catalog || catalog.Find(_state.SelectedMapId) is not { } selected) return;
        long generation = _state.ViewGeneration;
        var header = Ui.Row(_content); header.AddChild(Ui.Button(CompactLayout?"← 地图目录":"← 世界地图", () => { if (!Current(generation)) return; CaptureCurrentMapContext(); _detail = false; _state.Select(selected.Id); BuildWindow(); }));
        var selectedTitle=Ui.Label(selected.Name + "  [" + selected.Id + "]",23,Ui.Gold);
        if(CompactLayout){selectedTitle.ClipText=true;selectedTitle.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;selectedTitle.SizeFlagsHorizontal=SizeFlags.ExpandFill;}
        header.AddChild(selectedTitle);
        if(_portalDetailOrigin is{} origin&&ReferenceEquals(origin.Catalog,catalog)&&
            origin.Destination==selected.Id&&origin.CurrentMap==_state.CurrentMapId&&origin.Epoch==_state.OwnerEpoch&&
            ExperimentalMapAllowed(origin.Origin)&&catalog.Find(origin.Origin) is{} originMap)
        {
            var originContent=_content;
            var returnOrigin=new Button{Name="WorldMapReturnPortalOrigin",Text="返回入口图",
                CustomMinimumSize=new(0,46),MouseDefaultCursorShape=CursorShape.PointingHand,
                SizeFlagsHorizontal=SizeFlags.ShrinkBegin};
            returnOrigin.TooltipText=$"NEW：返回入口所在的 {originMap.Name} [{origin.Origin}] 详情，沿用普通选图的缩放和筛选重置；此按钮不移动或传送，也不取消此前动作。";
            returnOrigin.Pressed+=()=>
            {
                if(!Current(generation)||!_detail||_portalDetailOrigin is not{} currentOrigin||currentOrigin!=origin||
                    !ReferenceEquals(catalog,_state.Catalog)||!ReferenceEquals(_content,originContent)||selected.Id!=_state.SelectedMapId||
                    origin.CurrentMap!=_state.CurrentMapId||origin.Epoch!=_state.OwnerEpoch||
                    !GodotObject.IsInstanceValid(originContent)||originContent.IsQueuedForDeletion()||!originContent.IsInsideTree()||!originContent.IsVisibleInTree()||
                    !GodotObject.IsInstanceValid(returnOrigin)||returnOrigin.Disabled||returnOrigin.IsQueuedForDeletion()||
                    !returnOrigin.IsInsideTree()||!returnOrigin.IsVisibleInTree()||!ReferenceEquals(returnOrigin.GetParent(),originContent)||
                    !ExperimentalMapAllowed(selected.Id)||!ExperimentalMapAllowed(origin.Origin)||catalog.Find(origin.Origin) is null)return;
                Select(origin.Origin);
            };
            originContent.AddChild(returnOrigin);
        }
        if(selected.Id!=_state.CurrentMapId)
        {
            AddReadOnlyItineraryTarget(_content,generation,catalog,selected.Id);
            // NEW explicit touch-accessible snapshot; never a travel command.
            var routeText=Ui.Wrap("",14,Ui.Muted);routeText.Name="WorldMapRoutePreviewText";
            var preview=Ui.Button("查看路线参考",()=>
            {
                if(!Current(generation)||!ReferenceEquals(catalog,_state.Catalog)||selected.Id!=_state.SelectedMapId)return;
                routeText.Text="本次查看（位置变化后可再次点击刷新）\n"+
                    catalog.DescribePortalRoute(_state.CurrentMapId,selected.Id,_experimentalPortalWalk,_experimentalMapSet,_state.X,_state.Z);
            });
            preview.Name="WorldMapShowRoutePreview";
            preview.TooltipText="NEW：只读查看当前目录的首段入口与路线说明；不会走路或传送，也不保证可达。";
            _content.AddChild(preview);_content.AddChild(routeText);
            var firstEntry=Ui.Button("查看首段入口底图",()=>
            {
                if(!Current(generation)||!ReferenceEquals(catalog,_state.Catalog)||selected.Id!=_state.SelectedMapId)return;
                ShowRouteFirstEntry(catalog,selected.Id,generation,routeText);
            });
            firstEntry.Name="WorldMapRouteFirstEntry";
            firstEntry.TooltipText="NEW：按点击时当前位置重新计算路线参考，仅切回当前图并定位首段静态入口；不走近或传送，不保证通行。";
            _content.AddChild(firstEntry);
            AddRouteLegBrowser(_content,catalog,selected.Id,generation);
        }
        var portals = _portalNearOrigin is{} sortOrigin&&sortOrigin.Map==selected.Id&&sortOrigin.Map==_state.CurrentMapId&&sortOrigin.Epoch==_state.OwnerEpoch
            ? catalog.PortalsNear(selected.Id,sortOrigin.X,sortOrigin.Z).ToArray()
            : catalog.Portals.Where(x => x.SourceMapId == selected.Id).ToArray();
        var npcs = catalog.Npcs.Where(x => x.MapId == selected.Id).ToArray();
        _content.AddChild(Ui.Wrap($"传送连接 {portals.Length} · 来源NPC {npcs.Count(x => x.SourceNpc)} · 怪物 {npcs.Count(x => x.Monster)} · 其他配置 {npcs.Count(x => !x.SourceNpc && !x.Monster)}  |  {Availability(selected.Availability)}", 17, Ui.Muted));
        if(selected.Id==_state.CurrentMapId&&portals.Length>1)
        {
            var sort=Ui.Button("按当前位置就近排列入口",()=>
            {
                if(!Current(generation)||selected.Id!=_state.CurrentMapId||_state.X is not double x||_state.Z is not double z||!double.IsFinite(x)||!double.IsFinite(z))return;
                var waypointDraft=_captureZoomWaypoints?.Invoke();
                var sortDraft=PreserveExplicitLocalDrafts(generation,catalog,1);
                _portalNearOrigin=(selected.Id,_state.OwnerEpoch,x,z);_state.RefreshView();BuildWindow(sortDraft);
                if(!Current(generation+2)||!_detail||_state.SelectedMapId!=selected.Id)return;
                if(waypointDraft is not null)_restoreZoomWaypoints?.Invoke(waypointDraft,2);
            });
            sort.Name="WorldMapSortNearbyPortals";
            sort.TooltipText="NEW：仅按点击时坐标到入口的直线距离排序；移动后可再次点击重排。不代表步行距离、可达性或准入，不自动走路或传送。不可用入口仍保留原禁用状态。";
            _content.AddChild(sort);
        }
        AddIncomingPortalPages(catalog,selected.Id,generation);
        var sourceLegend=Ui.Wrap(EntitySourceLegend,14,Ui.Muted);sourceLegend.Name="WorldMapEntitySourceLegend";_content.AddChild(sourceLegend);
        BuildDetailImage(selected, portals, npcs);
        _runtimeMonsterNotice=Ui.Wrap("",14,Ui.Jade);_runtimeMonsterNotice.Name="WorldMapRuntimeMonsterNotice";
        _runtimeMonsterNotice.Visible=false;_content.AddChild(_runtimeMonsterNotice);
        _runtimeSnapshotActions=new HFlowContainer{Name="WorldMapRuntimeSnapshotActions"};_content.AddChild(_runtimeSnapshotActions);
        var portalScroll = new ScrollContainer { CustomMinimumSize = new(0, 70), SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled }; _content.AddChild(portalScroll);
        var portalNotice=Ui.Wrap("NEW：定位入口只滚动底图，不移动角色、不传送。",14,Ui.Muted);
        portalNotice.Name="WorldMapPortalPreviewNotice";_content.AddChild(portalNotice);
        var portalRows = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill }; portalScroll.AddChild(portalRows);
        if (portals.Length == 0) portalRows.AddChild(CompactLayout?Ui.Wrap("当前运行配置未提供此图传送连接。",17,Ui.Muted):Ui.Label("当前运行配置未提供此图传送连接。",17,Ui.Muted));
        var portalFilterRows=new List<(Control Row,WorldMapCatalogPortal Portal)>();
        foreach (var portal in portals)
        {
            Container row = CompactLayout?new VBoxContainer():new HBoxContainer();
            row.Name="WorldMapPortalRow_"+portal.SpawnId;
            portalRows.AddChild(row);portalFilterRows.Add((row,portal));
            Container description=row;
            if(CompactLayout){description=new HBoxContainer();row.AddChild(description);}
            description.AddChild(Icon("icon_chuansong", new(24, 24)));
            string availabilityText=Jianxia2.Client.Business.ConfiguredWorld.NewConfiguredPortalFeedback.WorldMapAvailability(
                portal.Available,portal.AvailabilityKnown,portal.AvailabilityCode);
            var label = Ui.Wrap($"{portal.Name} → {catalog.Find(portal.TargetMapId)?.Name}\nX {Number(portal.X)} / Z {Number(portal.Z)} · {portal.Provenance}" +
                (availabilityText.Length>0?" · "+availabilityText:""), 17);
            description.AddChild(label);
            bool CanLocatePortal()=>_detailImageMap is{} map&&map.MapId==selected.Id&&
                WorldMapLocalZoom.TryCenter(map,portal.X,portal.Z,1,1,1,1,out _);
            var locate=Ui.Button("底图定位入口",()=>
            {
                if(!Current(generation)||!GodotObject.IsInstanceValid(row)||!row.IsInsideTree()||!row.IsVisibleInTree()||
                    !ReferenceEquals(catalog,_state.Catalog)||selected.Id!=_state.SelectedMapId||
                    !ExperimentalMapAllowed(selected.Id)||!CanLocatePortal()||_detailImageScroll is not{} scroll||
                    !GodotObject.IsInstanceValid(scroll)||!scroll.IsInsideTree())return;
                if(!WorldMapLocalZoom.TryCenter(_detailImageMap,portal.X,portal.Z,_detailImageSize.X,_detailImageSize.Y,
                    scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var target))return;
                RetireRouteFirstLocation();
                ClearRuntimeMonsterSelection();
                scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;
                for(Node? parent=scroll.GetParent();parent is not null;parent=parent.GetParent())
                    if(parent is ScrollContainer outer)outer.EnsureControlVisible(scroll);
            });
            locate.Name="WorldMapLocatePortal_"+portal.SpawnId;locate.Disabled=!CanLocatePortal();
            locate.SizeFlagsVertical=SizeFlags.ShrinkBegin;
            locate.TooltipText="NEW：只滚动底图查看静态入口位置，保留缩放；不走路或传送，不代表入口已可用。缺少底图校准或坐标越界时不可定位。";
            row.AddChild(locate);
            AddPortalPreview(row,portal,generation,portalNotice);
            AddPortalCoordinateFill(row,catalog,portal,generation);
            // NEW: open the destination's local information, not a travel action.
            var destinationMap=catalog.Find(portal.TargetMapId);
            var viewDestination=new Button
            {
                Name="WorldMapViewPortalTarget_"+portal.SpawnId,Text="查看目的图",
                CustomMinimumSize=new(0,46),MouseDefaultCursorShape=CursorShape.PointingHand,
                SizeFlagsVertical=SizeFlags.ShrinkBegin,
                Disabled=destinationMap is null||portal.TargetMapId==selected.Id||!ExperimentalMapAllowed(portal.TargetMapId)
            };
            viewDestination.TooltipText="NEW：只切换本地地图详情；不走近 NPC、不传送，也不表示入口可用。目的图不在当前目录或显示范围时不可查看。";
            viewDestination.Pressed+=()=>
            {
                if(!Current(generation)||!_detail||!ReferenceEquals(catalog,_state.Catalog)||selected.Id!=_state.SelectedMapId||
                    !GodotObject.IsInstanceValid(row)||row.IsQueuedForDeletion()||!row.IsInsideTree()||!row.IsVisibleInTree()||
                    !GodotObject.IsInstanceValid(viewDestination)||viewDestination.Disabled||viewDestination.IsQueuedForDeletion()||
                    !viewDestination.IsInsideTree()||!viewDestination.IsVisibleInTree()||!row.IsAncestorOf(viewDestination)||
                    !ExperimentalMapAllowed(selected.Id)||!ExperimentalMapAllowed(portal.TargetMapId)||
                    portal.TargetMapId==selected.Id||catalog.Find(portal.TargetMapId) is null)return;
                SelectDetail(portal.TargetMapId,null,selected.Id);
                FocusPortalReturnAfterBrowse(selected.Id,portal.TargetMapId);
            };
            row.AddChild(viewDestination);
            var action = Ui.Button(selected.Id == _state.CurrentMapId ? "前往传送NPC" : "需先到达此图", () =>
            {
                if(!Current(generation)||!GodotObject.IsInstanceValid(row)||!row.IsVisibleInTree()||!ExperimentalPortalAllowed(portal))return;
                if (_state.RequestPortal(portal.Key, portal.SourceMapId, portal.SpawnId, generation) is { } request)
                    PortalWalkRequested?.Invoke(request);
            });
            action.SizeFlagsVertical = SizeFlags.ShrinkBegin; // Keep the action readable when connection text wraps.
            action.Name = "WorldMapPortal_" + portal.SpawnId; action.Disabled = !ExperimentalPortalAllowed(portal) || selected.Id != _state.CurrentMapId || !portal.Available;
            action.TooltipText = Jianxia2.Client.Business.ConfiguredWorld.NewConfiguredPortalFeedback.WorldMapActionHint(
                portal.Available, portal.AvailabilityCode, ExperimentalPortalAllowed(portal),
                selected.Id == _state.CurrentMapId, _experimentalMapReason, portal.AvailabilityKnown); row.AddChild(action);
            if(CompactLayout)
            {
                // Keep every original callback bound to the whole filtered row.
                var buttons=new HFlowContainer();row.AddChild(buttons);
                locate.Reparent(buttons);
                row.GetNode<Control>("WorldMapPortalPreview_"+portal.SpawnId).Reparent(buttons);
                viewDestination.Reparent(buttons);
                action.Reparent(buttons);
            }
        }
        AddPortalDestinationFilter(catalog,portalScroll,portalFilterRows,generation,portalFilterDraft);
        // All-configuration default remains NEW; the explicit curated mode restores only a verified map25 subset.
        var npcSearch = Ui.Input("筛选来源点名称或出生点ID"); _npcSearch = npcSearch;
        npcSearch.Name = "WorldMapEntitySearch"; npcSearch.MaxLength = 64; npcSearch.Text = _npcQuery;
        npcSearch.TooltipText = "NEW：怪物显示来源出生点，NPC/其他显示来源配置点；来源列表不显示实体运行时位置或生死状态；选中本图普通怪物时如有已核验快照将另列。仅筛当前图配置列表，按名称或出生点ID匹配；#123 精确匹配出生点编号；Enter 仅定位唯一匹配的静态配置点；不移动、交互或传送。筛选不改变底图标记或动作权限。";
        Container npcSearchRow;
        if(CompactLayout){npcSearchRow=new VBoxContainer();_content.AddChild(npcSearchRow);}
        else npcSearchRow=Ui.Row(_content);
        npcSearch.SizeFlagsHorizontal=SizeFlags.ExpandFill;npcSearchRow.AddChild(npcSearch);
        var npcKind = new OptionButton { Name = "WorldMapEntityKind", CustomMinimumSize = new(110, 0),
            TooltipText = "NEW：按配置中的来源NPC、怪物或其他标记筛选；不等同原版精选列表，不改变图点或动作权限。" };
        _npcKindControl=npcKind;npcKind.GetPopup().PopupHide += () => QueuePendingResize(generation);
        npcKind.GetPopup().WindowInput += @event => { if(Current(generation)) _Input(@event); };
        npcKind.AddItem("全部配置", (int)WorldMapEntityKind.All);
        npcKind.AddItem("来源NPC", (int)WorldMapEntityKind.SourceNpc);
        npcKind.AddItem("怪物", (int)WorldMapEntityKind.Monster);
        npcKind.AddItem("其他配置", (int)WorldMapEntityKind.Other);
        npcKind.AddItem("原版精选（只读）", (int)WorldMapEntityKind.Curated);
        npcKind.SetItemDisabled((int)WorldMapEntityKind.Curated,!WorldMapCuratedNpc.Supported(selected.Id));
        npcKind.TooltipText+=$" 本图原版来源候选 {WorldMapCuratedNpc.SourceCandidateCountFor(selected.Id)}；仅显示与当前目录精确匹配的来源NPC，未匹配不补造。精选左右键只定位，不移动。";
        npcKind.Select((int)_npcKind); npcSearchRow.AddChild(npcKind);
        var npcResults = new VBoxContainer { Name = "WorldMapEntityResults", SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        _content.AddChild(npcResults);
        void FillNpcResults(bool locateUnique = false,string? pagingFocus=null,Control? retiredPagingFocus=null)
        {
            if (!Current(generation)) return;
            // Retire old indices before removal. Never interpret an old ItemClicked
            // index against newly filtered rows, even when the same numeric index exists.
            RetireRouteFirstLocation();
            ClearRuntimeMonsterSelection();
            long rowsGeneration = ++_npcRowsGeneration;
            _detailEntityPointRatio=null;
            if(_detailEntityPreview is{} preview&&GodotObject.IsInstanceValid(preview))preview.Visible=false;
            _npcPointPicker=null;
            Ui.Clear(npcResults);
            var filtered = WorldMapEntitySearch.Find(catalog, selected.Id, _npcQuery, _npcKind);
            bool curated=_npcKind==WorldMapEntityKind.Curated;
            int pageCount = Math.Max(1, (filtered.Count + NpcPageSize - 1) / NpcPageSize);
            _npcPage = Math.Clamp(_npcPage, 0, pageCount - 1);
            bool CurrentRows() => Current(generation) && rowsGeneration == _npcRowsGeneration;
            Container pages;
            if(CompactLayout){pages=new HFlowContainer();npcResults.AddChild(pages);}
            else pages=Ui.Row(npcResults);
            pages.AddChild(Ui.Label($"配置筛选 {filtered.Count}/{npcs.Length} · {_npcPage + 1}/{pageCount}", 18, Ui.Gold));
            void ChangePage(int page,Button sender)
            {
                if(!CurrentRows()||!GodotObject.IsInstanceValid(sender)||sender.IsQueuedForDeletion()||
                    !sender.IsInsideTree()||!sender.IsVisibleInTree()||sender.Disabled)return;
                bool keepFocus=sender.HasFocus();string name=sender.Name.ToString();
                _npcPage=page;
                FillNpcResults(pagingFocus:keepFocus?name:null,retiredPagingFocus:keepFocus?sender:null);
            }
            var prev = new Button{Name="WorldMapEntityPreviousPage",Text="上一页",CustomMinimumSize=new(0,46),MouseDefaultCursorShape=Control.CursorShape.PointingHand};
            prev.Pressed+=()=>ChangePage(_npcPage-1,prev);
            prev.Disabled = _npcPage == 0; pages.AddChild(prev);
            var next = new Button{Name="WorldMapEntityNextPage",Text="下一页",CustomMinimumSize=new(0,46),MouseDefaultCursorShape=Control.CursorShape.PointingHand};
            next.Pressed+=()=>ChangePage(_npcPage+1,next);
            next.Disabled = _npcPage + 1 >= pageCount; pages.AddChild(next);
            AddEntityPageEdges(pages,pageCount,_npcPage,CurrentRows,ChangePage);
            // Recreate only result controls. Keep the input, image and portal rows intact.
            var npcList = new ItemList { Name = "WorldMapNpcList", CustomMinimumSize = new(0, 90), SizeFlagsVertical = SizeFlags.ExpandFill, SelectMode = ItemList.SelectModeEnum.Single };
            npcResults.AddChild(npcList);
            var visibleNpcs = filtered.Skip(_npcPage * NpcPageSize).Take(NpcPageSize).ToArray();
            AddEntityCoordinateFill(npcResults,catalog,visibleNpcs,generation,CurrentRows);
            foreach (var npc in visibleNpcs)
            {
                int item = npcList.AddItem($"{(npc.SourceNpc ? "NPC" : npc.Monster ? "怪" : "配置")} · {npc.Name}  [{npc.SpawnId}] · {EntitySourcePointLabel(npc)} X {Number(npc.X)} / Z {Number(npc.Z)}", SourceIcons.Get(npc.Monster ? "icon_guaiwu" : "icon_npc"));
                npcList.SetItemTooltip(item, npc.Name + " · " + EntitySourcePointLabel(npc) + "；本来源点不表示运行时位置或生死状态。" + npc.Presentation + (curated?"\n原版精选来源子集：左右键只定位底图，不移动、交互或传送。":npc.SourceNpc?"\nNEW：左键本图NPC可走近并打开来源只读菜单；不会自动接取/提交。跨图寻路尚未实现。":"\n只读配置条目；怪物不会自动攻击，传送点请使用上方传送入口。"));
            }
            var npcNotice = Ui.Wrap(curated?$"原版精选来源候选 {WorldMapCuratedNpc.SourceCandidateCountFor(selected.Id)}；当前目录匹配 {WorldMapCuratedNpc.Find(catalog,selected.Id).Count}；当前查询 {filtered.Count}。左右键仅定位，不移动、交互或传送。并非原版实时目录。":"NEW：右键仅定位底图配置点，不表示活体位置。左键本图NPC可走近；跨图只读，怪物不自动攻击。", 15, Ui.Muted);
            npcNotice.Name = "WorldMapNpcActionNotice"; npcResults.AddChild(npcNotice);
            if(locateUnique)
            {
                if(string.IsNullOrWhiteSpace(_npcQuery)||filtered.Count!=1)
                    npcNotice.Text="请输入可唯一匹配的配置查询后按 Enter；零项或多项不会猜测定位，不移动或传送。";
                else
                {
                    bool located=LocateEntityPoint(filtered[0],generation,rowsGeneration);
                    npcNotice.Text=located?DescribeEntityPointPreview(filtered[0]):"当前底图、配置点或布局不可定位；没有移动、交互或传送。";
                    if(located&&_content?.GetParent() is ScrollContainer details&&_detailImageScroll is{} imageScroll)
                        details.EnsureControlVisible(imageScroll);
                }
            }
            // NEW explicit read-only chooser: selecting here never uses the NPC left-click path.
            var pointPicker = new OptionButton { Name="WorldMapEntityPointPicker", FitToLongestItem=false, ClipText=true,
                SizeFlagsHorizontal=SizeFlags.ExpandFill, Disabled=visibleNpcs.Length==0,
                TooltipText="NEW：选择本页静态配置点，只滚图高亮；不移动、交互或传送，不表示活体位置。" };
            pointPicker.AddItem("只读定位本页配置点");pointPicker.SetItemDisabled(0,true);
            foreach(var row in visibleNpcs)pointPicker.AddItem($"{row.Name} [{row.SpawnId}] · {EntitySourcePointLabel(row)}");
            pointPicker.Select(0);_npcPointPicker=pointPicker;npcResults.AddChild(pointPicker);
            pointPicker.GetPopup().PopupHide += () => { if(CurrentRows())QueuePendingResize(generation); };
            pointPicker.GetPopup().WindowInput += @event => { if(CurrentRows())_Input(@event); };
            pointPicker.ItemSelected += index =>
            {
                if(!CurrentRows()||index<1||index>visibleNpcs.Length)return;
                var pointRow=visibleNpcs[(int)index-1];
                bool located=LocateEntityPoint(pointRow,generation,rowsGeneration);
                npcNotice.Text=located
                    ? DescribeEntityPointPreview(pointRow)
                    : "当前底图、配置点或布局不可定位；没有移动、交互或传送。";
                if(located&&_content?.GetParent() is ScrollContainer details&&_detailImageScroll is{} imageScroll)
                    details.EnsureControlVisible(imageScroll);
                pointPicker.Select(0);
            };
            // NEW explicit keyboard-accessible approach. Selection itself never dispatches.
            long approachOwner=_state.OwnerEpoch;uint approachMap=_state.CurrentMapId;
            Button? approachButton=null;long approachSelection=0;
            bool ApproachLive(Control control)=>GodotObject.IsInstanceValid(control)&&!control.IsQueuedForDeletion()&&
                control.IsInsideTree()&&control.IsVisibleInTree()&&IsAncestorOf(control);
            bool ApproachCurrent()=>CurrentRows()&&!curated&&_npcKind!=WorldMapEntityKind.Curated&&
                ReferenceEquals(catalog,_state.Catalog)&&_state.OwnerEpoch==approachOwner&&
                _state.CurrentMapId==approachMap&&selected.Id==approachMap&&ExperimentalMapAllowed(approachMap)&&
                ApproachLive(npcList)&&ApproachLive(npcResults)&&ReferenceEquals(npcList.GetParent(),npcResults);
            void RebuildApproach()
            {
                long selection=++approachSelection;
                if(approachButton is{} old)
                {old.Disabled=true;old.Hide();old.GetParent()?.RemoveChild(old);old.QueueFree();}
                approachButton=null;
                if(!ApproachCurrent())return;
                var indices=npcList.GetSelectedItems();
                if(indices.Length!=1||indices[0]<0||indices[0]>=visibleNpcs.Length)return;
                int chosen=indices[0];var chosenRow=visibleNpcs[chosen];
                var action=new Button{Name="WorldMapApproachSelectedNpc",Text="走近选中 NPC",FocusMode=FocusModeEnum.All,
                    Disabled=_state.RequestNpc(chosenRow,generation) is null};
                action.TooltipText="明确请求走近当前选中的本图来源 NPC；不是只读查看，不自动接取或提交。选中本身不发送。";
                approachButton=action;npcResults.AddChild(action);
                action.Pressed+=()=>
                {
                    if(!ApproachCurrent()||selection!=approachSelection||!ReferenceEquals(approachButton,action)||
                        !ApproachLive(action)||action.Disabled||!ReferenceEquals(action.GetParent(),npcResults))return;
                    var current=npcList.GetSelectedItems();
                    if(current.Length!=1||current[0]!=chosen||!ReferenceEquals(visibleNpcs[chosen],chosenRow))return;
                    if(_state.RequestNpc(chosenRow,generation) is{} request)
                    {action.AcceptEvent();NpcWalkRequested?.Invoke(request);}
                };
            }
            npcList.ItemSelected+=_=>RebuildApproach();
            npcList.ItemClicked += (index, at, button) =>
            {
                if(button==(long)MouseButton.Right||curated&&button==(long)MouseButton.Left)
                {
                    if(!CurrentRows()||index<0||index>=visibleNpcs.Length)return;
                    var pointRow=visibleNpcs[(int)index];
                    npcList.AcceptEvent();
                    npcNotice.Text=LocateEntityPoint(pointRow,generation,rowsGeneration)
                        ? DescribeEntityPointPreview(pointRow)
                        : "当前底图、配置点或布局不可定位；没有移动、交互或传送。";
                    return;
                }
                if(button!=(long)MouseButton.Left||!CurrentRows()||index<0||index>=visibleNpcs.Length)return;
                var row=visibleNpcs[(int)index];
                if(row.MapId!=_state.CurrentMapId){npcNotice.Text="跨图NPC寻路尚未实现；请先通过传送入口到达该地图。";return;}
                if(!row.SourceNpc||row.Monster){npcNotice.Text="该项不是来源NPC交互入口；怪物不自动攻击，传送点请使用上方入口。";return;}
                if(_state.RequestNpc(row,generation) is{} request)
                {
                    // Consume before a receiver can close this window synchronously.
                    npcList.AcceptEvent();NpcWalkRequested?.Invoke(request);
                }
            };
            if (visibleNpcs.Length == 0) npcList.AddItem(npcs.Length == 0
                ? "此地图暂无已导入实体配置；不代表原版地图没有实体。"
                : "未找到匹配配置；可点击“重置筛选”恢复本图全部配置。" );
            // Only an explicitly focused paging control hands focus to its replacement.
            // Filtering, pointer-only navigation and newer focus owners do not acquire it.
            if(pagingFocus is not null&&CurrentRows())
            {
                var target=pages.GetChildren().OfType<Button>().FirstOrDefault(b=>b.Name.ToString()==pagingFocus);
                if(target is not null&&target.Disabled)target=_npcPage==0?next:prev;
                var focused=GetViewport().GuiGetFocusOwner();
                if(target is not null&&!target.Disabled&&GodotObject.IsInstanceValid(target)&&!target.IsQueuedForDeletion()&&
                    target.IsInsideTree()&&target.IsVisibleInTree()&&ReferenceEquals(target.GetParent(),pages)&&
                    (focused is null||ReferenceEquals(focused,retiredPagingFocus)))target.GrabFocus();
            }
        }
        npcKind.ItemSelected += index =>
        {
            if (!Current(generation) || index < 0 || index > 4) return;
            if(index==(int)WorldMapEntityKind.Curated&&!WorldMapCuratedNpc.Supported(selected.Id))
            {npcKind.Select((int)_npcKind);return;}
            _npcKind = (WorldMapEntityKind)index; _npcPage = 0; FillNpcResults();
        };
        npcSearch.FocusExited += () => QueuePendingResize(generation);
        npcSearch.TextChanged += text =>
        {
            // Native TextChanged can arrive after TextSubmitted; the same already-applied
            // text must not erase explicit location. Never apply a stale notification.
            if (!Current(generation)||text!=npcSearch.Text||text==_npcQuery) return;
            _npcQuery = text; _npcPage = 0; FillNpcResults();
        };
        npcSearch.TextSubmitted += text =>
        {
            if(!Current(generation)||text!=npcSearch.Text)return;
            _npcQuery=text;_npcPage=0;FillNpcResults(locateUnique:true);
        };
        var npcReset = Ui.Button("重置筛选", () =>
        {
            if (!Current(generation)) return;
            _npcQuery = ""; _npcKind = WorldMapEntityKind.All; _npcPage = 0;
            npcSearch.Text = ""; npcKind.Select((int)WorldMapEntityKind.All);
            FillNpcResults();
        });
        npcReset.Name = "WorldMapEntityFilterReset";
        npcReset.TooltipText = "NEW：清空实体查询并恢复全部配置和第一页；只刷新本图列表，不移动角色、不传送，也不取消已接受的走近请求。";
        npcSearchRow.AddChild(npcReset);
        FillNpcResults();
    }
    private bool LocateEntityPoint(WorldMapCatalogNpc row,long generation,long rowsGeneration)
    {
        if(!Current(generation)||rowsGeneration!=_npcRowsGeneration)return false;
        RetireRouteFirstLocation();
        ClearRuntimeMonsterSelection();
        _detailEntityPointRatio=null;
        if(_detailEntityPreview is{} previous&&GodotObject.IsInstanceValid(previous))previous.Visible=false;
        if(!_detail||_detailImageScroll is not{} scroll||_detailEntityPreview is not{} marker||
            !GodotObject.IsInstanceValid(scroll)||!scroll.IsInsideTree()||
            !GodotObject.IsInstanceValid(marker)||!marker.IsInsideTree())return false;
        if(!WorldMapLocalZoom.TryLocateEntity(_state.Catalog,_state.SelectedMapId,row,_detailImageMap,
            _detailImageSize.X,_detailImageSize.Y,scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,_experimentalMapSet,out var target))return false;
        scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;
        marker.Position=new Vector2((float)target.X,(float)target.Y)-marker.Size/2;marker.Visible=true;
        _detailEntityPointRatio=new((float)(target.X/_detailImageSize.X),(float)(target.Y/_detailImageSize.Y));
        SelectRuntimeMonster(row,generation,rowsGeneration);return true;
    }
    // NEW: explicit zoom keeps the visible image center and validated static
    // outline. No locate, movement, or travel request is issued.
    private void RebuildLocalZoom(long generation,WorldMapCatalog? catalog)
    {
        var waypointDraft=_captureZoomWaypoints?.Invoke();
        var portalFilterDraft=PreserveExplicitLocalDrafts(generation,catalog);
        var point=_detailEntityPointRatio;
        WorldMapLocalScrollTarget? center=null;
        if(_detailImageScroll is{} old&&GodotObject.IsInstanceValid(old)&&old.IsInsideTree()&&
            WorldMapLocalZoom.TryViewportCenter(_detailImageSize.X,_detailImageSize.Y,
                old.GetHScrollBar().Page,old.GetVScrollBar().Page,old.ScrollHorizontal,old.ScrollVertical,out var ratio))center=ratio;
        BuildWindow(portalFilterDraft);
        if(!Current(generation+1)||!_detail||_detailImageMap is null)return;
        if(waypointDraft is not null)_restoreZoomWaypoints?.Invoke(waypointDraft,1);
        if(!Current(generation+1)||!_detail||_detailImageMap is null)return;
        if(point is{} outline&&_detailEntityPreview is{} marker&&GodotObject.IsInstanceValid(marker)&&marker.IsInsideTree())
        {marker.Position=outline*_detailImageSize-marker.Size/2;marker.Visible=true;_detailEntityPointRatio=outline;}
        if(center is not{} anchor||_detailImageScroll is not{} scroll)return;
        var size=_detailImageSize;
        // Container pages are only valid after deferred layout. A new selection,
        // resize, close, catalog or owner change retires this exact callback.
        Callable.From(() =>
        {
            if(!Current(generation+1)||!_detail||!ReferenceEquals(_detailImageScroll,scroll)||
                !GodotObject.IsInstanceValid(scroll)||!scroll.IsInsideTree())return;
            if(!WorldMapLocalZoom.TryRestoreViewportCenter(anchor,size.X,size.Y,
                scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var target))return;
            scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;
        }).CallDeferred();
    }
    private void BuildDetailImage(WorldMapCatalogMap selected, WorldMapCatalogPortal[] portals, WorldMapCatalogNpc[] npcs)
    {
        if (_content is null) return;
        // Source map_info -> scene_info -> auto_map_setting calibration. Never
        // stretch a different map or synthesize bounds from entity positions.
        if (OriginalWorldMapLocalMap.Resolve(selected.Id) is not { } projection || LoadOriginal(projection.TexturePath) is not { } image)
        {
            _content.AddChild(Ui.Wrap($"当前资源集未匹配区域地图图片或坐标校准（配置{selected.Id}）。下方连接与实体列表仅供配置参考。", 16, Ui.Muted)); return;
        }
        if (!WorldMapLocalZoom.TryLayout(projection, 560, DetailImageHeight, _localZoomStep, out var layout)) return;
        long generation = _state.ViewGeneration;var catalog=_state.Catalog;
        Container zoomBar;
        if(CompactLayout){zoomBar=new HFlowContainer();_content.AddChild(zoomBar);}
        else zoomBar=Ui.Row(_content);
        var zoomOut = Ui.Button("−", () => { if (!Current(generation)) return; _localZoomStep = WorldMapLocalZoom.Shift(_localZoomStep, -1); RebuildLocalZoom(generation,catalog); });
        zoomOut.Name = "WorldMapLocalZoomOut"; zoomOut.Disabled = _localZoomStep <= 0; zoomBar.AddChild(zoomOut);
        var zoomLabel = Ui.Label($"底图 {100 + _localZoomStep * 10}%", 16, Ui.Muted);
        zoomLabel.TooltipText = "NEW：相对适配尺寸放大，尽量保留当前视野中心；边缘按底图范围收拢。保留原图逻辑比例和坐标。重新选择地图或打开窗口恢复适配；不改变移动或传送规则。";
        zoomBar.AddChild(zoomLabel);
        var zoomIn = Ui.Button("＋", () => { if (!Current(generation)) return; _localZoomStep = WorldMapLocalZoom.Shift(_localZoomStep, 1); RebuildLocalZoom(generation,catalog); });
        zoomIn.Name = "WorldMapLocalZoomIn"; zoomIn.Disabled = _localZoomStep >= WorldMapLocalZoom.MaxStep; zoomBar.AddChild(zoomIn);
        var fit = Ui.Button("适配", () => { if (!Current(generation)) return; _localZoomStep = 0; RebuildLocalZoom(generation,catalog); });
        fit.Name = "WorldMapLocalZoomFit"; fit.Disabled = _localZoomStep == 0; zoomBar.AddChild(fit);
        // Bound the image viewport; enlarged canvas dimensions must not become
        // the detail body's minimum dimensions. Lists remain outside this viewport.
        var imageScroll = new ScrollContainer { Name = "WorldMapLocalImageScroll",
            CustomMinimumSize = new(0, (float)layout.ViewportHeight), SizeFlagsHorizontal = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Auto, VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
            MouseFilter = MouseFilterEnum.Stop, MouseForcePassScrollEvents = false };
        _content.AddChild(imageScroll); _detailImageScroll=imageScroll;
        var size = new Vector2((float)layout.CanvasWidth, (float)layout.CanvasHeight);
        _detailImageMap = projection; _detailImageSize = size;
        var holder = new Control { Name = "WorldMapLocalCanvas", CustomMinimumSize = size, MouseFilter = MouseFilterEnum.Ignore }; imageScroll.AddChild(holder);
        ConfigureMapPan(holder,imageScroll,projection,generation);
        ConfigurePointWalk(holder, imageScroll, projection, size, generation);
        holder.AddChild(new TextureRect { Texture = image, Size = size, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = MouseFilterEnum.Ignore });
        Vector2? Point(double x, double z) => !double.IsFinite(x) || !double.IsFinite(z) || x < projection.MinX || x > projection.MaxX || z < projection.MinZ || z > projection.MaxZ
            ? null : new((float)((x - projection.MinX) / (projection.MaxX - projection.MinX) * size.X), (float)((1 - (z - projection.MinZ) / (projection.MaxZ - projection.MinZ)) * size.Y));
        foreach (var npc in npcs)
            if (Point(npc.X, npc.Z) is { } p)
            {
                var icon = MarkerIcon(npc.Monster ? "icon_guaiwu" : "icon_npc", new(12, 12));
                icon.Name="WorldMapNpcMarker_"+npc.SpawnId;icon.Position=p-new Vector2(6,6);
                icon.MouseFilter=MouseFilterEnum.Pass;
                icon.TooltipText=$"{(npc.Monster?"怪物":"NPC/配置")} · {npc.Name} [{npc.SpawnId}]\nX {Number(npc.X)} / Z {Number(npc.Z)}\n{EntitySourcePointLabel(npc)}；本来源标记不表示运行时位置或生死状态，不能据此判断怪物仍在此处或已死亡；悬停只读。";
                holder.AddChild(icon);
            }
        foreach (var portal in portals)
            if (Point(portal.X, portal.Z) is { } p)
            {
                var icon=MarkerIcon("icon_chuansong",new(18,18));icon.Name="WorldMapPortalMarker_"+portal.SpawnId;
                icon.Position=p-new Vector2(9,9);icon.MouseFilter=MouseFilterEnum.Pass;
                icon.TooltipText=$"传送入口 · {portal.Name} → {_state.Catalog?.Find(portal.TargetMapId)?.Name??portal.TargetMapId.ToString()}\nX {Number(portal.X)} / Z {Number(portal.Z)} · {portal.Provenance}\n静态目录入口，是否可用以入口列表及服务器为准。\n悬停只读；当前地图底图点击仅请求步行，其他地图只读，传送须显式选择入口。";
                holder.AddChild(icon);
            }
        BuildNpcMarkerLayer(holder,npcs,generation,catalog);
        AddOriginalPortalLabels(holder,portals,Point,size);
        // NEW outline identifies one static configuration point, not a live target.
        var preview=new Panel {Name="WorldMapEntityPointPreview",Size=new(24,24),MouseFilter=MouseFilterEnum.Ignore,Visible=false};
        preview.AddThemeStyleboxOverride("panel",new StyleBoxFlat {BgColor=Colors.Transparent,BorderColor=Ui.Gold,
            BorderWidthLeft=2,BorderWidthTop=2,BorderWidthRight=2,BorderWidthBottom=2,
            CornerRadiusTopLeft=12,CornerRadiusTopRight=12,CornerRadiusBottomLeft=12,CornerRadiusBottomRight=12});
        holder.AddChild(preview);_detailEntityPreview=preview;
        BuildCoordinateInspect(projection,imageScroll,preview,size,generation);
        if(selected.Id==_state.CurrentMapId)CreateRuntimeSnapshotPoint(holder);
        if (selected.Id == _state.CurrentMapId)
        {
            _currentMarker = Icon("icon_zishen", new(20, 20)); holder.AddChild(_currentMarker);
            CreateMapFacingIndicator(_currentMarker);
            CreatePointWalkFeedback(holder);
            _currentPosition = CompactLayout?Ui.Wrap("",16,Ui.Jade):Ui.Label("",16,Ui.Jade);_content.AddChild(_currentPosition);
            UpdateDetailMarker(projection, size);
            var center = Ui.Button("定位自己", () =>
            {
                if (!Current(generation) || selected.Id != _state.CurrentMapId ||
                    _state.X is not double x || _state.Z is not double z ||
                    !GodotObject.IsInstanceValid(imageScroll) || !imageScroll.IsInsideTree()) return;
                if (!WorldMapLocalZoom.TryCenter(projection, x, z, size.X, size.Y,
                    imageScroll.GetHScrollBar().Page, imageScroll.GetVScrollBar().Page, out var target)) return;
                RetireRouteFirstLocation();
                imageScroll.ScrollHorizontal = (int)target.Horizontal;
                imageScroll.ScrollVertical = (int)target.Vertical;
            });
            center.Name = "WorldMapLocalCenterSelf";
            center.TooltipText = "NEW：仅滚动底图定位当前角色，保留缩放与筛选；不移动或传送。位置未知、超出边界或布局未就绪时不定位。";
            zoomBar.AddChild(center);
            BuildCoordinateWalk(projection,generation);
        }
    }
    private void UpdateLocation()
    {
        _coordinateRefresh?.Invoke();
        if (_location is not null) _location.Text = "当前：" + (_state.Catalog?.Find(_state.CurrentMapId)?.Name ?? "未确认") +
            (_state.X is double x && _state.Z is double z ? " · X " + Number(x) + " / Z " + Number(z) : " · 位置未确认");
        if (_detail && _state.SelectedMapId == _state.CurrentMapId && _detailImageMap is { } projection)
            UpdateDetailMarker(projection, _detailImageSize);
    }
    private void UpdateDetailMarker(OriginalWorldMapLocalMap projection, Vector2 size)
    {
        if (_currentMarker is null) return;
        bool known = _state.X is double x && _state.Z is double z && x >= projection.MinX && x <= projection.MaxX && z >= projection.MinZ && z <= projection.MaxZ;
        _currentMarker.Visible = known;
        if (known) _currentMarker.Position = new Vector2((float)((_state.X!.Value - projection.MinX) / (projection.MaxX - projection.MinX) * size.X),
            (float)((1 - (_state.Z!.Value - projection.MinZ) / (projection.MaxZ - projection.MinZ)) * size.Y)) - new Vector2(10, 10);
        if (_currentPosition is not null) _currentPosition.Text = known ? "● 当前角色位置（本机移动呈现）" : "当前角色位置未确认或超出原图边界";
        RefreshPointWalkFeedback(projection,size);
    }
    private float DetailImageHeight => Math.Clamp((GetViewportRect().Size.Y - 420) * .4f, 90, 210);
    private static string Availability(string value) => value switch
    {
        "NativeNavigationAvailable" => "原始导航已准备",
        "NotConverted" => "当前资源集尚未接入；配置参考",
        "SourceReferenceConversionFailed" => "当前资源集引用未匹配；配置参考",
        _ => value
    };
    private static string Number(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);
    private static TextureRect MarkerIcon(string name,Vector2 size)=>new ConfiguredWorldMapMarker
    {
        Texture=SourceIcons.Get(name),CustomMinimumSize=size,Size=size,
        ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,
        MouseFilter=MouseFilterEnum.Pass
    };
    private static TextureRect Icon(string name, Vector2 size) => new() { Texture = SourceIcons.Get(name), CustomMinimumSize = size, Size = size,
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, MouseFilter = MouseFilterEnum.Ignore };
    private TextureRect OriginalCurrentMapFlag()
    {
        // WorldMapWindow.$mapChess -> UI_Icon.mapChess-001, source atlas pixel rect
        // (193,579,26,30), original UI_Icon.prefab blob49e30969d67ca53d166db5bec94dd25340f19319.
        var icon = new TextureRect { CustomMinimumSize = new(26, 30), Size = new(26, 30),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, MouseFilter = MouseFilterEnum.Ignore };
        if (LoadOriginal("res://assets/ui/source/UI_Icon_0329f7e3ca.png") is { } atlas)
        {
            var region = new AtlasTexture { Atlas = atlas, Region = new(193, 579, 26, 30), FilterClip = true };
            _ownedAtlasTextures.Add(region); icon.Texture = region;
        }
        else icon.Texture = SourceIcons.Get("icon_zishen");
        return icon;
    }
    private Texture2D? LoadOriginal(string path)
    {
        if (_images.TryGetValue(path, out var cached)) return cached;
        Texture2D? texture = null;
        if (Godot.FileAccess.FileExists(path))
        {
            using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
            if (file is not null && file.GetLength() is > 0 and <= 33554432)
            {
                using var image = new Image();
                if (image.LoadPngFromBuffer(file.GetBuffer((long)file.GetLength())) == Error.Ok && !image.IsEmpty())
                { var owned = ImageTexture.CreateFromImage(image); _ownedTextures.Add(owned); texture = owned; }
            }
        }
        _images[path] = texture; return texture;
    }
}

// Native tooltip timing/ownership; width-bounded text does not add an action.
public partial class ConfiguredWorldMapMarker : TextureRect
{
    public override Control _MakeCustomTooltip(string forText)
    {
        var label=Ui.Wrap(forText,14);
        label.Name="WorldMapMarkerTooltip";
        label.CustomMinimumSize=new(Math.Clamp(GetViewportRect().Size.X-40,120,320),0);
        label.MouseFilter=MouseFilterEnum.Ignore;
        return label;
    }
}
