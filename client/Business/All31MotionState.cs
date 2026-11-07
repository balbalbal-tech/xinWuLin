using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.All31SourceMotionCandidate;
public sealed record MotionScope(long ConnectionGeneration,uint MapId,uint RuntimeMapId,long MapEpoch,string InstanceId);
public sealed record MotionCue(MotionScope Scope,long RequestSequence,long CombatRevision,string Checkpoint,uint EntityId,long Generation,string LifeId,int ServerHp,bool Death,bool Miss=false);
// Pure presentation correlation. Entry receives only the existing All31 gameplay model's admitted full snapshot.
public sealed class All31MotionState
{
 private sealed record Pending(NewConfiguredAll31Attack Request,NewConfiguredAll31HealthRow Before,long Revision,NewConfiguredAll31AttackResult? Result=null);
 private MotionScope? scope;private NewAll31ClientMapRegistry? registry;private Pending? pending;private long sequence;
 public string Diagnostic{get;private set;}="unbound";
 private static bool Hex(string? s,int n)=>s?.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public void Bind(MotionScope s,NewAll31ClientMapRegistry map)
 {Clear();if(s.ConnectionGeneration<1||s.MapId!=map.MapId||s.RuntimeMapId!=map.RuntimeMapId||s.MapEpoch<1||!Hex(s.InstanceId,32))throw new InvalidDataException("all31_motion_bind_scope");scope=s;registry=map;Diagnostic="bound_no_motion";}
 public void Cancel(){pending=null;Diagnostic="cancelled_no_gameplay_write";}
 public void Clear(){Cancel();scope=null;registry=null;Diagnostic="retired";}
 public bool Issued(MotionScope current,NewConfiguredAll31Attack q,NewConfiguredAll31HealthRow before,long combatRevision)
 {
  if(scope!=current){Cancel();return false;}
  if(pending is not null||registry is null||!registry.Candidates.ContainsKey(q.EntityId)||q.Version!=1||q.RequestSequence<=sequence||q.MapId!=current.MapId||q.MapEpoch!=current.MapEpoch||q.WorldRevision<1||q.Generation<1||q.TargetRevision<1||before.EntityId!=q.EntityId||before.Generation!=q.Generation||before.TargetRevision!=q.TargetRevision||before.LifeId!=$"{current.InstanceId}:{q.EntityId}:{q.Generation}"||before.Hp is <1 or >100||before.MaxHp!=100||combatRevision<0)return false;
  sequence=q.RequestSequence;pending=new(q,before,combatRevision);Diagnostic="waiting_committed_receipt_and_complete_HP";return true;
 }
 public bool AdmittedResult(MotionScope current,NewConfiguredAll31AttackResult result)
 {
  if(scope!=current){Cancel();return false;}
  if(pending is not{} p||result.RequestSequence!=p.Request.RequestSequence)return false;
  if(p.Result is not null||result.Version!=1||result.MapId!=current.MapId||result.MapEpoch!=current.MapEpoch||result.CombatInstanceId!=current.InstanceId||result.WorldRevision!=p.Request.WorldRevision||result.Code!="Committed"||result.SourceDamageOutcome is not (null or "" or "hit" or "miss")||result.CombatRevision<=p.Revision||!Hex(result.Checkpoint,64)){Cancel();Diagnostic="rejected_or_mismatched_no_motion";return false;}
  pending=p with{Result=result};return true;
 }
 public MotionCue? AdmittedSnapshot(MotionScope current,NewConfiguredAll31HealthSnapshot value)
 {
  if(scope!=current){Cancel();return null;}
  if(pending is not{} p||p.Result is not{} result||registry is null)return null;
  // Complete source roster is still checked here; upstream alone authenticates transport and page hash.
  if(value.Version!=1||value.MapId!=current.MapId||value.RuntimeMapId!=current.RuntimeMapId||value.MapEpoch!=current.MapEpoch||value.CombatInstanceId!=current.InstanceId||value.RegistrySha256!=NewConfiguredAll31CombatProtocol.RegistrySha256||value.MapSubsetSha256!=registry.SubsetSha256||value.Rows is null||value.Rows.Length!=registry.Candidates.Count||value.Rows.Select(r=>r.EntityId).Distinct().Count()!=value.Rows.Length||value.Rows.Any(r=>!registry.Candidates.ContainsKey(r.EntityId))){Cancel();Diagnostic="incomplete_or_foreign_source_no_motion";return null;}
  pending=null;
  var row=value.Rows.SingleOrDefault(r=>r.EntityId==p.Request.EntityId);
  if(value.CombatRevision!=result.CombatRevision||value.WorldRevision!=result.WorldRevision||value.Checkpoint!=result.Checkpoint||row is null||row.Generation!=p.Before.Generation||row.LifeId!=p.Before.LifeId||row.TargetRevision<=p.Before.TargetRevision||row.MaxHp!=100||row.Hp<0||(result.SourceDamageOutcome=="miss" ? row.Hp!=p.Before.Hp : row.Hp>=p.Before.Hp)){Diagnostic="superseded_no_damage_or_life_change_no_motion";return null;}
  Diagnostic="source_motion_cue_not_original_combat_timing";
  return new(current,result.RequestSequence,result.CombatRevision,result.Checkpoint,row.EntityId,row.Generation,row.LifeId,row.Hp,row.Hp==0,result.SourceDamageOutcome=="miss");
 }
}
// A pure owner model for a future runtime adapter. It NEVER infers AnimationFinished from wall time or HP.
public sealed record DeathPlaybackOwner(MotionScope Scope,uint EntityId,long Generation,string LifeId,long Ordinal,long RequestSequence,long CombatRevision,ulong ActorInstanceId,ulong AnimationPlayerInstanceId,string ImportedClipPath);
public sealed class All31DeathPlaybackState
{
 private long ordinal;public DeathPlaybackOwner? Owner{get;private set;}
 public bool Visible=>Owner is not null;
 public DeathPlaybackOwner Begin(MotionCue cue,string exactImportedClipPath,ulong actualActorInstanceId,ulong actualAnimationPlayerInstanceId)
 {
  Cancel();if(!cue.Death||cue.ServerHp!=0||cue.Generation<1||cue.LifeId!=$"{cue.Scope.InstanceId}:{cue.EntityId}:{cue.Generation}"||string.IsNullOrEmpty(exactImportedClipPath)||actualActorInstanceId==0||actualAnimationPlayerInstanceId==0)throw new InvalidDataException("death_playback_owner_requires_server_dead_and_verified_clip");
  // Caller must have verified r2 exact Wulai source+imported death25 contract before Begin.
  return Owner=new(cue.Scope,cue.EntityId,cue.Generation,cue.LifeId,checked(++ordinal),cue.RequestSequence,cue.CombatRevision,actualActorInstanceId,actualAnimationPlayerInstanceId,exactImportedClipPath);
 }
 public void Cancel()=>Owner=null;
 public bool Reconcile(MotionScope scope,NewConfiguredAll31HealthRow row,bool actualActorServerDead,ulong actualActorInstanceId,ulong actualAnimationPlayerInstanceId)
 {
  if(Owner is not{} owner)return false;
  if(owner.Scope!=scope||owner.EntityId!=row.EntityId||owner.Generation!=row.Generation||owner.LifeId!=row.LifeId||row.Hp!=0||!actualActorServerDead||owner.ActorInstanceId!=actualActorInstanceId||owner.AnimationPlayerInstanceId!=actualAnimationPlayerInstanceId){Cancel();return false;}
  return true; // Unrelated accepted fullHP may reset base Visible; restore only this same-life visual owner.
 }
 public bool AnimationFinished(DeathPlaybackOwner capturedOwner,string actualFinishedClip,ulong actualActorInstanceId,ulong actualAnimationPlayerInstanceId)
 {
  if(capturedOwner is null||Owner!=capturedOwner||actualFinishedClip!=capturedOwner.ImportedClipPath||actualActorInstanceId!=capturedOwner.ActorInstanceId||actualAnimationPlayerInstanceId!=capturedOwner.AnimationPlayerInstanceId)return false;
  Owner=null;return true;
 }
}
