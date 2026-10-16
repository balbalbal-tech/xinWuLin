using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

internal partial class OrdinaryObjectActorAdapter
{
    internal New_OrdinaryObject? PickRenderedObject(Vector3 origin, Vector3 direction, ref float distance)
    {
        if (!Current()) return null;
        New_OrdinaryObject? nearest = null;
        foreach (var value in shown.Values)
        {
            if (!scope.Current(value.Entry) || !ReferenceEquals(value.Creation, value.Entry.CreationIdentity) ||
                !GodotObject.IsInstanceValid(value.Actor)) continue;
            if (value.Actor.TrySourceMeshHit(origin, direction, distance, out float hit))
            { nearest = value.Entry; distance = hit; }
        }
        return nearest;
    }
}
