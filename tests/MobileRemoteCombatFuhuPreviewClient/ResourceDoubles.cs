// Engine/resource leaves only. Both renderer lifecycle implementations, their
// dispatcher and the extracted production197 branch execute without replacement.
namespace Godot
{
    public class Node
    {
        private Node? _parent; private bool _queued;
        public List<Node> Children {get;}=[];
        public bool Inside=true;
        public event Action? TreeExiting;
        public int ProcessPriority {get;set;}
        public Node? GetParent()=>_parent;
        public void AddChild(Node child){child._parent=this;Children.Add(child);}
        public void QueueFree()=>_queued=true;
        public bool IsQueuedForDeletion()=>_queued;
        public bool IsInsideTree()=>Inside;
        public bool IsVisibleInTree()=>Inside;
        public void ExitNow(){TreeExiting?.Invoke();Inside=false;}
        public virtual void _Ready(){}
        public virtual void _Process(double delta){}
        public virtual void _ExitTree(){}
    }
    public static class GodotObject {public static bool IsInstanceValid(object? o)=>o is not null;}
    public static class Mathf {public static float RadToDeg(float v)=>v*180f/MathF.PI;public static float Atan2(float y,float x)=>MathF.Atan2(y,x);}
    public static class ProjectSettings {public static string GlobalizePath(string p)=>p;}
    public sealed class AudioStreamOggVorbis {public static AudioStreamOggVorbis? LoadFromBuffer(byte[] b)=>new();}
    public sealed class AudioStreamPlayer : Node
    {
        public object? Stream {get;set;} public string Bus {get;set;}="";
        public bool Playing,Stopped;
        public event Action? Finished;
        public void Play()=>Playing=true;
        public void Stop(){Stopped=true;Playing=false;}
        public void FinishNow(){Playing=false;Finished?.Invoke();}
    }
}
namespace Jianxia2.Client.World
{
    public sealed class ActorView : Godot.Node {public uint EntityId {get;init;} public bool Dead {get;set;} public bool TryReserveFuhuAnimationOwner(out long lease){lease=1;return true;} public string ModelPath {get;init;}="humanoid";}
    public static class AssetFile {public static byte[] Read(string r,string p,CancellationToken c,int max)=>[];}
}
namespace Jianxia2.Client.Business {public static class NoviceHuntingAssets {public const string Model="rabbit";}}
namespace Jianxia2.Client.SkillVisual
{
    public sealed class LuohanSourceData {public static LuohanSourceData Load()=>new();}
    public sealed class JiayeSourceData {public static JiayeSourceData Load()=>new();public static byte[] ReadVerified(string n,string h,int max)=>[];}
    public static class JiayeSourceHashes {public const string HitSound="resource-double";}
    public enum LuohanImpactPlacement {Raw,Humanoid}
    public sealed record JiayeImpactPlacement(string Id) {public static readonly JiayeImpactPlacement Raw=new("raw"),Humanoid=new("humanoid");public static JiayeImpactPlacement ForRabbit()=>new("rabbit");}
    public static class JiayePlacementExtensions { }
    public class TrackedNode : Godot.Node
    {
        public bool AutomaticAdvance {get;set;}
        public bool Finished {get;private set;}
        public bool Stopped {get;private set;}
        public void Advance(double delta){}
        public void Stop(){Stopped=true;Finished=true;QueueFree();}
        public void FinishNow(){Finished=true;QueueFree();}
    }
    public sealed class LuohanSourceAnimation : TrackedNode {public bool Initialize(Jianxia2.Client.World.ActorView a,LuohanSourceData d)=>true;}
    public sealed class JiayeSourceAnimation : TrackedNode {public bool Initialize(Jianxia2.Client.World.ActorView a,JiayeSourceData d)=>true;}
    public sealed class LuohanMeshImpact : TrackedNode
    {public LuohanImpactPlacement Placement {get;set;}public void Initialize(LuohanSourceData d,Jianxia2.Client.World.ActorView a,bool order){}}
    public sealed class JiayeMeshImpact : TrackedNode
    {public JiayeImpactPlacement Placement {get;set;}=JiayeImpactPlacement.Raw;public void Initialize(JiayeSourceData d,Jianxia2.Client.World.ActorView a,bool order){}}
}

namespace Jianxia2.Client.SkillVisual
{internal static class HumanoidImpactTargets {internal const string Model="res://assets/characters/monster_10019.gltf";}}
namespace Jianxia2.Client.SkillVisual.Fuhu
{
    public sealed class FuhuSourceData
    {public const string HitDiagnostic="resource-double-no-particle",DamageSoundHash="resource-double";public static FuhuSourceData Load()=>new();public static byte[] ReadVerified(string name,string hash,int maximum)=>[];}
    public sealed class FuhuSourceAnimation : Jianxia2.Client.SkillVisual.TrackedNode
    {public bool Initialize(Jianxia2.Client.World.ActorView actor,FuhuSourceData data,long lease)=>true;}
}
