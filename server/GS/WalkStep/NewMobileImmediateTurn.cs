using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;
public sealed record NewMobileTurnResult(bool Accepted,bool Changed,string Code,NewMobileMetricSnapshot? Snapshot);
public sealed partial class NewMobileRuntimeRegistry
{
 // NEW mobile yaw-input adapter, not PC command9's target-UID operand.
 public NewMobileTurnResult TurnIdlePlayer(NewMobileRuntimeHandle handle,uint epoch,float yaw)
 {
  lock(gate)
  {
   var e=Resolve(handle);
   if(!IsMetric||readSaveOwnerFrame is null)return new(false,false,"turn_provider",null);
   if(!ReferenceEquals(players[e.PlayerPoolIndex],e.Player)||e.Player.Active==0||
      I(e.Root,0x13c)!=e.Player.Index)return new(false,false,"turn_player",null);
   try{return e.Authority.NewTurnIdlePlayer(epoch,yaw,e.Player.Index,readSaveOwnerFrame);}
   catch{e.Frozen=true;throw;}
  }
 }
}
public sealed partial class FiniteWalkAuthority
{
 internal NewMobileTurnResult NewTurnIdlePlayer(uint epoch,float yaw,int playerIndex,Func<uint> readFrame)
 {
  lock(state.Gate)
  {
   RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();ValidateMetricLedger();
   if(metricPracticeDead)return new(false,false,"turn_practice_dead",null);
   if(metric is null||epoch!=metricSpeedEpoch||!float.IsFinite(yaw))return new(false,false,"turn_input",null);
   if(metric.Moving||state.Queue.Count!=0||metricLedger.Count!=0||state.Data.Action140!=Known<int>.Of(0))
    return new(false,false,"turn_requires_idle_empty_fifo",null);
   if((ReadHeld(0x138,4,0x4b9eee)&0x200)==0||unchecked((int)(uint)ReadHeld(0x13c,4,0x4b9f08))!=playerIndex||playerIndex<=0)
    return new(false,false,"turn_player",null);
   if((ReadHeld(0x1448,4,0x5ab1f0)&0x04000000)!=0)return new(false,false,"turn_blocked",null);
   if(revision==long.MaxValue||metric.Revision==ulong.MaxValue||metricWorldRevision==ulong.MaxValue)throw new OverflowException("turn_revision");
   // Original immediate-command prefix runs even for unchanged direction.
   heldRoot!.NewCommitImmediateCommandStamps(owner,readFrame);revision++;
   // NEW Unity yaw degrees -> existing continuous metric XZ facing. Native
   // command9 instead resolves a target and computes a discrete direction64.
   double angle=(double)(yaw%360);if(angle<0)angle+=360;
   double radians=angle*Math.PI/180;var facing=new MetricFacing(Math.Sin(radians),Math.Cos(radians));
   if(Math.Abs(metric.Facing.X-facing.X)<1e-12&&Math.Abs(metric.Facing.Z-facing.Z)<1e-12)
    return new(true,false,"turn_unchanged",CaptureMetricCore());
   if(!MetricAction.TryFaceIdle(metric,facing,out var plan))throw new InvalidOperationException("turn_plan");
   metric=plan!.Proposed;metricWorldRevision++;
   return new(true,true,"turn_changed",CaptureMetricCore());
  }
 }
}
