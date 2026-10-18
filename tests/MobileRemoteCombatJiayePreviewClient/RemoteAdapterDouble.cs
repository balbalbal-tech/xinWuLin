// The actual production adapter partial is linked. Only Godot object liveness /
// actor handles and the existing adapter shell are test doubles, not its gates.
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
namespace Godot
{
    public static class GodotObject { public static bool IsInstanceValid(object? value) => value is not null; }
    public static class Mathf
    { public static float RadToDeg(float value) => value * 180f / MathF.PI; public static float Atan2(float y,float x) => MathF.Atan2(y,x); }
}
namespace Jianxia2.Client.World
{
    public sealed class ActorView
    { public bool Dead { get; set; } public bool IsQueuedForDeletion()=>false; public bool IsVisibleInTree()=>true; }
}
namespace Jianxia2.Client.Business
{
    internal partial class OrdinaryObjectActorAdapter
    {
        private sealed record Shown(New_OrdinaryObject Entry,object Creation,OrdinaryAssetContract Asset,ActorView Actor);
        private readonly Dictionary<ObjGuid,Shown> shown=[];
        private readonly New_OrdinaryRenderScope scope;
        private bool Current()=>scope.Registry.Active;
        internal OrdinaryObjectActorAdapter(New_OrdinaryRenderScope value,New_OrdinaryObject entry)
        {scope=value;shown[entry.Guid]=new(entry,entry.CreationIdentity,OrdinaryAssetContract.Male1011,new());}
        internal float? InspectHeading(New_OrdinaryObject entry)=>RemoteCombatHeading(scope.Project(entry));
    }
}
