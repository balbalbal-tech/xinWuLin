namespace XinWuLin.GenericNewQuest;
// Validates one actual GuideVisit transition. Cross-source-root cold restoration
// is intentionally not exposed: a caller must provide real live root authority.
public static class GuideOnly1267VisitRecovery
{
 public static void Transaction(Deployment d,Aggregate before,QuestTransaction tx,GuideRootObservation observed,IGuideRootProofAuthority authority)
 {
  ReviewedGuide1267Admission.Require(d);ArgumentNullException.ThrowIfNull(authority);
  if(before is null||observed is null||before.DeploymentSha256!=d.Sha256||before.Revision!=1||before.Quests.IsDefault||before.Quests.Length!=1||before.Rewards.IsDefault||!before.Rewards.IsEmpty||before.Deaths.IsDefault||!before.Deaths.IsEmpty||before.GuideVisits.IsDefault||!before.GuideVisits.IsEmpty)throw Bad("accepted_before_required");
  var old=before.Quests[0];var q=d.Get(1267);var target=q.Guide!;
  if(old.QuestId!=1267||old.SourceSha256!=q.SourceSha256||old.Phase!=QuestPhase.Active||old.Progress!=0||old.InstanceId is not{Length:32}||!old.InstanceId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||old.AcceptedDeathFloor<0)throw Bad("exact_active_instance");
  KillRootRecoveryRules.World(observed.World);
  try{KillRootRecoveryRules.Eligible(q,observed.World,before);}catch(InvalidOperationException){throw Bad("source_eligibility");}
  var w=observed.World;var b=before.World;
  if(w.CharacterId!=before.CharacterId||w.CharacterId!=b.CharacterId||w.Connection!=b.Connection||w.MapId!=b.MapId||w.Epoch!=b.Epoch||w.PoseRevision<b.PoseRevision||w.Level!=b.Level||w.Career!=b.Career||w.Sect!=b.Sect||w.Gender!=b.Gender||w.Camp!=b.Camp||w.MapId!=target.MapId||observed.StoreRevision<=old.AcceptedDeathFloor||observed.AggregateSha256 is not{Length:64}||!observed.AggregateSha256.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||!double.IsFinite(observed.X)||!double.IsFinite(observed.Y)||!double.IsFinite(observed.Z)||Math.Pow(observed.X-target.X,2)+Math.Pow(observed.Y-target.Y,2)+Math.Pow(observed.Z-target.Z,2)>2.25)throw Bad("actual_root_scope_and_3d_target");
  if(tx is null||tx.Kind!="GuideVisit"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=before.Revision||tx.BeforeSha256!=Policy.Hash(before)||tx.AfterSha256!=Policy.Hash(tx.After)||tx.TransactionSha256!=Policy.Hash(tx with{TransactionSha256=""}))throw Bad("transaction_chain");
  var visit=new GuideVisitCompletion(1267,old.InstanceId,q.SourceSha256,target,observed,"");visit=visit with{ReceiptId=Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=d.Sha256,Completion=visit})};
  var expected=before with{Revision=2,World=w,Quests=[old with{Progress=1,Phase=QuestPhase.Ready}],GuideVisits=[visit]};
  if(Policy.Hash(tx.After)!=Policy.Hash(expected))throw Bad("exact_zero_reward_visit");
  authority.RequireActiveInstance(observed,1267,old.InstanceId,q.SourceSha256,target);authority.RequireDirectPreviousRoot(observed);
 }
 static InvalidDataException Bad(string reason)=>new("guide1267_visit_recovery_"+reason);
}
