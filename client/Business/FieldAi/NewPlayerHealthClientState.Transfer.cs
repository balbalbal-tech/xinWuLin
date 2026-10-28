using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.FieldAi;

// Only a locally owned bundle and the current live transport can arm a transfer.
// This keeps the current health ledger; neither a map load nor Snapshot manufactures HP.
internal sealed partial class NewPlayerHealthClientState
{
 private NewMapScopedFieldPolicyBundle? transferBundle;private object? transferTransport;
 private sealed record TransferIntent(NewPlayerHealthScope Source,long WorldRevision,long LifeSequence,NewMapScopedFieldPolicySet Target,string PortalKey);
 private TransferIntent? transferPending;private long transferSequence,transferRejectedRevision,transferSourcePositionRevision;
 private bool transferDestinationObserved;
 internal bool TransferPending=>transferPending is not null;
 internal bool TransferEnabled=>mapOwned&&transferBundle is not null&&transferTransport is not null;
 internal bool CanBeginTransfer(long local,object transport,long revision,NewConfiguredPortal portal,NewMapScopedFieldPolicySet target)
 {
  if(!TransferEnabled||local!=localConnection||!ReferenceEquals(transport,transferTransport)||!CanAct||pending is not null||transferPending is not null||State is not{} s||scope!=s.Scope||revision!=observedWorldRevision||revision<entryWorldRevision||revision==long.MaxValue||s.Scope.MapEpoch==long.MaxValue||transferSequence==long.MaxValue)return false;
  return target is not null&&transferBundle!.Maps.TryGetValue(target.MapId,out var own)&&ReferenceEquals(own,target)&&target.Enabled&&target.MapId!=s.Scope.MapId&&transferBundle.Maps.ContainsKey(s.Scope.MapId)&&portal is not null&&portal.SourceClientMapId==s.Scope.MapId&&portal.TargetClientMapId==target.MapId&&portal.SourceMapType==1&&portal.TargetMapType==1&&portal.Key is{Length:>0 and <=256}&&portal.Key.Trim()==portal.Key&&!portal.Key.Any(char.IsControl);
 }
 internal bool BeginTransfer(long local,object transport,long revision,NewConfiguredPortal portal,NewMapScopedFieldPolicySet target)
 {
  if(!CanBeginTransfer(local,transport,revision,portal,target))return false;
  var current=State!;transferPending=new(current.Scope,revision,current.LifeSequence,target,portal.Key);transferSourcePositionRevision=revision;transferRejectedRevision=0;transferDestinationObserved=false;completeWorld=false;return true;
 }
 // Main calls this ONLY from a newly accepted authentic State packet, not a cached
 // position visited by a health/ACK callback. Rejection alone never reopens actions.
 internal bool ObserveTransferPosition(long local,object transport,NewConfiguredWorldPosition position)
 {
  if(transferPending is not{} p||local!=localConnection||!ReferenceEquals(transport,transferTransport))return false;
  NewConfiguredWorldContract.Validate(position);
  if(position.ClientMapId==p.Source.MapId&&position.RuntimeMapId==p.Source.RuntimeMapId&&position.MapEpoch==p.Source.MapEpoch)
  {
   if(transferDestinationObserved||position.Revision<transferSourcePositionRevision)return false;
   transferSourcePositionRevision=position.Revision;
   if(transferRejectedRevision==0||position.Revision<transferRejectedRevision)return false;
   transferPending=null;transferRejectedRevision=0;completeWorld=false;return true;
  }
  if(position.ClientMapId!=p.Target.MapId||position.RuntimeMapId!=1_000_000+p.Target.MapId||position.MapEpoch!=p.Source.MapEpoch+1||position.Revision!=p.WorldRevision+1)throw new InvalidDataException("player_health_transfer_position_owner");
  transferDestinationObserved=true;return false;
 }
 internal bool RejectTransfer(long local,object transport,NewPlayerHealthScope source,long revision,string code)
 {
  if(transferPending is not{} p||local!=localConnection||!ReferenceEquals(transport,transferTransport)||source!=p.Source||transferDestinationObserved||revision<p.WorldRevision||revision<transferRejectedRevision)return false;
  if(code is not("configured_world_travel_stale_scope"or"configured_world_travel_portal_unavailable"or"configured_world_travel_source_scope"or"configured_world_travel_portal_contact_required"or"configured_world_travel_target_not_navigable"or"configured_world_travel_commit_stale"or"configured_world_travel_commit_identity"or"configured_world_travel_player_dead"))return false;
  transferRejectedRevision=revision;return true;
 }
 private bool ObserveTransferWorld(NewPlayerHealthScope world,long revision,bool fullEntry)
 {
  if(transferPending is not{} p)return false;
  if(observedWorld is{} previous&&(world.MapEpoch<previous.MapEpoch||world.MapEpoch==previous.MapEpoch&&revision<observedWorldRevision))return true;
  if(observedWorld is{} same&&world.MapEpoch==same.MapEpoch&&world!=same)throw new InvalidDataException("player_health_transfer_world_alias");
  if(world!=p.Source&&(world.MapId!=p.Target.MapId||world.RuntimeMapId!=1_000_000+p.Target.MapId||world.MapEpoch!=p.Source.MapEpoch+1||revision!=p.WorldRevision+1))throw new InvalidDataException("player_health_transfer_unrequested_world");
  if(world!=p.Source)transferDestinationObserved=true;
  observedWorld=world;observedWorldRevision=revision;completeWorld=fullEntry;return true;
 }
 private NewPlayerHealthClientUpdate? AcceptTransfer(NewPlayerHealthMessage message)
 {
  if(!TransferEnabled)throw new InvalidDataException("player_health_transfer_not_negotiated");
  var proof=message.TransferProof!;var next=message.State;
  if(transferPending is not{} p)
  {if(proof.Sequence<=transferSequence&&proof.PreviousScope.MapEpoch<scope!.MapEpoch)return null;throw new InvalidDataException("player_health_transfer_without_intent");}
  var old=State??throw new InvalidDataException("player_health_transfer_without_health");
  if(transferRejectedRevision!=0||proof.Sequence!=transferSequence+1||proof.BundleIdentity!=transferBundle!.Identity||proof.SourceMemberIdentity!=transferBundle.Maps[p.Source.MapId].Identity||proof.TargetMemberIdentity!=p.Target.Identity||proof.PortalKey!=p.PortalKey||proof.PreviousScope!=p.Source||proof.PreviousWorldRevision!=p.WorldRevision||old.Scope!=p.Source||old.WorldRevision>p.WorldRevision||transferSourcePositionRevision>p.WorldRevision||old.Hp<=0||old.LifeSequence!=p.LifeSequence||proof.LifeSequence!=old.LifeSequence||proof.HealthRevision!=old.HealthRevision||proof.Hp!=old.Hp||proof.MaxHp!=old.MaxHp||next.Scope.MapId!=p.Target.MapId||next.Scope.RuntimeMapId!=1_000_000+p.Target.MapId||next.Scope.ConnectionGeneration!=p.Source.ConnectionGeneration||next.Scope.MapEpoch!=p.Source.MapEpoch+1||next.WorldRevision!=p.WorldRevision+1||next.Phase!=old.Phase||next.DeathNonce!=old.DeathNonce||next.Cause is not null||observedWorld is{} seen&&(seen.MapEpoch==next.Scope.MapEpoch&&seen!=next.Scope||seen==p.Source&&observedWorldRevision>p.WorldRevision))throw new InvalidDataException("player_health_transfer_proof_relation");
  // Shared validation already ties every destination health field to the typed proof.
  // This does not mount or ACK anything; WorldAdmitted remains false until the exact real entry meets it.
  scope=next.Scope;entryWorldRevision=next.WorldRevision;State=next;transferSequence=proof.Sequence;transferPending=null;transferRejectedRevision=0;transferDestinationObserved=false;return new(next,false,false,false,true);
 }
 private void ResetTransfer()
 {transferBundle=null;transferTransport=null;transferPending=null;transferSequence=transferRejectedRevision=transferSourcePositionRevision=0;transferDestinationObserved=false;}
}
