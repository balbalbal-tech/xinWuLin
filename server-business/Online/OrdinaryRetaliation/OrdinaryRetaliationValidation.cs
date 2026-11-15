using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryStorage;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;
internal static class OrdinaryRetaliationValidation
{
 internal static void Validate(OnlineState state)
 {
  if(state.AdventurePlayers.Values.Any(p=>p.Retaliation is not null))
   OrdinarySparring.OrdinarySparringPolicy.Validate(state);
  foreach(var (id,player) in state.AdventurePlayers)
  {
   if(player.Retaliation is null)continue;
   if(!Ordinary36UpgradePolicy.OwnerDomain(state,id)||state.CombatTestWorld?.Players.ContainsKey(id)==true||
    !AdventureInitialPolicy.ProfileValid(player)||!state.Gameplay.Actors.TryGetValue(id,out var actor)||
    !state.ActiveSkills.TryGetValue(id,out var owner)||player.OrdinarySparring is null)
    throw new InvalidDataException("ordinary_retaliation_owner");
   // Validate the real preexisting enrollment and its creation receipt. No birth is synthesized.
   OrdinaryRetaliationHistory.ValidateCutsAndHealth(player,actor,owner);
   // This cold guard is required even for an ordinary owner without warehouse adoption.
   // Storage's aggregation is patched in the companion reserve-consumer tranche.
   int existing=OrdinaryStoragePolicy.ReservedRevisions(player)+FactionTravel.FactionTravelPolicy.ReservedRevisions(player);
   // Candidate compilation/publication MUST include the companion StoragePolicy
   // aggregation; a numeric comparison cannot prove that wiring exists.
   if(player.Revision>AdventureInitialPolicy.MaximumRevision-existing||actor.Revision>long.MaxValue-existing)
    throw new InvalidDataException("ordinary_retaliation_revision_reserve");
  }
 }
}
