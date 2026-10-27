using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed record NewFieldPlayerContact(NewPlayerHealthState Before,NewPlayerHealthState After,NewFieldMonsterSkillCue Cue)
{internal bool Died=>After.Hp==0;}
// Informational proof is never itself a revive authority. Only the exact pending object belongs here.
internal sealed class NewFieldPlayerReviveIntent(long requestId,NewPlayerHealthReviveProof proof)
{internal long RequestId{get;}=requestId;internal NewPlayerHealthReviveProof Proof{get;}=proof;internal long NextLifeSequence=>checked(Proof.PreviousLifeSequence+1);}

// Volatile health bound to the actual controller's existing authenticated owner/provider and gate.
// No Apply(DTO), arbitrary damage setter, persistence writer, timer or client-configurable balance.
internal sealed class NewFieldPlayerHealthAuthority:IDisposable
{
 readonly object gate;readonly NewFieldAiController controller;readonly NewFieldMonsterSkillConfiguration skill;
 readonly NewFieldAiHealthBinding binding;readonly NewPlayerHealthScope scope;NewPlayerHealthState state;
 NewFieldPlayerReviveIntent? pending;bool busy,retired;
 internal NewFieldPlayerHealthAuthority(object gate,NewFieldAiController controller,NewFieldMonsterSkillConfiguration skill,NewFieldPlayerHealthConfiguration policy,long lifeSequence=1)
 {
  ArgumentNullException.ThrowIfNull(gate);ArgumentNullException.ThrowIfNull(controller);ArgumentNullException.ThrowIfNull(skill);ArgumentNullException.ThrowIfNull(policy);
  if(!Monitor.IsEntered(gate)||!controller.OwnsHostGate(gate)||!policy.Enabled||!skill.Enabled||lifeSequence<1)throw new InvalidOperationException("player_health_explicit_bound_gate_required");
  this.gate=gate;this.controller=controller;this.skill=skill;binding=controller.HealthBinding;
  scope=new(binding.ConnectionGeneration,binding.MapId,checked((int)(1_000_000+binding.MapId)),binding.MapEpoch,binding.InstanceId);
  if(!controller.TryObserveHealthOwner(out var owner)||!owner.Alive||owner.CharacterId!=binding.CharacterId)throw new InvalidOperationException("player_health_live_owner_required");
  controller.BindStrikePolicy(NewFieldMonsterSkillConfiguration.Profile,skill.Rule.ContactRange,skill.Rule.CooldownMilliseconds);
  state=new(scope,owner.Position.Revision,lifeSequence,1,100,100,"Alive","");NewConfiguredPlayerHealthProtocol.Validate(state);
 }
 // Used synchronously by the trusted Host owner provider; it must not recurse into the controller.
 internal bool IsAlive{get{lock(gate)return !retired&&state.Hp>0;}}
 internal bool IsRetired{get{lock(gate)return retired;}}
 bool Observe(out NewFieldAiOwner owner)
 {
  owner=null!;if(retired||busy||!controller.TryObserveHealthOwner(out owner)||owner.CharacterId!=binding.CharacterId||owner.Alive!=(state.Hp>0)){retired=true;return false;}return true;
 }
 internal NewPlayerHealthState Snapshot()
 {
  lock(gate){if(!Observe(out var owner))throw new InvalidOperationException("player_health_owner_retired");return state with{WorldRevision=owner.Position.Revision,Cause=null};}
 }
 internal bool TryContact(NewFieldAiController.StrikePermit permit,out NewFieldPlayerContact? contact)
 {
  lock(gate)
  {
   contact=null;if(retired||busy||pending is not null||state.Hp<=0)return false;
   NewFieldPlayerContact? result=null;
   try
   {
    busy=true;
    bool consumed=controller.TryConsume(permit,context=>
    {
     if(context.ConsumedAtMilliseconds is null||context.ConnectionGeneration!=binding.ConnectionGeneration||context.MapId!=binding.MapId||context.MapEpoch!=binding.MapEpoch||context.InstanceId!=binding.InstanceId||context.CharacterId!=binding.CharacterId)throw new InvalidOperationException("player_health_consumption_scope");
     var rule=skill.Select(context.SourceIdentity);if(rule is null||context.SourceIdentity.EntityId!=context.EntityId||context.PrototypeId!=rule.PrototypeId)return;
     double dx=context.OwnerX-context.X,dz=context.OwnerZ-context.Z;if(dx*dx+dz*dz>rule.ContactRange*rule.ContactRange)return;
     var before=state with{WorldRevision=context.WorldRevision,Cause=null};int hp=state.Hp-10;
     var cause=new NewPlayerHealthDamageCause(10,context.EntityId,context.Generation,context.TargetRevision,context.PoseRevision);
     var after=state with{WorldRevision=context.WorldRevision,HealthRevision=checked(state.HealthRevision+1),Hp=hp,Phase=hp>0?"Alive":"Dead",DeathNonce=hp>0?"":Guid.NewGuid().ToString("N"),Cause=cause};NewConfiguredPlayerHealthProtocol.Validate(after);
     var cue=new NewFieldMonsterSkillCue(NewFieldMonsterSkillConfiguration.Profile,context,rule.Source.DisplaySpellId,rule.Source.LevelRecordId,rule.Source.Animation,rule.WindupMilliseconds,rule.RecoveryMilliseconds,rule.CooldownMilliseconds);
     result=new(before,after,cue);state=after;
    });
    contact=result;return consumed&&result is not null;
   }
   catch{retired=true;throw;}
   finally{busy=false;}
  }
 }
 internal bool TryBeginRevive(NewPlayerHealthReviveRequest request,out NewFieldPlayerReviveIntent? intent)
 {
  lock(gate)
  {
   intent=null;if(retired||busy||pending is not null||state.Hp!=0)return false;
   try{NewConfiguredPlayerHealthProtocol.Validate(request);}catch(InvalidDataException){return false;}
   if(!Observe(out var owner)||request.Scope!=scope||request.WorldRevision!=owner.Position.Revision||request.LifeSequence!=state.LifeSequence||request.HealthRevision!=state.HealthRevision||request.DeathNonce!=state.DeathNonce||state.LifeSequence==long.MaxValue||scope.MapEpoch==long.MaxValue||owner.Position.Revision==long.MaxValue)return false;
   pending=intent=new(request.RequestId,new(scope,owner.Position.Revision,state.LifeSequence,state.HealthRevision,state.DeathNonce));return true;
  }
 }
 internal bool OwnsPendingRevive(NewFieldPlayerReviveIntent intent){lock(gate)return !retired&&intent is not null&&ReferenceEquals(pending,intent);}
 // Host must first perform a real same-map journal/entry transition. This method cannot refill HP.
 internal void RetireAfterReviveEntry(NewFieldPlayerReviveIntent intent)
 {lock(gate){if(intent is null||busy||retired||!ReferenceEquals(pending,intent))throw new InvalidOperationException("player_health_foreign_revive_intent");retired=true;pending=null;}}
 public void Dispose(){lock(gate){if(busy)throw new InvalidOperationException("player_health_reentrant_dispose");retired=true;pending=null;}}
}
