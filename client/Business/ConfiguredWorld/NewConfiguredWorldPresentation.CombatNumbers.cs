using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
    // Text needs a current admitted entity anchor, not a particular imported
    // hurt/death animation or model. Placeholders still have authoritative HP.
    internal ActorView? ResolveCombatNumberTarget(long epoch, uint entityId)
    {
        if (!Current || epoch != Epoch || !_actors.TryGetValue(entityId, out var value) ||
            !GodotObject.IsInstanceValid(value.Actor) || value.Actor.IsQueuedForDeletion() || !value.Actor.IsInsideTree()) return null;
        return value.Actor;
    }
}
