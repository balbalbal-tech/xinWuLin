namespace Jianxia2.Client.Business;
// Local display/issue lease only. Never grants server map membership or a write capability.
internal sealed record NewConfiguredFieldManualEntryOwner(long LocalConnection,object Transport,long ServerConnection,uint MapId,long MapEpoch);
internal sealed class NewConfiguredFieldManualEntryGate
{
 private NewConfiguredFieldManualEntryOwner? owner;private bool acknowledged,travelling,recoveryRequired;private long sentRevision;private long? rejectedRevision;
 private bool Current(NewConfiguredFieldManualEntryOwner value)=>owner is{} o&&value.LocalConnection==o.LocalConnection&&ReferenceEquals(value.Transport,o.Transport)&&value.ServerConnection==o.ServerConnection&&value.MapId==o.MapId&&value.MapEpoch==o.MapEpoch;
 internal void Enter(NewConfiguredFieldManualEntryOwner value)
 {ArgumentNullException.ThrowIfNull(value);if(value.LocalConnection<1||value.Transport is null||value.ServerConnection<1||value.MapId is <1 or >65535||value.MapEpoch<1)throw new InvalidDataException("field_manual_entry_owner");Clear();owner=value;}
 internal bool Travelling=>travelling;internal bool RecoveryRequired=>recoveryRequired;
 internal bool CanIssue(NewConfiguredFieldManualEntryOwner value)=>Current(value)&&acknowledged&&!travelling;
 internal bool Acknowledge(NewConfiguredFieldManualEntryOwner value){if(!Current(value)||travelling)return false;acknowledged=true;return true;}
 internal bool BeginTravel(NewConfiguredFieldManualEntryOwner value,long revision)
 {if(!CanIssue(value)||revision<1)return false;travelling=true;recoveryRequired=false;sentRevision=revision;rejectedRevision=null;return true;}
 internal bool Reject(NewConfiguredFieldManualEntryOwner value,long revision,string code)
 {
  if(!Current(value)||!acknowledged||!travelling||revision<sentRevision||rejectedRevision is{} previous&&revision<previous)return false;
  // Exact errors produced only by current Host Travel.Prepare/ValidateCommit, never Move/Poll.
  bool travelCode=code is "configured_world_travel_stale_scope" or "configured_world_travel_portal_unavailable" or "configured_world_travel_source_scope" or "configured_world_travel_portal_contact_required" or "configured_world_travel_target_not_navigable" or "configured_world_travel_commit_stale" or "configured_world_travel_commit_identity" or "configured_world_travel_player_dead";
  if(!travelCode){recoveryRequired=true;return false;}rejectedRevision=revision;recoveryRequired=false;return true;
 }
 internal bool ObserveState(NewConfiguredFieldManualEntryOwner value,long revision)
 {
  // A rejection alone never fabricates an ACK. A subsequent authoritative same-owner State
  // may reuse that epoch's already completed roster ACK; a new epoch must Enter and ACK anew.
  if(!Current(value)||!acknowledged||!travelling||rejectedRevision is not{} rejected||revision<rejected)return false;
  travelling=false;recoveryRequired=false;rejectedRevision=null;return true;
 }
 internal void Clear(){owner=null;acknowledged=travelling=recoveryRequired=false;sentRevision=0;rejectedRevision=null;}
}
