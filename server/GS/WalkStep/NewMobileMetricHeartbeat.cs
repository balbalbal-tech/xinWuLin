using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public enum NewMobileAdmissionMode { IdleV1, MetricV1, MetricRepeatedV1 }
public static class NewMobileMetricProfile
{
 public static string DefinitionFor(MobileMapDefinition map,bool repeated) => (repeated?NewMobileRepeatedMetricProfile.Definition:Definition).Replace("map=100;scene=10025;",$"map={map.SourceGsMapId};scene={map.ResourceMapId};",StringComparison.Ordinal)+(map.AllowsPortalTravel?";portal=25-8-radius2-v1":"");
 public static string HashFor(MobileMapDefinition map,bool repeated) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(DefinitionFor(map,repeated)))).ToLowerInvariant();
 public const string PolicyId="new-mobile-metric-v1";
 public const string WorldPolicy="new-mobile-owned-navmesh10025-no-gameplay-triggers-v1";
 public const string Definition="new-mobile-metric-v1;speed=4/18;R=18;map=100;scene=10025;nav=validated-provider;trigger=explicit-none;resources=restored-bounded;one-path-per-selection;mirror=away-from-zero;interrupted-path=resume-idle";
 public static string Hash {get;}=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Definition))).ToLowerInvariant();
}
// NEW isolated policy. No host selection, save schema or wire materialization is enabled here.
public static class NewMobileRepeatedMetricProfile
{
 public const string PolicyId="new-mobile-metric-repeated-v1";
 public const string Definition="new-mobile-metric-repeated-v1;speed=4/18;R=18;map=100;scene=10025;nav=validated-provider;trigger=explicit-none;resources=restored-bounded;fifo=source5-onepop-remaininggt1;current=persistent;sequence=execution;mirror=away-from-zero;interrupted-path=resume-idle;refusal=freeze;wire=unbound";
 public static string Hash {get;}=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Definition))).ToLowerInvariant();
}
public sealed record NewMobileMetricQueueInspection(int PendingCount,ulong LastToken,ulong ExecutionSequence,ulong? CurrentToken,ulong? RouteToken,MetricPoint? CurrentTarget);
public sealed record NewMobileResourceState(int Hp,int MaxHp,int Mp,int MaxMp,int Third,int MaxThird,
 int Counter18D4=2,ushort Word18B4=0,int Idle18C4=0,int Counter18B0=0,int Counter18CC=0);
public sealed record NewMobileMetricSnapshot(MetricState State,NewMobileResourceState Resources,long RootRevision,ulong WorldRevision,string PolicyId,string WorldPolicy)
{
 // Actual held-root read at this capture point; establishment callbacks receive
 // this snapshot before the action callback, without reentering CaptureMetric.
 public int HeldRootFlagsAt138 { get; init; }
 public bool IsPracticeDead { get; init; }
}
public sealed record NewMobileMetricEvent(string Kind,ulong Identity,MetricPoint Position,MetricFacing Facing);
public sealed record NewMobileMetricHeartbeatResult(FiniteHeartbeatResult Heartbeat,NewMobileMetricSnapshot Snapshot,IReadOnlyList<NewMobileMetricEvent> Events);
public sealed record NewMobileQueueResult(bool Accepted,string Code,bool SourceSuffixExecuted=false);

