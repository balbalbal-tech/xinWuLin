using System.Collections.Immutable;
namespace XinWuLin.GenericNewQuest;
// Full original transaction CAS is checked before validation-only projections.
// Guide1206 shares the current Generic aggregate; projections are validation only.
public static class GuideRootRecovery
{
 static bool Same<T>(T a,T b)=>Policy.Hash(a)==Policy.Hash(b);
 static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static InvalidDataException Bad(string s)=>new("guide_root_recovery_"+s);
 static Aggregate WithoutGuides(Deployment d,Aggregate a)=>a with{Quests=a.Quests.Where(q=>d.Get(q.QuestId).Primitive!="Guide").ToImmutableArray(),Rewards=a.Rewards.Where(q=>d.Get(q.QuestId).Primitive!="Guide").ToImmutableArray(),GuideVisits=ImmutableArray<GuideVisitCompletion>.Empty};
 static string VisitReceipt(string deployment,GuideVisitCompletion e)=>Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=deployment,Completion=e with{ReceiptId=""}});
 static string Reward(Aggregate a,QuestDefinition q,QuestState state)=>Policy.Hash(new{Domain="NEW-generic-quest-reward",a.CharacterId,q.Id,state.InstanceId,q.SourceSha256,q.Experience,Deployment=a.DeploymentSha256});
 static void ProofShape(GuideVisitCompletion e,QuestDefinition q,QuestState state,string deployment)
 {
  if(e is null||e.Observation is null||q.Guide is null||e.QuestId!=q.Id||e.InstanceId!=state.InstanceId||e.QuestSourceIdentity!=q.SourceSha256||e.Target!=q.Guide||e.ReceiptId!=VisitReceipt(deployment,e))throw Bad("visit_source_instance");
  var o=e.Observation;KillRootRecoveryRules.World(o.World);
  if(o.StoreRevision<0||!Hex(o.AggregateSha256,64)||o.World.MapId!=q.Guide.MapId||!double.IsFinite(o.X)||!double.IsFinite(o.Y)||!double.IsFinite(o.Z)||Math.Pow(o.X-q.Guide.X,2)+Math.Pow(o.Y-q.Guide.Y,2)+Math.Pow(o.Z-q.Guide.Z,2)>2.25)throw Bad("visit_root_geometry");
 }
 public static void Snapshot(Deployment d,Aggregate a,IRootDeathHistory deaths)
 {
  ReviewedGuideDeployment.Require(d);
  int maxQuests=d.QuestIds.Length,maxVisits=d.QuestIds.Count(id=>d.Get(id).Primitive=="Guide");
  if(a is null||a.Quests.IsDefault||a.Rewards.IsDefault||a.Deaths.IsDefault||a.GuideVisits.IsDefault||a.Quests.Length>maxQuests||a.Rewards.Length>maxQuests||a.GuideVisits.Length>maxVisits||a.Quests.Any(q=>q is null)||a.Rewards.Any(r=>r is null)||a.GuideVisits.Any(v=>v is null)||a.Quests.Select(q=>q.QuestId).Distinct().Count()!=a.Quests.Length||a.Quests.Select(q=>q.InstanceId).Distinct().Count()!=a.Quests.Length||a.Rewards.Select(q=>q.QuestId).Distinct().Count()!=a.Rewards.Length||a.GuideVisits.Select(q=>q.QuestId).Distinct().Count()!=a.GuideVisits.Length)throw Bad("full_snapshot_shape");
  KillRootRecoveryRules.Snapshot(d.WithoutGuideValidationOnly(),WithoutGuides(d,a),deaths);
  foreach(var state in a.Quests.Where(q=>d.Get(q.QuestId).Primitive=="Guide"))
  {
   var q=d.Get(state.QuestId);
   // Capacity two is only a domain bound, never permission to mix immutable careers.
   try{KillRootRecoveryRules.Eligible(q,a.World,a);}catch(InvalidOperationException){throw Bad("guide_role_or_prerequisite");}
   if(q.Guide is null||q.TargetCount!=1||q.Experience!=650||state.SourceSha256!=q.SourceSha256||!Hex(state.InstanceId,32)||state.AcceptedDeathFloor<0||!Enum.IsDefined(state.Phase)||state.Progress!=(state.Phase==QuestPhase.Active?0:1))throw Bad("guide_state");
   var visits=a.GuideVisits.Where(v=>v.QuestId==state.QuestId).ToArray();if(visits.Length!=(state.Phase==QuestPhase.Active?0:1))throw Bad("guide_visit_phase");foreach(var e in visits){ProofShape(e,q,state,a.DeploymentSha256);if(e.Observation.World.CharacterId!=a.CharacterId||e.Observation.World.Career!=a.World.Career||e.Observation.World.Sect!=a.World.Sect||e.Observation.World.Gender!=a.World.Gender||e.Observation.World.Camp!=a.World.Camp)throw Bad("visit_character_immutable_role");}
   var rewards=a.Rewards.Where(r=>r.QuestId==state.QuestId).ToArray();if(rewards.Length!=(state.Phase==QuestPhase.Completed?1:0))throw Bad("guide_reward_phase");foreach(var r in rewards)if(r.InstanceId!=state.InstanceId||r.SourceSha256!=q.SourceSha256||r.Experience!=q.Experience||r.ReceiptId!=Reward(a,q,state))throw Bad("guide_reward_identity");
  }
  if(a.GuideVisits.Any(e=>!a.Quests.Any(q=>q.QuestId==e.QuestId&&d.Get(q.QuestId).Primitive=="Guide"))||a.Rewards.Any(r=>!a.Quests.Any(q=>q.QuestId==r.QuestId))||a.Deaths.Any(e=>d.Get(e.QuestId).Primitive!="Kill"))throw Bad("orphan_or_wrong_primitive");_=a.TotalEarned;
 }
 static QuestTransaction Project(QuestTransaction original,Aggregate? before,Aggregate after,string? kind=null)
 {
  var tx=original with{Kind=kind??original.Kind,BeforeSha256=Policy.Hash(before??after with{Revision=-1}),After=after,AfterSha256=Policy.Hash(after),TransactionSha256=""};return tx with{TransactionSha256=Policy.Hash(tx)};
 }
 public static void Transition(Deployment d,Aggregate? before,QuestTransaction tx,WorldContext rootWorld,IRootDeathHistory deaths,IGuideRootProofAuthority authority)
 {
  ArgumentNullException.ThrowIfNull(deaths);ArgumentNullException.ThrowIfNull(authority);
  if(tx is null||!Hex(tx.TransactionId,32)||tx.TransactionSha256!=Policy.Hash(tx with{TransactionSha256=""})||tx.AfterSha256!=Policy.Hash(tx.After)||tx.After.World!=rootWorld)throw Bad("original_transaction_hash_world");
  var a=tx.After;Snapshot(d,a,deaths);
  if(before is null)
  {
   if(tx.Kind!="Genesis"||tx.BeforeRevision!=-1||a.Revision!=0||a.Quests.Length!=0||a.Rewards.Length!=0||a.Deaths.Length!=0||a.GuideVisits.Length!=0||tx.BeforeSha256!=Policy.Hash(a with{Revision=-1}))throw Bad("original_genesis");return;
  }
  Snapshot(d,before,deaths);
  if(tx.BeforeRevision!=before.Revision||tx.BeforeSha256!=Policy.Hash(before)||a.Revision!=checked(before.Revision+1)||a.CharacterId!=before.CharacterId||a.DeploymentSha256!=before.DeploymentSha256)throw Bad("full_original_cas");
  if(tx.Kind=="RootResume")
  {
   RootRecoveryRules.ResumeScope(before.World,rootWorld);if(!Same(before.Quests,a.Quests)||!Same(before.Rewards,a.Rewards)||!Same(before.Deaths,a.Deaths)||!Same(before.GuideVisits,a.GuideVisits))throw Bad("resume_full_state_preservation");return;
  }
  if(a.World.CharacterId!=before.World.CharacterId||a.World.Connection!=before.World.Connection||a.World.Epoch<before.World.Epoch||(a.World.Epoch==before.World.Epoch&&(a.World.MapId!=before.World.MapId||a.World.PoseRevision<before.World.PoseRevision)))throw Bad("owner_world_scope");
  // Preserve cross-primitive ordering too, not just two independently filtered arrays.
  if(tx.Kind=="Accept")
  {if(a.Quests.Length!=before.Quests.Length+1||!Same(a.Quests.Take(before.Quests.Length).ToArray(),before.Quests.ToArray()))throw Bad("accept_full_prefix");}
  else if(!a.Quests.Select(q=>q.QuestId).SequenceEqual(before.Quests.Select(q=>q.QuestId)))throw Bad("full_quest_order");
  if(tx.Kind=="Submit")
  {if(a.Rewards.Length!=before.Rewards.Length+1||!Same(a.Rewards.Take(before.Rewards.Length).ToArray(),before.Rewards.ToArray()))throw Bad("submit_full_reward_prefix");}
  else if(!Same(a.Rewards,before.Rewards))throw Bad("non_submit_full_rewards");
  var oldGuides=before.Quests.Where(q=>d.Get(q.QuestId).Primitive=="Guide").ToArray();var newGuides=a.Quests.Where(q=>d.Get(q.QuestId).Primitive=="Guide").ToArray();
  bool guideChange=!Same(oldGuides,newGuides)||!Same(before.GuideVisits,a.GuideVisits)||!Same(before.Rewards.Where(r=>d.Get(r.QuestId).Primitive=="Guide").ToArray(),a.Rewards.Where(r=>d.Get(r.QuestId).Primitive=="Guide").ToArray());
  if(!guideChange)
  {var b=WithoutGuides(d,before);var next=WithoutGuides(d,a);KillRootRecoveryRules.Transition(d.WithoutGuideValidationOnly(),b,Project(tx,b,next),deaths);return;}
  if(!Same(before.Deaths,a.Deaths))throw Bad("guide_death_mutation");
  QuestState changed;QuestState? old=null;
  if(tx.Kind=="Accept")changed=a.Quests[^1];
  else
  {
   var changes=a.Quests.Where((q,i)=>!Same(q,before.Quests[i])).ToArray();if(changes.Length!=1)throw Bad("exact_one_guide_change");changed=changes[0];old=before.Quests.Single(q=>q.QuestId==changed.QuestId);
  }
  var def=d.Get(changed.QuestId);if(def.Primitive!="Guide"||def.Guide is null)throw Bad("guide_only_change");KillRootRecoveryRules.Eligible(def,rootWorld,before);
  Aggregate expected;
  if(tx.Kind=="Accept")
  {
   if(changed.Phase!=QuestPhase.Active||changed.Progress!=0||before.Quests.Any(q=>q.QuestId==changed.QuestId))throw Bad("accept_state");
   // Actual Store retains live AND historical AcceptedDeathFloor==previous.StoreRevision.
   expected=before with{Revision=a.Revision,World=rootWorld,Quests=before.Quests.Add(changed)};
  }
  else if(tx.Kind=="GuideVisit")
  {
   if(old!.Phase!=QuestPhase.Active||old.Progress!=0||a.GuideVisits.Length!=before.GuideVisits.Length+1||!Same(a.GuideVisits.Take(before.GuideVisits.Length).ToArray(),before.GuideVisits.ToArray()))throw Bad("visit_append_active");var e=a.GuideVisits[^1];ProofShape(e,def,old,a.DeploymentSha256);
   if(e.Observation.World!=rootWorld)throw Bad("visit_world");authority.RequireActiveInstance(e.Observation,def.Id,old.InstanceId,def.SourceSha256,def.Guide);authority.RequireDirectPreviousRoot(e.Observation);
   expected=before with{Revision=a.Revision,World=rootWorld,Quests=before.Quests.SetItem(before.Quests.IndexOf(old),old with{Progress=1,Phase=QuestPhase.Ready}),GuideVisits=before.GuideVisits.Add(e)};
  }
  else if(tx.Kind=="Submit")
  {
   if(old!.Phase!=QuestPhase.Ready||old.Progress!=1||before.Rewards.Any(r=>r.QuestId==old.QuestId))throw Bad("submit_ready_once");var reward=new RewardReceipt(def.Id,old.InstanceId,def.SourceSha256,def.Experience,Reward(before,def,old));
   expected=before with{Revision=a.Revision,World=rootWorld,Quests=before.Quests.SetItem(before.Quests.IndexOf(old),old with{Phase=QuestPhase.Completed}),Rewards=before.Rewards.Add(reward)};
  }
  else throw Bad("guide_transaction_kind");
  if(!Same(a,expected))throw Bad("exact_full_transition");
 }
}
