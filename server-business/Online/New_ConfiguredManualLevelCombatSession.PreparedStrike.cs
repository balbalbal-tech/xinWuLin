using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Trusted Host observation only: never deserialize this or accept connection ownership from a packet.
internal sealed record NewPreparedStrikeHostFrame(object ConnectionOwner,bool ConnectionActive,bool RosterAcknowledged,bool MovementPending);
public sealed partial class NewConfiguredManualLevelCombatSession
{
 private sealed record PreparedStrikePending(NewPreparedStrikeStart Request,NewConfiguredWorldPosition Position,long Due,OrdinaryTargetWatch? TargetWatch);
 private Func<NewPreparedStrikeHostFrame>? preparedReadHost;
 private object? preparedConnection;
 private AggregateLease? preparedLease;
 private NewPreparedStrikeScope? preparedScope;
 private TimeProvider preparedClock=TimeProvider.System;
 private long preparedOrigin,preparedLastTimestamp,preparedSequence;
 private PreparedStrikePending? preparedPending;
 private NewPreparedStrikeStart? preparedLastRequest;
 private NewPreparedStrikeState? preparedTerminal;
 private bool preparedBound,preparedRetired,preparedSettling,preparedObserving,preparedOutcomeUnknown;
 internal bool PreparedStrikeBlocksOrdinaryAttack=>preparedPending is not null||preparedSettling||preparedObserving||preparedOutcomeUnknown;

