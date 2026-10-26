global using System.Threading;
namespace Jianxia2.Shared {public readonly record struct Vec3(float X,float Y,float Z);public record NativeModelState{public uint ModelId;public string ResourceName="",ModelPath="";}}
namespace Jianxia2.Client.UI {public static class SourceFonts {public static Godot.Font Load(string p)=>null!;}}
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
