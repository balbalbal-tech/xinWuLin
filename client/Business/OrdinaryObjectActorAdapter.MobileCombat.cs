using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class OrdinaryObjectActorAdapter
{
    // A current corpse may receive an already-confirmed impact. This accessor
    // never means it is an eligible input target; selection checks Dead separately.
    internal ActorView? CurrentCombatActor(New_OrdinaryObject entry, object creation)
    {
        if (!Current() || !scope.Current(entry) || !ReferenceEquals(entry.CreationIdentity, creation) ||
            !shown.TryGetValue(entry.Guid, out var value) || !ReferenceEquals(value.Entry, entry) ||
            !ReferenceEquals(value.Creation, creation) || value.Asset != OrdinaryAssetContract.Creature1183 ||
            !GodotObject.IsInstanceValid(value.Actor) || value.Actor.IsQueuedForDeletion() || !value.Actor.IsVisibleInTree()) return null;
        return value.Actor;
    }
}
