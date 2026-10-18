// Only engine/resource leaves are doubles. RemoteCombatUnityVisuals is production.
namespace Godot
{
    public class Node
    {
        private Node? _parent;
        public Node? GetParent()=>_parent;
        public void AddChild(Node child)=>child._parent=this;
        public virtual void _ExitTree() { }
    }
}
namespace Jianxia2.Client.SkillVisual
{
    public readonly record struct SkillVisualFence(uint CharacterId, long SelectionEpoch, long LifecycleRevision);
    public enum LuohanImpactPlacement { Humanoid }
    public enum JiayeImpactPlacement { Humanoid }
    public class VisualDouble : Godot.Node
    {
        public bool ApplyWorldOrderCompatibility {get;set;}
        public int Chants,Hits,Cancelled,Retired;
        public int ActiveCount {get;set;}
        public bool Invalidated;
        public string Diagnostic=>"test resource";
        public bool Activate(SkillVisualFence f)=>true;
        public bool PlayChant(SkillVisualFence f,long c,long s,Jianxia2.Client.World.ActorView a){Chants++;ActiveCount++;return true;}
        public bool PlayImpact(SkillVisualFence f,long c,long s,Jianxia2.Client.World.ActorView a,Jianxia2.Client.World.ActorView b){Hits++;ActiveCount+=2;return true;}
        public void RetireChant(long c){Retired++;ActiveCount--;}
        public void CancelCast(long c){Cancelled++;ActiveCount=0;}
        public void Invalidate(){Invalidated=true;ActiveCount=0;}
    }
    public sealed class LuohanUnityVisuals : VisualDouble
    {public const int MaximumActiveVisuals=32; public static LuohanUnityVisuals? Last; public LuohanUnityVisuals(){Last=this;}public LuohanImpactPlacement ImpactPlacement {get;set;}}
    public sealed class JiayeUnityVisuals : VisualDouble
    {public static JiayeUnityVisuals? Last; public JiayeUnityVisuals(){Last=this;}public JiayeImpactPlacement ImpactPlacement {get;set;}}
}