public sealed partial class FiniteWalkAuthority
{
 private MetricState? metric;
 private readonly Dictionary<ulong,MetricQueued> metricLedger=new();
 private sealed record MetricQueued(ulong Token,int Kind,MetricPoint Target,long InsertVersion,IReadOnlyList<MetricPoint>? SuppliedPoints=null);
 private ulong metricToken,metricWorldRevision,metricEventIdentity;
 private bool metricPathUsed,metricRepeated;
 private ulong metricExecutionSequence;
 private MetricQueued? metricCurrent;
 // Exact current-command source speed metadata; only the typed ordinary wander domain writes it.
 private int metricOrdinaryCurrentSpeed;
 private ulong? metricRouteToken;
 private readonly List<NewMobileMetricEvent> metricEvents=new();
 internal void BindMetric(MetricNavigation navigation,MetricLifetime lifetime,MetricPoint point,MetricFacing facing,uint speedEpoch,bool repeated=false)
 {
  lock(state.Gate)
  {
   RefuseReentry();RequireLiveHeldBinding();
   if(metric is not null || heldRoot is null || speedEpoch==0 || state.Queue.Count!=0)throw new InvalidOperationException("Invalid metric binding.");
   RequireMirror(point,navigation.Map);var initial=MetricState.Initial(lifetime,point,facing,navigation);
   var binding=new MetricSpatialBinding(this,navigation,speedEpoch,heldRoot,point);
   metricRepeated=repeated;metric=initial;metricSpatial=binding;
   BindMetricQueuedZeroSkillDomain();
   // Explicitly unknown live native spatial bytes. Historical construction seed is not authority.
   state.Data=state.Data with {Location=default,Context=default};
  }
 }
 private WalkWorldSnapshot UnavailableNativeWorld()=>new(root.Identity+"/native-world-unavailable-in-metric-mode",revision,-1,-1,0,0,0,new uint?[512],new int?[512],new byte?[512],new byte?[512],new byte?[512],"NEW metric mode: native world/occupancy unavailable; use CaptureMetric and owned metric membership");
 private void RetireMetric(){CancelMetricSpatialTransfer();metricLedger.Clear();metricCurrent=null;metricCompletedCurrent=null;metricOrdinaryCurrentSpeed=0;metricRouteToken=null;metricSpatial?.Revoke();}
 private void RequireMirror(MetricPoint point) => RequireMirror(point,metricNavigation!.Map);
 private static void RequireMirror(MetricPoint point,MobileMapDefinition map)
 {if(!MetricProjection.TryBusinessMirror(point,map,out var m) || m.XQ16<65536 || m.YQ16<65536 || m.XQ16>100000L*65536 || m.YQ16>100000L*65536)throw new InvalidOperationException("Metric point outside nonnegative business mirror domain.");}
 internal NewMobileQueueResult QueueMetric(uint epoch,MetricPoint target,bool stop,Func<int,uint?>? readActualPlayerFlags=null,Func<uint>? readSourceGlobalFrame=null,IReadOnlyList<MetricPoint>? suppliedPoints=null)
 {
  lock(state.Gate)
  {
   RefuseReentry();RequireLiveHeldBinding();
   if(metricPracticeDead)return new(false,"metric_practice_dead");
   if(metric is null || metricNavigation is null || epoch!=metricSpeedEpoch)return new(false,"metric_epoch_or_mode");
   if(suppliedPoints is not null && (stop || !metricRepeated || ordinaryWanderPoint is not null ||
    !(metricNavigation.Map.MobileMapId==25 || metricNavigation.Map.MobileMapId==8&&metricNavigation.Map.AllowsPortalTravel) ||
    !state.Data.Flags138.IsKnown || (state.Data.Flags138.Value&0x200)==0))return new(false,"metric_supplied_path_mode");
   IReadOnlyList<MetricPoint>? acceptedPoints=null;
   var sourcePrefixRejection=RejectMetricQueuedSourcePrefix(stop,readActualPlayerFlags);
   if(sourcePrefixRejection is not null)return new(false,sourcePrefixRejection);
   if(stop && !metricRepeated)
   {
    if(metricLedger.Values.Any(x=>x.Kind==1))return new(false,"metric_stop_pending");
    if(!metric.Moving && !metricLedger.Values.Any(x=>x.Kind==2))return new(false,"metric_already_idle");
   }
   else if(!stop)
   {
    if(!metricRepeated && (metricPathUsed || metric.Moving || metricLedger.Count!=0))return new(false,"metric_one_path_per_selection");
    MetricRoute? route;string code;
    bool valid=suppliedPoints is null?metricNavigation.TryPlan(metric.Position,target,out route,out code):metricNavigation.TryAcceptPath(metric.Position,target,suppliedPoints,out route,out code);
    if(!valid)return new(false,code);
    if(suppliedPoints is not null)acceptedPoints=route!.Waypoints;
    try {RequireMirror(target);foreach(var p in route!.Waypoints)RequireMirror(p);}catch(InvalidOperationException){return new(false,"metric_mirror_domain");}
   }
   if(readSourceGlobalFrame is not null&&revision==long.MaxValue)throw new OverflowException("Queue suffix revision exhausted before FIFO store.");
   if(metricToken==ulong.MaxValue)throw new OverflowException("Metric command token exhausted.");
   ulong token=metricToken+1;int kind=stop?1:2;
   // NEW opaque local token, not GS coordinates or speeds. Source kind is unchanged.
   var raw=new Recovered_RawNpcCommand(kind,unchecked((int)(uint)token),unchecked((int)(uint)(token>>32)),0,0x4d455452,1);
   metricLedger.EnsureCapacity(5);
   var metadata=new MetricQueued(token,kind,target,checked(state.Queue.MutationVersion+1),acceptedPoints);
   var stored=state.Queue.Recovered_StoreRaw(raw);
   if(stored!=Recovered_RawCommandStoreResult.StoredLocally)return new(false,"metric_fifo_full");
   metricLedger.Add(token,metadata);metricToken=token;
   if(!stop)metricPathUsed=true;
   if(readSourceGlobalFrame is not null)ApplyMetricQueuedSuffix(token,readSourceGlobalFrame);
   return new(true,"queued_actual_source_fifo",SourceSuffixExecuted:readSourceGlobalFrame is not null);
  }
 }
 // Re-anchor the SAME received ordered list at actual execution position, without
 // teleporting to wire Position or replacing it with a newly planned target path.
 private bool TryPlanQueuedMetric(MetricQueued command,out MetricRoute? route,out string code) => command.SuppliedPoints is {} points
  ?metricNavigation!.TryAcceptPath(metric!.Position,command.Target,points,out route,out code)
  :metricNavigation!.TryPlan(metric!.Position,command.Target,out route,out code);
 private void ReserveMetricFrame(AcceptedCoreFrame frame)
 {
  if(metric is null)return;
  if(metric.Revision>ulong.MaxValue-3 || metricWorldRevision>ulong.MaxValue-3 || metricEventIdentity>ulong.MaxValue-3 || (!metricRepeated && metricToken==ulong.MaxValue) || metricExecutionSequence>ulong.MaxValue-3)
   throw new OverflowException("Metric revisions exhausted before source prefix.");
  ReadCurrentMetricWorld();ValidateMetricLedger();metricEvents.EnsureCapacity(3);metricFrame=frame;metricEvents.Clear();
 }
 private void ReadCurrentMetricWorld()
 {
  if(metric is null || metricNavigation is null || heldRoot is null || !registrationLive || metricMembers.Count!=1 ||
   !metricMembers.TryGetValue(heldRoot,out var point) || point!=metric.Position || !metricNavigation.Contains(point))
   throw new InvalidOperationException("NEW metric membership/navigation authority invalid.");
  RequireMirror(point);
 }
 private void ValidateMetricLedger()
 {
  if(metricLedger.Count!=state.Queue.Count)throw new InvalidOperationException("Metric pending ledger/FIFO mismatch.");
  if(metricRepeated && metricCurrent is {} q)
  {
   var raw=state.Data.C;
   if(!raw.IsKnown || raw.Value.KindAt0x00!=q.Kind || raw.Value.OperandAt0x04!=unchecked((int)(uint)q.Token) || raw.Value.OperandAt0x08!=unchecked((int)(uint)(q.Token>>32)) || raw.Value.OperandAt0x0c!=(ordinaryWanderPoint is null?0:metricOrdinaryCurrentSpeed) || raw.Value.OperandAt0x10!=0x4d455452 || raw.Value.OperandAt0x14!=1)
    throw new InvalidOperationException("Persistent current metadata/raw command mismatch.");
  }
 }
 internal NewMobileMetricQueueInspection InspectMetricQueue()
 {lock(state.Gate){RefuseReentry();RequireLiveHeldBinding();ValidateMetricLedger();return new(metricLedger.Count,metricToken,metricExecutionSequence,metricCurrent?.Token,metricRouteToken,metricCurrent?.Target);}}
 private ulong MetricSequence(ulong fifoToken)=>metricRepeated?checked(++metricExecutionSequence):fifoToken;
 private readonly record struct MetricCommitFence(long RootRevision,ulong WorldRevision,AcceptedCoreFrame Frame,MetricLifetime Lifetime,ulong MetricRevision);
 private MetricCommitFence ValidateMetricPlan(MetricActionPlan plan)
 {
  if(metric is null || !ReferenceEquals(plan.Expected,metric) || plan.Proposed.Lifetime!=metric.Lifetime || metricFrame is null ||
   !busy || !state.Visiting || !registrationLive || !ReferenceEquals(metricAdapter?.Authority,this))throw new InvalidOperationException("Private metric CAS failed.");
  ReadCurrentMetricWorld();RequireMirror(plan.Proposed.Position);
  if(!metricNavigation!.Contains(plan.Proposed.Position) || plan.Proposed.Revision!=checked(metric.Revision+1))throw new InvalidOperationException("Metric proposal outside navigation/revision.");
  return new(revision,metricWorldRevision,metricFrame,metric.Lifetime,metric.Revision);
 }
 private void CommitMetric(MetricActionPlan plan,MetricCommitFence fence)
 {
  if(revision!=fence.RootRevision || metricWorldRevision!=fence.WorldRevision || !ReferenceEquals(metricFrame,fence.Frame) ||
    metric!.Lifetime!=fence.Lifetime || metric.Revision!=fence.MetricRevision ||
    state.Data.Action140.Value!=(plan.Proposed.Moving?1:0))throw new InvalidOperationException("Metric typed commit fence changed.");
  _=ValidateMetricPlan(plan);
  var terminal=plan.BecameIdle?new NewMobileMetricEvent("stopped",checked(metricEventIdentity+1),plan.Proposed.Position,plan.Proposed.Facing):null;
  bool completedCurrent=metricCurrent is {} completed && !plan.Proposed.Moving &&
   (completed.Kind==1 || plan.BecameIdle && metricRouteToken==completed.Token);
  metric=plan.Proposed;if(completedCurrent)metricCompletedCurrent=metricCurrent;
  if(!metric.Moving)metricRouteToken=null;metricMembers[heldRoot!]=metric.Position;metricWorldRevision++;
  if(terminal is not null){metricEventIdentity=terminal.Identity;metricEvents.Add(terminal);}
 }
 internal object MetricWorldLifetime=>metricMembers;
 internal int MetricMemberCount {get {lock(state.Gate){ReadCurrentMetricWorld();return metricMembers.Count;}}}
 internal NewMobileMetricSnapshot CaptureMetricOwned()
 {
  lock(state.Gate){RefuseReentry();RequireLiveHeldBinding();return CaptureMetricCore();}
 }
 private NewMobileMetricSnapshot CaptureMetricCore()
 {
  ReadCurrentMetricWorld();int A(int i)=>state.Data.Attributes[i];
  return new(metric!,new(A(2),A(1),A(0xf),A(0xe),A(0x11),A(0x10),unchecked((int)heldRoot!.ReadKnownDword(0x18d4)),
   (ushort)ReadHeld(0x18b4,2,0),state.Data.Idle18C4.Value,state.Data.Counter18B0.Value,state.Data.Counter18CC.Value),revision,metricWorldRevision,metricRepeated?NewMobileRepeatedMetricProfile.PolicyId:NewMobileMetricProfile.PolicyId,metricNavigation!.Map.WorldPolicy) { HeldRootFlagsAt138=unchecked((int)heldRoot!.ReadKnownDword(0x138)), IsPracticeDead=metricPracticeDead };
 }
 public NewMobileMetricHeartbeatResult ContinueHeldMobileMetricHeartbeatAndApply(AcceptedCoreFrame frame,FiniteHeartbeatObservations observations,Action<int,NewMobileMetricSnapshot>? onEstablished=null)
 {
  lock(state.Gate)
  {
   RefuseReentry();if(metric is null)throw new InvalidOperationException("Metric binding required.");
   if(metricPracticeDead)return ContinuePracticeDeadHold(frame,observations);
   metricEstablishedCallback=onEstablished;
   try
   {
    var heartbeat=ContinueHeartbeatCore(frame,observations);
    if(heartbeat.Disposition==FiniteHeartbeatDisposition.SourceReturned && heartbeat.BoundaryPc==0x5aaec4 &&
      (metric.Moving!=(state.Data.Action140.Value==1)))throw new InvalidOperationException("Metric route/source action pair disagree.");
    return new(heartbeat,CaptureMetricCore(),Array.AsReadOnly(metricEvents.ToArray()));
   }
   finally{metricFrame=null;metricEstablishedCallback=null;}
  }
 }
 private sealed class MetricSpatialAdapter(FiniteWalkAuthority authority,MetricSpatialBinding binding):INewSelectedSpatialAdapter
 {
  internal FiniteWalkAuthority Authority=>authority;
  private object? token;
  private MetricQueued? popped;
  private void Check(WalkState s,object visit)
  {
   if(!ReferenceEquals(authority.metricSpatial,binding) || binding.Revoked || !ReferenceEquals(s,authority.state) || !s.Visiting || !authority.busy || authority.metricFrame is null || !authority.registrationLive)
    throw new InvalidOperationException("Invalid metric dispatch visit.");
   if(token is null)token=visit;else if(!ReferenceEquals(token,visit))throw new InvalidOperationException("Foreign metric visit.");
  }
  public void ObservePoppedCommand(WalkState s,object visit,Recovered_RawNpcCommand raw)
  {
   Check(s,visit);ulong id=unchecked((uint)raw.OperandAt0x04)|((ulong)unchecked((uint)raw.OperandAt0x08)<<32);
   if(raw.OperandAt0x0c!=0 || raw.OperandAt0x10!=0x4d455452 || raw.OperandAt0x14!=1 ||
     !authority.metricLedger.Remove(id,out popped) || popped.Kind!=raw.KindAt0x00 || popped.InsertVersion>=s.Queue.MutationVersion)
    throw new InvalidOperationException("Actual pop has no matching metric metadata.");
   if(authority.metricRepeated){authority.metricCurrent=popped;authority.metricCompletedCurrent=null;authority.metricOrdinaryCurrentSpeed=0;}
   authority.ValidateMetricLedger();
  }
  public bool TryEstablishWalk(WalkState s,object visit,Action<string> mark)
  {
   Check(s,visit);var q=popped??throw new InvalidOperationException("Missing popped walk metadata.");
   if(q.Kind!=2)throw new InvalidOperationException("Wrong popped kind.");
   if(!WalkDispatcher.NewEstablishmentPrelude(s,mark))return false;
   var current=authority.metric??throw new InvalidOperationException("Metric binding required.");
   if(!authority.TryPlanQueuedMetric(q,out var route,out var code))throw new InvalidOperationException(code);
   foreach(var point in route!.Waypoints)authority.RequireMirror(point);
   var boundary=new MetricCommandBoundary(current.Lifetime,authority.MetricSequence(q.Token),2);
   MetricActionPlan? plan;
   bool accepted=authority.metricRepeated?MetricAction.TryReplace(current,boundary,route,false,out plan,out code):MetricAction.TryEstablish(current,boundary,route,out plan,out code);
   if(!accepted)throw new InvalidOperationException(code);
   var fence=authority.ValidateMetricPlan(plan!);WalkDispatcher.NewInstallWalk(s,mark);authority.CommitMetric(plan!,fence);authority.metricRouteToken=q.Token;mark("NEW.metric.established-no-position-write");return true;
  }
  public void ApplyPoppedStop(WalkState s,object visit,Action<string> mark)
  {
   Check(s,visit);var q=popped??throw new InvalidOperationException("Missing popped stop.");
   if(q.Kind!=1 || !MetricAction.TryStop(authority.metric!,new(authority.metric!.Lifetime,authority.MetricSequence(q.Token),1),out var plan,out _))throw new InvalidOperationException("Invalid metric stop plan.");
   var fence=authority.ValidateMetricPlan(plan!);authority.ApplyMetricSourceStop(mark);authority.CommitMetric(plan!,fence);mark("NEW.metric.stop");
  }
  public void ApplyForcedStop(WalkState s,object visit,Action<string> mark)
  {
   Check(s,visit);
   // A8 source stop needs an internal non-FIFO monotonic planner sequence.
   if(!authority.metricRepeated && authority.metricToken==ulong.MaxValue)throw new OverflowException("Metric stop sequence exhausted.");
   ulong sequence=authority.metricRepeated?authority.MetricSequence(0):++authority.metricToken;
   if(!MetricAction.TryStop(authority.metric!,new(authority.metric!.Lifetime,sequence,1),out var plan,out var code))throw new InvalidOperationException(code);
   var fence=authority.ValidateMetricPlan(plan!);authority.ApplyMetricSourceStop(mark);authority.CommitMetric(plan!,fence);
  }
  public void CaptureEstablishedEvent(WalkState s,object visit,Action<string> mark,bool notificationAllowed)
  {
   Check(s,visit);var m=authority.metric!;authority.metricEvents.Add(new("established",++authority.metricEventIdentity,m.Position,m.Facing));mark("NEW.metric.establishment-event-before-callback");
   int kind=popped?.Kind??throw new InvalidOperationException("Established event lacks the actual popped command.");
   if(kind is not (1 or 2) || !s.Data.C.IsKnown || s.Data.C.Value.KindAt0x00!=kind)throw new InvalidOperationException("Established command identity changed.");
   if(authority.ordinaryWanderPoint is not null && kind==2)
   {
    if(s.Data.Flags138!=Known<int>.Of(0)||!s.Data.Attributes.TryGetValue(0x99,out var speed))
     throw new InvalidOperationException("ordinary_metric_speed_owner");
    int packed=unchecked(speed<<16);
    if(s.Data.C.Value.OperandAt0x0c!=packed)
     throw new InvalidOperationException("ordinary_metric_source_speed_metadata");
    authority.metricOrdinaryCurrentSpeed=packed;
    authority.ValidateMetricLedger();
   }
   // 5afa17..5afa30 is a Player-only source notification gate. Keep the
   // establishment diagnostic even when the original PC26 broadcast is suppressed.
   if(notificationAllowed)authority.metricEstablishedCallback?.Invoke(kind,authority.CaptureMetricCore());
  }
  public ActionStatus ApplySelectedWalk(AcceptedCoreFrame frame,WalkState s,object visit,Action<string> mark)
  {
   Check(s,visit);if(!ReferenceEquals(frame,authority.metricFrame))throw new InvalidOperationException("Metric source frame mismatch.");
   if(authority.metricRepeated)
   {
    authority.ValidateMetricLedger();
    var current=authority.metricCurrent??throw new InvalidOperationException("Selected walk lacks persistent current metadata.");
    if(current.Kind!=2)throw new InvalidOperationException("Selected walk current kind is not walk.");
    if(authority.metricRouteToken!=current.Token)
    {
     if(!authority.TryPlanQueuedMetric(current,out var route,out var failure))throw new InvalidOperationException(failure);
     foreach(var point in route!.Waypoints)authority.RequireMirror(point);
     if(!MetricAction.TryReplace(authority.metric!,new(authority.metric!.Lifetime,authority.MetricSequence(current.Token),2),route,true,out var replacement,out failure))throw new InvalidOperationException(failure);
     var replacementFence=authority.ValidateMetricPlan(replacement!);authority.CommitMetric(replacement!,replacementFence);
     authority.metricRouteToken=current.Token;mark("NEW.metric.current-retarget-without-establishment");
    }
   }
   if(!MetricAction.TryAcceptedCallback(authority.metric!,new(authority.metric!.Lifetime,checked((ulong)frame.Context.Frame)),out var plan,out var code))throw new InvalidOperationException(code);
   var fence=authority.ValidateMetricPlan(plan!);
   if(plan!.BecameIdle)authority.ApplyMetricSourceStop(mark);
   if(plan.DistanceConsumed>0)s.Data=s.Data with {Flags1448=Known<int>.Of(s.Data.Flags1448.Value|0x1000000)};
   authority.CommitMetric(plan,fence);mark("NEW.metric.accepted-callback");return plan.BecameIdle?ActionStatus.Stopped:ActionStatus.NewMetricAdvanced;
  }
  public void EndVisit(WalkState s,object visit){if(token is not null && !ReferenceEquals(token,visit))throw new InvalidOperationException("Foreign metric retirement.");popped=null;token=null;}
 }
}
