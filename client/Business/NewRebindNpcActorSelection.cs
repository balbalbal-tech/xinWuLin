using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Dedicated publisher display, not the ordinary world's roster or combat owner.
// Entry.Reference is an opaque selection capability; the root keeps the original
// negotiated row and rechecks it again inside the guide transition semaphore.
internal sealed partial class NewRebindNpcActorSelection:Node3D
{
 internal sealed record Entry(object Reference,uint EntityId,uint PrototypeId,uint ModelId,string Name,Vector3 SourcePosition,float Heading);
 readonly List<(Entry Row,ActorView Actor)> actors=new();
 Func<object,bool>? current;Func<object,CancellationToken,Task<bool>>? select;bool mounted,retired,selecting;CancellationTokenSource? selectionStop;
 internal bool IsPresentationAlive=>!retired&&IsInsideTree()&&!IsQueuedForDeletion();
 internal Exception? Failure{get;private set;}
 internal static string ModelPath(uint prototype,uint model)
 {
  string resource=(prototype,model) switch
  {
  (1067,4024)=>"npc_10019",
  (1068,4066)=>"npc_10036",
  (1069,4067)=>"npc_10037",
  _=>throw new InvalidDataException("queued_npc_model_binding")
  };
  if(NewConfiguredPresentationPolicy.KnownResource(prototype,model)!=resource)throw new InvalidDataException("queued_npc_source_model_mismatch");
  return "res://assets/characters/"+resource+".gltf";
 }
 internal void Mount(IReadOnlyList<Entry> entries,Func<object,bool> ownerCurrent,Func<object,Task<bool>> onSelect,SourceModelLoader? loader=null)
 {ArgumentNullException.ThrowIfNull(onSelect);Mount(entries,ownerCurrent,(row,_)=>onSelect(row),loader);}
 internal void Mount(IReadOnlyList<Entry> entries,Func<object,bool> ownerCurrent,Func<object,CancellationToken,Task<bool>> onSelect,SourceModelLoader? loader=null)
 {
  if(mounted||retired||!IsInsideTree()||IsQueuedForDeletion())throw new InvalidOperationException("queued_npc_display_mount");
  ArgumentNullException.ThrowIfNull(entries);ArgumentNullException.ThrowIfNull(ownerCurrent);ArgumentNullException.ThrowIfNull(onSelect);
  if(entries.Count is <1 or >3)throw new InvalidDataException("queued_npc_display_count");
  var refs=new HashSet<object>(ReferenceEqualityComparer.Instance);var ids=new HashSet<uint>();
  foreach(var row in entries)
  {
   if(row is null||row.Reference is null||row.EntityId==0||!refs.Add(row.Reference)||!ids.Add(row.EntityId)||!row.SourcePosition.IsFinite()||!float.IsFinite(row.Heading)||!ownerCurrent(row.Reference))throw new InvalidDataException("queued_npc_display_scope");
   _=ModelPath(row.PrototypeId,row.ModelId);
  }
  mounted=true;current=ownerCurrent;select=onSelect;
  try
  {
   foreach(var row in entries)
   {
    if(!ownerCurrent(row.Reference))throw new InvalidOperationException("queued_npc_display_expired");
    var actor=new ActorView();AddChild(actor);actors.Add((row,actor));
    actor.Initialize(row.EntityId,row.Name,ModelPath(row.PrototypeId,row.ModelId),Colors.White,true,loader);
    actor.UpdateState(new(row.SourcePosition.X,row.SourcePosition.Y,-row.SourcePosition.Z),false,false,true);
    actor.SetSourceHeading(row.Heading);
    if(!ownerCurrent(row.Reference))throw new InvalidOperationException("queued_npc_display_expired");
   }
  }
  catch{Retire();throw;}
 }
 internal bool TryPick(Camera3D camera,Vector2 screen,out object? reference)
 {
  reference=null;
  if(retired||!mounted||selecting||!IsInsideTree()||IsQueuedForDeletion()||!IsVisibleInTree()||!screen.IsFinite()||!GodotObject.IsInstanceValid(camera)||!camera.IsInsideTree()||camera.IsQueuedForDeletion()||camera.GetViewport()!=GetViewport()||!GetViewport().GetVisibleRect().HasPoint(screen))return false;
  float nearest=float.MaxValue;var origin=camera.ProjectRayOrigin(screen);var direction=camera.ProjectRayNormal(screen);
  foreach(var (row,actor) in actors)
  {
   if(!current!(row.Reference)||!GodotObject.IsInstanceValid(actor)||actor.IsQueuedForDeletion()||!actor.IsVisibleInTree()||actor.Dead||camera.IsPositionBehind(actor.GlobalPosition))continue;
   if(actor.TrySourceMeshHit(origin,direction,nearest,out float hit)&&hit<nearest){nearest=hit;reference=row.Reference;}
  }
  return reference is not null&&current!(reference);
 }
 internal async Task<bool> SelectAtAsync(Camera3D camera,Vector2 screen)
 {
  if(!TryPick(camera,screen,out var reference))return false;
  selecting=true;using var intent=new CancellationTokenSource();selectionStop=intent;
  try{if(retired||!current!(reference!))return false;bool opened=await select!(reference!,intent.Token);return opened&&!intent.IsCancellationRequested&&!retired&&current!(reference!);}
  finally{if(ReferenceEquals(selectionStop,intent))selectionStop=null;selecting=false;}
 }
 public override async void _UnhandledInput(InputEvent input)
 {
  if(input is InputEventMouseButton{ButtonIndex:MouseButton.Right,Pressed:true}&&selecting){CancelSelection();GetViewport().SetInputAsHandled();return;}
  if(input is not InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true} mouse)return;
  try
  {
   var camera=GetViewport().GetCamera3D();
   if(camera is null||!TryPick(camera,mouse.Position,out _))return;
   GetViewport().SetInputAsHandled();await SelectAtAsync(camera,mouse.Position);
  }
  catch(Exception error){Failure=error;Retire();}
 }
 // Intent cancellation only: the coordinator settles a sent durable command
 // before stopping its still-current path. Never cancels the socket/receiver.
 internal void CancelSelection()=>selectionStop?.Cancel();
 internal void Retire()
 {
  if(retired)return;retired=true;CancelSelection();Visible=false;current=null;select=null;
  foreach(var (_,actor) in actors)if(GodotObject.IsInstanceValid(actor)){actor.Hide();actor.GetParent()?.RemoveChild(actor);actor.QueueFree();}
  actors.Clear();
 }
 public override void _ExitTree()=>Retire();
}
