using Godot;
using System.Globalization;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
 private readonly WorldMapPlaceNotes _placeNotes=new();
 private readonly List<LineEdit> _placeNoteNameInputs=new();
 private bool PlaceNoteNameHasFocus()=>_placeNoteNameInputs.Any(c=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c)&&c.HasFocus());
 private void ClearPlaceNotes(){_placeNotes.Clear();_placeNoteNameInputs.Clear();}
 private void BuildPlaceNotes(VBoxContainer column,long generation,WorldMapCatalog catalog)
 {
  _placeNoteNameInputs.Clear();
  _placeNotes.Bind(catalog,_state.OwnerEpoch,_state.CurrentMapId);
  if(_placeNotes.Items.Count==0)return;
  long owner=_state.OwnerEpoch;uint currentMap=_state.CurrentMapId;
  var box=new VBoxContainer{Name="WorldMapWindowPlaceNotes"};column.AddChild(box);
  box.AddChild(Ui.Wrap("NEW 本窗口地点便签（最多 8 项，关闭清空；只读，不是持久收藏）",14,Ui.Muted));
  bool Live(Control c)=>Current(generation)&&ReferenceEquals(catalog,_state.Catalog)&&owner==_state.OwnerEpoch&&currentMap==_state.CurrentMapId&&GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
  var scroll=new ScrollContainer{CustomMinimumSize=new(0,96),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};box.AddChild(scroll);
  var list=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(list);
  foreach(var note in _placeNotes.Items)
  {
   var row=new HFlowContainer();list.AddChild(row);
   row.AddChild(Ui.Label($"{note.Name} · 图 {note.Map} · {note.X.ToString("R",CultureInfo.InvariantCulture)}, {note.Z.ToString("R",CultureInfo.InvariantCulture)}",14));
   var open=new Button{Text="查看地图并填草稿",FocusMode=FocusModeEnum.All};row.AddChild(open);
   open.Pressed+=()=>
   {
    if(!Live(open)||!_placeNotes.Contains(note)||!ExperimentalMapAllowed(note.Map)||catalog.Find(note.Map) is null)return;
    Select(note.Map);
    if(!IsOpen||!_detail||_state.SelectedMapId!=note.Map||!ReferenceEquals(catalog,_state.Catalog)||owner!=_state.OwnerEpoch||currentMap!=_state.CurrentMapId)return;
    // Text only: no marker, pan restoration, entity selection, request or automatic locate.
    _coordinateInspectDraft=new(catalog,note.Map,currentMap,owner){X=note.X.ToString("R",CultureInfo.InvariantCulture),Z=note.Z.ToString("R",CultureInfo.InvariantCulture)};
    BuildWindow();
   };
   var nameInput=new LineEdit{Name="WorldMapPlaceNoteRename_"+note.Id,Text=note.Name,MaxLength=24,CustomMinimumSize=new(160,0),TooltipText="NEW：只修改这项本窗口便签名称，不改变地图或坐标。"};row.AddChild(nameInput);_placeNoteNameInputs.Add(nameInput);
   var rename=new Button{Text="改名",FocusMode=FocusModeEnum.All};row.AddChild(rename);
   var renameHint=Ui.Wrap("",13,Ui.Muted);row.AddChild(renameHint);
   rename.Pressed+=()=>
   {
    if(!Live(rename)||!Live(nameInput)||!Live(renameHint)||!_placeNotes.Contains(note))return;
    if(!_placeNotes.TryRename(catalog,owner,currentMap,note,nameInput.Text,out string reason)){renameHint.Text=reason;return;}
    BuildWindow();
   };
   nameInput.FocusExited+=()=>QueuePendingResize(generation);
   var remove=new Button{Text="删除",FocusMode=FocusModeEnum.All};row.AddChild(remove);
   remove.Pressed+=()=>{if(Live(remove)&&_placeNotes.Contains(note)){_placeNotes.Remove(note);BuildWindow();}};
  }
 }
}
