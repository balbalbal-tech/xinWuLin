using System.Text.Json.Nodes;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
using XinWuLin.NewQuest1201;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed record ReviewedGuide1267SubmitOutcome(G.RewardReceipt Receipt,long RootRevision,string BeforeRootSha256,string TransactionSha256);
public sealed record ReviewedGuide1268SubmitOutcome(G.RewardReceipt Receipt,long RootRevision,string BeforeRootSha256,string TransactionSha256);
public sealed record ReviewedGuide1269SubmitOutcome(G.RewardReceipt Receipt,long RootRevision,string BeforeRootSha256,string TransactionSha256);
public sealed record ReviewedGuideRootEntry(long RootRevision,string BeforeRootSha256,G.QuestTransaction Transaction);
public sealed partial class FreshCombatQuestStore
{
 static readonly Lazy<G.Deployment> CombinedReviewedDeployment=new(()=>{using var f=typeof(FreshCombatQuestStore).Assembly.GetManifestResourceStream("guide1267-admission.json")??throw Conflict("combined_review_resource");using var b=new MemoryStream();f.CopyTo(b);var bytes=b.ToArray();var d=G.Deployment.Load(bytes,G.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),G.ReviewedGuide1267Admission.RegistryIdentity);G.ReviewedGuide1267Admission.Require(d);if(d.Sha256!=CombinedGuideDeploymentSha256)throw Conflict("combined_review_resource_pin");return d;});
 CombinedGuideSession? combinedSession;
 public G.Aggregate AttachReviewedGuide1267(AggregateLease owner,CombatQuestSnapshot expected,G.ITrustedWorld world,G.IMonotonicClock clock)
 {
  lock(gate){RequireLease(owner);CheckExpected(expected);_=RequireGenericMapOwner(owner);if(!IsCombinedReviewedRuntimeProfile||current.DerivedLevel<3||current.PlayerLife?.Hp is not >0||current.ReviewedGuides1267 is not{Revision:0}||combinedSession is not null)throw Conflict("combined_attach_fresh_level3");
   var s=new CombinedGuideSession(this,owner,world);combinedSession=s;levelOperationBusy=true;
   try{s.Core=new G.QuestEngine(CombinedReviewedDeployment.Value,s,s,clock,s);return s.Core.ReadAcknowledged();}catch{combinedSession=null;if(s.PublicationAttempted)IsFaulted=true;throw;}finally{levelOperationBusy=false;}}
 }
 public G.ContactEvidence PrepareReviewedGuide1267(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{return s.PrepareContact(1267,G.ActionKind.Accept,CombinedReviewedDeployment.Value.Get(1267).Publishers.Single());}finally{levelOperationBusy=false;}}}
 public G.ContactEvidence PrepareReviewedGuide1268(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{return s.PrepareContact(1268,G.ActionKind.Accept,CombinedReviewedDeployment.Value.Get(1268).Publishers.Single());}finally{levelOperationBusy=false;}}}
 public G.ContactEvidence PrepareReviewedGuide1269(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{return s.PrepareContact(1269,G.ActionKind.Accept,CombinedReviewedDeployment.Value.Get(1269).Publishers.Single());}finally{levelOperationBusy=false;}}}
 public G.ContactEvidence PrepareReviewedGuide1268Submit(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{return s.PrepareContact(1268,G.ActionKind.Submit,CombinedReviewedDeployment.Value.Get(1268).Verifiers.Single());}finally{levelOperationBusy=false;}}}
 public ReviewedGuide1268SubmitOutcome? ReadReviewedGuide1268Submit(AggregateLease owner,CombatQuestSnapshot expected,string instanceId)
 {lock(gate){RequireLease(owner);CheckExpected(expected);if(!IsCombinedReviewedRuntimeProfile)throw Conflict("combined1268_outcome_profile");var p=current.ReviewedGuides1267!;if(p.Transactions.Length<7)return null;var e=p.Transactions[6];var reward=e.Transaction.After.Rewards.Single(x=>x.QuestId==1268);if(reward.InstanceId!=instanceId)throw Conflict("combined1268_outcome_instance");return new(reward,e.RootRevision,e.BeforeRootSha256,e.Transaction.TransactionSha256);}}
 public G.ContactEvidence PrepareReviewedGuide1269Submit(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{return s.PrepareContact(1269,G.ActionKind.Submit,CombinedReviewedDeployment.Value.Get(1269).Verifiers.Single());}finally{levelOperationBusy=false;}}}
 public ReviewedGuide1269SubmitOutcome? ReadReviewedGuide1269Submit(AggregateLease owner,CombatQuestSnapshot expected,string instanceId)
 {lock(gate){RequireLease(owner);CheckExpected(expected);if(!IsCombinedReviewedRuntimeProfile)throw Conflict("combined1269_outcome_profile");var p=current.ReviewedGuides1267!;if(p.Transactions.Length<10)return null;var e=p.Transactions[9];var reward=e.Transaction.After.Rewards.Single(x=>x.QuestId==1269);if(reward.InstanceId!=instanceId)throw Conflict("combined1269_outcome_instance");return new(reward,e.RootRevision,e.BeforeRootSha256,e.Transaction.TransactionSha256);}}
 public G.ContactEvidence PrepareReviewedGuide1267Submit(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{return s.PrepareContact(1267,G.ActionKind.Submit,CombinedReviewedDeployment.Value.Get(1267).Verifiers.Single());}finally{levelOperationBusy=false;}}}
 public ReviewedGuide1267SubmitOutcome? ReadReviewedGuide1267Submit(AggregateLease owner,CombatQuestSnapshot expected,string instanceId)
 {
  lock(gate){RequireLease(owner);CheckExpected(expected);if(!IsCombinedReviewedRuntimeProfile)throw Conflict("combined_submit_outcome_profile");var p=current.ReviewedGuides1267!;if(p.Transactions.Length<4)return null;var e=p.Transactions[3];var after=e.Transaction.After;var reward=after.Rewards.Single();if(reward.InstanceId!=instanceId)throw Conflict("combined_submit_outcome_instance");return new(reward,e.RootRevision,e.BeforeRootSha256,e.Transaction.TransactionSha256);}
 }
 public G.OperationResult ConfirmReviewedGuide1267(AggregateLease owner,CombatQuestSnapshot expected,G.ContactEvidence cap)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{s.RequireContactRoot(cap);return s.Core!.Confirm(cap);}finally{levelOperationBusy=false;}}}
 // Cancel only transient session evidence; the durable task and equipment root are unchanged.
 public void CancelReviewedGuide1267(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{s.CancelEvidence();}finally{levelOperationBusy=false;}}}
 public G.GuideVisitCapability PrepareReviewedGuide1267Visit(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{return s.Core!.PrepareGuideVisit(1267);}finally{levelOperationBusy=false;}}}
 public G.GuideVisitCapability PrepareReviewedGuide1268Visit(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{if(IsDefault1267ReviewedFamily(marker.Profile))throw Conflict("default1267_only_quest");return s.Core!.PrepareGuideVisit(1268);}finally{levelOperationBusy=false;}}}
 public G.GuideVisitCapability PrepareReviewedGuide1269Visit(AggregateLease owner,CombatQuestSnapshot expected)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{if(IsDefault1267ReviewedFamily(marker.Profile))throw Conflict("default1267_only_quest");return s.Core!.PrepareGuideVisit(1269);}finally{levelOperationBusy=false;}}}
 public G.OperationResult ConfirmReviewedGuide1267Visit(AggregateLease owner,CombatQuestSnapshot expected,G.GuideVisitCapability cap)
 {lock(gate){var s=RequireCombinedSession(owner,expected);levelOperationBusy=true;try{return s.Core!.ConfirmGuideVisit(cap);}finally{levelOperationBusy=false;}}}
 CombinedGuideSession RequireCombinedSession(AggregateLease owner,CombatQuestSnapshot expected)
 {RequireLease(owner);CheckExpected(expected);_=RequireGenericMapOwner(owner);var s=combinedSession;if(s?.Core is null||!ReferenceEquals(s.Owner,owner))throw Conflict("combined_session_required");return s;}
 static bool PublisherContact(CombatQuestSnapshot s)=>s.Position.MapId==1&&Math.Pow(s.Position.X-(-27.14739990234375),2)+Math.Pow(s.Position.Y,2)+Math.Pow(s.Position.Z-0.3445959985256195,2)<=2.25;
 static bool VerifierContact(CombatQuestSnapshot s)=>s.Position.MapId==1&&Math.Pow(s.Position.X-(-21.75429916381836),2)+Math.Pow(s.Position.Y,2)+Math.Pow(s.Position.Z-10.531700134277344,2)<=2.25;
 static bool Verifier1268Contact(CombatQuestSnapshot s)=>s.Position.MapId==1&&Math.Pow(s.Position.X-(-6.039919853210449),2)+Math.Pow(s.Position.Y,2)+Math.Pow(s.Position.Z-4.296309947967529,2)<=2.25;
 static bool Verifier1269Contact(CombatQuestSnapshot s)=>s.Position.MapId==1&&Math.Pow(s.Position.X-12.358699798583984,2)+Math.Pow(s.Position.Y,2)+Math.Pow(s.Position.Z-23.410600662231445,2)<=2.25;
 static void ValidateCombinedTransaction(CombatQuestSnapshot root,G.Aggregate? before,G.QuestTransaction tx,G.IGuideRootProofAuthority authority)
 {
  var d=CombinedReviewedDeployment.Value;var world=Projection(root);
  if(root.DerivedLevel<3||root.PlayerLife?.Hp is not >0)throw Conflict("combined_real_level_life");
  if(before is null)G.GuideOnly1267GenesisRecovery.Transaction(d,tx,world);
  else if(before.Revision==0){if(!PublisherContact(root))throw Conflict("combined_actual_publisher_position");ValidateCombinedAccept(d,before,tx,world,root.StoreRevision);}
  else if(before.Revision==1)ValidateCombined1267Visit(d,before,tx,GuideObservation(root),authority);
  else if(before.Revision==2){if(!VerifierContact(root))throw Conflict("combined_actual_verifier_position");ValidateCombinedSubmit(d,before,tx,world,root.ReviewedGuides1267!.Version==2);}
  else if(before.Revision==3){if(!VerifierContact(root))throw Conflict("combined1268_actual_publisher_position");ValidateCombined1268Accept(d,before,tx,world,root.StoreRevision);}
  else if(before.Revision==4)ValidateCombined1268Visit(d,before,tx,GuideObservation(root),authority);
  else if(before.Revision==5){if(!Verifier1268Contact(root))throw Conflict("combined1268_actual_verifier_position");ValidateCombined1268Submit(d,before,tx,world);}
  else if(before.Revision==6){if(!Verifier1268Contact(root))throw Conflict("combined1269_actual_publisher_position");ValidateCombined1269Accept(d,before,tx,world,root.StoreRevision);}
  else if(before.Revision==7)ValidateCombined1269Visit(d,before,tx,GuideObservation(root),authority);
  else if(before.Revision==8){if(!Verifier1269Contact(root))throw Conflict("combined1269_actual_verifier_position");ValidateCombined1269Submit(d,before,tx,world);}
  else throw Conflict("combined_guide_chain_completed");
 }
 static void ValidateCombined1269Accept(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.WorldContext actual,long floor)
 {
  var b=before.World;var q=d.Get(1269);G.RecoveryRules.World(actual);G.RecoveryRules.Eligible(q,actual,before);
  if(before.Revision!=6||before.Quests.Length!=2||before.Quests[0].QuestId!=1267||before.Quests[1].QuestId!=1268||before.Quests.Any(x=>x.Phase!=G.QuestPhase.Completed)||before.Rewards.Length!=2||before.TotalEarned!=1300)throw Conflict("combined1269_completed_prerequisites");
  if(actual.CharacterId!=b.CharacterId||actual.Connection!=b.Connection||actual.Epoch<b.Epoch||actual.Epoch==b.Epoch&&(actual.MapId!=b.MapId||actual.PoseRevision<b.PoseRevision)||actual.Level<b.Level||actual.Career!=b.Career||actual.Sect!=b.Sect||actual.Gender!=b.Gender||actual.Camp!=b.Camp)throw Conflict("combined1269_actual_world");
  if(tx.Kind!="Accept"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=6||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""})||tx.After.Quests.IsDefault||tx.After.Quests.Length!=3)throw Conflict("combined1269_accept_hash_chain");
  var accepted=tx.After.Quests[2];if(accepted.QuestId!=1269||accepted.SourceSha256!=q.SourceSha256||accepted.Phase!=G.QuestPhase.Active||accepted.Progress!=0||accepted.AcceptedDeathFloor!=floor||accepted.InstanceId is not{Length:32}||!accepted.InstanceId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||before.Quests.Any(x=>x.InstanceId==accepted.InstanceId))throw Conflict("combined1269_active_instance");
  var expected=before with{Revision=7,World=actual,Quests=before.Quests.Add(accepted)};if(G.Policy.Hash(tx.After)!=G.Policy.Hash(expected))throw Conflict("combined1269_accept_preserves_prior_state");
 }
 static void ValidateCombined1268Submit(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.WorldContext actual)
 {
  var b=before.World;var q=d.Get(1268);G.RecoveryRules.World(actual);G.RecoveryRules.Eligible(q,actual,before);
  if(before.Revision!=5||before.Quests.Length!=2||before.Quests[0].QuestId!=1267||before.Quests[0].Phase!=G.QuestPhase.Completed||before.Quests[1].QuestId!=1268||before.Quests[1].Phase!=G.QuestPhase.Ready||before.Quests[1].Progress!=1||before.GuideVisits.Length!=2||before.Rewards.Length!=1||before.Rewards[0].QuestId!=1267||before.TotalEarned!=650)throw Conflict("combined1268_exact_ready_prerequisite");
  if(actual.CharacterId!=b.CharacterId||actual.Connection!=b.Connection||actual.Epoch<b.Epoch||actual.Epoch==b.Epoch&&(actual.MapId!=b.MapId||actual.PoseRevision<b.PoseRevision)||actual.Level<b.Level||actual.Career!=b.Career||actual.Sect!=b.Sect||actual.Gender!=b.Gender||actual.Camp!=b.Camp)throw Conflict("combined1268_submit_actual_world");
  if(tx.Kind!="Submit"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=5||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""}))throw Conflict("combined1268_submit_hash_chain");
  var state=before.Quests[1];string receipt=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",before.CharacterId,q.Id,state.InstanceId,q.SourceSha256,q.Experience,Deployment=before.DeploymentSha256});
  var expected=before with{Revision=6,World=actual,Quests=before.Quests.SetItem(1,state with{Phase=G.QuestPhase.Completed}),Rewards=before.Rewards.Add(new(1268,state.InstanceId,q.SourceSha256,650,receipt))};
  if(q.Experience!=650||G.Policy.Hash(tx.After)!=G.Policy.Hash(expected))throw Conflict("combined1268_exact_preserved_reward");
 }
 static void ValidateCombined1269Submit(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.WorldContext actual)
 {
  var b=before.World;var q=d.Get(1269);G.RecoveryRules.World(actual);G.RecoveryRules.Eligible(q,actual,before);
  if(before.Revision!=8||before.Quests.Length!=3||before.Quests[0].QuestId!=1267||before.Quests[0].Phase!=G.QuestPhase.Completed||before.Quests[1].QuestId!=1268||before.Quests[1].Phase!=G.QuestPhase.Completed||before.Quests[2].QuestId!=1269||before.Quests[2].Phase!=G.QuestPhase.Ready||before.Quests[2].Progress!=1||before.GuideVisits.Length!=3||before.Rewards.Length!=2||before.Rewards[0].QuestId!=1267||before.TotalEarned!=1300)throw Conflict("combined1269_exact_ready_prerequisite");
  if(actual.CharacterId!=b.CharacterId||actual.Connection!=b.Connection||actual.Epoch<b.Epoch||actual.Epoch==b.Epoch&&(actual.MapId!=b.MapId||actual.PoseRevision<b.PoseRevision)||actual.Level<b.Level||actual.Career!=b.Career||actual.Sect!=b.Sect||actual.Gender!=b.Gender||actual.Camp!=b.Camp)throw Conflict("combined1269_submit_actual_world");
  if(tx.Kind!="Submit"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=8||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""}))throw Conflict("combined1269_submit_hash_chain");
  var state=before.Quests[2];string receipt=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",before.CharacterId,q.Id,state.InstanceId,q.SourceSha256,q.Experience,Deployment=before.DeploymentSha256});
  var expected=before with{Revision=9,World=actual,Quests=before.Quests.SetItem(2,state with{Phase=G.QuestPhase.Completed}),Rewards=before.Rewards.Add(new(1269,state.InstanceId,q.SourceSha256,650,receipt))};
  if(q.Experience!=650||G.Policy.Hash(tx.After)!=G.Policy.Hash(expected))throw Conflict("combined1269_exact_preserved_reward");
 }
 static void ValidateCombined1268Visit(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.GuideRootObservation observed,G.IGuideRootProofAuthority authority)
 {
  var q=d.Get(1268);var target=q.Guide!;var old=before.Quests.Single(x=>x.QuestId==1268);var w=observed.World;var b=before.World;G.RecoveryRules.World(w);G.RecoveryRules.Eligible(q,w,before);
  if(before.Revision!=4||before.Quests.Length!=2||before.GuideVisits.Length!=1||before.Rewards.Length!=1||before.TotalEarned!=650||old.Phase!=G.QuestPhase.Active||old.Progress!=0||old.SourceSha256!=q.SourceSha256)throw Conflict("combined1268_visit_active");
  // Accept legitimate same-root manual level progress while still rejecting rollback.
  if(w.CharacterId!=before.CharacterId||w.CharacterId!=b.CharacterId||w.Connection!=b.Connection||w.MapId!=b.MapId||w.Epoch!=b.Epoch||w.PoseRevision<b.PoseRevision||w.Level<b.Level||w.Career!=b.Career||w.Sect!=b.Sect||w.Gender!=b.Gender||w.Camp!=b.Camp||w.MapId!=target.MapId||observed.StoreRevision<=old.AcceptedDeathFloor||!Hash(observed.AggregateSha256)||!double.IsFinite(observed.X)||!double.IsFinite(observed.Y)||!double.IsFinite(observed.Z)||Math.Pow(observed.X-target.X,2)+Math.Pow(observed.Y-target.Y,2)+Math.Pow(observed.Z-target.Z,2)>2.25)throw Conflict("combined1268_visit_actual_target_scope");
  if(tx.Kind!="GuideVisit"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=4||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""}))throw Conflict("combined1268_visit_hash_chain");
  var visit=new G.GuideVisitCompletion(1268,old.InstanceId,q.SourceSha256,target,observed,"");visit=visit with{ReceiptId=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=d.Sha256,Completion=visit})};
  var expected=before with{Revision=5,World=w,Quests=before.Quests.SetItem(1,old with{Phase=G.QuestPhase.Ready,Progress=1}),GuideVisits=before.GuideVisits.Add(visit)};
  if(G.Policy.Hash(tx.After)!=G.Policy.Hash(expected))throw Conflict("combined1268_visit_no_reward_or_other_mutation");authority.RequireActiveInstance(observed,1268,old.InstanceId,q.SourceSha256,target);authority.RequireDirectPreviousRoot(observed);
 }
 static void ValidateCombined1269Visit(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.GuideRootObservation observed,G.IGuideRootProofAuthority authority)
 {
  var q=d.Get(1269);var target=q.Guide!;var old=before.Quests.Single(x=>x.QuestId==1269);var w=observed.World;var b=before.World;G.RecoveryRules.World(w);G.RecoveryRules.Eligible(q,w,before);
  if(before.Revision!=7||before.Quests.Length!=3||before.GuideVisits.Length!=2||before.Rewards.Length!=2||before.TotalEarned!=1300||old.Phase!=G.QuestPhase.Active||old.Progress!=0||old.SourceSha256!=q.SourceSha256)throw Conflict("combined1269_visit_active");
  // A real same-root manual upgrade may occur after acceptance. Reject rollback, not progress.
  if(w.CharacterId!=before.CharacterId||w.CharacterId!=b.CharacterId||w.Connection!=b.Connection||w.MapId!=b.MapId||w.Epoch!=b.Epoch||w.PoseRevision<b.PoseRevision||w.Level<b.Level||w.Career!=b.Career||w.Sect!=b.Sect||w.Gender!=b.Gender||w.Camp!=b.Camp||w.MapId!=target.MapId||observed.StoreRevision<=old.AcceptedDeathFloor||!Hash(observed.AggregateSha256)||!double.IsFinite(observed.X)||!double.IsFinite(observed.Y)||!double.IsFinite(observed.Z)||Math.Pow(observed.X-target.X,2)+Math.Pow(observed.Y-target.Y,2)+Math.Pow(observed.Z-target.Z,2)>2.25)throw Conflict("combined1269_visit_actual_target_scope");
  if(tx.Kind!="GuideVisit"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=7||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""}))throw Conflict("combined1269_visit_hash_chain");
  var visit=new G.GuideVisitCompletion(1269,old.InstanceId,q.SourceSha256,target,observed,"");visit=visit with{ReceiptId=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=d.Sha256,Completion=visit})};
  var expected=before with{Revision=8,World=w,Quests=before.Quests.SetItem(2,old with{Phase=G.QuestPhase.Ready,Progress=1}),GuideVisits=before.GuideVisits.Add(visit)};
  if(G.Policy.Hash(tx.After)!=G.Policy.Hash(expected))throw Conflict("combined1269_visit_no_reward_or_other_mutation");authority.RequireActiveInstance(observed,1269,old.InstanceId,q.SourceSha256,target);authority.RequireDirectPreviousRoot(observed);
 }
 static void RequireCombinedActive(G.Aggregate before,uint quest,string instance,string source,G.GuideSourceTarget target)
 {
  if(quest is not(1267 or 1268 or 1269))throw Conflict("combined_active_quest_not_enabled");var q=CombinedReviewedDeployment.Value.Get(quest);var s=before.Quests.SingleOrDefault(x=>x.QuestId==quest);
  if(s is null||s.InstanceId!=instance||s.Phase!=G.QuestPhase.Active||s.Progress!=0||s.SourceSha256!=source||source!=q.SourceSha256||target!=q.Guide)throw Conflict("combined_exact_active_source");G.RecoveryRules.Eligible(q,before.World,before);
 }
 // Called only while replaying the complete validated root chain or the acknowledged live Core.
 static void ValidateCombined1268Accept(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.WorldContext actual,long floor)
 {
  var b=before.World;G.RecoveryRules.World(actual);var q=d.Get(1268);
  if(before.Revision!=3||before.Quests.Length!=1||before.Quests[0].QuestId!=1267||before.Quests[0].Phase!=G.QuestPhase.Completed||before.Rewards.Length!=1||before.Rewards[0].QuestId!=1267||before.TotalEarned!=650)throw Conflict("combined1268_completed_prerequisite");
  if(actual.CharacterId!=b.CharacterId||actual.Connection!=b.Connection||actual.Epoch<b.Epoch||actual.Epoch==b.Epoch&&(actual.MapId!=b.MapId||actual.PoseRevision<b.PoseRevision)||actual.Level<b.Level||actual.Career!=b.Career||actual.Sect!=b.Sect||actual.Gender!=b.Gender||actual.Camp!=b.Camp)throw Conflict("combined1268_actual_world_scope");G.RecoveryRules.Eligible(q,actual,before);
  if(tx.Kind!="Accept"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=3||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""})||tx.After.Quests.IsDefault||tx.After.Quests.Length!=2)throw Conflict("combined1268_accept_hash_chain");
  var accepted=tx.After.Quests[1];
  if(accepted.QuestId!=1268||accepted.SourceSha256!=q.SourceSha256||accepted.Phase!=G.QuestPhase.Active||accepted.Progress!=0||accepted.AcceptedDeathFloor!=floor||accepted.InstanceId is not{Length:32}||!accepted.InstanceId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||accepted.InstanceId==before.Quests[0].InstanceId)throw Conflict("combined1268_exact_active_instance");
  var expected=before with{Revision=4,World=actual,Quests=before.Quests.Add(accepted)};
  if(G.Policy.Hash(tx.After)!=G.Policy.Hash(expected))throw Conflict("combined1268_accept_preserve_reward_and_visit");
 }
 static void ValidateCombinedSubmit(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.WorldContext actual,bool rebound=false)
 {
  if(rebound)ValidateReboundReady(d,before);else G.GuideOnly1267Resume.Ready(d,before);G.RecoveryRules.World(actual);var b=before.World;var q=d.Get(1267);var state=before.Quests.Single();
  if(actual.CharacterId!=b.CharacterId||actual.Connection!=b.Connection||actual.Epoch<b.Epoch||actual.Epoch==b.Epoch&&(actual.MapId!=b.MapId||actual.PoseRevision<b.PoseRevision)||actual.Level<b.Level||actual.Career!=b.Career||actual.Sect!=b.Sect||actual.Gender!=b.Gender||actual.Camp!=b.Camp)throw Conflict("combined_submit_actual_world_scope");G.RecoveryRules.Eligible(q,actual,before);
  if(tx.Kind!="Submit"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=2||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""}))throw Conflict("combined_submit_hash_chain");
  string receipt=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",before.CharacterId,q.Id,state.InstanceId,q.SourceSha256,q.Experience,Deployment=before.DeploymentSha256});
  var expected=before with{Revision=3,World=actual,Quests=[state with{Phase=G.QuestPhase.Completed}],Rewards=[new(1267,state.InstanceId,q.SourceSha256,650,receipt)]};
  if(q.Experience!=650||G.Policy.Hash(tx.After)!=G.Policy.Hash(expected))throw Conflict("combined_exact_single_source_reward");
 }
 static void ValidateCombinedAccept(G.Deployment d,G.Aggregate before,G.QuestTransaction tx,G.WorldContext actual,long floor)
 {
  G.GuideOnly1267GenesisRecovery.Snapshot(d,before);var b=before.World;G.RecoveryRules.World(actual);
  // Same-root manual upgrades after Genesis do not revoke original NPC eligibility.
  if(actual.CharacterId!=b.CharacterId||actual.Connection!=b.Connection||actual.Epoch<b.Epoch||actual.Epoch==b.Epoch&&(actual.MapId!=b.MapId||actual.PoseRevision<b.PoseRevision)||actual.Level<b.Level||actual.Career!=b.Career||actual.Sect!=b.Sect||actual.Gender!=b.Gender||actual.Camp!=b.Camp)throw Conflict("combined_accept_actual_world_scope");
  if(tx.Kind!="Accept"||tx.BeforeRevision!=0||tx.BeforeSha256!=G.Policy.Hash(before)||tx.AfterSha256!=G.Policy.Hash(tx.After)||tx.TransactionSha256!=G.Policy.Hash(tx with{TransactionSha256=""}))throw Conflict("combined_accept_original_hash_chain");
  // Validation-only projection: actual is derived from the real pre-CAS root.
  // The original transaction is checked above and is the only object persisted.
  var projectedBefore=before with{World=actual};var projected=tx with{BeforeSha256=G.Policy.Hash(projectedBefore),TransactionSha256=""};projected=projected with{TransactionSha256=G.Policy.Hash(projected)};
  G.GuideOnly1267AcceptRecovery.Transaction(d,projectedBefore,projected,actual,floor);
 }
 sealed class CombinedGuideSession(FreshCombatQuestStore store,AggregateLease owner,G.ITrustedWorld trusted):G.ITrustedWorld,G.IQuestJournal,G.IConfirmedDeathReader,G.IGuideRootProofAuthority,G.IReviewedGuideBoundResumeJournal
 {
  internal readonly AggregateLease Owner=owner;internal G.QuestEngine? Core;internal bool PublicationAttempted;
  internal ReviewedGuideOwnerBinding? BoundResume;internal string? BoundResumeRoot;
  public G.Aggregate ReadAcknowledgedOwnerBinding(string deployment,string version)
  {Owned();if(!store.IsCombinedGuideRebindProfile||deployment!=CombinedGuideDeploymentSha256||version!=G.QuestEngine.ReviewedGuideOwnerBindingVersion||BoundResume is null||BoundResumeRoot!=store.current.AggregateSha256||G.Policy.Hash(store.current.ReviewedGuides1267!.OwnerBindings!.Value.Last())!=G.Policy.Hash(BoundResume))throw Conflict("rebind_acknowledged_binding_required");return BoundResume.BoundState;}
  G.ContactEvidence? issuedContact;string? contactRoot;long contactRevision;
  internal G.ContactEvidence PrepareContact(uint quest,G.ActionKind action,G.NpcIdentity npc)
  {
   Owned();if(IsDefault1267ReviewedFamily(store.marker.Profile)&&quest!=1267)throw Conflict("default1267_only_quest");issuedContact=null;contactRoot=null;var root=store.current;
   var cap=Core!.Prepare(quest,action,npc);
   if(!ReferenceEquals(root,store.current))throw Conflict("combined_contact_prepare_root_changed");
   issuedContact=cap;contactRoot=root.AggregateSha256;contactRevision=root.StoreRevision;return cap;
  }
  internal void CancelEvidence(){Owned();issuedContact=null;contactRoot=null;Core!.CancelContact();}
  internal void RequireContactRoot(G.ContactEvidence cap)
  {
   Owned();var issued=issuedContact;var hash=contactRoot;issuedContact=null;contactRoot=null;
   if(issued is null||!ReferenceEquals(issued,cap)||hash!=store.current.AggregateSha256||contactRevision!=store.current.StoreRevision)
    throw Conflict("combined_contact_full_root_cas");
  }

  void Owned(){if(store.disposed||store.IsFaulted||!ReferenceEquals(store.activeLease,Owner)||!ReferenceEquals(store.combinedSession,this))throw Conflict("combined_owner_retired");_=store.RequireGenericMapOwner(Owner);}
  public G.WorldContext Read(){Owned();var old=store.current;var w=trusted.Read();Owned();if(!ReferenceEquals(old,store.current)||w!=Projection(old))throw Conflict("combined_world_projection");return w;}
  public bool IsContact(G.NpcIdentity npc){Owned();var old=store.current;bool contact=trusted.IsContact(npc);Owned();return ReferenceEquals(old,store.current)&&(npc==CombinedReviewedDeployment.Value.Get(1267).Publishers.Single()&&PublisherContact(old)||npc==CombinedReviewedDeployment.Value.Get(1267).Verifiers.Single()&&VerifierContact(old)||npc==CombinedReviewedDeployment.Value.Get(1268).Verifiers.Single()&&Verifier1268Contact(old)||npc==CombinedReviewedDeployment.Value.Get(1269).Verifiers.Single()&&Verifier1269Contact(old))&&contact;}
  public long LatestSequence{get{Owned();return store.current.StoreRevision;}}
  public bool TryRead(object value,out G.ConfirmedDeath? death){death=null;return false;}
  public G.GuideRootObservation ReadCurrent(){_=Read();return GuideObservation(store.current);}
  public void RequireDirectPreviousRoot(G.GuideRootObservation o){if(o!=ReadCurrent())throw Conflict("combined_actual_observation");}
  public void RequireActiveInstance(G.GuideRootObservation o,uint quest,string instance,string source,G.GuideSourceTarget target)
  {RequireDirectPreviousRoot(o);RequireCombinedActive(store.current.ReviewedGuides1267!.Transactions.Last().Transaction.After,quest,instance,source,target);}
  public G.JournalAck Commit(G.QuestTransaction tx)
  {
   try{Owned();_=Read();var old=store.current;var partition=old.ReviewedGuides1267!;var before=EffectiveReviewedState(partition);if(IsDefault1267ReviewedFamily(store.marker.Profile)&&(partition.Revision>=4||tx.After.Quests.Any(q=>q.QuestId!=1267)||tx.After.Rewards.Any(r=>r.QuestId!=1267)))return new(G.CommitStatus.Rejected,"","");
    if(before?.Revision==0&&!IsContact(CombinedReviewedDeployment.Value.Get(1267).Publishers.Single()))return new(G.CommitStatus.Rejected,"","");
    if((before?.Revision is 2 or 3)&&!IsContact(CombinedReviewedDeployment.Value.Get(1267).Verifiers.Single()))return new(G.CommitStatus.Rejected,"","");
    if((before?.Revision is 5 or 6)&&!IsContact(CombinedReviewedDeployment.Value.Get(1268).Verifiers.Single()))return new(G.CommitStatus.Rejected,"","");
    if(before?.Revision==8&&!IsContact(CombinedReviewedDeployment.Value.Get(1269).Verifiers.Single()))return new(G.CommitStatus.Rejected,"","");
    ValidateCombinedTransaction(old,before,tx,this);var next=partition with{Revision=partition.Revision+1,Transactions=partition.Transactions.Add(new(old.StoreRevision+1,old.AggregateSha256,tx))};
    PublicationAttempted=true;store.Commit(old.Position,old.Inventory,old.Quest,old.Combat,old.KillQuest,reviewedGuides1267:next);return new(G.CommitStatus.Applied,tx.TransactionSha256,tx.AfterSha256);
   }catch(QuestStoreConflictException){return new(G.CommitStatus.Rejected,"","");}catch{store.IsFaulted=true;return new(G.CommitStatus.OutcomeUnknown,"","");}
  }
 }
 sealed class CombinedHistoricalAuthority(CombatQuestSnapshot root,G.Aggregate before):G.IGuideRootProofAuthority
 {
  public G.GuideRootObservation ReadCurrent()=>GuideObservation(root);
  public void RequireDirectPreviousRoot(G.GuideRootObservation o){if(o!=ReadCurrent())throw Conflict("combined_history_observation");}
  public void RequireActiveInstance(G.GuideRootObservation o,uint q,string instance,string source,G.GuideSourceTarget target)
  {RequireDirectPreviousRoot(o);RequireCombinedActive(before,q,instance,source,target);}
 }
 static string CombinedPreserved(Aggregate a){var n=System.Text.Json.JsonSerializer.SerializeToNode(a,Json)!.AsObject();n.Remove("storeRevision");n.Remove("reviewedGuides1267");return G.Policy.Hash(n);}
 static void ValidateCombinedHistory(string directory,Marker marker,PinnedPolicy policy,All31Registry registry,Func<byte[],CommitRecord,CombatQuestSnapshot>? decode)
 {
  if(marker.Profile is not(OrdinaryGroundProfile or Default1267Profile or CombinedGuideEquipmentProfile or CombinedGuideRebindProfile))return;if(decode is null)throw Conflict("combined_history_decoder_required");Aggregate? previousWire=null;CombatQuestSnapshot? previous=null;
  var files=Directory.GetFiles(directory,"commit-*.json").Order(StringComparer.Ordinal);
  foreach(string file in files)
  {
   var record=Parse<CommitRecord>(ReadFile(directory,Path.GetFileName(file),4096));var bytes=ReadFile(directory,record.AggregateFile,MaximumAggregateBytes);if(Codec.Hash(bytes)!=record.AggregateSha256)throw Conflict("combined_history_payload");var wire=Parse<Aggregate>(bytes);var now=decode(bytes,record);var p=now.ReviewedGuides1267!;
   if(previous is null){if(p.Revision!=0)throw Conflict("combined_genesis_empty");}
   else if(G.Policy.Hash(p)!=G.Policy.Hash(previous.ReviewedGuides1267))
   {
    var old=previous.ReviewedGuides1267!;if(ValidateOwnerBindingTransition(previousWire!,wire,previous,now)){previous=now;previousWire=wire;continue;}if(p.Revision!=old.Revision+1||p.Transactions.Length!=old.Transactions.Length+1||G.Policy.Hash(p.Transactions.RemoveAt(p.Transactions.Length-1))!=G.Policy.Hash(old.Transactions)||CombinedPreserved(wire)!=CombinedPreserved(previousWire!))throw Conflict("combined_single_root_preservation");
    var e=p.Transactions[^1];if(e.RootRevision!=now.StoreRevision||e.BeforeRootSha256!=previous.AggregateSha256)throw Conflict("combined_exact_previous_root");var before=EffectiveReviewedState(old);ValidateCombinedTransaction(previous,before,e.Transaction,new CombinedHistoricalAuthority(previous,before!));
   }
   previous=now;previousWire=wire;
  }
 }
}
