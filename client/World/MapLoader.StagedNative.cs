using Godot;
using System.Text.Json;
namespace Jianxia2.Client.World;
public partial class MapLoader
{
 private bool _stagedResourceOwnership;
 private readonly List<Texture2D> _stagedOwnedTextures=new();
 private sealed record StagedOrder(MeshInstance3D Mesh,int Layer,int Order,int Queue,float Z,Node3D? Feet,bool Bounds);
 private readonly List<StagedOrder> _stagedOrder=new();
 private bool _stagedOrderActive;
 private void TrackNativeRenderer(bool staged,MeshInstance3D mesh,int layer,int order,int queue,float z,Node3D? feet,bool bounds)
 {
  if(staged)_stagedOrder.Add(new(mesh,layer,order,queue,z,feet,bounds));
  else SourceRenderOrder.Track(mesh,layer,order,queue,z,feet,bounds);
 }
 internal void ActivateStagedRenderOrder()
 {
  if(_stagedOrderActive||!IsInsideTree())throw new InvalidOperationException("staged_render_order_not_ready");
  // Set first so partial registration is also retired on any subsequent failure.
  _stagedOrderActive=true;
  foreach(var item in _stagedOrder)SourceRenderOrder.Track(item.Mesh,item.Layer,item.Order,item.Queue,item.Z,item.Feet,item.Bounds);
 }
 private void ForgetStagedRenderOrder()
 {
  if(_stagedOrderActive)foreach(var item in _stagedOrder)if(GodotObject.IsInstanceValid(item.Mesh))SourceRenderOrder.Forget(item.Mesh);
  _stagedOrderActive=false;_stagedOrder.Clear();
 }
 internal static NewStagedNativeInstallation CreateStagedNative(NewPreparedNativeMap prepared,string path,string? expected)
 {
  if(System.Environment.CurrentManagedThreadId!=prepared.Input.MainThreadId||prepared.Input.MapPath!=path||prepared.Input.ExpectedNavigationIdentity!=expected)throw new InvalidDataException("staged_map_input_scope");
  return new(prepared);
 }
 internal sealed class NewStagedNativeInstallation:IDisposable
 {
  private readonly NewPreparedNativeMap prepared;
  private readonly Node3D root;
  internal MapLoader Loader{get;}
  private IEnumerator<int>? steps;
  private bool complete,transferred,disposed;
  internal NewStagedNativeInstallation(NewPreparedNativeMap input)
  {
   prepared=input;root=new Node3D{Name="StagedNativeWorld",Visible=false,ProcessMode=ProcessModeEnum.Disabled};
   Loader=new MapLoader();
   try
   {
    root.AddChild(Loader); // Detached: no scene-tree Ready/process or actor registration.
    steps=Loader.InstallPreparedNativeSteps(input.Map,input.Rendering,input.Cpu,input.Header,true,true).GetEnumerator();
   }
   catch{try{if(Loader.GetParent() is null)Loader.Free();}finally{root.Free();}throw;}
  }
  internal bool Step()
  {
   if(disposed||transferred||root.IsInsideTree()||System.Environment.CurrentManagedThreadId!=prepared.Input.MainThreadId)throw new InvalidOperationException("staged_map_step_scope");
   if(complete)return true;
   if(steps!.MoveNext())return false; // At most one texture/draw/collision item per pump.
   steps.Dispose();steps=null;complete=true;return true;
  }
  internal bool Matches(string path,string? expected)=>prepared.Input.MapPath==path&&prepared.Input.ExpectedNavigationIdentity==expected;
  internal Node3D TakeRoot()
  {
   if(disposed||transferred||!complete||root.IsInsideTree())throw new InvalidOperationException("staged_map_not_transferable");
   transferred=true;return root;
  }
  public void Dispose()
  {
   if(disposed)return;disposed=true;
   try{steps?.Dispose();steps=null;if(!transferred){try{Loader.UnloadMap();}finally{root.Free();}}}
   finally{prepared.Dispose();}
  }
 }
}
