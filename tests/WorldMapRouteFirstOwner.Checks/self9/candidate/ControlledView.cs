using Godot;
using System.Globalization;
namespace Jianxia2.Client.UI;
public enum WorldMapEntityKind { All=0, SourceNpc=1, Monster=2, Other=3, Curated=4 }
public partial class ConfiguredWorldMapView : Control
{
 private readonly WorldMapWindowState _state=new();
 private Container? _content;
 private ScrollContainer? _detailImageScroll;
 private Control? _detailEntityPreview;
 private OriginalWorldMapLocalMap? _detailImageMap;
 private Vector2 _detailImageSize=new(480,320);
 private Vector2? _detailEntityPointRatio;
 private bool _detail;
 private bool _experimentalPortalWalk=true;
 private HashSet<uint>? _experimentalMapSet=null;
 private long _npcRowsGeneration;
 private int _npcPage,_localZoomStep,_clearCalls,_markerResets,_captureCalls;
 private string _npcQuery="";
 private WorldMapEntityKind _npcKind=WorldMapEntityKind.All;
 private object? _npcPointPicker;
 public bool IsOpen=>_state.IsOpen;
    private bool Current(long generation) => IsOpen && generation == _state.ViewGeneration;
    private bool ExperimentalMapAllowed(uint id)=>_experimentalMapSet is null||_experimentalMapSet.Contains(id);
    private void Select(uint id) => SelectDetail(id, null);
    private void SelectDetail(uint id, string? detailQuery)
    {
        if(!ExperimentalMapAllowed(id)||_state.Catalog?.Find(id) is null)return;
        if(id!=_state.CurrentMapId)CaptureCurrentMapContext();
        if (!_state.Select(id)) return;
        ResetNpcMarkerLayer();
        _detail = true; _npcPage = 0; _localZoomStep = 0; _npcQuery = detailQuery ?? ""; _npcKind = WorldMapEntityKind.All; BuildWindow();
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
 private static string Number(double value)=>value.ToString("0.0",CultureInfo.InvariantCulture);
 // Non-location side effects and complete window construction are explicit doubles.
 private void CaptureCurrentMapContext()=>_captureCalls++;
 private void ResetNpcMarkerLayer()=>_markerResets++;
 private void ClearRuntimeMonsterSelection()=>_clearCalls++;
 private void SelectRuntimeMonster(WorldMapCatalogNpc row,long generation,long rows){}
 private void BuildWindow()
 {
  _state.RefreshView();_npcRowsGeneration++; // real ClearWindow increments row owner
  _content=new VBoxContainer();_detailImageScroll=new();_detailEntityPreview=new(){Visible=false};
  _detailImageMap=OriginalWorldMapLocalMap.Resolve(_state.SelectedMapId);
  _content.AddChild(_detailImageScroll);_content.AddChild(_detailEntityPreview);
  ClearResultsControlled(_state.ViewGeneration);
 }
 public void ClearResultsControlled(long generation)
 {
  var npcResults=new VBoxContainer();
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
 }
 public Button PortalButton(WorldMapCatalogPortal portal,long offset=0,bool visible=true)
 {
  var row=new VBoxContainer{Visible=visible};var notice=new Label{Text="portal"};
  _content!.AddChild(row);_content.AddChild(notice);
  AddPortalPreview(row,portal,_state.ViewGeneration+offset,notice);
  LastPortalNotice=notice;
  return row.Children.OfType<Button>().Single();
 }
 public Label? LastPortalNotice;
 public Button CenterButton(WorldMapCatalogPortal portal)
 {
  var catalog=_state.Catalog!;var selected=catalog.Find(_state.SelectedMapId)!;
  long generation=_state.ViewGeneration;var row=new VBoxContainer();_content!.AddChild(row);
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
  return locate;
 }
 public void Entity(WorldMapCatalogNpc row,bool stale=false)=>LocateEntityPoint(row,_state.ViewGeneration,_npcRowsGeneration+(stale?-1:0));
 public void SetScope(params uint[] maps)=>_experimentalMapSet=maps.ToHashSet();
 public void Start(WorldMapCatalog catalog,double x,double z)
 {
  Deferred.Reset();_state.SetCatalog(catalog);_state.SetLocation(25,x,z,7);
  if(!_state.Open()||!_state.Select(8))throw new Exception("setup");
  _detail=true;BuildWindow();
 }
 public void QueueFirst()
 {
  ShowRouteFirstEntry(_state.Catalog!,8,_state.ViewGeneration,new Label());
  if(Deferred.Queue.Count!=1)throw new Exception("missing deferred");
  TrackedScroll=_detailImageScroll!;TrackedMarker=_detailEntityPreview!;
  TrackedNotice=_content!.Children.OfType<Label>().Single(n=>n.Name=="WorldMapRouteFirstNotice");
 }
 public ScrollContainer TrackedScroll=null!;
 public Control TrackedMarker=null!;
 public Label TrackedNotice=null!;
 public void CloseControlled()
 {_state.Close();_npcRowsGeneration++;_content=null;_detailImageScroll=null;_detailEntityPreview=null;_detailImageMap=null;}
 public void ChangeOwner()
 {_state.SetLocation(25,_state.X!.Value,_state.Z!.Value,8);_npcRowsGeneration++;_content=null;_detailImageScroll=null;_detailEntityPreview=null;_detailImageMap=null;}
 public void ChangeCatalog(WorldMapCatalog catalog){_state.SetCatalog(catalog);BuildWindow();}
 public string ReadOnlyDescription()=>_state.Catalog!.DescribePortalRoute(25,8,true,null,_state.X,_state.Z);
 public object Snapshot()=>new {
  Open=IsOpen,Current=_state.CurrentMapId,Selected=_state.SelectedMapId,Owner=_state.OwnerEpoch,Generation=_state.ViewGeneration,
  RowsGeneration=_npcRowsGeneration,Catalog=_state.Catalog!.Revision,Detail=_detail,
  TrackedInCurrentView=ReferenceEquals(TrackedScroll,_detailImageScroll),
  ScrollH=TrackedScroll.ScrollHorizontal,ScrollV=TrackedScroll.ScrollVertical,ScrollWrites=TrackedScroll.Writes,
  MarkerVisible=TrackedMarker.Visible,MarkerX=TrackedMarker.Position.X,MarkerY=TrackedMarker.Position.Y,MarkerWrites=TrackedMarker.PositionWrites,
  RatioX=_detailEntityPointRatio?.X,RatioY=_detailEntityPointRatio?.Y,Notice=TrackedNotice.Text,PortalNotice=LastPortalNotice?.Text,
  ClearCalls=_clearCalls,MarkerResets=_markerResets,ContextCaptures=_captureCalls,
  NpcPage=_npcPage,Zoom=_localZoomStep,NpcQuery=_npcQuery,NpcKind=(int)_npcKind,NpcPickerNull=_npcPointPicker is null
 };
 public Button SelfCenterButton(long offset=0)
 {
  var selected=_state.Catalog!.Find(_state.SelectedMapId)!;
  var projection=_detailImageMap!;var imageScroll=_detailImageScroll!;var size=_detailImageSize;
  long generation=_state.ViewGeneration+offset;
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
  return center;
 }
 // Controlled same-epoch coordinate update uses real WindowState; full View.SetLocation effects are not simulated as proof.
 public void PositionControlled(double x,double z)=>_state.SetLocation(25,x,z,7);
 public object SelfSnapshot()=>new{Ui=Snapshot(),X=_state.X,Z=_state.Z,PageH=TrackedScroll.GetHScrollBar().Page,ScrollValid=TrackedScroll.Valid,ScrollInTree=TrackedScroll.InTree};
}
