using Godot;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Godot
{
 internal class Node
 {
  readonly List<Node> children=[];Node? parent;
  internal string Name="";internal bool Freed;internal bool Attached=true;
  internal void AddChild(Node n){children.Add(n);n.parent=this;}
  internal void RemoveChild(Node n){children.Remove(n);n.parent=null;}
  internal Node? GetParent()=>parent;internal IEnumerable<Node> GetChildren()=>children;
  internal void QueueFree(){Freed=true;Attached=false;}
  internal bool IsInsideTree()=>Attached;internal SceneTree GetTree()=>new();
  internal Func<Task>? FrameWait;
  internal Task ToSignal(SceneTree tree,string signal)=>FrameWait?.Invoke()??Task.CompletedTask;
  public virtual void _ExitTree(){}
 }
 internal class Node3D:Node {internal bool Visible=true;}
 internal sealed class MeshInstance3D:Node3D;
 internal static class GodotObject{internal static bool IsInstanceValid(Node n)=>!n.Freed;}
 internal readonly record struct Vector3(float X,float Y,float Z);
 internal readonly record struct Color(string Value);
 internal sealed class Environment{internal enum BGMode{Color} internal enum AmbientSource{Color} internal BGMode BackgroundMode;internal Color BackgroundColor;internal AmbientSource AmbientLightSource;internal Color AmbientLightColor;internal float AmbientLightEnergy;}
 internal sealed class WorldEnvironment:Node3D {internal Environment? Environment;}
 internal sealed class Camera3D:Node3D{internal enum ProjectionType{Orthogonal} internal ProjectionType Projection;internal float Size,Near,Far;internal Vector3 RotationDegrees,Position;internal bool Current;}
 internal static class Colors{internal static Color White=>new("white");}
 internal sealed class SceneTree{internal static class SignalName{internal const string ProcessFrame="frame";}}
 internal static class GD{internal static void Print(string message){}}
 internal static class ProjectSettings{internal static string GlobalizePath(string path)=>path;}
}
namespace Jianxia2.Client.Business
{
 internal sealed record MobileBootstrapViewBinding(Guid FacadeId,long ConnectionGeneration,long ScopeEpoch,ObjGuid HeroGuid,InstGuid InstanceGuid,long ViewEpoch);
 internal sealed class MapLoader:Node3D{internal int MapId=>10025;internal int BatchCount=>1;internal void LoadMap(string path){} internal Vector3 RenderActorPosition(Vec3 v)=>new(v.X,v.Y,v.Z);}
 internal sealed class ActorView:Node3D;
 internal static class MobileBootstrapAssets{internal static string VerifyGeometry(string project,CancellationToken ct)=>"synthetic_verified_map";}
 internal static class SourceRenderOrder{internal static void Forget(MeshInstance3D mesh){}}
 internal sealed class InvalidationBoundary{internal void Invalidate(string value){} internal void StopNpcInteraction(){}}
 // Engine boundaries are deliberately inert. Load/clear/failure/finally decision
 // methods are generated verbatim, and use real CTS/semaphore/async scheduling.
 internal partial class AdventureView:Node3D
 {
  private object? _binding=null,_latest=null,_world=null,_self=null;
  private bool _exiting,_mobileMode,_mobileGeometryReady,_mobileNpcSeen;
  private long _epoch;private CancellationTokenSource? _loading;
  private readonly SemaphoreSlim _serial=new(1,1);private int _activeLoads;
  private Node3D? _held;private MapLoader? _map;private Camera3D? _camera;private ActorView? _player;
  private MobileMotionPresentation? _mobileMotion;
  private MobileMapPresentation? _mobileMap;private MobileBootstrapSnapshot? _mobileSnapshot;private MobileBootstrapViewBinding? _mobileBinding;
  private readonly Dictionary<ObjGuid,ActorView> _mobileActors=[];
  private readonly Dictionary<ObjGuid,object> _mobileActorCreations=[];
  private readonly Dictionary<ObjGuid,MobileActorLoad> _mobileActorLoads=[];
  private sealed record MobileActorLoad(CancellationTokenSource Cancellation,object Projection);
  private readonly Dictionary<uint,object> _others=[];private readonly Dictionary<string,object> _npcs=[];
  private readonly InvalidationBoundary? _npcAudio=null,_pathMovement=null;
  private object? _pathPresentationBinding=null,_pathResetCursor=null,_pathFatalPose=null;
  internal event Action<string,string>? Changed;
  internal event Action<MobileBootstrapViewBinding>? MobileGeometryLoaded;
  internal Func<CancellationToken,Task>? BeforeBuild{get;set;}
  internal Func<CancellationToken,Task>? BeforePublish{get;set;}
  internal string Phase{get;private set;}="hidden";
  internal int CreatedScenes{get;private set;}internal int ReleasedScenes{get;private set;}
  internal bool GeometryReady=>_mobileMode&&_mobileGeometryReady&&!_exiting&&Phase=="ready"&&_held is{Visible:true}&&_map is not null&&_camera is not null;
  internal int ActiveLoads=>_activeLoads;internal long Scope=>_mobileBinding?.ScopeEpoch??-1;
  internal CancellationToken? LoadingToken=>_loading?.Token;
  internal int PendingCount=>_mobileActorLoads.Count;internal bool PlayerAbsent=>_player is null;
  internal int Reconciles;
  private void ReconcileMobileActors(){Reconciles++;}
  internal void FailCurrent()=>FailMobilePresentation(_mobileBinding!,"test_current_asset_failure",new IOException("fixture"));
  internal object SeedPending(ObjGuid guid,object projection){var pending=new MobileActorLoad(new(),projection);_mobileActorLoads.Add(guid,pending);_activeLoads++;return pending;}
  internal CancellationToken PendingToken(object p)=>((MobileActorLoad)p).Cancellation.Token;
  internal void FinishPending(ObjGuid guid,object p)=>FinishActorForTest(null,false,guid,(MobileActorLoad)p);
  internal void ReplacePending(ObjGuid guid,object p){_mobileActorLoads[guid]=(MobileActorLoad)p;}
  private void ClearCombatTestEquipment(){}private void ClearCombatTestVisual(){}private void ClearCombatTestActors(){}
  private void ClearStaticTransfers(){}private void DetachPathMovement(){}private void ClearPathAuthorityRecovery(){}
  private void ClearActiveSkill(){}private void ClearStarterTraining(){}private void ClearNoviceHunting(){}
  // Read boundary-only fields so warnings-as-errors does not weaken compilation.
  internal bool BoundaryFieldsEmpty=>_binding is null&&_latest is null&&_world is null&&_self is null&&_mobileMotion is null&&!_mobileNpcSeen&&_pathPresentationBinding is null&&_pathResetCursor is null&&_pathFatalPose is null;
 }
}
namespace Jianxia2.Client.Networking.MobileBootstrap
{
 internal sealed record MobileMotionPresentation(Vector3f Position,Vector3f Direction,bool Moving);
}
