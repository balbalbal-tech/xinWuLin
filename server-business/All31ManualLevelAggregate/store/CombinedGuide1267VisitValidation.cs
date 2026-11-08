using G=XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;
// The combined root owns actual level history. Keep the old isolated validator strict.
public sealed partial class FreshCombatQuestStore
{
 static void ValidateCombined1267Visit(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.GuideRootObservation observed,G.IGuideRootProofAuthority authority)
 {
  G.ReviewedGuide1267Admission.Require(d);ArgumentNullException.ThrowIfNull(authority);
  if(before is null||observed is null||before.DeploymentSha256!=d.Sha256||before.Revision!=1||before.Quests.IsDefault||before.Quests.Length!=1||before.Rewards.IsDefault||!before.Rewards.IsEmpty||before.Deaths.IsDefault||!before.Deaths.IsEmpty||before.GuideVisits.IsDefault||!before.GuideVisits.IsEmpty)throw Conflict("combined1267_visit_accepted_before_required");
  var old=before.Quests[0];var q=d.Get(1267);var target=q.Guide!;
  if(old.QuestId!=1267||old.SourceSha256!=q.SourceSha256||old.Phase!=G.QuestPhase.Active||old.Progress!=0||old.InstanceId is not{Length:32}||!old.InstanceId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||old.AcceptedDeathFloor<0)throw Conflict("combined1267_visit_exact_active_instance");
  G.KillRootRecoveryRules.World(observed.World);
  try{G.KillRootRecoveryRules.Eligible(q,observed.World,before);}catch(InvalidOperationException){throw Conflict("combined1267_visit_source_eligibility");}
  var w=observed.World;var b=before.World;
  if(w.CharacterId!=before.CharacterId||w.CharacterId!=b.CharacterId||w.Connection!=b.Connection||w.MapId!=b.MapId||w.Epoch!=b.Epoch||w.PoseRevision<b.PoseRevision||w.Level<b.Level||w.Career!=b.Career||w.Sect!=b.Sect||w.Gender!=b.Gender||w.Camp!=b.Camp||w.MapId!=target.MapId||observed.StoreRevision<=old.AcceptedDeathFloor||observed.AggregateSha256 is not{Length:64}||!observed.AggregateSha256.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||!double.IsFinite(observed.X)||!double.IsFinite(observed.Y)||!double.IsFinite(observed.Z)||Math.Pow(observed.X-target.X,2)+Math.Pow(observed.Y-target.Y,2)+Math.Pow(observed.Z-target.Z,2)>2.25)throw Conflict("combined1267_visit_actual_root_scope_and_3d_target");
  if(tx is null||tx.Kind!="GuideVisit"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=before.Revision||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""}))throw Conflict("combined1267_visit_transaction_chain");
  var visit=new G.GuideVisitCompletion(1267,old.InstanceId,q.SourceSha256,target,observed,"");visit=visit with{ReceiptId=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=d.Sha256,Completion=visit})};
  var expected=before with{Revision=2,World=w,Quests=[old with{Progress=1,Phase=G.QuestPhase.Ready}],GuideVisits=[visit]};
  if(G.Policy.Hash(tx.After)!=G.Policy.Hash(expected))throw Conflict("combined1267_visit_exact_zero_reward_visit");
  authority.RequireActiveInstance(observed,1267,old.InstanceId,q.SourceSha256,target);authority.RequireDirectPreviousRoot(observed);
 }
}