 // Explicit server opt-in plus exact current gate and negotiated mode. This component registers no Host route.
 internal bool EnablePreparedStrike(object expectedHostGate,bool serverEnabled,string negotiatedMode,Func<NewPreparedStrikeHostFrame> readHost,TimeProvider? clock=null)
 {
  ArgumentNullException.ThrowIfNull(readHost);
  lock(gate)
  {
   if(!ReferenceEquals(expectedHostGate,gate)||!serverEnabled||negotiatedMode!=NewConfiguredPreparedStrikeProtocol.Mode||preparedBound||observedPreparedBound||observedPreparedObserving||observedPreparedSettling||preparedObserving||preparedSettling||IsFaulted||save.IsRuntimeFieldProfile||save.IsRuntimePrototypeProfile||save.Aggregate.StorageSchemaVersion is not(11 or 14))return false;
   preparedObserving=true;
   try
   {
   var root=save.Aggregate.Read();var p=position();var s=core.Snapshot();var frame=readHost();
   if(frame is null||frame.ConnectionOwner is null||!frame.ConnectionActive||save.OwnerLease is null||root.PlayerLife is not{Hp:>0,LifeSequence:>0} life||
      s.MapId!=p.ClientMapId||s.RuntimeMapId!=p.RuntimeMapId||s.MapEpoch!=p.MapEpoch||s.CharacterId!=root.CharacterId||position()!=p||!ReferenceEquals(save.Aggregate.Read(),root))return false;
   _=TalkFamilyOwnedJournal;
   preparedClock=clock??TimeProvider.System;preparedOrigin=preparedLastTimestamp=preparedClock.GetTimestamp();
   preparedScope=new(root.CharacterId,save.ConnectionGeneration,p.ClientMapId,p.MapEpoch,s.InstanceId,life.LifeSequence);NewConfiguredPreparedStrikeProtocol.Validate(preparedScope);
   preparedReadHost=readHost;preparedConnection=frame.ConnectionOwner;preparedLease=save.OwnerLease;preparedBound=true;return true;
   }finally{preparedObserving=false;}
  }
 }
 internal NewPreparedStrikeScope? PreparedStrikeScope{get{lock(gate)return preparedBound?preparedScope:null;}}
 private bool PreparedNow(out long now)
 {
  now=0;long timestamp=preparedClock.GetTimestamp();
  if(timestamp<preparedLastTimestamp)return false;
  double elapsed=preparedClock.GetElapsedTime(preparedOrigin,timestamp).TotalMilliseconds;
  if(!double.IsFinite(elapsed)||elapsed<0||elapsed>315360000000L)return false;
  preparedLastTimestamp=timestamp;now=(long)elapsed;return true;
 }
 private bool PreparedOwner(out NewConfiguredWorldPosition p,out string reason)
 {
  p=null!;reason="owner";
  if(!preparedBound||preparedRetired||preparedScope is not{} scope||preparedReadHost is null||preparedObserving)return false;
  preparedObserving=true;
  try
  {
   var frame=preparedReadHost();p=position();var root=save.Aggregate.Read();var snapshot=core.Snapshot();
   if(frame is null||!ReferenceEquals(frame.ConnectionOwner,preparedConnection)||!frame.ConnectionActive||!ReferenceEquals(save.OwnerLease,preparedLease)||
      save.ConnectionGeneration!=scope.ConnectionGeneration||root.CharacterId!=scope.CharacterId||snapshot.InstanceId!=scope.CombatInstanceId||
      p.ClientMapId!=scope.MapId||p.RuntimeMapId!=snapshot.RuntimeMapId||p.MapEpoch!=scope.MapEpoch||snapshot.MapId!=scope.MapId||snapshot.MapEpoch!=scope.MapEpoch)return false;
   if(!frame.RosterAcknowledged){reason="roster";return false;}
   if(frame.MovementPending){reason="moving";return false;}
   if(root.PlayerLife is not{Hp:>0} life||life.LifeSequence!=scope.PlayerLifeSequence){reason="player_life";return false;}
   _=TalkFamilyOwnedJournal;
   if(position()!=p||!ReferenceEquals(save.Aggregate.Read(),root)){reason="owner_changed";return false;}
   return true;
  }
  finally{preparedObserving=false;}
 }
 private bool PreparedTarget(NewConfiguredAll31Attack request,OrdinaryTargetWatch? targetWatch,out string reason)
 {
  reason="target";var target=core.Snapshot().Targets.SingleOrDefault(t=>t.Identity.EntityId==request.EntityId);
  if(target is null||target.Hp<=0||target.Generation!=request.Generation||target.Revision!=request.TargetRevision)return false;
  var root=save.Aggregate.Read();
  if(root.OrdinaryPoses is{} poses)
  {
   if(request.RuntimePoseRevision is not>0){reason="target_pose";return false;}
   if(targetWatch is null)
   {if(request.RuntimePoseRevision!=poses.PoseRevision){reason="target_pose";return false;}}
   else if(save.OwnerLease is not{} lease||!save.Aggregate.IsOrdinaryTargetWatchCurrent(targetWatch,lease,TalkFamilyOwnedJournal,root))
   {reason="target_pose";return false;}
  }
  return true;
 }
 private NewPreparedStrikeState? PreparedState(long now)
 {
  if(preparedPending is{} pending)
  {
   var r=pending.Request;return new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,r.Scope,r.PreparationSequence,r.Attack.RequestSequence,
    preparedSettling?"Settling":"Preparing",preparedSettling?"Settling":"Preparing",preparedSettling?0:(int)Math.Clamp(pending.Due-now,0,NewConfiguredPreparedStrikeProtocol.PreparationMilliseconds),null);
  }
  return preparedTerminal;
 }
 private NewPreparedStrikeReply PreparedReject(string code,long now=0)=>new(false,"Rejected:"+code,PreparedState(now));
 private NewPreparedStrikeState FinishPrepared(string phase,string code,NewConfiguredAll31AttackResult? result=null)
 {
  var pending=preparedPending;var r=pending?.Request??preparedLastRequest??throw new InvalidOperationException("prepared_terminal_without_request");
  preparedTerminal=new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,r.Scope,r.PreparationSequence,r.Attack.RequestSequence,phase,code,0,result);
  preparedPending=null;if(pending?.TargetWatch is{} watch)save.Aggregate.ReleaseOrdinaryTargetWatch(watch);return preparedTerminal;
 }
 internal NewPreparedStrikeReply StartPreparedStrike(NewPreparedStrikeStart request)
 {
  NewConfiguredPreparedStrikeProtocol.Validate(request);
  lock(gate)
  {
   if(!preparedBound||preparedRetired)return PreparedReject("not_negotiated");
   if(preparedOutcomeUnknown||IsFaulted){LockPreparedFault();return PreparedReject("outcome_unknown_locked");}
   if(preparedSettling||preparedObserving)return PreparedReject("busy");
   if(!PreparedNow(out long now)){RetirePreparedStrike("clock");return PreparedReject("clock");}
   if(request.Scope!=preparedScope)return PreparedReject("scope",now);
   if(request.PreparationSequence==preparedSequence)
    return request==preparedLastRequest?new(true,"Replay",PreparedState(now)):PreparedReject("sequence_conflict",now);
   if(request.PreparationSequence<preparedSequence)return PreparedReject("stale_sequence",now);
   if(preparedPending is not null)return PreparedReject("busy",now);
   if(!PreparedOwner(out var p,out var reason))return PreparedReject(reason,now);
   if(request.Attack.WorldRevision!=p.Revision||request.Attack.RequestSequence<=lastRequest)return PreparedReject("attack_scope_or_sequence",now);
   if(!PreparedTarget(request.Attack,null,out reason))return PreparedReject(reason,now);
   long due=checked(now+NewConfiguredPreparedStrikeProtocol.PreparationMilliseconds);
   OrdinaryTargetWatch? targetWatch=null;
   var targetRoot=save.Aggregate.Read();
   if(save.Aggregate.StorageSchemaVersion==14&&targetRoot.OrdinaryPoses is not null)
   {
    try
    {
     var lease=save.OwnerLease??throw new InvalidOperationException("prepared_strike_watch_owner_required");
     targetWatch=save.Aggregate.CaptureOrdinaryTargetWatch(lease,TalkFamilyOwnedJournal,targetRoot,request.Attack.EntityId,request.Attack.Generation,
      request.Attack.TargetRevision,request.Attack.RuntimePoseRevision!.Value);
    }
    catch(XinWuLin.NewQuest1201.Persistence.QuestStoreConflictException){return PreparedReject("target_pose",now);}
   }
   preparedSequence=request.PreparationSequence;preparedLastRequest=request;preparedTerminal=null;
   preparedPending=new(request,p,due,targetWatch);
   return new(true,"Preparing",PreparedState(now));
  }
 }
 // Read is never a settlement trigger. Caller still owns complete-health reconciliation after Committed.
 internal NewPreparedStrikeReply ReadPreparedStrike(NewPreparedStrikeControl request)
 {
  NewConfiguredPreparedStrikeProtocol.Validate(request);
  lock(gate)
  {
   if(!preparedBound||request.Scope!=preparedScope)return PreparedReject("scope");
   if(request.PreparationSequence!=preparedSequence)return PreparedReject("unknown_preparation");
   if(IsFaulted){LockPreparedFault();return new(true,"OutcomeUnknownLocked",preparedTerminal);}
   if(preparedSettling||preparedObserving)return new(true,"Settling",PreparedState(0));
   if(!PreparedNow(out long now)){RetirePreparedStrike("clock");return new(true,"Retired",PreparedState(0));}
   return new(true,"Snapshot",PreparedState(now));
  }
 }
 internal NewPreparedStrikeReply CancelPreparedStrike(NewPreparedStrikeControl request)
 {
  NewConfiguredPreparedStrikeProtocol.Validate(request);
  lock(gate)
  {
   if(!preparedBound||request.Scope!=preparedScope||request.PreparationSequence!=preparedSequence)return PreparedReject("scope_or_sequence");
   if(preparedOutcomeUnknown||IsFaulted){LockPreparedFault();return PreparedReject("outcome_unknown_locked");}
   if(preparedSettling||preparedObserving)return PreparedReject("settling");
   if(preparedPending is null)return new(true,"Terminal",preparedTerminal);
   // The serialized cancel wins until the actual settlement call begins, even if the due timestamp has passed.
   return new(true,"Cancelled",FinishPrepared("Cancelled","Cancelled:explicit"));
  }
 }
 // Must be called independently of ordinary Tick's stationary/respawn schedule by the future Host integration.
 internal NewPreparedStrikeState? AdvancePreparedStrike()
 {
  lock(gate)
  {
   if(preparedPending is not{} pending||preparedSettling||preparedObserving)return preparedTerminal;
   try
   {
   if(preparedOutcomeUnknown||IsFaulted){preparedOutcomeUnknown=true;return FinishPrepared("OutcomeUnknown","OutcomeUnknown:owner_fault");}
   if(!PreparedNow(out long now)){RetirePreparedStrike("clock");return preparedTerminal;}
   if(!PreparedOwner(out var p,out var reason)||p!=pending.Position)return FinishPrepared("Cancelled","Cancelled:"+(reason=="owner"&&p!=pending.Position?"position":reason));
   if(!PreparedTarget(pending.Request.Attack,pending.TargetWatch,out reason))return FinishPrepared("Cancelled","Cancelled:"+reason);
   if(now<pending.Due)return PreparedState(now);
   preparedSettling=true;
    // Private existing owned path, not a global bypass flag. Public Attack stays blocked throughout callbacks.
    var result=AttackOwned(pending.Request.Attack);
    if(result.Code=="Committed")return FinishPrepared("Committed","Committed",result);
    if(result.Code.StartsWith("Rejected:",StringComparison.Ordinal))return FinishPrepared("Rejected",result.Code,result);
    preparedOutcomeUnknown=true;return FinishPrepared("OutcomeUnknown","OutcomeUnknown:attack_result");
   }
   catch
   {
    // Even if in-memory HP has not changed, save publication may already have happened. No retry or cancellation.
    preparedOutcomeUnknown=true;return FinishPrepared("OutcomeUnknown","OutcomeUnknown:settlement_exception");
   }
   finally{preparedSettling=false;}
  }
 }
 private void LockPreparedFault()
 {
  preparedOutcomeUnknown=true;
  if(preparedPending is not null&&!preparedSettling)FinishPrepared("OutcomeUnknown","OutcomeUnknown:owner_fault");
 }
 private void RetirePreparedStrike(string reason)
 {
  preparedRetired=true;
  if(preparedPending is not null&&!preparedSettling&&!preparedOutcomeUnknown)FinishPrepared("Cancelled","Cancelled:"+reason);
 }
 private NewConfiguredAll31AttackResult PreparedOrdinaryRejected(NewConfiguredAll31Attack request)
 {
  var p=position();var s=core.Snapshot();return new(1,request.RequestSequence,p.ClientMapId,p.MapEpoch,p.Revision,"Rejected:prepared_strike_busy",s.InstanceId,s.Revision,core.Checkpoint);
 }
}

