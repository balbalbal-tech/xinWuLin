using System.Collections.ObjectModel;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewAll31ClientScope(long ConnectionGeneration,uint MapId,uint RuntimeMapId,long MapEpoch,long EntryWorldRevision,string ExpectedInstanceId="");
public sealed record NewAll31InitialLife(uint EntityId,long Generation,bool Alive);
// Only fully authenticated roster/Join/travel owner creates scope. Raw pages never change published HP.
public sealed class NewAll31CombatClientState
{
 private NewAll31ClientScope? scope;private NewAll31ClientMapRegistry? registry;private Dictionary<uint,NewAll31InitialLife> initial=new();
 private NewConfiguredAll31HealthPage? first;private List<NewConfiguredAll31HealthRow>? partial;private int nextPage;
 private NewConfiguredAll31Attack? pending;private NewConfiguredAll31AttackResult? committed;private long sequence;
 private NewConfiguredAll31HealthRow? feedbackBefore;private long issuedPlayerLife;private bool feedbackRetired;private NewFieldWindupHitFeedback? completedFeedback;
 public void RetireWindupFeedback(){feedbackRetired=true;feedbackBefore=null;completedFeedback=null;if(committed is not null)committed=committed with{WindupFeedback=null};}
 public NewFieldWindupHitFeedback? TakeWindupFeedback(long currentPlayerLife){var value=completedFeedback;completedFeedback=null;return value?.PlayerLife==currentPlayerLife?value:null;}
 private string publishedCheckpoint="";
 public string PublishedCheckpoint=>publishedCheckpoint;
 public IReadOnlyDictionary<uint,NewConfiguredAll31HealthRow> Published{get;private set;}=Empty();
 public long PublishedRevision{get;private set;}=-1;
 public string InstanceId{get;private set;}="";
 public bool HasPublished{get;private set;}
 public bool WaitingForHealth=>scope is not null&&(!HasPublished||partial is not null||committed is not null);
 public bool AttackPending=>pending is not null||committed is not null;
 public bool Ready=>scope is not null&&HasPublished&&!WaitingForHealth&&!AttackPending;
 public string Diagnostic{get;private set;}="unbound";
 private static IReadOnlyDictionary<uint,NewConfiguredAll31HealthRow> Empty()=>new ReadOnlyDictionary<uint,NewConfiguredAll31HealthRow>(new Dictionary<uint,NewConfiguredAll31HealthRow>());
 private static bool Hex(string? s,int n)=>s?.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public void Reset(){feedbackRetired=false;feedbackBefore=null;issuedPlayerLife=0;completedFeedback=null;scope=null;registry=null;initial.Clear();ClearRound();pending=null;committed=null;Published=Empty();PublishedRevision=-1;HasPublished=false;InstanceId="";publishedCheckpoint="";Diagnostic="retired";}
 private void ClearRound(){first=null;partial=null;nextPage=0;}
 public void Bind(NewAll31ClientScope current,NewAll31ClientMapRegistry source,IEnumerable<NewAll31InitialLife> authoritativeRoster)
 {
  Reset();if(current.ConnectionGeneration<1||current.MapEpoch<1||current.EntryWorldRevision<1||current.MapId!=source.MapId||current.RuntimeMapId!=source.RuntimeMapId||current.ExpectedInstanceId.Length>0&&!Hex(current.ExpectedInstanceId,32))throw new InvalidDataException("all31_client_scope");
  var rows=authoritativeRoster.ToArray();if(rows.Length!=source.Candidates.Count||rows.Select(r=>r.EntityId).Distinct().Count()!=rows.Length||rows.Any(r=>!source.Candidates.ContainsKey(r.EntityId)||r.Generation is <1 or >int.MaxValue))throw new InvalidDataException("all31_client_initial_roster");
  initial=rows.ToDictionary(r=>r.EntityId);scope=current;registry=source;InstanceId=current.ExpectedInstanceId;Diagnostic="await_complete_map_health";
 }
 public NewConfiguredAll31Attack? TryAttack(NewAll31ClientScope current,uint entity,long worldRevision,bool inputAllowed)=>TryAttack(current,entity,worldRevision,inputAllowed,0);
 public NewConfiguredAll31Attack? TryAttack(NewAll31ClientScope current,uint entity,long worldRevision,bool inputAllowed,long playerLife)
 {
  if(scope!=current||!Ready||!inputAllowed||worldRevision<current.EntryWorldRevision||!Published.TryGetValue(entity,out var target)||target.Hp<=0)return null;
  feedbackRetired=false;completedFeedback=null;feedbackBefore=target;issuedPlayerLife=playerLife;
  pending=new(1,checked(++sequence),current.MapId,current.MapEpoch,worldRevision,entity,target.Generation,target.TargetRevision);return pending;
 }
 // Only an authenticated explicit prepared cancellation can release its exact ordinary reservation.
 public bool CancelPreparedReservation(NewAll31ClientScope current,long requestSequence)
 {
  if(scope!=current||committed is not null||pending?.RequestSequence!=requestSequence)return false;
  pending=null;feedbackBefore=null;issuedPlayerLife=0;completedFeedback=null;Diagnostic="prepared_cancelled";return true;
 }
 public bool AcceptResult(NewAll31ClientScope current,NewConfiguredAll31AttackResult value)=>AcceptResult(current,value,false,0);
 public bool AcceptResult(NewAll31ClientScope current,NewConfiguredAll31AttackResult value,bool feedbackNegotiated,long playerLife)
 {
  if(scope!=current||value.MapId!=current.MapId||value.MapEpoch!=current.MapEpoch||pending is null||value.RequestSequence!=pending.RequestSequence)return false;
  try{
   if(value.WindupFeedback is{} feedback)
   {
    NewFieldWindupFeedback.Validate(feedback);
    if(!feedbackNegotiated||value.Code!="Committed"||value.SourceDamageOutcome=="miss"||issuedPlayerLife<1||feedback.PlayerLife!=issuedPlayerLife||!feedbackRetired&&playerLife!=issuedPlayerLife||feedback.EntityId!=pending.EntityId||feedback.Generation!=pending.Generation)
     throw new InvalidDataException("windup_feedback_owner_or_receipt");
    if(feedbackRetired)value=value with{WindupFeedback=null};
   }
   if(value.SourceDamageOutcome is not(null or "hit" or "miss")||value.SourceDamageOutcome is not null&&value.Code!="Committed"||value.Version!=1||value.WorldRevision<current.EntryWorldRevision||value.CombatInstanceId!=InstanceId||!Hex(value.Checkpoint,64)||value.CombatRevision<0)throw new InvalidDataException("all31_result_scope");
   if(value.Code=="Committed")
   {if(value.WorldRevision!=pending.WorldRevision||value.CombatRevision<=PublishedRevision)throw new InvalidDataException("all31_result_commit_revision");committed=value;}
   else if(!value.Code.StartsWith("Rejected:",StringComparison.Ordinal))throw new InvalidDataException("all31_result_unknown_no_retry");
   pending=null;Diagnostic=value.Code;return true;
  }catch{Reset();throw;}
 }
 public bool AcceptHealth(NewAll31ClientScope current,NewConfiguredAll31HealthPage p)
 {
  // Retired connection/map pages are ignored, never imported into current map or allowed to reset it.
  if(scope!=current||p.MapId!=current.MapId||p.MapEpoch!=current.MapEpoch)return false;
  try{
   int count=registry!.Candidates.Count,pages=Math.Max(1,(count+31)/32);
   if(p.Version!=1||p.RuntimeMapId!=current.RuntimeMapId||p.WorldRevision<current.EntryWorldRevision||p.RegistrySha256!=NewConfiguredAll31CombatProtocol.RegistrySha256||p.MapSubsetSha256!=registry.SubsetSha256||!Hex(p.CombatInstanceId,32)||InstanceId.Length>0&&p.CombatInstanceId!=InstanceId||!Hex(p.Checkpoint,64)||!Hex(p.SnapshotSha256,64)||p.CombatRevision<0||p.Pages!=pages||p.Pages>30||p.Page<0||p.Page>=pages||p.TotalRows!=count||p.Rows is null||p.Rows.Length!=Math.Min(32,count-p.Page*32))throw new InvalidDataException("all31_health_scope_shape");
   if(p.CombatRevision<PublishedRevision)return false;
   if(first is null)
   {if(p.Page!=0)throw new InvalidDataException("all31_page_zero_required");first=p;partial=new(count);nextPage=0;}
   if(p.Page!=nextPage||p.Version!=first.Version||p.MapId!=first.MapId||p.RuntimeMapId!=first.RuntimeMapId||p.MapEpoch!=first.MapEpoch||p.WorldRevision!=first.WorldRevision||p.CombatInstanceId!=first.CombatInstanceId||p.CombatRevision!=first.CombatRevision||p.RegistrySha256!=first.RegistrySha256||p.MapSubsetSha256!=first.MapSubsetSha256||p.Checkpoint!=first.Checkpoint||p.SnapshotSha256!=first.SnapshotSha256||p.Pages!=first.Pages||p.TotalRows!=first.TotalRows)throw new InvalidDataException("all31_round_mismatch");
   foreach(var r in p.Rows)
   {
    if(r is null||!registry.Candidates.ContainsKey(r.EntityId)||r.Generation is <1 or >int.MaxValue||r.LifeId!=$"{p.CombatInstanceId}:{r.EntityId}:{r.Generation}"||r.TargetRevision<1||r.MaxHp!=100||r.Hp<0||r.Hp>r.MaxHp||partial!.Count>0&&r.EntityId<=partial[^1].EntityId)throw new InvalidDataException("all31_health_row_source_life_order");
    partial!.Add(r);
   }
   nextPage++;if(nextPage!=pages)return false;
   var rows=partial!.ToArray();var snapshot=new NewConfiguredAll31HealthSnapshot(first.Version,first.MapId,first.RuntimeMapId,first.MapEpoch,first.WorldRevision,first.CombatInstanceId,first.CombatRevision,first.RegistrySha256,first.MapSubsetSha256,first.Checkpoint,rows);
   if(rows.Length!=count||NewConfiguredAll31CombatProtocol.Hash(snapshot)!=first.SnapshotSha256||HasPublished&&first.CombatRevision==PublishedRevision&&(first.Checkpoint!=publishedCheckpoint||rows.Length!=Published.Count||rows.Any(r=>!Published.TryGetValue(r.EntityId,out var oldRow)||oldRow!=r))||committed is not null&&(first.CombatRevision!=committed.CombatRevision||first.WorldRevision!=committed.WorldRevision||first.Checkpoint!=committed.Checkpoint))throw new InvalidDataException("all31_complete_hash_commit");
   foreach(var row in rows)
   {
    if(!HasPublished&&(!initial.TryGetValue(row.EntityId,out var life)||life.Generation!=row.Generation||life.Alive!=(row.Hp>0)))throw new InvalidDataException("all31_initial_life");
    if(Published.TryGetValue(row.EntityId,out var old)&&(row.Generation<old.Generation||row.TargetRevision<old.TargetRevision||row.Generation>old.Generation&&(!registry.Candidates[row.EntityId].Respawn||row.TargetRevision<=old.TargetRevision)||row.Generation==old.Generation&&(row.Hp>old.Hp||row.TargetRevision==old.TargetRevision&&row!=old)))throw new InvalidDataException("all31_life_rollback_equivocation_or_forbidden_respawn");
   }
   NewFieldWindupHitFeedback? admittedFeedback=null;
   if(committed?.WindupFeedback is{} feedback)
   {
    var after=rows.SingleOrDefault(r=>r.EntityId==feedback.EntityId);
    if(feedbackBefore is not{} before||after is null||after.Generation!=before.Generation||after.LifeId!=before.LifeId||after.TargetRevision<=before.TargetRevision||after.Hp<=0||after.Hp>=before.Hp)
     throw new InvalidDataException("windup_feedback_requires_same_living_target_positive_damage");
    admittedFeedback=feedback;
   }
   if(committed is not null){completedFeedback=admittedFeedback;feedbackBefore=null;issuedPlayerLife=0;}
   Published=new ReadOnlyDictionary<uint,NewConfiguredAll31HealthRow>(rows.ToDictionary(r=>r.EntityId));PublishedRevision=first.CombatRevision;publishedCheckpoint=first.Checkpoint;InstanceId=first.CombatInstanceId;HasPublished=true;committed=null;ClearRound();Diagnostic="full_map_health_published";return true;
  }catch{Reset();throw;}
 }
}
