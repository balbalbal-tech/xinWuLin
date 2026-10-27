using System.Collections.Immutable;
namespace XinWuLin.GenericNewQuest;
public sealed class QuestEngine {
 private readonly object gate=new();private readonly Guid owner=Guid.NewGuid();private readonly Deployment deployment;private readonly ITrustedWorld world;private readonly IConfirmedDeathReader deaths;private readonly IMonotonicClock clock;private readonly IQuestJournal journal;
 private Aggregate state;private long lastClock;private long lastDeathSequence;private bool faulted;private bool busy;private ContactEvidence? pending;
 public bool Faulted {get {lock(gate)return faulted;}}
 public Aggregate ReadAcknowledged(){lock(gate){using var operation=Enter();Check();return state;}}
 public QuestEngine(Deployment deployment,ITrustedWorld world,IConfirmedDeathReader deaths,IMonotonicClock clock,IQuestJournal journal) {
  this.deployment=deployment;this.world=world;this.deaths=deaths;this.clock=clock;this.journal=journal;
  var c=world.Read();if(string.IsNullOrWhiteSpace(c.CharacterId)||c.Connection<=0||c.MapId==0||c.Epoch<=0||c.PoseRevision<0)throw new InvalidOperationException("invalid_context");
  state=new(c.CharacterId,deployment.Sha256,-1,c,ImmutableArray<QuestState>.Empty,ImmutableArray<DeathConsumption>.Empty,ImmutableArray<RewardReceipt>.Empty);
  var result=Commit("Genesis",state with {Revision=0},c);if(result.Status!="Applied")throw new InvalidOperationException("genesis_not_acknowledged");
 }
 private IDisposable Enter(){if(busy)throw new InvalidOperationException("reentrant_operation");busy=true;return new Operation(this);}
 private sealed class Operation:IDisposable {private readonly QuestEngine core;public Operation(QuestEngine core){this.core=core;}public void Dispose(){core.busy=false;}}
 private void Check(){if(faulted)throw new InvalidOperationException("outcome_unknown_core_locked");}
 private long Now(){long t=clock.Milliseconds;if(t<lastClock||t<0)throw new InvalidOperationException("clock_regression");lastClock=t;return t;}
 private long Sequence(){long s=deaths.LatestSequence;if(s<lastDeathSequence||s<0)throw new InvalidOperationException("death_sequence_regression");lastDeathSequence=s;return s;}
 private WorldContext Current(){var c=world.Read();if(c.CharacterId!=state.CharacterId||c.Connection!=state.World.Connection||!c.Alive||c.Epoch<state.World.Epoch||(c.Epoch==state.World.Epoch&&(c.MapId!=state.World.MapId||c.PoseRevision<state.World.PoseRevision)))throw new InvalidOperationException("owner_retired_or_dead");return c;}
 private void Eligible(QuestDefinition q,WorldContext c) {
  if(c.Level<1||c.Career<0||c.Career>22||c.Level<q.MinLevel||(q.MaxLevel>0&&c.Level>q.MaxLevel))throw new InvalidOperationException("level_gate");
  if(q.CareerMask!=0&&(q.CareerMask&(1<<c.Career))==0)throw new InvalidOperationException("career_gate");
  if((q.Sect!=0&&q.Sect!=c.Sect)||(q.Gender!=0&&q.Gender!=c.Gender)||(q.Camp!=0&&q.Camp!=c.Camp))throw new InvalidOperationException("role_gate");
  if(q.Prerequisites.Any(id=>!state.Quests.Any(x=>x.QuestId==id&&x.Phase==QuestPhase.Completed&&state.Rewards.Any(r=>r.QuestId==id&&r.InstanceId==x.InstanceId&&r.SourceSha256==x.SourceSha256))))throw new InvalidOperationException("prerequisite_gate");
 }
 public ContactEvidence Prepare(uint questId,ActionKind action,NpcIdentity npc) {lock(gate){using var operation=Enter();Check();var c=Current();var q=deployment.Get(questId);Eligible(q,c);var existing=state.Quests.SingleOrDefault(x=>x.QuestId==questId);
  var targets=action switch {ActionKind.Accept=>q.Publishers,ActionKind.Submit=>q.Verifiers,ActionKind.Talk when q.Primitive=="Talk"=>q.TalkTargets,_=>throw new InvalidOperationException("action_kind")};
  if(action==ActionKind.Accept?existing is not null:existing is null||existing.Phase!=(action==ActionKind.Submit?QuestPhase.Ready:QuestPhase.Active))throw new InvalidOperationException("quest_phase");
  if(!targets.Contains(npc)||npc.MapId!=c.MapId||!world.IsContact(npc))throw new InvalidOperationException("npc_contact");
  if(pending is not null)pending.Used=true;pending=new(owner,action,questId,c,npc,checked(Now()+10000),state.Revision);return pending;
 }}
 public void CancelContact(){lock(gate){using var operation=Enter();if(pending is not null)pending.Used=true;pending=null;}}
 public OperationResult Confirm(ContactEvidence evidence) {lock(gate){using var operation=Enter();Check();var c=Current();if(evidence is null||evidence.Owner!=owner||evidence.Used||!ReferenceEquals(evidence,pending))throw new InvalidOperationException("contact_capability");
  if(evidence.Context!=c||evidence.Revision!=state.Revision||Now()>=evidence.Expires||!world.IsContact(evidence.Npc))throw new InvalidOperationException("contact_fence");
  evidence.Used=true;pending=null;var q=deployment.Get(evidence.QuestId);Eligible(q,c);var quests=state.Quests;var rewards=state.Rewards;string? receipt=null;
  if(evidence.Action==ActionKind.Accept){if(quests.Any(x=>x.QuestId==q.Id))throw new InvalidOperationException("already_accepted");quests=quests.Add(new(q.Id,q.SourceSha256,QuestPhase.Active,0,Guid.NewGuid().ToString("N"),Sequence()));}
  else {var old=quests.Single(x=>x.QuestId==q.Id);var index=quests.IndexOf(old);
   if(evidence.Action==ActionKind.Talk){if(q.Primitive!="Talk"||old.Phase!=QuestPhase.Active)throw new InvalidOperationException("phase");quests=quests.SetItem(index,old with {Progress=1,Phase=QuestPhase.Ready});}
   else {if(old.Phase!=QuestPhase.Ready||rewards.Any(x=>x.QuestId==q.Id))throw new InvalidOperationException("already_rewarded_or_not_ready");receipt=Policy.Hash(new {Domain="NEW-generic-quest-reward",state.CharacterId,q.Id,old.InstanceId,q.SourceSha256,q.Experience,Deployment=deployment.Sha256});rewards=rewards.Add(new(q.Id,old.InstanceId,q.SourceSha256,q.Experience,receipt));quests=quests.SetItem(index,old with {Phase=QuestPhase.Completed});}
  }
  var after=state with {Revision=state.Revision+1,World=c,Quests=quests,Rewards=rewards};_ = after.TotalEarned;return Commit(evidence.Action.ToString(),after,c,receipt);
 }}
 public DeathEvidence CaptureDeath(object opaqueServerDeath){lock(gate){using var operation=Enter();Check();var c=Current();if(!deaths.TryRead(opaqueServerDeath,out var d)||d is null||string.IsNullOrWhiteSpace(d.DeathId)||d.KillerCharacterId!=c.CharacterId||d.MapId!=c.MapId||d.Epoch!=c.Epoch||d.Identity.MapId!=c.MapId||d.ServerSequence<=0||d.ServerSequence>Sequence())throw new InvalidOperationException("not_authoritative_death");return new(owner,d,c,state.Revision,checked(Now()+10000));}}
 public OperationResult CreditDeath(uint questId,DeathEvidence evidence){lock(gate){using var operation=Enter();Check();var c=Current();if(evidence is null||evidence.Owner!=owner||evidence.Used||evidence.Context!=c||evidence.Revision!=state.Revision||Now()>=evidence.Expires)throw new InvalidOperationException("death_fence");evidence.Used=true;
  var q=deployment.Get(questId);Eligible(q,c);var old=state.Quests.SingleOrDefault(x=>x.QuestId==questId);var d=evidence.Death;
  if(q.Primitive!="Kill"||old is null||old.Phase!=QuestPhase.Active||d.ServerSequence<=old.AcceptedDeathFloor||!q.KillTargets.Contains(d.Identity))throw new InvalidOperationException("death_source_or_phase");
  if(state.Deaths.Any(x=>x.DeathId==d.DeathId))throw new InvalidOperationException("death_consumed");
  int progress=checked(old.Progress+1);var updated=old with {Progress=progress,Phase=progress>=q.TargetCount?QuestPhase.Ready:QuestPhase.Active};
  return Commit("Death",state with {Revision=state.Revision+1,World=c,Quests=state.Quests.SetItem(state.Quests.IndexOf(old),updated),Deaths=state.Deaths.Add(new(d,q.Id,old.InstanceId))},c);
 }}
 private OperationResult Commit(string kind,Aggregate after,WorldContext context,string? receipt=null) {
  try{if(world.Read()!=context)return new("Rejected",null);}catch{faulted=true;return new("OutcomeUnknown",null);}
  if(after.Quests.Length>256||after.Deaths.Length>4096||after.Rewards.Length>256)throw new InvalidOperationException("bounded_model_capacity");
  var tx=new QuestTransaction(Guid.NewGuid().ToString("N"),kind,state.Revision,Policy.Hash(state),after,Policy.Hash(after),"");tx=tx with {TransactionSha256=Policy.Hash(tx)};
  JournalAck ack;try{ack=journal.Commit(tx);}catch{faulted=true;return new("OutcomeUnknown",null);}
  if(ack is null){faulted=true;return new("OutcomeUnknown",null);}
  if(ack.Status==CommitStatus.Rejected)return new("Rejected",null);
  bool sameContext;try{sameContext=world.Read()==context;}catch{faulted=true;return new("OutcomeUnknown",null);}
  if(ack.Status!=CommitStatus.Applied||ack.TransactionSha256!=tx.TransactionSha256||ack.AfterSha256!=tx.AfterSha256||!sameContext){faulted=true;return new("OutcomeUnknown",null);}
  state=after;return new("Applied",state,receipt);
 }
}
