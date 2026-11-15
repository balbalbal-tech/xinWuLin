using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.BusinessHost.OrdinaryStorage;
namespace Jianxia2.BusinessHost.OrdinaryLethalTraining;

internal enum LethalMutationKind { Begin, End, Revive }
internal sealed record LethalCaller(uint CharacterId,int Generation,string Account,long Peer);
internal sealed record LethalMutation(LethalMutationKind Kind,string RequestId,string AdmissionToken,long PlayerBefore,long ActorBefore,
 string EncounterId,int LifeSequence,string DeathId,PracticeTargetRef? Target);
internal sealed record LethalResult(bool Accepted,bool Saved,string Outcome,string Code,string EncounterId="",bool Replayed=false);
// Isolated transactions, not registered with Host. All calls require the same Host
// gate. Authority must distinguish dead Read/Revive from alive Begin, never reuse
// an alive-only combat admission for Revive. No default mode is changed.
internal sealed partial class OrdinaryLethalTrainingService
{
 private readonly OnlineState state;
 private readonly Func<LethalCaller,LethalMutationKind?,bool> authority;
 private readonly Func<LethalCaller,AdventureMovementState?> movement;
 private readonly Func<LethalCaller,bool> idle;
 private readonly Func<bool> saved;
 private readonly Func<long> unixMs;
 private readonly Action<OnlineState,Action> commit;
 private sealed record Admission(LethalCaller Caller,string Token,string MovementSession,long Player,long Actor);
 private readonly Dictionary<long,Admission> admissions=[];
 private bool executing,faulted;
 internal bool Faulted=>faulted;
 internal OrdinaryLethalTrainingService(OnlineState state,Func<LethalCaller,LethalMutationKind?,bool> authority,
  Func<LethalCaller,AdventureMovementState?> movement,Func<LethalCaller,bool> idle,Func<bool> saved,Func<long> unixMs,
  Action<OnlineState,Action> commit)
 {this.state=state;this.authority=authority;this.movement=movement;this.idle=idle;this.saved=saved;this.unixMs=unixMs;this.commit=commit;}
 private bool Owner(LethalCaller c)=>state.Characters.TryGetValue(c.CharacterId,out var ch)&&ch.Account==c.Account&&
  state.AdventurePlayers.TryGetValue(c.CharacterId,out var p)&&p.CharacterGeneration==c.Generation&&
  state.Gameplay.Actors.TryGetValue(c.CharacterId,out var a)&&a.Generation==c.Generation;
 private LethalResult Deny(string code)=>new(false,!faulted&&saved(),faulted?"unknown":"rejected",code);
 internal void Retire(LethalCaller c)
 {RetireOwnLease(c);if(admissions.TryGetValue(c.Peer,out var a)&&a.Caller==c)admissions.Remove(c.Peer);}
 internal string ReadAdmission(LethalCaller c)
 {
  if(executing||faulted||!saved()||!Owner(c)||!authority(c,null))return "";
  BusinessStore.Validate(state);
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var m=movement(c);
  if(m is null||!m.Saved||m.Moving||m.GsMap is not(100 or 204)||m.PositionRevision!=p.Revision)return "";
  if(!admissions.ContainsKey(c.Peer)&&admissions.Count>=4096)return "";
  string token=Guid.NewGuid().ToString("N");admissions[c.Peer]=new(c,token,m.Session,p.Revision,a.Revision);return token;
 }
 private bool TokenCurrent(LethalCaller c,LethalMutation q)=>admissions.TryGetValue(c.Peer,out var a)&&a.Caller==c&&a.Token==q.AdmissionToken&&
  a.Player==q.PlayerBefore&&a.Actor==q.ActorBefore&&movement(c)?.Session==a.MovementSession;
 private static bool Shape(LethalMutation q)=>q.RequestId is{Length:32}&&q.RequestId.All(char.IsAsciiHexDigit)&&q.PlayerBefore>0&&q.ActorBefore>0&&q.LifeSequence==1&&
  (q.Kind==LethalMutationKind.Begin?q.Target is not null&&q.EncounterId==""&&q.DeathId=="":
   q.Kind is LethalMutationKind.End or LethalMutationKind.Revive&&q.Target is null&&q.EncounterId is{Length:32}&&q.EncounterId.All(char.IsAsciiHexDigit)&&
   (q.Kind==LethalMutationKind.End?q.DeathId=="":q.DeathId is{Length:32}&&q.DeathId.All(char.IsAsciiHexDigit)));
 private static bool SameCut(LethalTrainingCut cut,LethalMutation q)=>cut.PlayerBefore==q.PlayerBefore&&cut.ActorBefore==q.ActorBefore;
 private LethalResult? Prior(StoredLethalTraining? h,LethalMutation q)
 {
  if(h is null)return null;
  if(h.Birth.RequestId==q.RequestId)return q.Kind==LethalMutationKind.Begin&&h.Birth.Target==q.Target&&SameCut(h.Birth.Cut,q)?
   new(true,true,"committed","",h.Birth.EncounterId,true):Deny("lethal_nonce_conflict");
  if(h.End is{} e&&e.RequestId==q.RequestId)return q.Kind==LethalMutationKind.End&&q.EncounterId==h.Birth.EncounterId&&SameCut(e.Cut,q)?
   new(true,true,"committed","",q.EncounterId,true):Deny("lethal_nonce_conflict");
  if(h.Revive is{} r&&r.RequestId==q.RequestId)return q.Kind==LethalMutationKind.Revive&&q.EncounterId==h.Birth.EncounterId&&r.DeathId==q.DeathId&&SameCut(r.Cut,q)?
   new(true,true,"committed","",q.EncounterId,true):Deny("lethal_nonce_conflict");
  return null;
 }
 internal LethalResult Check(LethalCaller c,LethalMutation q)
 {
  if(!Shape(q)||executing||faulted||!saved()||!Owner(c)||!authority(c,null))return Deny("lethal_check_unavailable");
  BusinessStore.Validate(state); // A malformed root never certifies absence.
  var result=Prior(state.AdventurePlayers[c.CharacterId].LethalTraining,q);if(result is not null)return result;
  Retire(c);return new(false,true,"not_committed","",q.EncounterId);
 }
 internal LethalResult Execute(LethalCaller c,LethalMutation q)
 {
  if(!Shape(q)||executing||faulted||!saved()||!Owner(c)||!authority(c,null))return Deny("lethal_unavailable");
  BusinessStore.Validate(state);
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var h=p.LethalTraining;
  var prior=Prior(h,q);if(prior is not null)return prior;
  // Stop the exact runtime lease before an explicit terminal attempt, but keep
  // its admission token until commit/absence. Retiring a failed End is safe.
  if(q.Kind!=LethalMutationKind.Begin){RetireOwnLease(c);}
  if(!authority(c,q.Kind)||!TokenCurrent(c,q)||!idle(c)||p.Revision!=q.PlayerBefore||a.Revision!=q.ActorBefore)return Deny("lethal_cut_unavailable");
  var m=movement(c);
  if(m is null||!m.Saved||m.Moving||m.GsMap is not(100 or 204)||m.PositionRevision!=p.Revision)return Deny("lethal_movement_stale");
  long now=unixMs();var cut=new LethalTrainingCut(p.Revision,a.Revision,now);Action<StoredAdventurePlayer> stage;string encounter;
  if(q.Kind==LethalMutationKind.Begin)
  {
   if(h is not null||p.Hp<=0||p.OrdinarySparring is null||p.Position.Map!=100||m.GsMap!=100||p.Retaliation?.Sessions.Any(s=>s.Close is null)==true)return Deny("lethal_birth_unavailable");
   var round=OrdinaryPracticePolicy.Last(p);var target=q.Target!;
   if(round?.SkillTimeline is null||target.LocalId is<1 or>10||target!=OrdinaryPracticeSkillPolicy.Reference(p,round,target.LocalId)||
    OrdinaryPracticeSkillPolicy.CurrentHealth(round)[target.LocalId-1]<=0||!OrdinaryRetaliation.OrdinaryRetaliationEvidence.InRange(p.Position,NoviceHunting.NoviceContacts.RabbitPosition(target.LocalId)))return Deny("lethal_target_unavailable");
   int reserve=checked(OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p)+22);
   if(p.Revision>AdventureInitialPolicy.MaximumRevision-reserve||a.Revision>long.MaxValue-reserve)return Deny("lethal_revision_capacity");
   encounter=Guid.NewGuid().ToString("N");var b=new LethalTrainingBirth(encounter,q.RequestId,"",AdventureInitialPolicy.Digest(JsonSerializer.Serialize(p.OrdinarySparring.Enrollment,BusinessStore.Json)),target,1,p.Hp,cut);
   b=b with{RequestSha256=OrdinaryLethalTrainingHistory.BirthHash(b)};stage=np=>np.LethalTraining=new(){Birth=b};
  }
  else
  {
   if(h is null||h.Birth.EncounterId!=q.EncounterId||h.End is not null||h.Revive is not null)return Deny("lethal_encounter_unavailable");
   encounter=h.Birth.EncounterId;
   if(q.Kind==LethalMutationKind.End)
   {
    if(p.Hp<=0)return Deny("lethal_dead_requires_revive");
    var end=new LethalTrainingEnd(q.RequestId,"",1,p.Hp,cut);end=end with{RequestSha256=OrdinaryLethalTrainingHistory.EndHash(encounter,end)};
    stage=np=>np.LethalTraining!.End=end;
   }
   else
   {
    string death=h.Hits.LastOrDefault()?.DeathId??"";
    if(!OrdinaryLethalTrainingPlan.TryRevive(p.Hp,1,death!="",false,death,q.DeathId,out var plan))return Deny("lethal_death_mismatch");
    var revive=new LethalTrainingRevive(q.RequestId,"",death,1,2,0,1,cut);revive=revive with{RequestSha256=OrdinaryLethalTrainingHistory.ReviveHash(encounter,revive)};
    stage=np=>{np.LethalTraining!.Revive=revive;np.Hp=plan.HpAfter;};
   }
  }
  var outcome=CommitChange(c,q.Kind,m,p,a,encounter,stage,()=>TokenCurrent(c,q));
  if(outcome.Accepted)Retire(c);return outcome;
 }
 private LethalResult CommitChange(LethalCaller c,LethalMutationKind kind,AdventureMovementState m,
  StoredAdventurePlayer p,Jianxia2.BusinessScripts.LearningActor a,string encounter,Action<StoredAdventurePlayer> stage,Func<bool> fence)
 {
  long pr=p.Revision,ar=a.Revision;
  int published=0;bool handed=false;executing=true;
  try
  {
   var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
   var np=next.AdventurePlayers[c.CharacterId];var na=next.Gameplay.Actors[c.CharacterId];stage(np);np.Revision=checked(pr+1);na.Revision=checked(ar+1);
   BusinessStore.Validate(next);
   if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Deny("lethal_snapshot_capacity");
   if(faulted||!saved()||!Owner(c)||!authority(c,kind)||!idle(c)||!fence()||movement(c)!=m||
    !ReferenceEquals(state.AdventurePlayers[c.CharacterId],p)||!ReferenceEquals(state.Gameplay.Actors[c.CharacterId],a)||p.Revision!=pr||a.Revision!=ar)return Deny("lethal_commit_fence");
   handed=true;commit(next,()=>{if(++published!=1){faulted=true;return;}p.LethalTraining=np.LethalTraining;p.Hp=np.Hp;p.Revision=np.Revision;a.Revision=na.Revision;});
   if(published!=1||faulted){faulted=true;Retire(c);return new(false,false,"unknown","lethal_save_unknown",encounter);}
   return new(true,true,"committed","",encounter);
  }
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
  {if(handed||published!=0)faulted=true;Retire(c);return Deny(faulted?"lethal_save_unknown":"lethal_validation_rejected");}
  finally{executing=false;}
 }
}
