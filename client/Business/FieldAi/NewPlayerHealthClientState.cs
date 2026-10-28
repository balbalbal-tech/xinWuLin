using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.FieldAi;

internal sealed record NewPlayerHealthClientUpdate(NewPlayerHealthState State,bool ContactDamageObserved,bool Revived,bool ReviveRejected,bool Transferred=false);
// Admission only. Never calculates authoritative HP from a cue, a timer or a local hit.
internal sealed partial class NewPlayerHealthClientState
{
 private bool mapOwned;
 private void ValidateScope(NewPlayerHealthScope value){if(mapOwned)NewConfiguredMapOwnedPlayerHealthProtocol.Validate(value);else NewConfiguredPlayerHealthProtocol.Validate(value);}
 private void ValidateMessage(NewPlayerHealthMessage value){if(mapOwned)NewConfiguredMapOwnedPlayerHealthProtocol.Validate(value);else NewConfiguredPlayerHealthProtocol.Validate(value);}
 private long localConnection,lastLocalConnection,nextRequest,entryWorldRevision;
 private NewPlayerHealthScope? scope,observedWorld;
 private long observedWorldRevision;private bool completeWorld;
 private NewPlayerHealthReviveRequest? pending;private double sentAt,lastTime=-1;
 internal NewPlayerHealthState? State{get;private set;}
 internal bool Active=>scope is not null;
 internal bool WorldAdmitted=>transferPending is null&&State is{} s&&completeWorld&&observedWorld==s.Scope&&observedWorldRevision>=s.WorldRevision;
 internal bool CanAct=>WorldAdmitted&&State!.Hp>0;
 internal bool IsDead=>State is{Hp:0};
 internal bool RevivePending=>pending is not null;
 internal bool CanRequestRevive=>WorldAdmitted&&IsDead&&pending is null;
 internal void Join(long local,NewPlayerHealthScope initial,long worldRevision,bool mapOwnedMode=false,NewMapScopedFieldPolicyBundle? bundle=null,object? transport=null)
 {
  if(mapOwnedMode)NewConfiguredMapOwnedPlayerHealthProtocol.Validate(initial);else NewConfiguredPlayerHealthProtocol.Validate(initial);
  if(local<1||local<=lastLocalConnection||worldRevision<1)throw new InvalidDataException("player_health_client_join_scope");
  if(bundle is not null&&(!mapOwnedMode||!bundle.Enabled||transport is null||!bundle.Maps.ContainsKey(initial.MapId)))throw new InvalidDataException("player_health_transfer_join_owner");
  Invalidate();transferBundle=bundle;transferTransport=transport;mapOwned=mapOwnedMode;localConnection=lastLocalConnection=local;scope=initial;entryWorldRevision=worldRevision;
 }
 internal void ObserveWorld(long local,NewPlayerHealthScope world,long worldRevision,bool rosterAndMonsterHealthComplete)
 {
  if(scope is null||local!=localConnection)return;ValidateScope(world);
  if(world.ConnectionGeneration!=scope.ConnectionGeneration||worldRevision<1)return;
  if(ObserveTransferWorld(world,worldRevision,rosterAndMonsterHealthComplete))return;
  if(world.MapId!=scope.MapId||world.RuntimeMapId!=scope.RuntimeMapId||world.InstanceId!=scope.InstanceId)throw new InvalidDataException("player_health_client_foreign_world_owner");
  if(observedWorld is{} previous&&(world.MapEpoch<previous.MapEpoch||world.MapEpoch==previous.MapEpoch&&worldRevision<observedWorldRevision))return;
  // A genuine State/roster entry may arrive before the positive revive proof. It cannot
  // authorize health or input on its own; the two scopes must meet in WorldAdmitted.
  if(world!=scope&&(pending is null||world.MapEpoch!=pending.Scope.MapEpoch+1))throw new InvalidDataException("player_health_client_unproven_world_entry");
  observedWorld=world;observedWorldRevision=worldRevision;completeWorld=rosterAndMonsterHealthComplete;
 }
 private bool Clock(double now)
 {if(!double.IsFinite(now)||now<0||now<lastTime){Invalidate();return false;}lastTime=now;return true;}
 internal NewPlayerHealthReviveRequest? BeginRevive(long local,long worldRevision,double now)
 {
  if(scope is null||local!=localConnection||!Clock(now)||!CanRequestRevive||worldRevision!=observedWorldRevision)return null;
  if(nextRequest==long.MaxValue){Invalidate();return null;}
  var s=State!;pending=new(mapOwned?NewConfiguredMapOwnedPlayerHealthProtocol.Version:1,mapOwned?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode,++nextRequest,s.Scope,worldRevision,s.LifeSequence,s.HealthRevision,s.DeathNonce);sentAt=now;return pending;
 }
 // Timeout never fabricates death/revival, clears the request, or retries a mutation.
 // A late positive reply is still checked against the original exact death request.
 internal bool ReviveUnconfirmed(double now)=>Clock(now)&&pending is not null&&now-sentAt>=NewConfiguredPlayerHealthProtocol.ReviveUnconfirmedMilliseconds;
 private static bool SameHealth(NewPlayerHealthState a,NewPlayerHealthState b)=>a.Scope==b.Scope&&a.LifeSequence==b.LifeSequence&&a.HealthRevision==b.HealthRevision&&a.Hp==b.Hp&&a.MaxHp==b.MaxHp&&a.Phase==b.Phase&&a.DeathNonce==b.DeathNonce;
 internal NewPlayerHealthClientUpdate? Accept(long local,NewPlayerHealthMessage message)
 {
  if(scope is null||local!=localConnection)return null;
  ValidateMessage(message);if(message.State.Scope.ConnectionGeneration!=scope.ConnectionGeneration)return null;var next=message.State;
  if(message.Code=="Transferred")return AcceptTransfer(message);
  if(message.Code=="Revived")
  {
   if(pending is not{} request||message.RequestId!=request.RequestId||State is not{Hp:0} dead)return null;
   var proof=message.ReviveProof!;
   if(proof.PreviousScope!=request.Scope||proof.PreviousWorldRevision!=request.WorldRevision||proof.PreviousLifeSequence!=request.LifeSequence||proof.PreviousHealthRevision!=request.HealthRevision||proof.DeathNonce!=request.DeathNonce||dead.Scope!=request.Scope||dead.LifeSequence!=request.LifeSequence||dead.HealthRevision!=request.HealthRevision||dead.DeathNonce!=request.DeathNonce)return null;
   // Positive health transition does not mount/warp the world. Input remains blocked
   // until the real State + full source roster + complete monster-health entry agree.
   scope=next.Scope;entryWorldRevision=next.WorldRevision;State=next;pending=null;return new(next,false,true,false);
  }
  if(next.Scope!=scope||next.WorldRevision<entryWorldRevision)return null;
  if(State is null)
  {
   if(message.RequestId!=0||message.Code!="Snapshot"||next.LifeSequence!=1||next.HealthRevision!=1||next.Hp!=100)throw new InvalidDataException("player_health_client_initial_full_snapshot");
   State=next;return new(next,false,false,false);
  }
  var old=State;
  if(next.LifeSequence<old.LifeSequence||next.LifeSequence==old.LifeSequence&&next.HealthRevision<old.HealthRevision||next.WorldRevision<old.WorldRevision)return null;
  if(next.LifeSequence!=old.LifeSequence)throw new InvalidDataException("player_health_client_life_without_revive_proof");
  if(next.HealthRevision==old.HealthRevision&&!SameHealth(old,next))throw new InvalidDataException("player_health_client_revision_alias");
  if(message.RequestId>0)
  {
   if(message.Accepted||pending is not{} request||message.RequestId!=request.RequestId||next.Scope!=request.Scope||!SameHealth(old,next))return null;
   pending=null;State=next;return new(next,false,false,true);
  }
  // Map-owned variable damage is admitted only as an adjacent authoritative event.
  // A Snapshot cannot skip missing damage, heal, or change health at a new revision.
  // State remains unchanged on any failed relation; neither cues nor local timers calculate HP.
  if(mapOwned&&next.HealthRevision>old.HealthRevision)
  {
   if(message.Code!="ContactDamage"||next.HealthRevision!=old.HealthRevision+1||old.Hp<=0||
      next.Cause is not{} cause||cause.Damage>old.Hp||next.Hp!=old.Hp-cause.Damage)
    throw new InvalidDataException("player_health_client_nonconsecutive_damage");
  }
  bool newDamage=message.Code=="ContactDamage"&&next.HealthRevision>old.HealthRevision;
  if(message.Code=="ContactDamage"&&next.HealthRevision==old.HealthRevision)return null;
  State=next;return new(next,newDamage,false,false);
 }
 internal void Invalidate()
 {ResetTransfer();scope=null;observedWorld=null;completeWorld=false;observedWorldRevision=entryWorldRevision=0;State=null;pending=null;sentAt=0;lastTime=-1;localConnection=0;}
}
