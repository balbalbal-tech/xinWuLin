using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Host-owned mutually exclusive field runtime, never deserialized from the network.
internal interface INewConfiguredFieldRuntimeSession:INewConfiguredAll31CombatSession
{
 bool RosterReady{get;}bool PlayerAlive{get;}
 void CompleteRosterAcknowledgement(NewConfiguredPopulationSession actors);
 void EnablePlayerHealth(NewFieldPlayerHealthConfiguration policy,long lifeSequence=1);
 NewPlayerHealthState? PlayerHealthSnapshot();NewFieldPlayerContact[] DrainPlayerContacts();
 bool TryBeginPlayerRevive(NewPlayerHealthReviveRequest request,out NewFieldPlayerReviveIntent? intent);
 void RetirePlayerAfterReviveEntry(NewFieldPlayerReviveIntent intent,INewConfiguredFieldRuntimeSession next);
 void TickRuntime();
}
