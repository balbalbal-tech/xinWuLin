using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31Combat;
namespace XinWuLin.All31ManualLevel.Persistence;
// Opaque and non-serializable authority by reference; constructors/fields are not public.
public sealed class ObservedCommitContext:ICombatCommitContext
{
 internal readonly FreshCombatQuestStore Store;internal readonly AggregateLease Lease;internal readonly MapJournal Journal;internal readonly OrdinaryTargetWatch Watch;
 public ObservedAttackRequest Original {get;}
 internal ObservedAttackRequest? Settlement;internal string? RootHash;internal long RootRevision;internal bool Retired,Consumed;
 internal ObservedCommitContext(FreshCombatQuestStore store,AggregateLease lease,MapJournal journal,OrdinaryTargetWatch watch,ObservedAttackRequest original)
 {Store=store;Lease=lease;Journal=journal;Watch=watch;Original=original;}
}
public sealed partial class FreshCombatQuestStore
{
 private ObservedCommitContext? observedCommitContext;
 private sealed record ObservedCommitInvocation(WorldCombatCore Core,ObservedAttackRequest Original,ObservedAttackRequest Settlement,ICombatCommitContext Context);
 public ObservedCommitContext CaptureObservedCommitContext(AggregateLease owner,MapJournal journal,CombatQuestSnapshot expected,ObservedAttackRequest original)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);
   if(original is null||original.Intent is not{} intent||intent.RequestSequence<=0||intent.MapId!=current.Position.MapId||intent.MapEpoch!=current.Position.MapEpoch||intent.WorldRevision!=current.Position.Revision||original.PoseRevision!=current.OrdinaryPoses?.PoseRevision)throw Conflict("observed_original_scope");
   var watch=CaptureOrdinaryTargetWatch(owner,journal,expected,intent.EntityId,intent.Generation,intent.TargetRevision,original.PoseRevision);
   if(observedCommitContext is{} old)old.Retired=true;
   return observedCommitContext=new(this,owner,journal,watch,original);
  }
 }
 public ObservedAttackRequest BindObservedSettlement(ObservedCommitContext context,AggregateLease owner,MapJournal journal,CombatQuestSnapshot expected)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);
   if(!ObservedContextCurrent(context,owner,journal)||context.Settlement is not null)throw Conflict("observed_context_not_bindable");
   context.RootHash=current.AggregateSha256;context.RootRevision=current.StoreRevision;
   return context.Settlement=new(context.Original.Intent,current.OrdinaryPoses!.PoseRevision);
  }
 }
 public void RetireObservedCommitContext(ObservedCommitContext? context)
 {
  lock(gate){if(context is not null&&ReferenceEquals(context,observedCommitContext)){context.Retired=true;ReleaseOrdinaryTargetWatch(context.Watch);observedCommitContext=null;}}
 }
 private bool ObservedContextCurrent(ObservedCommitContext? context,AggregateLease owner,MapJournal journal)=>context is not null&&ReferenceEquals(context,observedCommitContext)&&ReferenceEquals(context.Store,this)&&ReferenceEquals(context.Lease,owner)&&ReferenceEquals(context.Journal,journal)&&!context.Retired&&!context.Consumed&&IsOrdinaryTargetWatchCurrent(context.Watch,owner,journal,current);
 private void ValidateAndConsumeObservedCommit(ObservedCommitInvocation invocation,MapJournal journal,CombatMutation mutation)
 {
  if(invocation.Context is not ObservedCommitContext context||!ReferenceEquals(invocation.Core,journal.RuntimeCore)||!ObservedContextCurrent(context,journal.Owner,journal)||context.Settlement is null||
     invocation.Original!=context.Original||invocation.Settlement!=context.Settlement||invocation.Original.Intent!=invocation.Settlement.Intent||context.RootRevision!=current.StoreRevision||context.RootHash!=current.AggregateSha256||
     invocation.Settlement.PoseRevision!=current.OrdinaryPoses!.PoseRevision||mutation.Kind!="Damage"||mutation.EntityId!=context.Original.Intent.EntityId||mutation.RuntimeHit?.Target.PoseRevision!=invocation.Settlement.PoseRevision)
   throw Conflict("observed_commit_identity_or_watch_changed");
  context.Consumed=true;ReleaseOrdinaryTargetWatch(context.Watch);
 }
 internal JournalAcknowledgement CommitObservedMap(MapJournal journal,WorldCombatCore core,ObservedAttackRequest original,ObservedAttackRequest settlement,CombatMutation mutation,ICombatCommitContext context)
 {
  lock(gate)
  {
   try{return CommitMapChecked(journal,mutation,new(core,original,settlement,context));}
   catch(QuestStoreConflictException){return new(JournalStatus.Rejected,"","");}
   catch{RetireOrdinaryTargetWatch();journal.Retired=true;return new(JournalStatus.OutcomeUnknown,"","");}
  }
 }
}
