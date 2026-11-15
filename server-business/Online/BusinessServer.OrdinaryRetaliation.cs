using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryRetaliation;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private readonly OrdinaryRetaliationService? _ordinaryRetaliation;
 // Lease identity/eligibility only. Normal dirty saving and accepted multi-stage
 // actions are NOT loss of this authority: the service defers at its safe cut.
 private string? RetaliationAuthority(RetaliationCaller c,bool attack)
 {
  if(_unpublishedRecoveryRequired||UnpublishedStateSignaled)return "business_cold_reload_required";
  if(!_peers.TryGetValue(c.OwnerToken,out var peer)||peer.Account!=c.Account||
   !OrdinaryCombatOwner(peer,out uint id)||id!=c.CharacterId)return "retaliation_owner";
  var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
  if(p.CharacterGeneration!=c.Generation||a.Generation!=c.Generation||peer.TravelTerminal)return "retaliation_owner";
  if(peer.MobileBootstrap||_store.State.CombatTestWorld?.Players.ContainsKey(id)==true||!Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)||!AdventureInitialPolicy.ProfileValid(p))return "retaliation_profile";
  if(!attack)return null;
  if(p.LethalTraining is not null)return "retaliation_superseded_by_lethal_training";
  if(!_ordinaryCombatEnabled||_activeSkills is null||p.Gender!="male"||p.AppearanceId!=AdventureInitialPolicy.AppearanceId||
   !OrdinaryProgression.OrdinaryProgressionPolicy.GrowthProfileValid(p)||_store.State.CombatSkills.ContainsKey(id))return "retaliation_profile";
  if(p.OrdinaryGrowth is null&&(a.Level!=1||a.Potential!=0))return "retaliation_growth_history";
  if(p.Hp<=1||a.Travel is not{FightState:0}||p.StarterTraining is not{TriggerCompleted:true,KillCount:3,Completion:not null}||
   !OrdinaryCombatTrainingPolicy.IsEquipmentSupported(_store.State,p))return "retaliation_admission";
  if(_store.PendingWantedMapEntry is not null)return "retaliation_transition";
  return null;
 }
 private bool RetaliationSafeCut(RetaliationCaller c)
  =>_store.State.Gameplay.Actors.TryGetValue(c.CharacterId,out var actor)&&
   !_npc.HasOwnedInteraction(new(c.CharacterId,actor.Generation))&&
   _adventureMovement?.ReadRoute(c.CharacterId,c.OwnerToken) is{AuthorityMatches:true} route&&route.RemainingWaypoints.Count==0;
}
