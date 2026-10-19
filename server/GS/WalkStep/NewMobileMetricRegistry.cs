using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
 public NewMobileRuntimeHandle PrepareMetric(NewMobileAdmissionInput input,MetricPoint position,MetricFacing facing,uint speedEpoch,NewMobileResourceState resources,bool practiceDead=false)
 {
  ArgumentNullException.ThrowIfNull(input);ArgumentNullException.ThrowIfNull(resources);
  if(!uint.TryParse(input.CharacterId,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out var character) || character==0 || character.ToString(System.Globalization.CultureInfo.InvariantCulture)!=input.CharacterId)throw new ArgumentException("Canonical nonzero metric character identity required.");
  if(!IsMetric || speedEpoch==0 || !MetricProjection.TryBusinessMirror(position,navigation!.Map,out var mirror) ||
   mirror.XQ16<65536 || mirror.YQ16<65536 || mirror.XQ16>100000L*65536 || mirror.YQ16>100000L*65536 || mirror.XQ16!=input.XQ16 || mirror.YQ16!=input.YQ16 || resources.Hp!=input.Hp || resources.MaxHp!=input.MaxHp)
   throw new ArgumentException("Metric admission mode/epoch/canonical mirror/resources mismatch.");
  return PrepareCore(input,position,facing,resources,speedEpoch,practiceDead);
 }
 public NewMobileRuntimeHandle PrepareRootEnemyDeadMetric(NewMobileAdmissionInput input,MetricPoint position,MetricFacing facing,uint speedEpoch,NewMobileResourceState resources)
 {
  ArgumentNullException.ThrowIfNull(input);ArgumentNullException.ThrowIfNull(resources);
  if(!uint.TryParse(input.CharacterId,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out var character)||character==0||character.ToString(System.Globalization.CultureInfo.InvariantCulture)!=input.CharacterId||
     !IsMetric||speedEpoch==0||!MetricProjection.TryBusinessMirror(position,navigation!.Map,out var mirror)||
     mirror.XQ16<65536||mirror.YQ16<65536||mirror.XQ16>100000L*65536||mirror.YQ16>100000L*65536||mirror.XQ16!=input.XQ16||mirror.YQ16!=input.YQ16||
     resources.Hp!=0||input.Hp!=0||resources.MaxHp!=105||input.MaxHp!=105)
      throw new ArgumentException("Root105 dead metric identity/resources mismatch.");
  return PrepareCore(input,position,facing,resources,speedEpoch,rootEnemyDead:true);
 }
 public NewMobileMetricSnapshot CaptureMetric(NewMobileRuntimeHandle handle)
 {lock(gate){return Resolve(handle).Authority.CaptureMetricOwned();}}
 public bool IsMetricSpatialTransferReady(NewMobileRuntimeHandle handle)
 {lock(gate){return Resolve(handle).Authority.IsMetricSpatialTransferReady();}}
 public NewMobileQueueResult EnqueueMetricWalk(NewMobileRuntimeHandle handle,uint speedEpoch,MetricPoint target)
 {return QueueMetricChecked(handle,speedEpoch,target,false);}
 public NewMobileQueueResult EnqueueMetricPath(NewMobileRuntimeHandle handle,uint speedEpoch,MetricPoint target,IReadOnlyList<MetricPoint> points)
 {
  ArgumentNullException.ThrowIfNull(points);
  // Host owns the exact audience/peer capability gate. Core admits only repeated
  // Player paths on the original map25 or the explicit portal25/8 domain.
  if(Mode!=NewMobileAdmissionMode.MetricRepeatedV1 || navigation is null ||
   !(navigation.Map.MobileMapId==25 || navigation.Map.MobileMapId==8&&navigation.Map.AllowsPortalTravel))
   throw new InvalidOperationException("metric_supplied_path_mode");
  return QueueMetricChecked(handle,speedEpoch,target,false,points);
 }
 public NewMobileQueueResult EnqueueMetricStop(NewMobileRuntimeHandle handle,uint speedEpoch)
 {return QueueMetricChecked(handle,speedEpoch,default,true);}
 public NewMobileMetricQueueInspection InspectMetricQueue(NewMobileRuntimeHandle handle)
 {lock(gate){return Resolve(handle,false).Authority.InspectMetricQueue();}}
 private NewMobileQueueResult QueueMetricChecked(NewMobileRuntimeHandle handle,uint epoch,MetricPoint target,bool stop,IReadOnlyList<MetricPoint>? suppliedPoints=null)
 {
  lock(gate)
  {
   var e=Resolve(handle);
   // Per-call exact Player pool resolver; no cached state.Player flags or wire facts.
   var actual=new ActualCompanionStopSource(this,e);
   uint? ReadFlags(int index)
   {var address=actual.ResolvePlayer4d4f3c(index);return address==0?null:actual.ReadPlayer32(address,0x8720c);}
   try {var result=e.Authority.QueueMetric(epoch,target,stop,ReadFlags,readSaveOwnerFrame,suppliedPoints);if(!result.Accepted && Mode==NewMobileAdmissionMode.MetricRepeatedV1 && result.Code!="metric_practice_dead")e.Frozen=true;return result;}
   catch {if(Mode==NewMobileAdmissionMode.MetricRepeatedV1 || readSaveOwnerFrame is not null)e.Frozen=true;throw;}
  }
 }
 public NewMobileMetricHeartbeatResult ContinueMetric(NewMobileRuntimeHandle handle,AcceptedCoreFrame frame,Action<int,NewMobileMetricSnapshot>? onCommandNotification=null)
 {
  ArgumentNullException.ThrowIfNull(frame);
  lock(gate)
  {
   var e=Resolve(handle);
   if(!IsMetric)throw new InvalidOperationException("Metric registry required.");
   if(frame.Context.Frame<=e.LastFrame)throw new InvalidOperationException("Metric admission cannot replay or reverse accepted frames.");
   var s=e.Authority.Snapshot();var p=e.Player;
   var o=new FiniteHeartbeatObservations {RootLifetime=e.Root,ExpectedRevision=s.RootRevision,
    Provenance=(Mode==NewMobileAdmissionMode.MetricRepeatedV1?NewMobileRepeatedMetricProfile.PolicyId:NewMobileMetricProfile.PolicyId)+"/actual-registry-readback",RootAddress=K(e.Topology),GlobalR12EF08=K(NewMobileRuntimeProfile.GlobalR),
    Player=new(){PlayerLifetime=p,PoolSlotPlayerLifetime=players[e.PlayerPoolIndex]!,Index13C=K(p.Index),PoolCount=K(players.Length),
     Field6008=K(p.Field6008),Field6010=K(p.Field6010),Active0C=K(p.Active),Flags8720C=K(p.Flags8720C),Flags8721C=K(p.Flags8721C)}};
   e.LastFrame=frame.Context.Frame;
   try
   {
    // Source successful command1/2 notification opportunity, before the selected
    // action callback. The supplied snapshot is safe to read during this visit;
    // reentering CaptureMetric on the same authority is deliberately rejected.
    var result=e.Authority.ContinueHeldMetricWithActualStop(frame,o,onCommandNotification,new ActualCompanionStopSource(this,e));
    if(!((result.Heartbeat.Disposition==FiniteHeartbeatDisposition.SourceReturned && result.Heartbeat.BoundaryPc==0x5aaec4) ||
       (result.Heartbeat.Disposition==FiniteHeartbeatDisposition.NewPracticeDeadHold && result.Snapshot.IsPracticeDead && result.Snapshot.Resources.Hp==0)))e.Frozen=true;
    return result;
   }
   catch{e.Frozen=true;throw;}
  }
 }
 public SourceSubjectState ReadMetricSampleState(NewMobileRuntimeHandle handle)
 {
  lock(gate)
  {
   var e=Resolve(handle);var metric=e.Authority.CaptureMetricOwned();
   if(!MetricProjection.TryBusinessMirror(metric.State.Position,navigation!.Map,out var mirror))throw new InvalidOperationException("Metric sample projection failed.");
   // NEW presentation-only facing projection. Never fed back to canonical movement.
   double angle=Math.Atan2(metric.State.Facing.Z,metric.State.Facing.X);
   int direction=((int)Math.Round(angle*32/Math.PI,MidpointRounding.AwayFromZero)%64+64)%64;
   return new(I(e.Root,0x138),I(e.Root,0x1c0+4*0xc1),I(e.Root,0x1358),I(e.Root,0x135c),I(e.Root,0x133c),
    new(mirror.ScriptX,mirror.ScriptY,(byte)direction,I(e.Root,0x140),Recovered_SourceHpPercent.Encode(metric.Resources.Hp,metric.Resources.MaxHp)));
  }
 }
}
