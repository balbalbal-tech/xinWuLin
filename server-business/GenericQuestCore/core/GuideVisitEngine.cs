namespace XinWuLin.GenericNewQuest;
public sealed record GuideVisitCompletion(uint QuestId,string InstanceId,string QuestSourceIdentity,GuideSourceTarget Target,GuideRootObservation Observation,string ReceiptId);
public sealed partial class QuestEngine
{
 private GuideVisitProofScope? guideProof;
 private void InitializeGuideProof()
 {if(deployment.QuestIds.Any(id=>deployment.Get(id).Primitive=="Guide"))guideProof=new(journal as IGuideRootProofAuthority??throw new InvalidOperationException("guide_actual_root_authority_required"),clock);}
 private void CancelGuideProof()=>guideProof?.Cancel();
 public GuideVisitCapability PrepareGuideVisit(uint questId)
 {
  lock(gate){using var operation=Enter();Check();if(pending is not null)pending.Used=true;pending=null;var c=Current();var q=deployment.Get(questId);Eligible(q,c);var stateQuest=state.Quests.SingleOrDefault(s=>s.QuestId==questId);
   if(q.Primitive!="Guide"||q.Guide is null||stateQuest is null||stateQuest.Phase!=QuestPhase.Active||stateQuest.Progress!=0||state.GuideVisits.Any(v=>v.QuestId==questId))throw new InvalidOperationException("guide_active_real_instance_required");
   var proof=guideProof??throw new InvalidOperationException("guide_authority_required");var cap=proof.Prepare(questId,stateQuest.InstanceId,q.SourceSha256,q.Guide);
   if(cap.Observation.World!=c){proof.Cancel();throw new InvalidOperationException("guide_world_projection_mismatch");}return cap;
  }
 }
 public OperationResult ConfirmGuideVisit(GuideVisitCapability exact)
 {
  lock(gate){using var operation=Enter();Check();ArgumentNullException.ThrowIfNull(exact);var c=Current();var q=deployment.Get(exact.QuestId);Eligible(q,c);var old=state.Quests.SingleOrDefault(s=>s.QuestId==q.Id);
   if(q.Primitive!="Guide"||q.Guide is null||old is null||old.Phase!=QuestPhase.Active||old.Progress!=0||state.GuideVisits.Any(v=>v.QuestId==q.Id))throw new InvalidOperationException("guide_active_real_instance_required");
   var proof=guideProof??throw new InvalidOperationException("guide_authority_required");var o=proof.Consume(exact,q.Id,old.InstanceId,q.SourceSha256,q.Guide);if(o.World!=c)throw new InvalidOperationException("guide_world_projection_mismatch");
   var completion=new GuideVisitCompletion(q.Id,old.InstanceId,q.SourceSha256,q.Guide,o,"");completion=completion with{ReceiptId=Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=deployment.Sha256,Completion=completion})};
   // Zero XP: the sole publication is the root journal. Reward list is untouched.
   var after=state with{Revision=checked(state.Revision+1),World=c,Quests=state.Quests.SetItem(state.Quests.IndexOf(old),old with{Progress=1,Phase=QuestPhase.Ready}),GuideVisits=state.GuideVisits.Add(completion)};
   return Commit("GuideVisit",after,c,completion.ReceiptId,beforeJournal:()=>proof.RecheckConsumedDeadline(exact));
  }
 }
}
