using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class OrdinaryObjectActorAdapter
{
    internal ActorView? CurrentRenderedSelection(New_OrdinaryObject entry)
    {
        if (!Current() || !scope.Current(entry) || !shown.TryGetValue(entry.Guid, out var value) ||
            !ReferenceEquals(value.Entry, entry) || !ReferenceEquals(value.Creation, entry.CreationIdentity) ||
            !GodotObject.IsInstanceValid(value.Actor) || value.Actor.IsQueuedForDeletion() ||
            !value.Actor.IsVisibleInTree() || value.Actor.Dead) return null;
        return value.Actor;
    }
}