// Separate opt-in observed v2 owner. No Host registration.

// Trusted Host observation only: never deserialize this or accept connection ownership from a packet.
internal sealed record NewObservedPreparedStrikeHostFrame(object ConnectionOwner,bool ConnectionActive,bool RosterAcknowledged,bool MovementPending);
public sealed partial class NewConfiguredManualLevelCombatSession
{
 private sealed record ObservedPreparedStrikePending(NewObservedPreparedStrikeStart Request,NewConfiguredWorldPosition Position,long Due,ObservedCommitContext Context);
 private Func<NewObservedPreparedStrikeHostFrame>? observedPreparedReadHost;
 private object? observedPreparedConnection;
 private AggregateLease? observedPreparedLease;
 private NewObservedPreparedStrikeScope? observedPreparedScope;
 private TimeProvider observedPreparedClock=TimeProvider.System;
 private long observedPreparedOrigin,observedPreparedLastTimestamp,observedPreparedSequence;
 private ObservedPreparedStrikePending? observedPreparedPending;
 private NewObservedPreparedStrikeStart? observedPreparedLastRequest;
 private NewObservedPreparedStrikeState? observedPreparedTerminal;
 private bool observedPreparedBound,observedPreparedRetired,observedPreparedSettling,observedPreparedObserving,observedPreparedOutcomeUnknown;
 internal bool ObservedPreparedStrikeBlocksOrdinaryAttack=>observedPreparedPending is not null||observedPreparedSettling||observedPreparedObserving||observedPreparedOutcomeUnknown;

