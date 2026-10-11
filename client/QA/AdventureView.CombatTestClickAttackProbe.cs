using Godot;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    internal Vector2? QaCombatTargetLabelPoint(long id) => _combatActors.TryGetValue(id, out var shown) &&
        TryCombatLabelScreenBounds(shown.Label, out var bounds) ? bounds.GetCenter() : null;
}
