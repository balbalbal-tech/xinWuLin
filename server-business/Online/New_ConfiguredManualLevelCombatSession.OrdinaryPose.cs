using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed partial class NewConfiguredManualLevelCombatSession
{
 // Explicit NEW temporary rules, not original GS pathfinding/aggro. No wall-clock catch-up.
 internal const int OrdinaryChaseTickMilliseconds=NewConfiguredOrdinaryChasePolicy.TickMilliseconds;
 internal const double OrdinaryChaseSpeed=NewConfiguredOrdinaryChasePolicy.Speed,OrdinaryChaseStopRange=NewConfiguredOrdinaryChasePolicy.StopRange,OrdinaryChaseLeash=NewConfiguredOrdinaryChasePolicy.Leash;
 readonly NewConfiguredOrdinaryChaseRoute ordinaryChaseRoute=new();
 long nextOrdinaryChaseAt;
 internal bool HasOrdinaryPose{get{lock(gate)return save.Aggregate.Read().OrdinaryPoses is not null;}}
 OrdinaryTargetPose OrdinaryPose(TargetState target)=>save.Aggregate.ReadOrdinaryPose(save.Aggregate.Read(),target);

 internal NewOrdinaryMonsterPosePage[] OrdinaryPoses(long baseRevision=0,uint? changedEntity=null)
 {
  lock(gate)
  {
   if(IsFaulted)throw new InvalidOperationException("ordinary_pose_faulted");
   var root=save.Aggregate.Read();var poses=root.OrdinaryPoses;
   if(poses is null)return [];
   _=TalkFamilyOwnedJournal;var s=core.Snapshot();var p=position();
   if(poses.InstanceId!=s.InstanceId||poses.MapId!=p.ClientMapId||poses.MapEpoch!=p.MapEpoch||s.MapEpoch!=p.MapEpoch||s.MapId!=p.ClientMapId)throw new InvalidOperationException("ordinary_pose_scope");
   bool full=changedEntity is null;
   var rows=s.Targets.OrderBy(t=>t.Identity.EntityId).Where(t=>full||t.Identity.EntityId==changedEntity).Select(t=>
   {
    var pose=save.Aggregate.ReadOrdinaryPose(root,t);
    return new NewOrdinaryMonsterPoseRow(t.Identity.EntityId,t.Generation,$"{s.InstanceId}:{t.Identity.EntityId}:{t.Generation}",t.Revision,pose.X,pose.Y,pose.Z,pose.Heading,t.Hp>0&&pose.Moving);
   }).ToArray();
   int pages=full?Math.Max(1,(rows.Length+31)/32):1;
   var result=Enumerable.Range(0,pages).Select(i=>new NewOrdinaryMonsterPosePage(1,NewConfiguredOrdinaryPoseProtocol.Mode,s.CharacterId,save.ConnectionGeneration,s.MapId,s.RuntimeMapId,s.MapEpoch,p.Revision,s.InstanceId,s.Revision,core.Checkpoint,poses.PoseRevision,full?0:baseRevision,full,i,pages,s.Targets.Length,rows.Skip(i*32).Take(32).ToArray())).ToArray();
   foreach(var page in result)NewConfiguredOrdinaryPoseProtocol.Validate(page);
   return result;
  }
 }

 bool CommitOrdinaryPose(TargetState target,OrdinaryTargetPose pose)
 {
  var p=position();save.Commit(p);var root=save.Aggregate.Read();
  if(root.OrdinaryPoses is not{} partition)return false;
  var before=save.Aggregate.ReadOrdinaryPose(root,target);
  if(before==pose)return false;
  var after=save.Aggregate.CommitOrdinaryPoses(save.OwnerLease!,TalkFamilyOwnedJournal,root,partition.PoseRevision,new[]{pose});
  return !ReferenceEquals(after,root);
 }
 void StopOrdinaryChase()
 {
  if(retaliator is{} selected&&HasOrdinaryPose)
  {
   var t=core.Snapshot().Targets.SingleOrDefault(t=>t.Identity.EntityId==selected.EntityId&&t.Generation==selected.Generation);
   if(t is not null){var pose=OrdinaryPose(t);if(pose.Moving)CommitOrdinaryPose(t,pose with{Moving=false});}
  }
  ordinaryChaseRoute.Reset();retaliator=null;nextOrdinaryChaseAt=0;
 }

 // Called only under the authenticated host gate after roster ACKs. A blocked/leashed target
 // uses only bounded authoritative detours; no healing, teleporting home or Field AI transition.
 internal NewOrdinaryMonsterPosePage[] TickOrdinaryChase(long monotonicMilliseconds)
 {
  lock(gate)
  {
   if(IsFaulted||!HasOrdinaryPose||retaliator is not{} selected){ordinaryChaseRoute.Reset();return [];}
   var root=save.Aggregate.Read();var partition=root.OrdinaryPoses!;var player=root.PlayerLife;
   var p=position();var s=core.Snapshot();var target=s.Targets.SingleOrDefault(t=>t.Identity.EntityId==selected.EntityId);
   if(player is null||player.Hp<=0||player.LifeSequence!=selected.PlayerLife||s.MapId!=p.ClientMapId||s.MapEpoch!=p.MapEpoch||target is null||target.Hp<=0||target.Generation!=selected.Generation||!NewConfiguredOrdinaryReactionSource.Eligible(target.Identity))
   {
    long before=partition.PoseRevision;StopOrdinaryChase();return save.Aggregate.Read().OrdinaryPoses!.PoseRevision>before?OrdinaryPoses():[];
   }
   if(monotonicMilliseconds<nextOrdinaryChaseAt)return [];
   nextOrdinaryChaseAt=checked(monotonicMilliseconds+OrdinaryChaseTickMilliseconds);
   var pose=OrdinaryPose(target);
   var step=ordinaryChaseRoute.Next(new(p.ClientMapId,p.MapEpoch,s.InstanceId,target.Identity.EntityId,target.Generation,player.LifeSequence),monotonicMilliseconds,
    pose.X,pose.Z,pose.Heading,p.X,p.Z,target.Identity.X,target.Identity.Z,
    (x,z,tx,tz)=>catalog.ContainsSegment(p.ClientMapId,x,z,tx,tz),
    (x,z,tx,tz)=>catalog.FindAuthoritativePath(p.ClientMapId,x,z,tx,tz)?.Select(q=>new NewConfiguredOrdinaryChaseRoute.Point(q.X,q.Z)).ToArray());
   OrdinaryTargetPose next;bool retire=step.Retire;
   if(!step.NeedsNavigation)next=pose with{Heading=step.Heading,Moving=false};
   else if(!catalog.TryResolveMovementStep(p.ClientMapId,pose.X,pose.Z,step.X,step.Z,out var resolved))
   {next=pose with{Moving=false};retire=true;}
   else next=pose with{X=resolved.X,Y=catalog.RequirePlayable(p.ClientMapId).ExperimentalNavigation is null?pose.Y:resolved.Y,Z=resolved.Z,Heading=step.Heading,Moving=step.Moving};
   long baseRevision=partition.PoseRevision;bool changed=CommitOrdinaryPose(target,next);
   if(retire){ordinaryChaseRoute.Reset();retaliator=null;nextOrdinaryChaseAt=0;}
   return changed?OrdinaryPoses(baseRevision,target.Identity.EntityId):[];
  }
 }
}
