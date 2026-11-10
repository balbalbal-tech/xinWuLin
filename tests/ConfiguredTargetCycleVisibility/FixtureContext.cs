using Godot;
namespace Jianxia2.Client.World
{
 // Real engine nodes and the complete existing mesh-picking partials; fixture-only registration/state.
 public partial class ActorView:Node3D
 {
  private readonly Dictionary<ulong,MeshInstance3D> _sourceMeshes=new();
  public bool Dead;public string ModelPath="fixture";
  public bool HasConfiguredRetainedBody()=>throw new NotSupportedException("production admission not exercised");
  public bool ApplyNewConfiguredCombatHealth(long g,long r,int h,int m)=>throw new NotSupportedException("production health owner not exercised");
  public MeshInstance3D AddFixtureMesh(Vector3 at)
  {var mesh=new MeshInstance3D{Mesh=new BoxMesh{Size=Vector3.One},Position=at};AddChild(mesh);_sourceMeshes.Add(mesh.GetInstanceId(),mesh);return mesh;}
 }
}
namespace Jianxia2.Shared.ConfiguredWorld
{
 public sealed record NewConfiguredAll31HealthRow(uint EntityId,long Generation,long TargetRevision,int Hp,int MaxHp);
}
namespace Jianxia2.Client.Business.ConfiguredWorld
{
 using Jianxia2.Client.World;
 internal sealed record FixtureRow(uint EntityId,uint SourceId,uint PrototypeId,uint ModelId,uint ClientMapId,string Role,long Generation,bool Alive,bool CombatEnabled);
 public sealed record FixtureSource(uint EntityId,uint SpawnId,uint PrototypeId,uint ModelId);
 internal sealed record FixtureMesh(bool IsFallback,string ModelPath);
 public sealed class NewAll31ClientMapRegistry
 {public uint MapId=1;public Dictionary<uint,FixtureSource> Candidates=new(),ReadOnly=new();public string ReadOnlyReason(uint id)=>"fixture readonly";}
 internal static class NewConfiguredPresentationPolicy
 {
  public const string WulaiModelPath="unused",StaticWoodstakeModelPath="unused";
  public static bool IsConfiguredRetainedBody(FixtureRow row)=>throw new NotSupportedException("admission not exercised");
  public static bool IsConfiguredStaticWoodstake(FixtureRow row)=>throw new NotSupportedException("admission not exercised");
 }
 public partial class NewConfiguredWorldPresentation:Node3D
 {
  private readonly Dictionary<uint,(FixtureRow Row,ActorView Actor,FixtureMesh Mesh)> _actors=new();
  public long Epoch=>1;internal bool FixtureOwnerCurrent=true;public bool Current=>FixtureOwnerCurrent&&IsInsideTree()&&!IsQueuedForDeletion();
  internal ActorView Seed(uint id,Vector3 at,bool candidate=true)
  {all31Registry??=new();var source=new FixtureSource(id,id,id,id);if(candidate)all31Registry.Candidates.Add(id,source);else all31Registry.ReadOnly.Add(id,source);var actor=new ActorView{Position=at};AddChild(actor);actor.AddFixtureMesh(Vector3.Zero);_actors.Add(id,(new(id,id,id,id,1,"Monster",1,true,candidate),actor,new(false,"fixture")));return actor;}
 }
}
