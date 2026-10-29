using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One authenticated ordinary root; no client damage setter, Field controller or HP sidecar.
internal sealed class NewConfiguredOrdinaryPlayerLifeSession:IDisposable
{
 readonly object gate;readonly NewConfiguredManualLevelWorldSave save;readonly AggregateLease lease;
 readonly string character;readonly long connection;readonly Func<NewConfiguredWorldPosition> position;
 readonly Func<string> instance,checkpoint;readonly Func<bool> active;long lastRequest;bool retired,observing;NewOrdinaryPlayerLifeRevive? pending;NewOrdinaryPlayerLifeState? pendingPrevious;
 internal NewConfiguredOrdinaryPlayerLifeSession(object gate,NewConfiguredManualLevelWorldSave save,Func<NewConfiguredWorldPosition> position,Func<string> instance,Func<string> checkpoint,Func<bool> active)
 {
  this.gate=gate;this.save=save;this.position=position;this.instance=instance;this.checkpoint=checkpoint;this.active=active;
  lease=save.OwnerLease??throw new InvalidOperationException("ordinary_life_owner_lease");var root=save.Aggregate.Read();
  _=root.PlayerLife??throw new InvalidOperationException("ordinary_life_persistent_profile_required");character=root.CharacterId;connection=save.ConnectionGeneration;
 }
 void RequireCurrent()
 {bool current=active();if(retired||!current||save.IsFaulted||!ReferenceEquals(save.OwnerLease,lease)||save.ConnectionGeneration!=connection||save.Aggregate.Read().CharacterId!=character)throw new InvalidOperationException("ordinary_life_owner_retired");}
 internal bool IsAlive{get{lock(gate)return Snapshot().Hp>0;}}
 internal NewOrdinaryPlayerLifeState Snapshot()
 {
  lock(gate)
  {
   if(observing)throw new InvalidOperationException("ordinary_life_observer_reentrancy");observing=true;
   try
   {
    RequireCurrent();var root=save.Aggregate.Read();var p=position();var id=instance();var combatCheckpoint=checkpoint();
    if(!root.Maps.TryGetValue(p.ClientMapId,out var map)||map.After.InstanceId!=id||map.After.MapEpoch!=p.MapEpoch||map.After.MapId!=p.ClientMapId||map.AfterCheckpoint!=combatCheckpoint)throw new InvalidOperationException("ordinary_life_actual_combat_root_mismatch");var life=root.PlayerLife??throw new InvalidOperationException("ordinary_life_missing");
    var result=new NewOrdinaryPlayerLifeState(new(character,connection,p.ClientMapId,p.RuntimeMapId,p.MapEpoch,id),p.Revision,root.StoreRevision,root.AggregateSha256,life.LifeSequence,life.HealthRevision,life.Hp,life.MaxHp,life.Hp>0?"Alive":"Dead",life.DeathNonce??"");NewConfiguredOrdinaryPlayerLifeProtocol.Validate(result);
    bool current=active();var finalPosition=position();var finalInstance=instance();var finalCheckpoint=checkpoint();
    if(retired||!current||save.IsFaulted||!ReferenceEquals(save.OwnerLease,lease)||save.ConnectionGeneration!=connection||!ReferenceEquals(save.Aggregate.Read(),root)||finalPosition!=p||finalInstance!=id||finalCheckpoint!=combatCheckpoint)throw new InvalidOperationException("ordinary_life_snapshot_changed");return result;
   }
   finally{observing=false;}
  }
 }
 internal NewOrdinaryPlayerLifeMessage Read(NewOrdinaryPlayerLifeRead request)
 {
  lock(gate){NewConfiguredOrdinaryPlayerLifeProtocol.Validate(request);var current=Snapshot();bool valid=request.RequestId>lastRequest&&request.Scope==current.Scope&&request.WorldRevision==current.WorldRevision;if(valid)lastRequest=request.RequestId;return new(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,request.RequestId,valid,valid?"Snapshot":"Rejected:scope_or_sequence",current);}
 }
 internal bool TryBeginRevive(NewOrdinaryPlayerLifeRevive request,out NewOrdinaryPlayerLifeState previous)
 {
  lock(gate){NewConfiguredOrdinaryPlayerLifeProtocol.Validate(request);previous=Snapshot();bool valid=pending is null&&request.RequestId>lastRequest&&previous.Hp==0&&request.Scope==previous.Scope&&request.WorldRevision==previous.WorldRevision&&request.LifeSequence==previous.LifeSequence&&request.HealthRevision==previous.HealthRevision&&request.DeathNonce==previous.DeathNonce;if(valid){lastRequest=request.RequestId;pending=request;pendingPrevious=previous;}return valid;}
 }
 internal NewOrdinaryPlayerLifeMessage CompleteRevive(NewOrdinaryPlayerLifeRevive request,NewOrdinaryPlayerLifeState previous,NewConfiguredWorldPosition entry)
 {
  lock(gate){RequireCurrent();if(!ReferenceEquals(pending,request)||!ReferenceEquals(pendingPrevious,previous))throw new InvalidOperationException("ordinary_life_owned_revive_required");pending=null;pendingPrevious=null;var root=save.Aggregate.Read();var life=root.PlayerLife??throw new InvalidOperationException("ordinary_life_missing");
   if(position()!=entry||entry.ClientMapId!=previous.Scope.MapId||entry.MapEpoch!=checked(previous.Scope.MapEpoch+1)||entry.Revision!=checked(previous.WorldRevision+1)||life.LifeSequence!=previous.LifeSequence||life.HealthRevision!=previous.HealthRevision||life.Hp!=0||life.DeathNonce!=previous.DeathNonce)throw new InvalidOperationException("ordinary_life_revive_entry_changed");
   RequireCurrent();if(!ReferenceEquals(save.Aggregate.Read(),root))throw new InvalidOperationException("ordinary_life_revive_root_changed");
   // The real dead map entry has already committed. A failure here leaves a dead root.
   save.Aggregate.ReviveOrdinaryPlayer(lease,root,previous.LifeSequence,previous.HealthRevision,previous.DeathNonce,NewConfiguredQuest1201Save.Stored(entry));
   var result=new NewOrdinaryPlayerLifeMessage(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,request.RequestId,true,"Revived",Snapshot(),previous);NewConfiguredOrdinaryPlayerLifeProtocol.Validate(result);return result;
  }
 }
 public void Dispose(){lock(gate){retired=true;pending=null;pendingPrevious=null;}}
}
