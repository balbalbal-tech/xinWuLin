using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Volatile health bound to the actual controller's existing authenticated owner/provider and gate.
// No Apply(DTO), arbitrary damage setter, persistence writer, timer or client-configurable balance.
internal sealed partial class NewMapScopedPlayerHealthAuthority:IDisposable
{
 readonly object gate;readonly NewMapScopedFieldAiController controller;readonly NewMapScopedFieldPolicySet skill;
 readonly NewFieldPlayerHealthConfiguration healthPolicy;readonly NewFieldAiHealthBinding binding;readonly NewPlayerHealthScope scope;NewPlayerHealthState state;
 NewFieldPlayerReviveIntent? pending;TransferTicket? transfer;bool busy,retired;readonly long transferSequence;
 internal NewMapScopedPlayerHealthAuthority(object gate,NewMapScopedFieldAiController controller,NewMapScopedFieldPolicySet skill,NewFieldPlayerHealthConfiguration policy,long lifeSequence=1,long transferSequence=0)
  :this(gate,controller,skill,policy,lifeSequence,transferSequence,null){}
 private NewMapScopedPlayerHealthAuthority(object gate,NewMapScopedFieldAiController controller,NewMapScopedFieldPolicySet skill,NewFieldPlayerHealthConfiguration policy,long lifeSequence,long transferSequence,NewPlayerHealthState? transferred)
 {
  ArgumentNullException.ThrowIfNull(gate);ArgumentNullException.ThrowIfNull(controller);ArgumentNullException.ThrowIfNull(skill);ArgumentNullException.ThrowIfNull(policy);
  if(!Monitor.IsEntered(gate)||!controller.OwnsHostGate(gate)||!policy.Enabled||!policy.IsMapOwned||!skill.Enabled||lifeSequence<1||transferSequence<0)throw new InvalidOperationException("player_health_explicit_bound_gate_required");
  this.gate=gate;this.controller=controller;this.skill=skill;healthPolicy=policy;binding=controller.HealthBinding;this.transferSequence=transferSequence;policy.RequireMember(skill);
  if(binding.MapId!=skill.MapId)throw new InvalidOperationException("player_health_owned_map_required");
  scope=new(binding.ConnectionGeneration,binding.MapId,checked((int)(1_000_000+binding.MapId)),binding.MapEpoch,binding.InstanceId);
  if(!controller.TryObserveHealthOwner(out var owner)||!owner.Alive||owner.CharacterId!=binding.CharacterId)throw new InvalidOperationException("player_health_live_owner_required");
  controller.BindPolicy(skill);
  state=transferred is null?new(scope,owner.Position.Revision,lifeSequence,1,100,100,"Alive",""):transferred with{Scope=scope,WorldRevision=owner.Position.Revision,Cause=null};NewConfiguredMapOwnedPlayerHealthProtocol.Validate(state);
  if(policy.WindupImpactEnabled)EnableWindupImpact(new(true,policy.HitInterruptEnabled));
 }
 // Used synchronously by the trusted Host owner provider; it must not recurse into the controller.
 internal bool IsAlive{get{lock(gate)return !retired&&transfer is null&&state.Hp>0;}}
 internal bool IsRetired{get{lock(gate)return retired;}}
 bool Observe(out NewFieldAiOwner owner)
 {
  owner=null!;if(retired||busy||transfer is not null||!controller.TryObserveHealthOwner(out owner)||owner.CharacterId!=binding.CharacterId||owner.Alive!=(state.Hp>0)){retired=true;return false;}return true;
 }
 internal NewPlayerHealthState Snapshot()
 {
  lock(gate){if(!Observe(out var owner))throw new InvalidOperationException("player_health_owner_retired");return state with{WorldRevision=owner.Position.Revision,Cause=null};}
 }
 internal bool TryContact(NewMapScopedFieldAiController.StrikePermit permit,out NewFieldPlayerContact? contact)
 {
  lock(gate)
  {
   contact=null;if(windupImpactEnabled||retired||busy||pending is not null||transfer is not null||state.Hp<=0)return false;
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
     var cue=new NewFieldMonsterSkillCue(NewMapScopedFieldPolicySet.Profile,context,source.DisplaySpellId,source.SourceLevelRecordId,source.AnimationKey,rule.WindupMilliseconds,rule.RecoveryMilliseconds,context.ConsumedCooldownMilliseconds??rule.CooldownMilliseconds);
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
   intent=null;if(retired||busy||pending is not null||transfer is not null||state.Hp!=0)return false;
   try{NewConfiguredMapOwnedPlayerHealthProtocol.Validate(request);}catch(InvalidDataException){return false;}
   if(!Observe(out var owner)||request.Scope!=scope||request.WorldRevision!=owner.Position.Revision||request.LifeSequence!=state.LifeSequence||request.HealthRevision!=state.HealthRevision||request.DeathNonce!=state.DeathNonce||state.LifeSequence==long.MaxValue||scope.MapEpoch==long.MaxValue||owner.Position.Revision==long.MaxValue)return false;
   pending=intent=new(request.RequestId,new(scope,owner.Position.Revision,state.LifeSequence,state.HealthRevision,state.DeathNonce));return true;
  }
 }
 internal bool OwnsPendingRevive(NewFieldPlayerReviveIntent intent){lock(gate)return !retired&&intent is not null&&ReferenceEquals(pending,intent);}
 // Host must first perform a real same-map journal/entry transition. This method cannot refill HP.
 internal void RetireAfterReviveEntry(NewFieldPlayerReviveIntent intent)
 {lock(gate){if(intent is null||busy||retired||!ReferenceEquals(pending,intent))throw new InvalidOperationException("player_health_foreign_revive_intent");retired=true;pending=null;}}
 // The ticket is a server-owned once-only handoff, not a health DTO or packet credential.
 // Its origin pointer must be that exact authority's pending transfer, even if another Host
 // component manufactures a lookalike object. Dispose retires the old source but leaves the
 // ticket available to its one real target entry; disposing the ticket itself cancels it.
 internal sealed class TransferTicket:IDisposable
 {
  internal readonly NewMapScopedPlayerHealthAuthority Origin;
  internal readonly NewMapScopedFieldPolicyBundle Bundle;
  internal readonly NewMapScopedFieldPolicySet Target;
  internal readonly NewConfiguredWorldTravelProposal Proposal;
  internal readonly NewPlayerHealthState Before;
  internal readonly object Lease;
  internal readonly long Sequence;
  internal bool Used;
  internal TransferTicket(NewMapScopedPlayerHealthAuthority origin,NewMapScopedFieldPolicyBundle bundle,NewMapScopedFieldPolicySet target,NewConfiguredWorldTravelProposal proposal,NewPlayerHealthState before,object lease,long sequence)
  {Origin=origin;Bundle=bundle;Target=target;Proposal=proposal;Before=before;Lease=lease;Sequence=sequence;}
  public void Dispose(){lock(Origin.gate){Used=true;if(ReferenceEquals(Origin.transfer,this))Origin.transfer=null;}}
 }
 internal TransferTicket BeginTransfer(NewMapScopedFieldPolicyBundle bundle,NewMapScopedFieldPolicySet target,NewConfiguredWorldTravelProposal proposal,long sequence)
 {
  if(!Monitor.IsEntered(gate)||retired||busy||pending is not null||transfer is not null||state.Hp<=0||transferSequence==long.MaxValue||sequence!=transferSequence+1)throw new InvalidOperationException("player_health_transfer_current_alive_once");
  healthPolicy.RequireBundle(bundle);
  if(!ReferenceEquals(bundle.RequireMap(scope.MapId),skill)||!ReferenceEquals(bundle.RequireMap(target.MapId),target)||target.MapId==scope.MapId||!Observe(out var owner)||!owner.Alive||owner.Position!=proposal.Before||proposal.Before.ClientMapId!=scope.MapId||proposal.Before.MapEpoch!=scope.MapEpoch||proposal.Before.RuntimeMapId!=scope.RuntimeMapId||proposal.After.ClientMapId!=target.MapId||proposal.After.RuntimeMapId!=1_000_000+target.MapId||scope.MapEpoch==long.MaxValue||owner.Position.Revision==long.MaxValue||proposal.After.MapEpoch!=scope.MapEpoch+1||proposal.After.Revision!=owner.Position.Revision+1)
   throw new InvalidOperationException("player_health_transfer_owned_proposal");
  var before=state with{WorldRevision=owner.Position.Revision,Cause=null};
  transfer=new(this,bundle,target,proposal,before,owner.Lease,sequence);return transfer;
 }
 internal static NewMapScopedPlayerHealthAuthority AdoptTransfer(object gate,NewMapScopedFieldAiController controller,NewMapScopedFieldPolicySet skill,NewFieldPlayerHealthConfiguration policy,TransferTicket ticket,out NewPlayerHealthMessage message)
 {
  message=null!;
  if(ticket is null||!Monitor.IsEntered(gate)||!ReferenceEquals(gate,ticket.Origin.gate)||ticket.Used||!ticket.Origin.retired||!ReferenceEquals(ticket.Origin.transfer,ticket)||!ReferenceEquals(ticket.Target,skill)||!ReferenceEquals(ticket.Origin.healthPolicy,policy)||ReferenceEquals(ticket.Origin.controller,controller))throw new InvalidOperationException("player_health_exact_retired_transfer_ticket");
  policy.RequireBundle(ticket.Bundle);policy.RequireMember(skill);
  if(!controller.OwnsHostGate(gate)||!controller.TryObserveHealthOwner(out var owner)||!owner.Alive||!ReferenceEquals(owner.Lease,ticket.Lease)||owner.CharacterId!=ticket.Origin.binding.CharacterId||owner.ConnectionGeneration!=ticket.Before.Scope.ConnectionGeneration||owner.Position!=ticket.Proposal.After)throw new InvalidOperationException("player_health_transfer_live_target_owner");
  var next=new NewMapScopedPlayerHealthAuthority(gate,controller,skill,policy,ticket.Before.LifeSequence,ticket.Sequence,ticket.Before);
  var proof=new NewPlayerHealthTransferProof(ticket.Sequence,ticket.Bundle.Identity,ticket.Origin.skill.Identity,skill.Identity,ticket.Proposal.Portal.Key,ticket.Before.Scope,ticket.Before.WorldRevision,ticket.Before.LifeSequence,ticket.Before.HealthRevision,ticket.Before.Hp,ticket.Before.MaxHp,next.scope,next.state.WorldRevision);
  var result=new NewPlayerHealthMessage(2,NewConfiguredMapOwnedPlayerHealthProtocol.Mode,0,true,"Transferred",next.state,null,proof);
  NewConfiguredMapOwnedPlayerHealthProtocol.Validate(result);
  ticket.Used=true;ticket.Origin.transfer=null;message=result;return next;
 }
 public void Dispose(){lock(gate){if(busy)throw new InvalidOperationException("player_health_reentrant_dispose");retired=true;pending=null;}}
}
