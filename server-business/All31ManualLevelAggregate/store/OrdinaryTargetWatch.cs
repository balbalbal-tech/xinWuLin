using XinWuLin.All31Combat;
namespace XinWuLin.All31ManualLevel.Persistence;
// NEW transient authority observation only. Never serialized or accepted from a packet.
public sealed class OrdinaryTargetWatch
{
 internal readonly FreshCombatQuestStore Store;internal readonly AggregateLease Lease;internal readonly MapJournal Journal;
 internal readonly string Character,Instance;internal readonly long Connection,Epoch;internal readonly OrdinaryPlayerLife PlayerLife;internal readonly uint Map;
 internal readonly XinWuLin.NewQuest1201.Persistence.QuestWorldPosition Position;internal readonly TargetState Target;internal readonly OrdinaryTargetPose Pose;internal bool Invalid;
 internal OrdinaryTargetWatch(FreshCombatQuestStore store,AggregateLease lease,MapJournal journal,CombatQuestSnapshot root,TargetState target,OrdinaryTargetPose pose)
 {Store=store;Lease=lease;Journal=journal;Character=root.CharacterId;Connection=root.ConnectionGeneration;Instance=root.Combat!.InstanceId;Map=root.Combat.MapId;Epoch=root.Combat.MapEpoch;PlayerLife=root.PlayerLife!;Position=root.Position;Target=target;Pose=pose;}
}
public sealed partial class FreshCombatQuestStore
{
 private OrdinaryTargetWatch? ordinaryTargetWatch;
 private void RetireOrdinaryTargetWatch(){if(ordinaryTargetWatch is{} watch)watch.Invalid=true;ordinaryTargetWatch=null;}
 public OrdinaryTargetWatch CaptureOrdinaryTargetWatch(AggregateLease owner,MapJournal journal,CombatQuestSnapshot expected,uint entity,long generation,long healthRevision,long globalPoseRevision)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);
   if(StorageSchemaVersion!=14||!ReferenceEquals(journal,activeMapJournal)||!ReferenceEquals(journal.Owner,owner)||journal.Retired||!journal.Entered||journal.RuntimeCore is null||current.PlayerLife is not{Hp:>0}||current.OrdinaryPoses?.PoseRevision!=globalPoseRevision)throw Conflict("target_watch_scope");
   var target=current.Combat?.Targets.SingleOrDefault(t=>t.Identity.EntityId==entity);
   if(target is null||target.Hp<=0||target.Generation!=generation||target.Revision!=healthRevision)throw Conflict("target_watch_target");
   var captured=new OrdinaryTargetWatch(this,owner,journal,current,target,ReadOrdinaryPose(current,target));
   RetireOrdinaryTargetWatch();return ordinaryTargetWatch=captured;
  }
 }
 public bool IsOrdinaryTargetWatchCurrent(OrdinaryTargetWatch? watch,AggregateLease owner,MapJournal journal,CombatQuestSnapshot expected)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);
   return watch is not null&&ReferenceEquals(watch,ordinaryTargetWatch)&&ReferenceEquals(watch.Store,this)&&ReferenceEquals(watch.Lease,owner)&&ReferenceEquals(watch.Journal,journal)&&!watch.Invalid&&WatchMatches(watch,current);
  }
 }
 public void ReleaseOrdinaryTargetWatch(OrdinaryTargetWatch watch)
 {lock(gate){if(ReferenceEquals(watch,ordinaryTargetWatch))RetireOrdinaryTargetWatch();}}
 private bool WatchMatches(OrdinaryTargetWatch watch,CombatQuestSnapshot state)
 {
  if(watch.Invalid||disposed||IsFaulted||!ReferenceEquals(watch.Lease,activeLease)||!ReferenceEquals(watch.Journal,activeMapJournal)||watch.Journal.Retired||!watch.Journal.Entered||state.Position!=watch.Position||state.CharacterId!=watch.Character||state.ConnectionGeneration!=watch.Connection||state.PlayerLife is not{Hp:>0} life||life!=watch.PlayerLife||state.Combat is not{} combat||combat.InstanceId!=watch.Instance||combat.MapId!=watch.Map||combat.MapEpoch!=watch.Epoch)return false;
  var target=combat.Targets.SingleOrDefault(t=>t.Identity.EntityId==watch.Target.Identity.EntityId);
  return target is not null&&target==watch.Target&&ReadOrdinaryPose(state,target)==watch.Pose;
 }
 // Called inside the existing Store gate after PublishCommit and inside its unknown-fault catch scope.
 // No arbitrary observer delegate; a changed target stays invalid even if a later commit restores its pose.
 private void ObserveOrdinaryTargetWatch(CombatQuestSnapshot next)
 {try{if(ordinaryTargetWatch is{} watch&&!WatchMatches(watch,next))watch.Invalid=true;}catch{RetireOrdinaryTargetWatch();IsFaulted=true;throw;}}
}
