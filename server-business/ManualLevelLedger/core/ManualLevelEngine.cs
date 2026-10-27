using XinWuLin.GenericNewQuest;
namespace XinWuLin.NewManualLevel;
public sealed class ManualLevelEngine {
 public const string Schema="NEW-manual-level-ledger-fresh-v1";
 private readonly object gate=new();private readonly Guid owner=Guid.NewGuid();private readonly LevelTable table;private readonly IProgressionJournal journal;private readonly ITrustedSession session;private readonly IMonotonicClock clock;private ProgressionAggregate state;private LevelCapability? pending;private bool faulted;private bool busy;private long lastTime;
 public bool Faulted {get{lock(gate)return faulted;}}
 public ManualLevelEngine(LevelTable table,IProgressionJournal journal,ITrustedSession session,IMonotonicClock clock){this.table=table;this.journal=journal;this.session=session;this.clock=clock;state=journal.ReadCommitted();Validate(state);var c=session.Read();if(!SameOwner(c,state.Scope)||!c.Alive)throw new InvalidDataException("authenticated_scope_required");}
 private static bool SameOwner(SessionScope a,SessionScope b)=>a.CharacterId==b.CharacterId&&a.Connection==b.Connection;
 private IDisposable Enter(){if(busy)throw new InvalidOperationException("reentrant_operation");busy=true;return new Operation(this);}
 private sealed class Operation:IDisposable {private readonly ManualLevelEngine core;public Operation(ManualLevelEngine core){this.core=core;}public void Dispose(){core.busy=false;}}
 private void Check(){if(faulted)throw new InvalidOperationException("unknown_outcome_locked");}
 private long Now(){var t=clock.Milliseconds;if(t<0||t<lastTime)throw new InvalidOperationException("clock_regression");lastTime=t;return t;}
 private SessionScope Current(){var c=session.Read();if(!SameOwner(c,state.Scope)||!c.Alive||c.Epoch<state.Scope.Epoch||(c.Epoch==state.Scope.Epoch&&(c.MapId!=state.Scope.MapId||c.PoseRevision<state.Scope.PoseRevision)))throw new InvalidOperationException("retired_or_stale_scope");return c;}
 public ProgressionAggregate ReadAcknowledged(){lock(gate){using var operation=Enter();Check();return state;}}
 public LevelCapability Prepare(){lock(gate){using var operation=Enter();Check();var c=Current();var latest=journal.ReadCommitted();Validate(latest);if(Policy.Hash(latest)!=Policy.Hash(state))throw new InvalidOperationException("aggregate_changed_requires_reopen");long cost=table.Cost(state.Level);if(cost<=0||state.Available<cost)throw new InvalidOperationException("insufficient_available_exp");if(pending is not null)pending.Used=true;pending=new(owner,c,state.Revision,state.Level,cost,checked(Now()+10000));return pending;}}
 public void Cancel(){lock(gate){using var operation=Enter();if(pending is not null)pending.Used=true;pending=null;}}
 public LevelResult Confirm(LevelCapability capability){lock(gate){using var operation=Enter();Check();var c=Current();if(capability is null||capability.Owner!=owner||!ReferenceEquals(capability,pending)||capability.Used||capability.Scope!=c||capability.Revision!=state.Revision||capability.Level!=state.Level||capability.Cost!=table.Cost(state.Level)||Now()>=capability.Expires)throw new InvalidOperationException("capability_fence");capability.Used=true;pending=null;
  if(state.Available<capability.Cost)throw new InvalidOperationException("insufficient_available_exp");var spend=new LevelSpend(Guid.NewGuid().ToString("N"),state.Scope.CharacterId,state.Level,checked(state.Level+1),capability.Cost,LevelTable.SourceSha256,LevelTable.PolicyVersion,state.Revision,"");spend=spend with {ReceiptSha256=Policy.Hash(spend)};
  var after=state with {Revision=checked(state.Revision+1),Scope=c,Level=spend.ToLevel,Spends=state.Spends.Add(spend)};Validate(after);
  var tx=new LevelTransaction(Guid.NewGuid().ToString("N"),state.Revision,Policy.Hash(state),after,Policy.Hash(after),"");tx=tx with {TransactionSha256=Policy.Hash(tx)};
  JournalAck? ack;try{if(session.Read()!=c)return new("Rejected",null);ack=journal.Commit(tx);}catch{faulted=true;return new("OutcomeUnknown",null);}
  if(ack?.Status==CommitStatus.Rejected)return new("Rejected",null);
  bool same;try{same=session.Read()==c;}catch{faulted=true;return new("OutcomeUnknown",null);}
  if(ack is null||ack.Status!=CommitStatus.Applied||ack.TransactionSha256!=tx.TransactionSha256||ack.AfterSha256!=tx.AfterSha256||!same){faulted=true;return new("OutcomeUnknown",null);}
  state=after;return new("Applied",state,spend.ReceiptSha256);
 }}
 private void Validate(ProgressionAggregate a){
  if(a.Schema!=Schema||a.PolicyVersion!=LevelTable.PolicyVersion||a.LevelTableSha256!=LevelTable.SourceSha256||a.Revision<0||a.Scope.CharacterId.Length==0||a.Scope.Connection<=0||a.Scope.MapId==0||a.Scope.Epoch<=0||a.Scope.PoseRevision<0||a.QuestDeploymentSha256.Length!=64||a.OtherGameplayStateSha256.Length!=64)throw new InvalidDataException("aggregate_domain");
  _=table.At(a.Level);if(a.Quests.IsDefault||a.Deaths.IsDefault||a.Rewards.IsDefault||a.Spends.IsDefault||a.Quests.Length>256||a.Rewards.Length>256||a.Deaths.Length>4096||a.Spends.Length>119)throw new InvalidDataException("aggregate_budget");
  if(a.Quests.Select(x=>x.QuestId).Distinct().Count()!=a.Quests.Length||a.Rewards.Select(x=>x.QuestId).Distinct().Count()!=a.Rewards.Length||a.Rewards.Select(x=>x.ReceiptId).Distinct().Count()!=a.Rewards.Length)throw new InvalidDataException("duplicate_quest_reward");
  foreach(var r in a.Rewards){if(r.Experience<=0||r.SourceSha256.Length!=64||!a.Quests.Any(q=>q.QuestId==r.QuestId&&q.InstanceId==r.InstanceId&&q.SourceSha256==r.SourceSha256&&q.Phase==QuestPhase.Completed))throw new InvalidDataException("reward_requires_same_aggregate_completion");var expected=Policy.Hash(new {Domain="NEW-generic-quest-reward",CharacterId=a.Scope.CharacterId,Id=r.QuestId,r.InstanceId,r.SourceSha256,r.Experience,Deployment=a.QuestDeploymentSha256});if(r.ReceiptId!=expected)throw new InvalidDataException("reward_receipt_hash");}
  int level=1;long revision=-1;var seen=new HashSet<string>();foreach(var s in a.Spends){if(!seen.Add(s.SpendId)||s.CharacterId!=a.Scope.CharacterId||s.FromLevel!=level||s.ToLevel!=level+1||s.Amount!=table.Cost(level)||s.SourceTableSha256!=LevelTable.SourceSha256||s.PolicyVersion!=LevelTable.PolicyVersion||s.BeforeRevision<=revision||s.BeforeRevision>=a.Revision||s.ReceiptSha256!=Policy.Hash(s with {ReceiptSha256=""}))throw new InvalidDataException("spend_chain");level++;revision=s.BeforeRevision;}
  if(level!=a.Level||a.Earned<0||a.Spent<0||a.Available<0)throw new InvalidDataException("level_balance_chain");
 }
}
