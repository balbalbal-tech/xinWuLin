using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryLethalTraining;
using Jianxia2.BusinessHost.OrdinaryPractice;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private readonly OrdinaryLethalTrainingService? _ordinaryLethalTraining;
 private LethalCaller? LethalCallerFor(Peer peer)=>OrdinaryCombatOwner(peer,out uint id)?
  new(id,_store.State.AdventurePlayers[id].CharacterGeneration,peer.Account!,peer.Id):null;
 // Identity/read authority is deliberately independent of alive HP and dirty state.
 // Begin is also the permanent runtime attack gate; pending work belongs to Idle.
 private bool LethalAuthority(LethalCaller c,LethalMutationKind? kind)
 {
  if(_unpublishedRecoveryRequired||UnpublishedStateSignaled||!_peers.TryGetValue(c.Peer,out var peer)||peer.Account!=c.Account||
   !OrdinaryCombatOwner(peer,out uint id)||id!=c.CharacterId||peer.TravelTerminal)return false;
  var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
  if(p.CharacterGeneration!=c.Generation||a.Generation!=c.Generation||peer.MobileBootstrap||
   _store.State.CombatTestWorld?.Players.ContainsKey(id)==true||!Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)||!AdventureInitialPolicy.ProfileValid(p)||
   p.Position.Map is not(100 or 204))return false;
  if(kind!=LethalMutationKind.Begin)return true; // End/Revive certify their own live/death receipt.
  if(!_ordinaryCombatEnabled||_activeSkills is null||p.Gender!="male"||p.AppearanceId!=AdventureInitialPolicy.AppearanceId||
   !OrdinaryProgression.OrdinaryProgressionPolicy.GrowthProfileValid(p)||_store.State.CombatSkills.ContainsKey(id)||p.Position.Map!=100)return false;
  if(p.OrdinaryGrowth is null&&(a.Level!=1||a.Potential!=0))return false;
  return p.Hp>0&&a.Travel is{FightState:0}&&p.StarterTraining is{TriggerCompleted:true,KillCount:3,Completion:not null}&&
   OrdinaryCombatTrainingPolicy.IsEquipmentSupported(_store.State,p)&&_store.PendingWantedMapEntry is null;
 }
 private bool LethalIdle(LethalCaller c)
 {
  if(!_store.State.AdventurePlayers.TryGetValue(c.CharacterId,out var p)||!_store.State.Gameplay.Actors.TryGetValue(c.CharacterId,out var a)||
   !_store.State.ActiveSkills.TryGetValue(c.CharacterId,out var owner)||!Ordinary36UpgradePolicy.NoPendingActivity(p,owner)||
   p.OrdinaryPractice?.Rounds.Any(r=>r.SkillTimeline?.PendingImpactCommands>0)==true||
   global::Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingPolicy.Pending(p) is not null||global::Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingRestHistory.Pending(p) is not null||
   p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is{Completed:false}||_npc.HasOwnedInteraction(new(c.CharacterId,a.Generation)))return false;
  return _adventureMovement?.ReadRoute(c.CharacterId,c.Peer) is{AuthorityMatches:true} route&&route.RemainingWaypoints.Count==0;
 }
}