 // Explicit server opt-in plus exact current gate and negotiated mode. This component registers no Host route.
 internal bool EnableObservedPreparedStrike(object expectedHostGate,bool serverEnabled,string negotiatedMode,Func<NewObservedPreparedStrikeHostFrame> readHost,TimeProvider? clock=null)
 {
  ArgumentNullException.ThrowIfNull(readHost);
  lock(gate)
  {
   if(!ReferenceEquals(expectedHostGate,gate)||!serverEnabled||negotiatedMode!=NewConfiguredObservedPreparedStrikeProtocol.Mode||observedPreparedBound||preparedBound||preparedObserving||preparedSettling||observedPreparedObserving||observedPreparedSettling||IsFaulted||save.IsRuntimeFieldProfile||save.IsRuntimePrototypeProfile||save.Aggregate.StorageSchemaVersion!=14)return false;
   observedPreparedObserving=true;
   try
   {
   var root=save.Aggregate.Read();var p=position();var s=core.Snapshot();var frame=readHost();
   if(frame is null||frame.ConnectionOwner is null||!frame.ConnectionActive||save.OwnerLease is null||root.PlayerLife is not{Hp:>0,LifeSequence:>0} life||
      s.MapId!=p.ClientMapId||s.RuntimeMapId!=p.RuntimeMapId||s.MapEpoch!=p.MapEpoch||s.CharacterId!=root.CharacterId||position()!=p||!ReferenceEquals(save.Aggregate.Read(),root))return false;
   _=TalkFamilyOwnedJournal;
   observedPreparedClock=clock??TimeProvider.System;observedPreparedOrigin=observedPreparedLastTimestamp=observedPreparedClock.GetTimestamp();
   observedPreparedScope=new(root.CharacterId,save.ConnectionGeneration,p.ClientMapId,p.MapEpoch,s.InstanceId,life.LifeSequence);NewConfiguredObservedPreparedStrikeProtocol.Validate(observedPreparedScope);
   observedPreparedReadHost=readHost;observedPreparedConnection=frame.ConnectionOwner;observedPreparedLease=save.OwnerLease;observedPreparedBound=true;return true;
   }finally{observedPreparedObserving=false;}
  }
 }
 internal NewObservedPreparedStrikeScope? ObservedPreparedStrikeScope{get{lock(gate)return observedPreparedBound?observedPreparedScope:null;}}
 private bool ObservedPreparedNow(out long now)
 {
  now=0;long timestamp=observedPreparedClock.GetTimestamp();
  if(timestamp<observedPreparedLastTimestamp)return false;
  double elapsed=observedPreparedClock.GetElapsedTime(observedPreparedOrigin,timestamp).TotalMilliseconds;
  if(!double.IsFinite(elapsed)||elapsed<0||elapsed>315360000000L)return false;
  observedPreparedLastTimestamp=timestamp;now=(long)elapsed;return true;
 }
 private bool ObservedPreparedOwner(out NewConfiguredWorldPosition p,out string reason)
 {
  p=null!;reason="owner";
  if(!observedPreparedBound||observedPreparedRetired||observedPreparedScope is not{} scope||observedPreparedReadHost is null||observedPreparedObserving)return false;
  observedPreparedObserving=true;
  try
  {
   var frame=observedPreparedReadHost();p=position();var root=save.Aggregate.Read();var snapshot=core.Snapshot();
   if(frame is null||!ReferenceEquals(frame.ConnectionOwner,observedPreparedConnection)||!frame.ConnectionActive||!ReferenceEquals(save.OwnerLease,observedPreparedLease)||
      save.ConnectionGeneration!=scope.ConnectionGeneration||root.CharacterId!=scope.CharacterId||snapshot.InstanceId!=scope.CombatInstanceId||
      p.ClientMapId!=scope.MapId||p.RuntimeMapId!=snapshot.RuntimeMapId||p.MapEpoch!=scope.MapEpoch||snapshot.MapId!=scope.MapId||snapshot.MapEpoch!=scope.MapEpoch)return false;
   if(!frame.RosterAcknowledged){reason="roster";return false;}
   if(frame.MovementPending){reason="moving";return false;}
   if(root.PlayerLife is not{Hp:>0} life||life.LifeSequence!=scope.PlayerLifeSequence){reason="player_life";return false;}
   _=TalkFamilyOwnedJournal;
   if(position()!=p||!ReferenceEquals(save.Aggregate.Read(),root)){reason="owner_changed";return false;}
   return true;
  }
  finally{observedPreparedObserving=false;}
 }
 private bool ObservedPreparedTarget(NewConfiguredAll31Attack request,out string reason)
 {
  reason="target";var target=core.Snapshot().Targets.SingleOrDefault(t=>t.Identity.EntityId==request.EntityId);
  if(target is null||target.Hp<=0||target.Generation!=request.Generation||target.Revision!=request.TargetRevision)return false;
  var root=save.Aggregate.Read();
  if(root.OrdinaryPoses is null||request.RuntimePoseRevision is not>0){reason="target_pose";return false;}
  return true;
 }
 private NewObservedPreparedStrikeState? ObservedPreparedState(long now)
 {
  if(observedPreparedPending is{} pending)
  {
   var r=pending.Request;return new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,NewConfiguredObservedPreparedStrikeProtocol.Slot,r.Scope,r.PreparationSequence,r.Attack.RequestSequence,
    observedPreparedSettling?"Settling":"Preparing",observedPreparedSettling?"Settling":"Preparing",observedPreparedSettling?0:(int)Math.Clamp(pending.Due-now,0,NewConfiguredObservedPreparedStrikeProtocol.PreparationMilliseconds),null);
  }
  return observedPreparedTerminal;
 }
 private NewObservedPreparedStrikeReply ObservedPreparedReject(string code,long now=0)=>new(false,"Rejected:"+code,ObservedPreparedState(now));
 private NewObservedPreparedStrikeState FinishObservedPrepared(string phase,string code,NewConfiguredAll31AttackResult? result=null)
 {
  var r=observedPreparedPending?.Request??observedPreparedLastRequest??throw new InvalidOperationException("observedPrepared_terminal_without_request");
  observedPreparedTerminal=new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,NewConfiguredObservedPreparedStrikeProtocol.Slot,r.Scope,r.PreparationSequence,r.Attack.RequestSequence,phase,code,0,result);
  var detached=observedPreparedPending;observedPreparedPending=null;
  try{return observedPreparedTerminal;}finally{save.Aggregate.RetireObservedCommitContext(detached?.Context);}
 }
 internal NewObservedPreparedStrikeReply StartObservedPreparedStrike(NewObservedPreparedStrikeStart request)
 {
  NewConfiguredObservedPreparedStrikeProtocol.Validate(request);
  lock(gate)
  {
   if(!observedPreparedBound||observedPreparedRetired)return ObservedPreparedReject("not_negotiated");
   if(observedPreparedOutcomeUnknown||IsFaulted){LockObservedPreparedFault();return ObservedPreparedReject("outcome_unknown_locked");}
   if(observedPreparedSettling||observedPreparedObserving)return ObservedPreparedReject("busy");
   if(!ObservedPreparedNow(out long now)){RetireObservedPreparedStrike("clock");return ObservedPreparedReject("clock");}
   if(request.Scope!=observedPreparedScope)return ObservedPreparedReject("scope",now);
   if(request.PreparationSequence==observedPreparedSequence)
    return request==observedPreparedLastRequest?new(true,"Replay",ObservedPreparedState(now)):ObservedPreparedReject("sequence_conflict",now);
   if(request.PreparationSequence<observedPreparedSequence)return ObservedPreparedReject("stale_sequence",now);
   if(observedPreparedPending is not null)return ObservedPreparedReject("busy",now);
   if(!ObservedPreparedOwner(out var p,out var reason))return ObservedPreparedReject(reason,now);
   if(request.Attack.WorldRevision!=p.Revision||request.Attack.RequestSequence<=lastRequest)return ObservedPreparedReject("attack_scope_or_sequence",now);
   if(!ObservedPreparedTarget(request.Attack,out reason))return ObservedPreparedReject(reason,now);
   var original=new XinWuLin.All31Combat.ObservedAttackRequest(new(request.Attack.RequestSequence,request.Attack.MapId,request.Attack.MapEpoch,request.Attack.WorldRevision,request.Attack.EntityId,request.Attack.Generation,request.Attack.TargetRevision),request.Attack.RuntimePoseRevision!.Value);
   ObservedCommitContext context;
   try{context=save.Aggregate.CaptureObservedCommitContext(save.OwnerLease!,TalkFamilyOwnedJournal,save.Aggregate.Read(),original);}
   catch(XinWuLin.NewQuest1201.Persistence.QuestStoreConflictException){return ObservedPreparedReject("capture_scope",now);}
   observedPreparedSequence=request.PreparationSequence;observedPreparedLastRequest=request;observedPreparedTerminal=null;
   observedPreparedPending=new(request,p,checked(now+NewConfiguredObservedPreparedStrikeProtocol.PreparationMilliseconds),context);
   return new(true,"Preparing",ObservedPreparedState(now));
  }
 }
 // Read is never a settlement trigger. Caller still owns complete-health reconciliation after Committed.
 internal NewObservedPreparedStrikeReply ReadObservedPreparedStrike(NewObservedPreparedStrikeControl request)
 {
  NewConfiguredObservedPreparedStrikeProtocol.Validate(request);
  lock(gate)
  {
   if(!observedPreparedBound||request.Scope!=observedPreparedScope)return ObservedPreparedReject("scope");
   if(request.PreparationSequence!=observedPreparedSequence)return ObservedPreparedReject("unknown_preparation");
   if(IsFaulted){LockObservedPreparedFault();return new(true,"OutcomeUnknownLocked",observedPreparedTerminal);}
   if(observedPreparedSettling||observedPreparedObserving)return new(true,"Settling",ObservedPreparedState(0));
   if(!ObservedPreparedNow(out long now)){RetireObservedPreparedStrike("clock");return new(true,"Retired",ObservedPreparedState(0));}
   return new(true,"Snapshot",ObservedPreparedState(now));
  }
 }
 internal NewObservedPreparedStrikeReply CancelObservedPreparedStrike(NewObservedPreparedStrikeControl request)
 {
  NewConfiguredObservedPreparedStrikeProtocol.Validate(request);
  lock(gate)
  {
   if(!observedPreparedBound||request.Scope!=observedPreparedScope||request.PreparationSequence!=observedPreparedSequence)return ObservedPreparedReject("scope_or_sequence");
   if(observedPreparedOutcomeUnknown||IsFaulted){LockObservedPreparedFault();return ObservedPreparedReject("outcome_unknown_locked");}
   if(observedPreparedSettling||observedPreparedObserving)return ObservedPreparedReject("settling");
   if(observedPreparedPending is null)return new(true,"Terminal",observedPreparedTerminal);
   // The serialized cancel wins until the actual settlement call begins, even if the due timestamp has passed.
   return new(true,"Cancelled",FinishObservedPrepared("Cancelled","Cancelled:explicit"));
  }
 }
 // Must be called independently of ordinary Tick's stationary/respawn schedule by the future Host integration.
 internal NewObservedPreparedStrikeState? AdvanceObservedPreparedStrike()
 {
  lock(gate)
  {
   if(observedPreparedPending is not{} pending||observedPreparedSettling||observedPreparedObserving)return observedPreparedTerminal;
   try
   {
   if(observedPreparedOutcomeUnknown||IsFaulted){observedPreparedOutcomeUnknown=true;return FinishObservedPrepared("OutcomeUnknown","OutcomeUnknown:owner_fault");}
   if(!ObservedPreparedNow(out long now)){RetireObservedPreparedStrike("clock");return observedPreparedTerminal;}
   if(!ObservedPreparedOwner(out var p,out var reason)||p!=pending.Position)return FinishObservedPrepared("Cancelled","Cancelled:"+(reason=="owner"&&p!=pending.Position?"position":reason));
   if(!ObservedPreparedTarget(pending.Request.Attack,out reason))return FinishObservedPrepared("Cancelled","Cancelled:"+reason);
   if(now<pending.Due)return ObservedPreparedState(now);
   observedPreparedSettling=true;
    // Private existing owned path, not a global bypass flag. Public Attack stays blocked throughout callbacks.
    var result=AttackOwned(pending.Request.Attack,pending.Context);
    if(result.Code=="Committed")return FinishObservedPrepared("Committed","Committed",result);
    if(result.Code.StartsWith("Rejected:",StringComparison.Ordinal))return FinishObservedPrepared("Rejected",result.Code,result);
    observedPreparedOutcomeUnknown=true;return FinishObservedPrepared("OutcomeUnknown","OutcomeUnknown:attack_result");
   }
   catch
   {
    // Even if in-memory HP has not changed, save publication may already have happened. No retry or cancellation.
    observedPreparedOutcomeUnknown=true;return FinishObservedPrepared("OutcomeUnknown","OutcomeUnknown:settlement_exception");
   }
   finally{if(observedPreparedSettling){observedPreparedSettling=false;save.Aggregate.RetireObservedCommitContext(pending.Context);}}
  }
 }
 private void LockObservedPreparedFault()
 {
  observedPreparedOutcomeUnknown=true;
  if(observedPreparedPending is not null&&!observedPreparedSettling)FinishObservedPrepared("OutcomeUnknown","OutcomeUnknown:owner_fault");
 }
 private void RetireObservedPreparedStrike(string reason)
 {
  observedPreparedRetired=true;
  if(observedPreparedPending is not null&&!observedPreparedSettling)
  {
   // A Store/core failure may precede this owner's next Read/Advance. Retirement cannot relabel uncertainty as cancellation.
   if(observedPreparedOutcomeUnknown||IsFaulted)LockObservedPreparedFault();
   else FinishObservedPrepared("Cancelled","Cancelled:"+reason);
  }
 }
 private NewConfiguredAll31AttackResult ObservedPreparedOrdinaryRejected(NewConfiguredAll31Attack request)
 {
  var p=position();var s=core.Snapshot();return new(1,request.RequestSequence,p.ClientMapId,p.MapEpoch,p.Revision,"Rejected:observedPrepared_strike_busy",s.InstanceId,s.Revision,core.Checkpoint);
 }
}
