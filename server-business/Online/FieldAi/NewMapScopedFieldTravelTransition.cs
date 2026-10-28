using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// This boundary is called while Serve owns hostGate, before any destination State is emitted.
// It is not a request handler or an alternate travel/contact authority.
internal static class NewMapScopedFieldTravelTransition
{
 internal static NewMapScopedPlayerHealthAuthority.TransferTicket? Commit(object gate,NewConfiguredManualLevelWorldSave save,NewConfiguredWorldTravel travel,
  NewConfiguredWorldTravelProposal proposal,ref NewConfiguredWorldPosition current,
  ref INewConfiguredAll31CombatSession? all31,ref INewConfiguredFieldRuntimeSession? field,
  Func<NewConfiguredWorldPosition,NewConfiguredMapScopedFieldCombatSession> create,long nextHealthTransferSequence=0)
 {
  if(!Monitor.IsEntered(gate))throw new InvalidOperationException("field_travel_host_gate_required");
  var health=save.PlayerHealthConfiguration;
  var bundle=save.MapScopedFieldConfiguration??throw new InvalidOperationException("field_travel_owned_bundle_required");
  if(!bundle.Enabled||save.GenericTalkBinding is not null)throw new InvalidOperationException("field_travel_exclusive_bundle_required");
  _=bundle.RequireMap(current.ClientMapId);_=bundle.RequireMap(proposal.After.ClientMapId);
  travel.ValidateCommit(current,proposal);
  var old=field??throw new InvalidOperationException("field_travel_current_runtime_required");
  if(old is not NewConfiguredMapScopedFieldCombatSession currentField||!ReferenceEquals(all31,old)||!old.RosterReady||old.IsFaulted)throw new InvalidOperationException("field_travel_current_pair_required");
  if(health is not null){health.RequireBundle(bundle);if(proposal.After.ClientMapId==current.ClientMapId)throw new InvalidOperationException("configured_world_travel_source_scope");}
  currentField.RequireTravelOwner(current,health is not null);
  NewMapScopedPlayerHealthAuthority.TransferTicket? ticket=null;
  try
  {
   save.Commit(current);
   if(health is not null)ticket=currentField.BeginPlayerTransfer(proposal,nextHealthTransferSequence);
   // Retire permits, cue cache and live pose provider before committing a destination journal.
   field=null;all31=null;old.Dispose();
   var next=create(proposal.After);
   try{next.RequirePreparedTravelEntry(gate,save,proposal.After);}catch{next.Dispose();throw;}
   // No asynchronous continuation lies between these assignments. The new entry still cannot act
   // until Serve validates every real page ACK and attaches the controller to this exact session.
   current=proposal.After;all31=next;field=next;return ticket;
  }
  catch(Exception e)when(e is InvalidOperationException or InvalidDataException or IOException or System.Text.Json.JsonException)
  {ticket?.Dispose();field?.Dispose();field=null;all31?.Dispose();all31=null;old.Dispose();throw new InvalidDataException("field_travel_atomic_entry_failed",e);}
 }
}
