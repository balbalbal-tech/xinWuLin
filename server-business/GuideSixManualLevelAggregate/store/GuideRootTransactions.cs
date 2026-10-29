using G=XinWuLin.GuideSixQuest;
namespace XinWuLin.GuideSixManualLevel.Persistence;
public sealed class GuideVisitRootCapability
{
 internal readonly G.GuideVisitCapability Inner;internal readonly AggregateLease Owner;internal readonly long Revision;internal readonly string Root;
 internal GuideVisitRootCapability(G.GuideVisitCapability inner,AggregateLease owner,long revision,string root){Inner=inner;Owner=owner;Revision=revision;Root=root;}
}
public sealed partial class FreshCombatQuestStore
{
 private GuideVisitRootCapability? guideVisitCapability;
 private static bool HasGuide(G.Deployment? d)=>d is not null&&d.QuestIds.Any(id=>d.Get(id).Primitive=="Guide");
 internal static void RequireGuideOrOldDeployment(G.Deployment d)
 {if(!HasGuide(d)){G.KillRootRecoveryRules.RequireDeployment(d);return;}if(!d.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209})||d.Get(1206).Primitive!="Guide"||d.Get(1209).Primitive!="Guide")throw new InvalidDataException("guide_six_deployment_scope");}
 public GuideVisitRootCapability PrepareGuideVisit(AggregateLease owner,CombatQuestSnapshot expected,uint quest)
 {
  lock(gate){RequireLease(owner);CheckExpected(expected);if(!HasGuide(genericDeployment))throw Conflict("guide_not_enabled");var s=RequireGeneric(owner);genericCapability=null;guideVisitCapability=null;levelOperationBusy=true;
   try{s.Expected=current;return guideVisitCapability=new(s.Core!.PrepareGuideVisit(quest),owner,current.StoreRevision,current.AggregateSha256);}finally{levelOperationBusy=false;}}
 }
 public G.OperationResult ConfirmGuideVisit(AggregateLease owner,CombatQuestSnapshot expected,GuideVisitRootCapability exact)
 {
  lock(gate){RequireLease(owner);var cap=guideVisitCapability;guideVisitCapability=null;if(cap is null||!ReferenceEquals(cap,exact)||!ReferenceEquals(cap.Owner,owner))throw Conflict("guide_opaque_capability");CheckExpected(expected);if(current.StoreRevision!=cap.Revision||current.AggregateSha256!=cap.Root)throw Conflict("guide_full_root_cas");var s=RequireGeneric(owner);levelOperationBusy=true;
   try{s.Expected=current;var result=s.Core!.ConfirmGuideVisit(cap.Inner);if(result.Status=="OutcomeUnknown"){IsFaulted=true;s.OutcomeUnknown=true;}return result;}finally{levelOperationBusy=false;}}
 }
 private static G.GuideRootObservation GuideProjection(CombatQuestSnapshot s)=>new(Projection(s),s.StoreRevision,s.AggregateSha256,s.Position.X,s.Position.Y,s.Position.Z);
 private static void RequireGuideInstance(CombatQuestSnapshot before,G.Deployment d,G.GuideRootObservation observation,uint quest,string instance,string source,G.GuideSourceTarget target)
 {
  if(observation!=GuideProjection(before))throw Conflict("guide_direct_previous_root_pose");var a=before.GenericRoot?.Transaction.After??throw Conflict("guide_partition_required");var q=d.Get(quest);var state=a.Quests.SingleOrDefault(x=>x.QuestId==quest);
  if(a.DeploymentSha256!=d.Sha256||q.Primitive!="Guide"||q.Guide!=target||q.SourceSha256!=source||state is null||state.InstanceId!=instance||state.SourceSha256!=source||state.Phase!=G.QuestPhase.Active||state.Progress!=0||a.GuideVisits.Any(x=>x.QuestId==quest))throw Conflict("guide_actual_active_instance_source");
  G.KillRootRecoveryRules.Eligible(q,Projection(before),a);
 }
 private sealed class PreviousGuideRootAuthority(CombatQuestSnapshot previous,G.Deployment deployment):G.IGuideRootProofAuthority
 {
  public G.GuideRootObservation ReadCurrent()=>throw Conflict("historical_authority_not_live");
  public void RequireActiveInstance(G.GuideRootObservation root,uint quest,string instance,string source,G.GuideSourceTarget target)=>RequireGuideInstance(previous,deployment,root,quest,instance,source,target);
  public void RequireDirectPreviousRoot(G.GuideRootObservation expected){if(expected!=GuideProjection(previous))throw Conflict("guide_history_direct_previous_root");}
 }
 private sealed partial class GenericSession
 {
  public G.GuideRootObservation ReadCurrent()
  {Owned();store.CheckExpected(Expected);var before=store.current;var map=store.activeMapJournal;var context=Read();Owned();if(!ReferenceEquals(before,store.current)||!ReferenceEquals(map,store.activeMapJournal)||context!=Projection(before))throw Conflict("guide_actual_read_reentry");return GuideProjection(before);}
  public void RequireActiveInstance(G.GuideRootObservation root,uint quest,string instance,string source,G.GuideSourceTarget target)
  {Owned();store.CheckExpected(Expected);if(root!=ReadCurrent())throw Conflict("guide_live_root");RequireGuideInstance(store.current,store.genericDeployment!,root,quest,instance,source,target);}
  public void RequireDirectPreviousRoot(G.GuideRootObservation expected)
  {Owned();store.CheckExpected(Expected);if(expected!=ReadCurrent())throw Conflict("guide_live_direct_before_root");}
 }
}
