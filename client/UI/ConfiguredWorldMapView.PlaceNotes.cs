using Godot;
using System.Globalization;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
 private readonly WorldMapPlaceNotes _placeNotes=new();
 private readonly Dictionary<long,string> _placeNoteRenameDrafts=new();
 private string _placeNoteFilterDraft="";
 private readonly List<LineEdit> _placeNoteNameInputs=new();
 private bool PlaceNoteNameHasFocus()=>_placeNoteNameInputs.Any(c=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c)&&c.HasFocus());
 private void ClearPlaceNotes(){_placeNoteRowsRefresh=null;_placeNoteWaypointAdd=null;_placeNotes.Clear();_placeNoteRenameDrafts.Clear();_placeNoteFilterDraft="";_placeNoteNameInputs.Clear();}
 private void BuildPlaceNoteRows(VBoxContainer column,long generation,WorldMapCatalog catalog,Action refreshRows)
 {
  _placeNoteNameInputs.Clear();
  _placeNotes.Bind(catalog,_state.OwnerEpoch,_state.CurrentMapId);
  foreach(long id in _placeNoteRenameDrafts.Keys.Where(id=>!_placeNotes.Items.Any(n=>n.Id==id)).ToArray())_placeNoteRenameDrafts.Remove(id);
  if(_placeNotes.Items.Count==0)return;
  long owner=_state.OwnerEpoch;uint currentMap=_state.CurrentMapId;
  var box=new VBoxContainer{Name="WorldMapWindowPlaceNotes"};column.AddChild(box);
  box.AddChild(Ui.Wrap("NEW 地点便签草稿（最多 8 项，关闭清空；仅显式本机保存可留存）",14,Ui.Muted));
  bool Live(Control c)=>Current(generation)&&ReferenceEquals(catalog,_state.Catalog)&&owner==_state.OwnerEpoch&&currentMap==_state.CurrentMapId&&GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
  if(!Live(box))return;
  var filterRow=new HBoxContainer();box.AddChild(filterRow);
  if(!Live(box)||!Live(filterRow))return;
  var filter=new LineEdit{Name="WorldMapPlaceNoteFilter",PlaceholderText="按便签名称筛选",Text=_placeNoteFilterDraft,MaxLength=24,SizeFlagsHorizontal=SizeFlags.ExpandFill,
   TooltipText="NEW：仅筛选本窗口便签名称；重建保留筛选，关闭或角色/当前地图变化后清空。不切图、更改坐标或保存。"};filterRow.AddChild(filter);
  if(!Live(filterRow)||!Live(filter))return;
  _placeNoteNameInputs.Add(filter);
  var clearFilter=new Button{Text="清空筛选",FocusMode=FocusModeEnum.All};filterRow.AddChild(clearFilter);
  if(!Live(filterRow)||!Live(filter)||!Live(clearFilter))return;
  var filterHint=Ui.Wrap("",13,Ui.Muted);box.AddChild(filterHint);
  if(!Live(filterHint)||!Live(filter))return;
  var noteSnapshot=_placeNotes.Items.ToArray();
  var filterRows=new List<(WorldMapPlaceNotes.Note Note,HFlowContainer Row)>();
  long filterRevision=0;
  var scroll=new ScrollContainer{CustomMinimumSize=new(0,96),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};box.AddChild(scroll);
  var list=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(list);
  foreach(var note in noteSnapshot)
  {
   var row=new HFlowContainer();list.AddChild(row);
   filterRows.Add((note,row));
   row.AddChild(Ui.Label($"{note.Name} · 图 {note.Map} · {note.X.ToString("R",CultureInfo.InvariantCulture)}, {note.Z.ToString("R",CultureInfo.InvariantCulture)}",14));
   var open=new Button{Text="查看地图并填草稿",FocusMode=FocusModeEnum.All,
    TooltipText="同一正在查看地图只填只读草稿，保留路点；跨图查看会重建窗口并清空本地路点。不自动定位或移动。"};row.AddChild(open);
   if(!Live(row)||!Live(open))return;
   var fillHint=Ui.Wrap("",13,Ui.Muted);row.AddChild(fillHint);
   if(!Live(row)||!Live(open)||!Live(fillHint))return;
   open.Pressed+=()=>
   {
    if(!Live(open)||!_placeNotes.Contains(note)||!ExperimentalMapAllowed(note.Map)||catalog.Find(note.Map) is null)return;
    if(_detail&&_state.SelectedMapId==note.Map)
    {
     bool filled=_coordinateInspectNoteFill?.Invoke(note)==true;
     if(Live(open)&&Live(fillHint)&&_placeNotes.Contains(note))
      fillHint.Text=filled?"已填入同图草稿，路点保留；尚未定位。":"当前只读输入不可用，未重建窗口；路点未因本操作清空。";
     return; // Never fall back to a destructive rebuild after a stale fill callback.
    }
    Select(note.Map);
    if(!IsOpen||!_detail||_state.SelectedMapId!=note.Map||!ReferenceEquals(catalog,_state.Catalog)||owner!=_state.OwnerEpoch||currentMap!=_state.CurrentMapId)return;
    // Text only: no marker, pan restoration, entity selection, request or automatic locate.
    _coordinateInspectDraft=new(catalog,note.Map,currentMap,owner){X=note.X.ToString("R",CultureInfo.InvariantCulture),Z=note.Z.ToString("R",CultureInfo.InvariantCulture)};
    BuildWindow();
   };

   var locateNote=new Button{Name="WorldMapPlaceNoteLocate_"+note.Id,Text="仅定位此便签",
    Disabled=!_detail||note.Map!=_state.SelectedMapId||_coordinateInspectNoteLocate is null,
    TooltipText="仅在正在查看的地图上定位便签标记；不切图、不改输入或路点、不移动角色。"};row.AddChild(locateNote);
   if(!Live(row)||!Live(locateNote))return;
   locateNote.Pressed+=()=>
   {
    bool CurrentNote()=>Live(row)&&Live(locateNote)&&Live(fillHint)&&!locateNote.Disabled&&
     ReferenceEquals(locateNote.GetParent(),row)&&_detail&&note.Map==_state.SelectedMapId&&_placeNotes.Contains(note);
    if(!CurrentNote())return;
    bool located=_coordinateInspectNoteLocate?.Invoke(note)==true;
    if(CurrentNote())fillHint.Text=located?"已仅定位此便签；未移动角色。":"当前只读定位不可用；未切图或发送操作。";
   };
   // NEW explicit same-map walk; reuse the existing synchronous coordinate dispatch.
   if(_detail&&note.Map==currentMap&&note.Map==_state.SelectedMapId&&ExperimentalMapAllowed(note.Map)&&
      PointWalkRequested is not null&&OriginalWorldMapLocalMap.Resolve(note.Map) is{} walkProjection&&
      double.IsFinite(note.X)&&double.IsFinite(note.Z)&&note.X>=walkProjection.MinX&&note.X<=walkProjection.MaxX&&
      note.Z>=walkProjection.MinZ&&note.Z<=walkProjection.MaxZ&&
      _state.X is double initialX&&_state.Z is double initialZ&&double.IsFinite(initialX)&&double.IsFinite(initialZ)&&
      initialX>=walkProjection.MinX&&initialX<=walkProjection.MaxX&&initialZ>=walkProjection.MinZ&&initialZ<=walkProjection.MaxZ)
   {
    var walkNote=new Button{Name="WorldMapPlaceNoteWalk_"+note.Id,Text="请求步行到便签",FocusMode=FocusModeEnum.All,
     TooltipText="NEW：显式请求向本图便签坐标步行；仍由现有入口和服务器核对。不会切图、传送、追踪或自动重试。"};row.AddChild(walkNote);
    bool CurrentWalk()=>Live(row)&&Live(walkNote)&&!walkNote.Disabled&&ReferenceEquals(walkNote.GetParent(),row)&&
     _detail&&note.Map==_state.CurrentMapId&&note.Map==_state.SelectedMapId&&_placeNotes.Contains(note)&&
     ExperimentalMapAllowed(note.Map)&&PointWalkRequested is not null&&
     _state.X is double px&&_state.Z is double pz&&double.IsFinite(px)&&double.IsFinite(pz)&&
     px>=walkProjection.MinX&&px<=walkProjection.MaxX&&pz>=walkProjection.MinZ&&pz<=walkProjection.MaxZ;
    long? walkArmed=null;
    walkNote.FocusExited+=()=>walkArmed=null;
    walkNote.ButtonDown+=()=>walkArmed=CurrentWalk()&&!_coordinateDoubleDown?_pointLocationGeneration:null;
    walkNote.Pressed+=()=>
    {
     long? activation=walkArmed;walkArmed=null;
     if(activation is null||activation!=_pointLocationGeneration||!CurrentWalk())return;
     var request=new WorldMapPointWalkSelection(note.Map,owner,note.X,note.Z);
     _dispatchingPoint=request;
     try{PointWalkRequested?.Invoke(request);}finally{_dispatchingPoint=null;}
    };
   }
   var addPoint=new Button{Name="WorldMapPlaceNoteWaypoint_"+note.Id,Text="加入本图路点",
    Disabled=!_detail||note.Map!=_state.CurrentMapId||note.Map!=_state.SelectedMapId,
    TooltipText="仅把此便签加入当前本地图参考路点（最多8点）；不切图、不改步行输入、不发送步行。"};
   if(!Live(row)||!Live(fillHint))return;
   row.AddChild(addPoint);
   if(!Live(row)||!Live(addPoint)||!ReferenceEquals(addPoint.GetParent(),row))return;
   addPoint.Pressed+=()=>
   {
    bool CurrentNote()=>Live(row)&&Live(addPoint)&&Live(fillHint)&&!addPoint.Disabled&&
     ReferenceEquals(addPoint.GetParent(),row)&&_detail&&note.Map==_state.CurrentMapId&&note.Map==_state.SelectedMapId&&_placeNotes.Contains(note);
    if(!CurrentNote())return;
    bool added=_placeNoteWaypointAdd?.Invoke(note)==true;
    if(CurrentNote())fillHint.Text=added?"已加入本地参考路点；未发送步行。":"当前路点不可用、已满或坐标超范围；未切图或发送步行。";
   };
   var distance=new Button{Name="WorldMapPlaceNoteDistance_"+note.Id,Text="查看距离",FocusMode=FocusModeEnum.All,
    TooltipText="仅比较本图便签与点击时玩家最后确认位置；不是寻路距离、可达或步行许可。"};
   if(!Live(row))return;
   row.AddChild(distance);
   if(!Live(row)||!Live(distance)||!ReferenceEquals(distance.GetParent(),row))return;
   var distanceHint=Ui.Wrap("",13,Ui.Muted);row.AddChild(distanceHint);
   if(!Live(row)||!Live(distance)||!Live(distanceHint)||!ReferenceEquals(distanceHint.GetParent(),row))return;
   distance.Pressed+=()=>
   {
    bool CurrentNote()=>Live(row)&&Live(distance)&&!distance.Disabled&&Live(distanceHint)&&
     ReferenceEquals(distance.GetParent(),row)&&ReferenceEquals(distanceHint.GetParent(),row)&&_placeNotes.Contains(note);
    if(!CurrentNote())return;
    if(note.Map!=_state.CurrentMapId)
    {distanceHint.Text="便签不在玩家当前地图；不比较跨图距离。";return;}
    if(_state.X is not double x||_state.Z is not double z||!double.IsFinite(x)||!double.IsFinite(z)||
     Math.Abs(x)>100000||Math.Abs(z)>100000||!double.IsFinite(note.X)||!double.IsFinite(note.Z)||Math.Abs(note.X)>100000||Math.Abs(note.Z)>100000)
    {distanceHint.Text="当前没有可比较的已确认位置。";return;}
    double dx=note.X-x,dz=note.Z-z,d=Math.Sqrt(dx*dx+dz*dz);
    if(!CurrentNote())return;
    distanceHint.Text="本次读取：平面直线距离 "+d.ToString("F1",CultureInfo.InvariantCulture)+
     "；ΔX "+dx.ToString("+0.0;-0.0;0.0",CultureInfo.InvariantCulture)+"，ΔZ "+dz.ToString("+0.0;-0.0;0.0",CultureInfo.InvariantCulture)+
     "（上次确认位置，非实时；非寻路距离，不代表可达）。移动后请再次点击。";
   };
   // HFlow keeps existing rename/delete controls at their natural size when wrapping.
   var copy=new Button{Name="WorldMapPlaceNoteCopy_"+note.Id,Text="复制便签",FocusMode=FocusModeEnum.All,
    TooltipText="仅点击时复制此便签名称、地图ID和X/Z；不切图、不读取剪贴板、不移动。"};row.AddChild(copy);
   if(!Live(row)||!Live(copy)||!ReferenceEquals(copy.GetParent(),row))return;
   var copyHint=Ui.Wrap("",13,Ui.Muted);row.AddChild(copyHint);
   if(!Live(row)||!Live(copy)||!Live(copyHint)||!ReferenceEquals(copyHint.GetParent(),row))return;
   copy.Pressed+=()=>
   {
    bool CurrentNote()=>Live(row)&&Live(copy)&&!copy.Disabled&&Live(copyHint)&&
     ReferenceEquals(copy.GetParent(),row)&&ReferenceEquals(copyHint.GetParent(),row)&&_placeNotes.Contains(note);
    if(!CurrentNote())return;
    if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))
    {copyHint.Text="当前显示环境不支持剪贴板；未复制。";return;}
    string text=note.Name+" · map:"+note.Map.ToString(CultureInfo.InvariantCulture)+
     " X:"+note.X.ToString("R",CultureInfo.InvariantCulture)+" Z:"+note.Z.ToString("R",CultureInfo.InvariantCulture);
    DisplayServer.ClipboardSet(text);
    if(CurrentNote())copyHint.Text="已请求复制此便签。";
   };
   var nameInput=new LineEdit{Name="WorldMapPlaceNoteRename_"+note.Id,Text=_placeNoteRenameDrafts.TryGetValue(note.Id,out var renameDraft)?renameDraft:note.Name,MaxLength=24,CustomMinimumSize=new(160,0),TooltipText="NEW：只修改这项本窗口便签名称，不改变地图或坐标。"};row.AddChild(nameInput);_placeNoteNameInputs.Add(nameInput);
   var rename=new Button{Text="改名",FocusMode=FocusModeEnum.All};row.AddChild(rename);
   var renameHint=Ui.Wrap("",13,Ui.Muted);row.AddChild(renameHint);
   nameInput.TextChanged+=text=>{if(Live(nameInput)&&_placeNotes.Contains(note)&&text.Length<=24)_placeNoteRenameDrafts[note.Id]=text;};
   void RenameNote()
   {
    if(!Live(rename)||!Live(nameInput)||!Live(renameHint)||!_placeNotes.Contains(note))return;
    if(!_placeNotes.TryRename(catalog,owner,currentMap,note,nameInput.Text,out string reason)){renameHint.Text=reason;return;}
    _placeNoteRenameDrafts.Remove(note.Id);
    refreshRows(); // Rebuild note rows only; preserve unrelated coordinates and local waypoints.
   }
   rename.Pressed+=RenameNote;
   nameInput.TextSubmitted+=_=>
   {
    if(!Live(rename)||!Live(nameInput)||!Live(renameHint)||!_placeNotes.Contains(note))return;
    nameInput.AcceptEvent();
    RenameNote();
   };
   nameInput.FocusExited+=()=>QueuePendingResize(generation);
   var remove=new Button{Text="删除",FocusMode=FocusModeEnum.All};row.AddChild(remove);
   remove.Pressed+=()=>{if(Live(remove)&&_placeNotes.Contains(note)){if(_placeNotes.Remove(note)){_placeNoteRenameDrafts.Remove(note.Id);refreshRows();}}};
  }
  bool CurrentFilter()=>Live(filter)&&Live(clearFilter)&&Live(filterRow)&&Live(filterHint)&&Live(list)&&
   ReferenceEquals(filter.GetParent(),filterRow)&&ReferenceEquals(clearFilter.GetParent(),filterRow)&&
   _placeNotes.Items.Count==noteSnapshot.Length&&noteSnapshot.All(n=>_placeNotes.Contains(n));
  bool OwnedRow(HFlowContainer row)=>GodotObject.IsInstanceValid(row)&&!row.IsQueuedForDeletion()&&row.IsInsideTree()&&ReferenceEquals(row.GetParent(),list);
  void ApplyFilter()
  {
   if(!CurrentFilter())return;
   long revision=++filterRevision;string text=filter.Text;
   if(text.Length>24)return;
   _placeNoteFilterDraft=text;string query=text.Trim();int shown=0;
   foreach(var entry in filterRows)
   {
    if(revision!=filterRevision||!CurrentFilter()||!OwnedRow(entry.Row))return;
    bool match=entry.Note.Name.Contains(query,StringComparison.OrdinalIgnoreCase);
    entry.Row.Visible=match;
    if(revision!=filterRevision||!CurrentFilter()||!OwnedRow(entry.Row))return;
    if(match)shown++;
   }
   filterHint.Text=shown==0?"没有匹配的便签；清空筛选可查看全部。":$"显示 {shown}/{noteSnapshot.Length} 项本窗口便签";
  }
  if(!CurrentFilter())return;
  filter.TextChanged+=_=>ApplyFilter();
  filter.FocusExited+=()=>QueuePendingResize(generation);
  clearFilter.Pressed+=()=>{if(CurrentFilter())filter.Text="";};
  ApplyFilter();
 }
}
