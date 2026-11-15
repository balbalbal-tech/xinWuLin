using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;

internal sealed record RetaliationCaller(uint CharacterId,int Generation,string Account,long OwnerToken);
internal sealed record RetaliationStart(string RequestId,long PlayerBefore,long ActorBefore,PracticeTargetRef Target,string AdmissionToken);
internal sealed record RetaliationEnd(string RequestId,string SessionId,long PlayerBefore,long ActorBefore,string AdmissionToken);
internal sealed record RetaliationResult(bool Accepted,bool Saved,string Code,string SessionId="",bool Replayed=false);
// Detached transactions only. Host wiring/lease scheduler and wire protocol are not installed.
internal sealed partial class OrdinaryRetaliationService
{
 private readonly OnlineState state;
 private readonly Func<RetaliationCaller,bool,string?> authorize;
 private readonly Func<RetaliationCaller,AdventureMovementState?> movement;
 private readonly Func<bool> saved;
 private readonly Func<RetaliationCaller,bool> safeCut;
 private readonly Func<long> unixMs;
 private readonly Action<OnlineState,Action> commit;
 private bool executing,faulted;
 internal bool Faulted=>faulted;
 internal OrdinaryRetaliationService(OnlineState state,Func<RetaliationCaller,bool,string?> authorize,
  Func<RetaliationCaller,AdventureMovementState?> movement,Func<bool> saved,Func<long> unixMs,Action<OnlineState,Action> commit,Func<RetaliationCaller,bool> safeCut)
 {this.state=state;this.authorize=authorize;this.movement=movement;this.saved=saved;this.unixMs=unixMs;this.commit=commit;this.safeCut=safeCut;}
 private RetaliationResult Deny(string code)=>new(false,!faulted&&saved(),code);
 private bool Owner(RetaliationCaller c)
  =>state.Characters.TryGetValue(c.CharacterId,out var ch)&&ch.Account==c.Account&&
   state.AdventurePlayers.TryGetValue(c.CharacterId,out var p)&&p.CharacterGeneration==c.Generation&&
   state.Gameplay.Actors.TryGetValue(c.CharacterId,out var a)&&a.Generation==c.Generation;
 private bool Idle(uint id)
 {
  var p=state.AdventurePlayers[id];
  return OrdinaryPracticePolicy.BusyCode(p)==""&&state.ActiveSkills.TryGetValue(id,out var owner)&&owner.PendingCastId.Length==0&&
   owner.Whole is not null&&owner.Whole.Casts.All(c=>c.Status=="completed")&&owner.Target.FetterCount==0&&owner.Target.Fetters.Count==0&&
   p.NoviceHunting?.Combat?.Targets.Values.Any(t=>t.FetterCount!=0)!=true&&
   !p.OrdinaryPractice!.Rounds.Any(r=>r.SkillTimeline is{} t&&(t.PendingCastId.Length!=0||t.PendingImpactCommands!=0||t.Facets.Values.Any(f=>f.Fetters.Count!=0)))&&
   OrdinaryCrafting.OrdinaryCraftingPolicy.Pending(p) is null&&OrdinaryCrafting.OrdinaryCraftingRestHistory.Pending(p) is null&&
   p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is not {Completed:false};
 }
 internal RetaliationResult Start(RetaliationCaller c,RetaliationStart request)
 {
  if(!Owner(c)||authorize(c,true) is not null)return Deny("retaliation_owner_or_admission");
  if(executing||faulted||!saved())return Deny("retaliation_save_pending");
  if(request.Target is null||request.Target.LocalId is <1 or >10||!OrdinaryCrafting.OrdinaryCraftingPolicy.RequestValid(request.RequestId))return Deny("retaliation_request_invalid");
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];
  var prior=p.Retaliation?.Sessions.SingleOrDefault(s=>s.Birth.RequestId==request.RequestId);
  if(prior is not null)return prior.Birth.Target==request.Target&&prior.Birth.Cut.PlayerBefore==request.PlayerBefore&&prior.Birth.Cut.ActorBefore==request.ActorBefore?
   new(true,true,"retaliation_replayed",prior.Birth.SessionId,true):Deny("retaliation_nonce_conflict");
  if(p.Retaliation?.Sessions.Any(s=>s.Close?.RequestId==request.RequestId)==true)return Deny("retaliation_nonce_conflict");
  if(!AdmissionCurrent(c,request.AdmissionToken,request.PlayerBefore,request.ActorBefore))return Deny("retaliation_admission_stale");
  if(p.OrdinarySparring is null||p.OrdinaryPractice is null||p.Hp<=1||(!Idle(c.CharacterId)||!safeCut(c)))return Deny("retaliation_activity_unavailable");
  if(p.Retaliation is{} h&&(h.Sessions.Count>=4||h.Sessions.Any(s=>s.Close is null||s.Birth.Target.RoundGeneration==request.Target.RoundGeneration)))return Deny("retaliation_history_capacity");
  if(p.Revision!=request.PlayerBefore||a.Revision!=request.ActorBefore)return Deny("retaliation_revision_stale");
  var m=movement(c);if(m is null||m.GsMap!=100||!m.Saved||m.Moving||m.PositionRevision!=p.Revision||p.Position.Map!=100)return Deny("retaliation_position_stale");
  var round=OrdinaryPracticePolicy.Last(p);
  if(round is null||round.SkillTimeline is null||request.Target!=OrdinaryPracticeSkillPolicy.Reference(p,round,request.Target.LocalId)||
   OrdinaryPracticeSkillPolicy.CurrentHealth(round)[request.Target.LocalId-1]<=0||
   !OrdinaryRetaliationEvidence.InRange(p.Position,NoviceHunting.NoviceContacts.RabbitPosition(request.Target.LocalId)))return Deny("retaliation_target_unavailable");
  int reserve=checked(OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p)+18);
  if(p.Revision>AdventureInitialPolicy.MaximumRevision-reserve||a.Revision>long.MaxValue-reserve)return Deny("retaliation_revision_capacity");
  long now=unixMs();var birth=new RetaliationBirth(Guid.NewGuid().ToString("N"),request.RequestId,"",request.Target,new(p.Revision,a.Revision,now),p.Hp);
  birth=birth with{RequestSha256=OrdinaryRetaliationEvidence.BirthHash(birth)};
  return Mutate(c,m,true,p,a,birth.SessionId,next=>
  {var np=next.AdventurePlayers[c.CharacterId];np.Retaliation??=new();np.Retaliation.Sessions.Add(new(){Birth=birth});},()=>AdmissionCurrent(c,request.AdmissionToken,request.PlayerBefore,request.ActorBefore));
 }
 internal RetaliationResult Close(RetaliationCaller c,RetaliationEnd request)
 {
  // Runtime retirement precedes durable close; failure cannot leave attacks running.
  RetireSession(c,request.SessionId);
  if(!Owner(c)||authorize(c,false) is not null)return Deny("retaliation_owner");
  if(executing||faulted||!saved())return Deny("retaliation_save_pending");
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];
  var session=p.Retaliation?.Sessions.SingleOrDefault(s=>s.Birth.SessionId==request.SessionId);
  if(session is null||!OrdinaryCrafting.OrdinaryCraftingPolicy.RequestValid(request.RequestId))return Deny("retaliation_session_missing");
  if(session.Close is{} old)return old.RequestId==request.RequestId&&old.Cut.PlayerBefore==request.PlayerBefore&&old.Cut.ActorBefore==request.ActorBefore?
   new(true,true,"retaliation_replayed",request.SessionId,true):Deny("retaliation_closed");
  if(p.Retaliation!.Sessions.Any(s=>s.Birth.RequestId==request.RequestId||s.Close?.RequestId==request.RequestId))return Deny("retaliation_nonce_conflict");
  if(!AdmissionCurrent(c,request.AdmissionToken,request.PlayerBefore,request.ActorBefore))return Deny("retaliation_admission_stale");
  if(!Idle(c.CharacterId)||!safeCut(c))return Deny("retaliation_close_deferred");
  var m=movement(c);if(m is null||!m.Saved||m.Moving||m.GsMap is not (100 or 204)||m.PositionRevision!=p.Revision)return Deny("retaliation_close_not_ready");
  if(p.Revision!=request.PlayerBefore||a.Revision!=request.ActorBefore)return Deny("retaliation_revision_stale");
  var close=new RetaliationClose(request.RequestId,"",new(p.Revision,a.Revision,unixMs()));close=close with{RequestSha256=OrdinaryRetaliationEvidence.CloseHash(session.Birth,close)};
  return Mutate(c,m,false,p,a,request.SessionId,next=>next.AdventurePlayers[c.CharacterId].Retaliation!.Sessions.Single(s=>s.Birth.SessionId==request.SessionId).Close=close,()=>AdmissionCurrent(c,request.AdmissionToken,request.PlayerBefore,request.ActorBefore));
 }
 private RetaliationResult Mutate(RetaliationCaller c,AdventureMovementState m,bool attack,
  StoredAdventurePlayer p,Jianxia2.BusinessScripts.LearningActor a,string sessionId,Action<OnlineState> stage,Func<bool>? extraFence=null)
 {
  int published=0;bool handed=false;executing=true;long pr=p.Revision,ar=a.Revision;
  try
  {
   BusinessStore.Validate(state);
   var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
   stage(next);var np=next.AdventurePlayers[c.CharacterId];var na=next.Gameplay.Actors[c.CharacterId];np.Revision=checked(pr+1);na.Revision=checked(ar+1);
   BusinessStore.Validate(next);
   if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Deny("retaliation_snapshot_capacity");
   if(faulted||!saved()||!safeCut(c)||extraFence?.Invoke()==false||!Owner(c)||authorize(c,attack) is not null||movement(c)!=m||!ReferenceEquals(state.AdventurePlayers[c.CharacterId],p)||!ReferenceEquals(state.Gameplay.Actors[c.CharacterId],a)||p.Revision!=pr||a.Revision!=ar)
    return Deny("retaliation_commit_fence");
   handed=true;commit(next,()=>{if(++published!=1){faulted=true;return;}p.Retaliation=np.Retaliation;p.Hp=np.Hp;p.Revision=np.Revision;a.Revision=na.Revision;});
   if(published!=1||faulted){faulted=true;Retire(c.OwnerToken,c.CharacterId);return new(false,false,"retaliation_outcome_unknown",sessionId);}
   return new(true,true,"",sessionId);
  }
  catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
  {if(handed||published!=0)faulted=true;Retire(c.OwnerToken,c.CharacterId);return new(false,!faulted&&saved(),faulted?"retaliation_outcome_unknown":"retaliation_rejected",sessionId);}
  finally{executing=false;}
 }
}
