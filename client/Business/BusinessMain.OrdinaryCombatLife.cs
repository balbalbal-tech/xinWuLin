using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly OrdinaryCombatLifeFence _ordinaryCombatLife = new();
    private OrdinaryCombatLifeFence.Owner OrdinaryCombatLifeOwner =>
        new(_selected, _cachedBusinessState?.Generation ?? 0, _adventureMovement?.Session ?? "");
    private bool OrdinaryCombatDeathBlocked => _ordinaryCombatLife.Blocks(OrdinaryCombatLifeOwner);

    private bool ObserveOrdinaryCombatWorldLife()
    {
        if (_adventureWorld is { } world && _adventureMovement is { } movement &&
            world.CharacterId == _selected && world.CharacterGeneration == _cachedBusinessState?.Generation &&
            world.Movement?.Session == movement.Session && AdventureMapProfiles.Matches(world, movement))
            _ordinaryCombatLife.ObserveWorld(OrdinaryCombatLifeOwner, world.Self.Revision, world.Self.Hp);
        if (!OrdinaryCombatDeathBlocked) return false;
        RetireOrdinaryCombatAfterDeath(); return true;
    }

    private void RetireOrdinaryCombatAfterDeath()
    {
        // Unlike a target's live Hurt/Death event, owner death ends the action
        // context itself. Retire request IDs as well as the rendered adapter.
        if (_ordinaryCombatFresh || _pendingOrdinaryCombat is not null || _ordinaryActiveSkill ||
            _ordinaryTargetSelected || _ordinaryTargetPressed)
            InvalidateOrdinaryCombat();
        _ui.UpdateOrdinaryCombatCast(null, 0, false, false, OrdinaryCombatDeathFeedback());
    }

    private bool ObserveOrdinaryCombatSkillLife(ActiveSkillState state)
    {
        if (state.Hp > 0 || !ActiveSkillEnvelope.Ordinary(state)) return false;
        _ordinaryCombatLife.ObserveDeath(OrdinaryCombatLifeOwner, state.PlayerRevision);
        if (!OrdinaryCombatDeathBlocked) return false;
        RetireOrdinaryCombatAfterDeath();
        return true;
    }
}
