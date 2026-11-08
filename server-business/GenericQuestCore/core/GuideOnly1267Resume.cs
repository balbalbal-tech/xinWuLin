namespace XinWuLin.GenericNewQuest;
public sealed partial class QuestEngine
{
 // Separate reviewed Guide-only route. Existing mixed-deployment recovery stays closed.
 public static QuestEngine RestoreGuide1267(Deployment d,ITrustedWorld world,IConfirmedDeathReader deaths,IMonotonicClock clock,IRootBoundQuestJournal journal)
 {
  var recovered=journal.ReadRecovered(d.Sha256);GuideOnly1267Resume.Ready(d,recovered);
  var current=world.Read();RecoveryRules.ResumeScope(recovered.World,current);journal.ValidateRootResume(recovered,current);
  long sequence=deaths.LatestSequence;if(sequence<recovered.Quests[0].AcceptedDeathFloor)throw new InvalidDataException("guide1267_resume_source_floor");
  var core=new QuestEngine(d,world,deaths,clock,journal,recovered){busy=true,lastDeathSequence=sequence};
  try{var result=core.Commit("RootResume",recovered with{Revision=3,World=current},current,null);if(result.Status!="Applied")throw new InvalidOperationException("guide1267_resume_not_acknowledged");return core;}finally{core.busy=false;}
 }
}
public static class GuideOnly1267Resume
{
 public static void Ready(Deployment d,Aggregate a)
 {
  ReviewedGuide1267Admission.Require(d);
  if(a is null||a.Revision!=2||a.DeploymentSha256!=d.Sha256||a.CharacterId!=a.World.CharacterId||a.Quests.IsDefault||a.Quests.Length!=1||a.GuideVisits.IsDefault||a.GuideVisits.Length!=1||a.Rewards.IsDefault||!a.Rewards.IsEmpty||a.Deaths.IsDefault||!a.Deaths.IsEmpty)throw Bad("ready_shape");
  KillRootRecoveryRules.World(a.World);var q=d.Get(1267);var s=a.Quests[0];var v=a.GuideVisits[0];var o=v.Observation;var t=q.Guide!;
  if(s.QuestId!=1267||s.SourceSha256!=q.SourceSha256||s.Phase!=QuestPhase.Ready||s.Progress!=1||s.AcceptedDeathFloor<0||s.InstanceId is not{Length:32}||!s.InstanceId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||v.QuestId!=1267||v.InstanceId!=s.InstanceId||v.QuestSourceIdentity!=q.SourceSha256||v.Target!=t||o.World!=a.World||o.StoreRevision<=s.AcceptedDeathFloor||o.AggregateSha256 is not{Length:64}||!o.AggregateSha256.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||!double.IsFinite(o.X)||!double.IsFinite(o.Y)||!double.IsFinite(o.Z)||Math.Pow(o.X-t.X,2)+Math.Pow(o.Y-t.Y,2)+Math.Pow(o.Z-t.Z,2)>2.25||v.ReceiptId!=Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=d.Sha256,Completion=v with{ReceiptId=""}}))throw Bad("exact_original_visit");
  KillRootRecoveryRules.Eligible(q,a.World,a);
 }
 public static void Transaction(Deployment d,Aggregate before,QuestTransaction tx,WorldContext actual)
 {
  Ready(d,before);RecoveryRules.ResumeScope(before.World,actual);
  if(tx.Kind!="RootResume"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=2||tx.BeforeSha256!=Policy.Hash(before)||tx.AfterSha256!=Policy.Hash(tx.After)||tx.TransactionSha256!=Policy.Hash(tx with{TransactionSha256=""})||Policy.Hash(tx.After)!=Policy.Hash(before with{Revision=3,World=actual}))throw Bad("zero_reward_exact_resume");
 }
 static InvalidDataException Bad(string s)=>new("guide1267_resume_"+s);
}
