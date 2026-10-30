using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed partial class NewConfiguredManualLevelCombatSession
{
 // Explicit NEW temporary rules, not original GS pathfinding/aggro. No wall-clock catch-up.
 internal const int OrdinaryChaseTickMilliseconds=NewConfiguredOrdinaryChasePolicy.TickMilliseconds;
 internal const double OrdinaryChaseSpeed=NewConfiguredOrdinaryChasePolicy.Speed,OrdinaryChaseStopRange=NewConfiguredOrdinaryChasePolicy.StopRange,OrdinaryChaseLeash=NewConfiguredOrdinaryChasePolicy.Leash;
 internal bool HasOrdinaryPose{get{lock(gate)return save.Aggregate.Read().OrdinaryPoses is not null;}}
 OrdinaryTargetPose OrdinaryPose(TargetState target)=>save.Aggregate.ReadOrdinaryPose(save.Aggregate.Read(),target);

 internal NewOrdinaryMonsterPosePage[] OrdinaryPoses(long baseRevision=0,IReadOnlyCollection<uint>? changedEntities=null)
 {
  lock(gate)
  {
   if(IsFaulted)throw new InvalidOperationException("ordinary_pose_faulted");
   var root=save.Aggregate.Read();var poses=root.OrdinaryPoses;
   if(poses is null)return [];
   _=TalkFamilyOwnedJournal;var s=core.Snapshot();var p=position();
   if(poses.InstanceId!=s.InstanceId||poses.MapId!=p.ClientMapId||poses.MapEpoch!=p.MapEpoch||s.MapEpoch!=p.MapEpoch||s.MapId!=p.ClientMapId)throw new InvalidOperationException("ordinary_pose_scope");
   bool full=changedEntities is null;
   var rows=s.Targets.OrderBy(t=>t.Identity.EntityId).Where(t=>full||changedEntities!.Contains(t.Identity.EntityId)).Select(t=>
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

 // One same-root batch produces one atomic multi-row delta, never repeated bases.
 internal NewOrdinaryMonsterPosePage[] TickOrdinaryChase(long monotonicMilliseconds)
 {
  lock(gate)
  {
   if(IsFaulted||!HasOrdinaryPose||!ValidateOrdinaryScope())return [];
   try
   {
    TryAcquireOrdinaryProximity(monotonicMilliseconds);
    if((retaliators.Count==0&&ordinaryReturn is null&&ordinaryReturnStop is null)||monotonicMilliseconds<nextOrdinaryBatchAt)return [];
    nextOrdinaryBatchAt=checked(monotonicMilliseconds+OrdinaryChaseTickMilliseconds);
    var root=save.Aggregate.Read();var partition=root.OrdinaryPoses!;var player=root.PlayerLife!;
    var p=position();var s=core.Snapshot();var targets=s.Targets.ToDictionary(t=>t.Identity.EntityId);
    var updates=new List<OrdinaryTargetPose>();
    AppendOrdinaryReturnStop(root,updates);
    // Earliest due first ensures deferred entries run before already serviced entries.
    foreach(var selected in retaliators.Values.OrderBy(x=>x.NextChaseAt).ThenBy(x=>x.EntityId).Take(OrdinaryBatchBudget-updates.Count).ToArray())
    {
     if(!targets.TryGetValue(selected.EntityId,out var target)||target.Hp<=0||target.Generation!=selected.Generation||selected.PlayerLife!=player.LifeSequence||!NewConfiguredOrdinaryReactionSource.Eligible(target.Identity))
     {RetireOrdinary(selected.EntityId,monotonicMilliseconds);continue;}
     if(TryBeginOrdinaryReturn(selected,target,monotonicMilliseconds,p.X,p.Z))continue;
     if(monotonicMilliseconds<selected.NextChaseAt)continue;
     selected.NextChaseAt=checked(monotonicMilliseconds+OrdinaryChaseTickMilliseconds);
     var pose=save.Aggregate.ReadOrdinaryPose(root,target);
     var step=selected.Route.Next(new(p.ClientMapId,p.MapEpoch,s.InstanceId,target.Identity.EntityId,target.Generation,player.LifeSequence),monotonicMilliseconds,
      pose.X,pose.Z,pose.Heading,p.X,p.Z,target.Identity.X,target.Identity.Z,
      (x,z,tx,tz)=>catalog.ContainsSegment(p.ClientMapId,x,z,tx,tz),
      (x,z,tx,tz)=>catalog.FindAuthoritativePath(p.ClientMapId,x,z,tx,tz)?.Select(q=>new NewConfiguredOrdinaryChaseRoute.Point(q.X,q.Z)).ToArray());
     OrdinaryTargetPose next;bool retire=step.Retire;
     if(!step.NeedsNavigation)next=pose with{Heading=step.Heading,Moving=false};
     else if(!catalog.TryResolveMovementStep(p.ClientMapId,pose.X,pose.Z,step.X,step.Z,out var resolved))
     {next=pose with{Moving=false};retire=true;}
     else next=pose with{X=resolved.X,Y=catalog.RequirePlayable(p.ClientMapId).ExperimentalNavigation is null?pose.Y:resolved.Y,Z=resolved.Z,Heading=step.Heading,Moving=step.Moving};
     if(next!=pose)updates.Add(next);
     if(retire)RetireOrdinary(selected.EntityId,monotonicMilliseconds);
    }
    AppendOrdinaryReturnPose(monotonicMilliseconds,root,updates);
    if(updates.Count==0)return [];
    _=TalkFamilyOwnedJournal;save.Commit(p);root=save.Aggregate.Read();partition=root.OrdinaryPoses!;
    long baseRevision=partition.PoseRevision;
    var after=save.Aggregate.CommitOrdinaryPoses(save.OwnerLease!,TalkFamilyOwnedJournal,root,baseRevision,updates);
    return ReferenceEquals(after,root)?[]:OrdinaryPoses(baseRevision,updates.Select(x=>x.EntityId).ToArray());
   }
   catch{ordinarySchedulerFaulted=true;ClearOrdinaryRetaliators();throw;}
  }
 }
}
