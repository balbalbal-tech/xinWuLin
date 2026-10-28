using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Volatile health bound to the actual controller's existing authenticated owner/provider and gate.
// No Apply(DTO), arbitrary damage setter, persistence writer, timer or client-configurable balance.
internal sealed class NewMapScopedPlayerHealthAuthority:IDisposable
{
 readonly object gate;readonly NewMapScopedFieldAiController controller;readonly NewMapScopedFieldPolicySet skill;
 readonly NewFieldPlayerHealthConfiguration healthPolicy;readonly NewFieldAiHealthBinding binding;readonly NewPlayerHealthScope scope;NewPlayerHealthState state;
 NewFieldPlayerReviveIntent? pending;bool busy,retired;
 internal NewMapScopedPlayerHealthAuthority(object gate,NewMapScopedFieldAiController controller,NewMapScopedFieldPolicySet skill,NewFieldPlayerHealthConfiguration policy,long lifeSequence=1)
 {
  ArgumentNullException.ThrowIfNull(gate);ArgumentNullException.ThrowIfNull(controller);ArgumentNullException.ThrowIfNull(skill);ArgumentNullException.ThrowIfNull(policy);
  if(!Monitor.IsEntered(gate)||!controller.OwnsHostGate(gate)||!policy.Enabled||!policy.IsMapOwned||!skill.Enabled||lifeSequence<1)throw new InvalidOperationException("player_health_explicit_bound_gate_required");
  this.gate=gate;this.controller=controller;this.skill=skill;healthPolicy=policy;binding=controller.HealthBinding;
  if(binding.MapId!=skill.MapId||binding.MapId!=NewMapScopedFieldPolicySet.PilotMapId)throw new InvalidOperationException("player_health_owned_map_required");
  scope=new(binding.ConnectionGeneration,binding.MapId,checked((int)(1_000_000+binding.MapId)),binding.MapEpoch,binding.InstanceId);
  if(!controller.TryObserveHealthOwner(out var owner)||!owner.Alive||owner.CharacterId!=binding.CharacterId)throw new InvalidOperationException("player_health_live_owner_required");
  controller.BindPolicy(skill);
  state=new(scope,owner.Position.Revision,lifeSequence,1,100,100,"Alive","");NewConfiguredMapOwnedPlayerHealthProtocol.Validate(state);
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
 internal bool TryContact(NewMapScopedFieldAiController.StrikePermit permit,out NewFieldPlayerContact? contact)
 {
  lock(gate)
  {
   contact=null;if(retired||busy||pending is not null||state.Hp<=0)return false;
   NewFieldPlayerContact? result=null;
   try
   {
    busy=true;
    bool consumed=controller.TryConsume(permit,(context,selected)=>
    {
     if(context.ConsumedAtMilliseconds is null||context.ConnectionGeneration!=binding.ConnectionGeneration||context.MapId!=binding.MapId||context.MapEpoch!=binding.MapEpoch||context.InstanceId!=binding.InstanceId||context.CharacterId!=binding.CharacterId)throw new InvalidOperationException("player_health_consumption_scope");
     var rule=selected.Rule.Attack??throw new InvalidOperationException("player_health_map_owned_static_strike_forbidden");var source=selected.Source.Attack??throw new InvalidOperationException("player_health_map_owned_source_without_attack");if(!ReferenceEquals(selected.Identity,context.SourceIdentity)||context.SourceIdentity.EntityId!=context.EntityId||context.PrototypeId!=selected.Rule.PrototypeId||context.PolicyId!=skill.Identity)throw new InvalidOperationException("player_health_map_owned_exact_slot_policy");
     double dx=context.OwnerX-context.X,dz=context.OwnerZ-context.Z;if(dx*dx+dz*dz>rule.ContactRange*rule.ContactRange)return;
     // Actual applied damage is capped by remaining HP; no negative HP or arbitrary setter.
     int damage=Math.Min(state.Hp,healthPolicy.MapOwnedDamage(context.SourceIdentity.PrototypeId,context.SourceIdentity.ModelId));
     var before=state with{WorldRevision=context.WorldRevision,Cause=null};int hp=state.Hp-damage;
     var cause=new NewPlayerHealthDamageCause(damage,context.EntityId,context.Generation,context.TargetRevision,context.PoseRevision);
     var after=state with{WorldRevision=context.WorldRevision,HealthRevision=checked(state.HealthRevision+1),Hp=hp,Phase=hp>0?"Alive":"Dead",DeathNonce=hp>0?"":Guid.NewGuid().ToString("N"),Cause=cause};NewConfiguredMapOwnedPlayerHealthProtocol.Validate(after);
     var cue=new NewFieldMonsterSkillCue(NewMapScopedFieldPolicySet.Profile,context,source.DisplaySpellId,source.SourceLevelRecordId,source.AnimationKey,rule.WindupMilliseconds,rule.RecoveryMilliseconds,rule.CooldownMilliseconds);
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
   try{NewConfiguredMapOwnedPlayerHealthProtocol.Validate(request);}catch(InvalidDataException){return false;}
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
