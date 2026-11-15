using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
 private Action? _placeNoteRowsRefresh;
 private WorldMapNoteOwner? _persistentNoteOwner;
 private long _persistentNoteOwnerGeneration;
 private WorldMapNoteStore? _persistentNoteStore;
 // Only the verified ordinary-lobby join calls this. Anonymous/ordinary bridge stays temporary.
 public void BindPersistentNoteOwner(WorldMapNoteOwner? owner)
 {
  if(_persistentNoteOwner==owner)return;
  _persistentNoteOwner=owner;++_persistentNoteOwnerGeneration;
  ClearPlaceNotes();
 }
 private void BuildPlaceNotes(VBoxContainer column,long generation,WorldMapCatalog catalog)
 {
  if(!Current(generation))return;
  _placeNoteRowsRefresh=null;
  _placeNotes.Bind(catalog,_state.OwnerEpoch,_state.CurrentMapId);
  var identity=_persistentNoteOwner;long identityGeneration=_persistentNoteOwnerGeneration;
  long owner=_state.OwnerEpoch;uint map=_state.CurrentMapId;
  bool Scope()=>Current(generation)&&ReferenceEquals(catalog,_state.Catalog)&&owner==_state.OwnerEpoch&&map==_state.CurrentMapId&&
   identityGeneration==_persistentNoteOwnerGeneration&&ReferenceEquals(identity,_persistentNoteOwner)&&
   GodotObject.IsInstanceValid(column)&&!column.IsQueuedForDeletion()&&column.IsInsideTree()&&IsAncestorOf(column);
  bool Allowed(uint id,double x,double z)=>id==map&&catalog.Find(id)is not null&&ExperimentalMapAllowed(id)&&
   OriginalWorldMapLocalMap.Resolve(id)is{} bounds&&x>=bounds.MinX&&x<=bounds.MaxX&&z>=bounds.MinZ&&z<=bounds.MaxZ;
  VBoxContainer? rows=null;
  void RefreshRows()
  {
   if(!Scope())return;
   var old=rows;rows=null;
   if(old is not null&&GodotObject.IsInstanceValid(old))
   {
    if(ReferenceEquals(old.GetParent(),column))column.RemoveChild(old);
    if(GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();
    if(!Scope())return;
   }
   var next=new VBoxContainer();column.AddChild(next);
   if(!Scope()||!GodotObject.IsInstanceValid(next)||next.IsQueuedForDeletion()||!ReferenceEquals(next.GetParent(),column))return;
   rows=next;BuildPlaceNoteRows(next,generation,catalog,RefreshRows);
  }
  if(identity is not null&&WorldMapNoteDocumentCodec.FileName(identity,map)is not null)
  {
   var actions=new HFlowContainer();column.AddChild(actions);
   if(!Scope())return;
   var save=new Button{Text="保存所在地图便签（本机）",TooltipText="NEW：只保存玩家所在地图便签，其他图草稿不保存。同一角色完整存档的备份/克隆共用本机便签；不保存路点、步行或权限。"};
   var load=new Button{Text="载入所在地图便签（替换）",TooltipText="显式读取并替换玩家所在地图便签；其他图便签保留，总计最多8条。坏文件不自动覆盖。"};
   var hint=Ui.Wrap($"NEW 所在地图 {map}：仅保存/载入此图便签，其他图草稿不保存。独立新存档分隔，完整克隆共用。",13,Ui.Muted);
   actions.AddChild(save);if(!Scope())return;
   actions.AddChild(load);if(!Scope())return;
   column.AddChild(hint);if(!Scope())return;
   bool Live(Control c)=>Scope()&&GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
   bool busy=false;
   void Run(bool loading)
   {
    var sender=loading?load:save;
    if(busy||!Live(sender)||!Live(hint)||sender.Disabled)return;
    busy=true;
    try
    {
     // Globalize a fixed application path only on an explicit click. No owner text enters the path.
     var store=_persistentNoteStore??=new WorldMapNoteStore(ProjectSettings.GlobalizePath("user://new-map-notes-v1"));
     WorldMapNoteStore.Result result=loading?store.Load(identity,map,Allowed,Scope):
      store.Save(identity,map,_placeNotes.Items.Where(n=>n.Map==map).Select(n=>new WorldMapSavedNote(n.Name,n.X,n.Z)).ToArray(),Allowed,Scope);
     if(!Live(sender)||!Live(hint))return;
     string message=result.Status switch
     {
      WorldMapNoteStore.Outcome.Saved=>"已保存所在地图便签到本机；其他图草稿未保存。",
      WorldMapNoteStore.Outcome.Missing=>"本机尚无所在地图便签文件；当前草稿保留。",
      WorldMapNoteStore.Outcome.Changed=>"已有文件尚未载入或已改变；请先显式载入核对，未覆盖。",
      WorldMapNoteStore.Outcome.Invalid=>"便签内容或当前地图范围无效；文件和草稿均未替换。",
      WorldMapNoteStore.Outcome.Unknown=>"保存/读取结果未知；草稿保留。请显式载入核对，不自动重试。",
      _=>"当前角色或地图已改变，未应用旧结果。"
     };
     if(result.Status==WorldMapNoteStore.Outcome.Loaded&&result.Notes is{} notes)
     {
      if(!Scope())return;
      bool imported=_placeNotes.TryImport(catalog,owner,map,notes,Allowed);
      if(imported)RefreshRows();
      if(!Live(sender)||!Live(hint))return;
      message=imported?"已载入所在地图便签；路点与步行状态未改变。":"载入将超过8条或范围已改变；草稿未替换。";
     }
     hint.Text=message;
    }
    finally{busy=false;}
   }
   save.Pressed+=()=>Run(false);load.Pressed+=()=>Run(true);
  }
  if(!Scope())return;
  _placeNoteRowsRefresh=RefreshRows; // Bound even when there are no notes, for the first explicit Add.
  RefreshRows();
 }
}
