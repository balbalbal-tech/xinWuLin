using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTestMap;

// This exception is reachable only through the isolated test-world owner marker.
// Ordinary player validation remains on its existing 100/204 receipt contract.
// Held-domain validation additionally checks native navigation against the loaded profile.
internal static class CombatTestPositionBinding
{
    internal static bool Valid(OnlineState state, uint id)
    {
        if (state.CombatTestWorld is not { } world || world.PolicyId != CombatTestContract.Policy ||
            !world.Players.TryGetValue(id, out var owner) || !state.AdventurePlayers.TryGetValue(id, out var player) ||
            !state.Gameplay.Actors.TryGetValue(id, out var actor) || owner.CharacterId != id || owner.Generation != player.CharacterGeneration ||
            owner.Generation != actor.Generation || player.FactionTravel is not null || actor.Travel is null ||
            actor.Map != player.Position.Map || actor.X != player.Position.ScriptX || actor.Y != player.Position.ScriptY) return false;
        return player.Position.Map switch
        {
            100 => AdventureInitialPolicy.PositionDomain(player.Position) && player.MovementProfileId == AdventureNavigation.PolicyId &&
                player.MovementProfileRevision == AdventureNavigation.PolicyVersion && actor.Travel.FightState == 0,
            105 => CombatTestMapProfile.ValidFixed(player.Position) && player.MovementProfileId == CombatTestMapProfile.Id &&
                player.MovementProfileRevision == CombatTestMapProfile.Revision && actor.Travel.FightState == 1,
            _ => false
        };
    }
}
