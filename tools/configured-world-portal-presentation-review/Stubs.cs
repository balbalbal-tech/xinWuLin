global using System.Threading;
// Deliberate pure-.NET test doubles. No Godot binary/native calls, asset loader,
// rendering or listener. Production source files are compiled unchanged against
// this minimal scene graph to execute ownership/picking/identity branches.
namespace Godot {
 public class GodotObject {public bool Invalid; public static bool IsInstanceValid(GodotObject? n)=>n is not null&&!n.Invalid;}
 public class Node:GodotObject {
  public string Name{get;set;}=""; public bool Root,Queued; Node? parent; readonly List<Node> children=[];
  public virtual void _Process(double d){} public virtual void _ExitTree(){}
  public void AddChild(Node n){if(n.parent is not null)throw new Exception("already parented");children.Add(n);n.parent=this;}
  public void RemoveChild(Node n){if(children.Remove(n)){n._ExitTree();n.parent=null;}}
  public Node? GetParent()=>parent;public Node[] GetChildren()=>children.ToArray();
  public void QueueFree()=>Queued=true;public bool IsQueuedForDeletion()=>Queued;
  public bool IsInsideTree()=>Root||parent?.IsInsideTree()==true;
  public void Reparent(Node n,bool keep=true){parent?.RemoveChild(this);n.AddChild(this);}
  public void AddToGroup(string n){} public Viewport GetViewport()=>new();
 }
 public class Node3D:Node {public bool Visible{get;set;}=true;public Vector3 Position{get;set;}public Vector3 Scale{get;set;}=new(1,1,1);public Vector3 GlobalPosition=>Position+(GetParent() is Node3D n?n.GlobalPosition:Vector3.Zero);public bool IsVisibleInTree()=>IsInsideTree()&&Visible&&(GetParent() is not Node3D n||n.IsVisibleInTree());}
 public readonly record struct Vector2(float X,float Y){public bool IsFinite()=>float.IsFinite(X)&&float.IsFinite(Y);public float DistanceSquaredTo(Vector2 a)=>(X-a.X)*(X-a.X)+(Y-a.Y)*(Y-a.Y); public static Vector2 operator-(Vector2 a,Vector2 b)=>new(a.X-b.X,a.Y-b.Y);public static Vector2 operator*(Vector2 a,float n)=>new(a.X*n,a.Y*n);}
 public readonly record struct Vector3(float X,float Y,float Z){public static Vector3 Zero=>new(0,0,0);public bool IsFinite()=>float.IsFinite(X)&&float.IsFinite(Y)&&float.IsFinite(Z);public static Vector3 operator+(Vector3 a,Vector3 b)=>new(a.X+b.X,a.Y+b.Y,a.Z+b.Z);}
 public readonly record struct Rect2(Vector2 Position,Vector2 Size){public bool HasPoint(Vector2 p)=>p.X>=Position.X&&p.Y>=Position.Y&&p.X<Position.X+Size.X&&p.Y<Position.Y+Size.Y;}
 public class Viewport {public Rect2 GetVisibleRect()=>new(new(0,0),new(1600,900));}
 public class Camera3D:Node3D {public bool Behind; public Vector2 UnprojectPosition(Vector3 p)=>new(800+p.X*128.57143f,450+p.Z*128.57143f);public bool IsPositionBehind(Vector3 p)=>Behind;public Vector3 ProjectRayOrigin(Vector2 p)=>new(p.X,0,p.Y);public Vector3 ProjectRayNormal(Vector2 p)=>new(0,-1,0);}
 public class Font{} public class Material{} public class TorusMesh {public float InnerRadius,OuterRadius;public int Rings,RingSegments;}
 public class GeometryInstance3D:Node3D {public enum ShadowCastingSetting{Off}public ShadowCastingSetting CastShadow;}
 public class MeshInstance3D:GeometryInstance3D {public TorusMesh? Mesh;public Material? MaterialOverride;}
 public class BaseMaterial3D:Material {public enum ShadingModeEnum{Unshaded}public enum TransparencyEnum{Alpha}public enum BillboardModeEnum{Enabled}}
 public class StandardMaterial3D:BaseMaterial3D {public Color AlbedoColor;public ShadingModeEnum ShadingMode;public TransparencyEnum Transparency;public bool NoDepthTest;}
 public struct Color {public float A;public string Value;public Color(string v){Value=v;A=1;}}
 public class Label3D:Node3D {public string Text="";public Font? Font;public int FontSize,RenderPriority,OutlineRenderPriority,OutlineSize;public float PixelSize;public BaseMaterial3D.BillboardModeEnum Billboard;public bool NoDepthTest;public Color Modulate;}
 public static class ProjectSettings {public static string GlobalizePath(string p)=>"/test";}
}
namespace Jianxia2.Shared {public readonly record struct Vec3(float X,float Y,float Z);public record NativeModelState{public uint ModelId;public string ResourceName="",ModelPath="";}}
namespace Jianxia2.Client.UI {public static class SourceFonts {public static Godot.Font Load(string p)=>new();}}
namespace Jianxia2.Client.World {
 public class MapLoader:Godot.Node3D {public Godot.Vector3 RenderActorPosition(Jianxia2.Shared.Vec3 p)=>new(p.X,p.Y,-p.Z);}
 public class ActorView:Godot.Node3D {public uint EntityId;public string ModelPath="";public string Title="";public bool Dead;public float Heading;public static HashSet<string> FailPaths=[];public static bool MeshHit;public static int MeshChecks;
  public void Initialize(uint id,string title,string path,Godot.Color color,bool nativePresentation=false){if(FailPaths.Contains(path))throw new InvalidDataException("test_missing");EntityId=id;Title=title;ModelPath=path;}
  public void SetSourceProps(Jianxia2.Shared.NativeModelState? a,Jianxia2.Shared.NativeModelState? b){}
  public void SetSourceHeading(float h)=>Heading=h;public void UpdateState(Godot.Vector3 p,bool move,bool dead,bool snap=false){Position=p;Dead=dead;}
  internal bool TrySourceMeshHit(Godot.Vector3 a,Godot.Vector3 b,float max,out float distance){MeshChecks++;distance=9;return MeshHit;}
 }
 public static class ActorOverheadHealthBar {public const float SourcePixelSize=.007f;public static Godot.Vector3 NameAnchor=>new(0,.08f,-1.19f);}
}
namespace Jianxia2.Client.Networking.OrdinaryObjects {
 public record OrdinaryNpcProp(uint ModelId,string ResourceName,string ModelPath);
 public record OrdinaryNpcPresentation(int Asset,uint PrototypeId,uint ModelId,string ModelPath,OrdinaryNpcProp? RightProp=null);
 public static class OrdinaryNpcPresentations {public static OrdinaryNpcPresentation? Find(uint p,uint m){var r=Jianxia2.Client.Business.ConfiguredWorld.NewConfiguredPresentationPolicy.KnownResource(p,m);return r is null?null:new((int)p,p,m,"res://assets/characters/"+r+".gltf");}}
}
namespace Jianxia2.Client.Business {
 internal static class MobileBootstrapAssets {
  internal sealed record ModelClosure(string Path);
  internal static IReadOnlyList<ModelClosure> VerifyActor(string p,bool hero,CancellationToken t,bool combatHumanoid=false)=>[new("res://assets/characters/monster_10019.gltf")];
  internal static IReadOnlyList<ModelClosure> VerifyOrdinaryCreature(string p,int a,CancellationToken t)=>[new("verified")];
  internal static void VerifyLoaded(Jianxia2.Client.World.ActorView a,IReadOnlyList<ModelClosure> c){}
 }
}
