using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinarySparring;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private bool ordinarySparringFaulted;
 private static bool OrdinarySparringOpcode(ushort op)=>op is OrdinarySparringOp.Read or OrdinarySparringOp.Begin or OrdinarySparringOp.Attack;
 private string SparringCode(Peer peer,bool begin)
 {
  if(ordinarySparringFaulted)return "sparring_recovery_required";
  if(peer.MobileBootstrap||!OrdinaryCombatOwner(peer,out uint id)||!Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)||_store.State.CombatTestWorld?.Players.ContainsKey(id)==true)return "sparring_owner_required";
  string code=OrdinaryCombatAdmission(peer,begin);if(code.Length!=0)return code;
  var p=_store.State.AdventurePlayers[id];
  if(p.Sect!=0||p.Route!=0)return "sparring_enrollment_domain_closed";
  if(OrdinaryPractice.OrdinaryPracticePolicy.BusyCode(p)!="")return "sparring_other_activity_pending";
  if(_store.State.ActiveSkills.TryGetValue(id,out var active)&&!Ordinary36UpgradePolicy.NoPendingActivity(p,active))return "sparring_cast_pending";
  if(begin)return p.OrdinarySparring is not null?"sparring_already_enrolled":p.Hp!=AdventureInitialPolicy.InitialHp?"sparring_birth_health_required":"";
  if(p.OrdinarySparring is not{} h)return "sparring_begin_required";
  if(h.Hits.Count>=OrdinarySparringContract.MaximumHits)return "sparring_completed";
  if(h.Hits.LastOrDefault() is{} last&&Now<last.AcceptedUnixMs+OrdinarySparringContract.CooldownMs)return "sparring_cooldown";
  if(_adventureNavigation is null||!_adventureNavigation.Contains(p.Position)||!_adventureNavigation.ContainsSegment(p.Position,OrdinarySparringPolicy.TargetPosition)||
   AdventureNavigation.Distance(AdventureNavigation.Project(p.Position),AdventureNavigation.Project(OrdinarySparringPolicy.TargetPosition))>OrdinarySparringContract.AttackRange)return "sparring_out_of_range";
  return "";
 }
 private OrdinarySparringState? SparringView(Peer peer)
 {
  if(peer.MobileBootstrap||!OrdinaryCombatOwner(peer,out uint id)||!Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)||_store.State.CombatTestWorld?.Players.ContainsKey(id)==true)return null;
  var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var m=_adventureMovement?.State(id,peer.Id);
  if(m is null)return null;
  var h=p.OrdinarySparring;string code=SparringCode(peer,h is null);
  return new(){CharacterId=id,Generation=p.CharacterGeneration,ActorRevision=a.Revision,PlayerRevision=p.Revision,PositionRevision=m.PositionRevision,MovementSession=m.Session,
   Saved=AllBusinessSaved,Enrolled=h is not null,Completed=h?.Hits.Count==5,CanBegin=h is null&&code=="",CanAttack=h is not null&&code=="",Code=code,
   HitCount=h?.Hits.Count??0,RecoveredHpTotal=Jianxia2.BusinessHost.OrdinaryHealth.OrdinaryHealthHistory.RecoveredHpTotal(p),SparringCounterDamageTotal=Jianxia2.BusinessHost.OrdinaryHealth.OrdinaryHealthHistory.SparringCounterDamageTotal(p),RetaliationDamageTotal=Jianxia2.BusinessHost.OrdinaryHealth.OrdinaryHealthHistory.RetaliationDamageTotal(p),LethalHealth=Jianxia2.BusinessHost.OrdinaryHealth.OrdinaryHealthHistory.LethalHealthProjection(p),PlayerHp=p.Hp,PlayerMaxHp=p.MaxHp,ServerUnixMs=Now,NextAttackUnixMs=h?.Hits.LastOrDefault() is{} last?checked(last.AcceptedUnixMs+700):0,
   Target=h is null?null:new(h.Enrollment.EncounterId,1,AdventureNavigation.Project(OrdinarySparringPolicy.TargetPosition),h.Hits.LastOrDefault()?.TargetHpAfter??50,50)};
 }
 private void HandleOrdinarySparring(Peer peer,Packet packet,string requestId)
 {
  var q=Read<OrdinarySparringRequest>(packet);bool accepted=false,replay=false;string code="sparring_owner_required";
  if(!peer.MobileBootstrap&&OrdinaryCombatOwner(peer,out uint id))
  {
   if(packet.Opcode==OrdinarySparringOp.Read)
   {
    bool domain=Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)&&_store.State.CombatTestWorld?.Players.ContainsKey(id)!=true;
    var m=_adventureMovement?.State(id,peer.Id);
    accepted=domain&&q.Generation==_store.State.AdventurePlayers[id].CharacterGeneration&&m is not null&&q.MovementSession==m.Session;
    code=accepted?"":!domain?"sparring_owner_required":"sparring_read_session_stale";
   }
   else (accepted,replay,code)=CommitSparring(peer,q,packet.Opcode);
  }
  Send(peer,OrdinarySparringOp.Reply,new OrdinarySparringReply{RequestId=requestId,RequestOp=packet.Opcode,Accepted=accepted,Saved=AllBusinessSaved,WasReplay=replay,Code=code,State=SparringView(peer)});
  // The typed read alone cannot refresh the actor cut used by subsequent actions.
  if(accepted&&packet.Opcode==OrdinarySparringOp.Read)State(peer,"");
  if(accepted&&!replay&&packet.Opcode!=OrdinarySparringOp.Read&&peer.Character is uint changed)
  {InvalidateStarterSessions(peer);State(peer,"");PublishAdventureWorlds();}
 }
 private (bool Accepted,bool Replay,string Code) CommitSparring(Peer peer,OrdinarySparringRequest q,ushort op)
 {
  if(!OrdinaryCombatOwner(peer,out uint id)||!OrdinarySparringPolicy.RequestValid(q))return(false,false,"sparring_request_invalid");
  var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var h=p.OrdinarySparring;
  string hash=OrdinarySparringPolicy.IntentHash(op,q);
  if(h is not null)
  {
   if(h.Enrollment.RequestId==q.RequestId)return op==OrdinarySparringOp.Begin&&hash==h.Enrollment.RequestSha256?(true,true,""):(false,false,"sparring_request_conflict");
   if(h.Hits.SingleOrDefault(x=>x.RequestId==q.RequestId) is{} receipt)return op==OrdinarySparringOp.Attack&&hash==receipt.RequestSha256?(true,true,""):(false,false,"sparring_request_conflict");
  }
  bool begin=op==OrdinarySparringOp.Begin;
  string code=SparringCode(peer,begin);if(code!="")return(false,false,code);
  var m=_adventureMovement!.State(id,peer.Id)!;
  if(q.Generation!=p.CharacterGeneration||q.MovementSession!=m.Session||q.PositionRevision!=m.PositionRevision||q.ExpectedPlayerRevision!=p.Revision||q.ExpectedActorRevision!=a.Revision||
   (begin?q.EncounterId!=""||q.ExpectedHitCount!=0:h is null||q.EncounterId!=h.Enrollment.EncounterId||q.ExpectedHitCount!=h.Hits.Count))return(false,false,"sparring_stale_intent");
  long now=Now;
  if(now<OrdinaryCombat.SecondCombatLessonPolicy.LatestRecordedTime(p,_store.State.ActiveSkills.GetValueOrDefault(id)))return(false,false,"sparring_clock_stale");
  int requiredRevisions=checked(Jianxia2.BusinessHost.OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p)+(begin?6:0));
  if(p.Revision>AdventureInitialPolicy.MaximumRevision-requiredRevisions||a.Revision>long.MaxValue-requiredRevisions)return(false,false,"sparring_revision_capacity");
  int published=0;bool handed=false;
  try
  {
   BusinessStore.Validate(_store.State);
   var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
   var np=next.AdventurePlayers[id];var na=next.Gameplay.Actors[id];var intent=q with{RequestId=""};
   if(begin)
   {
    var birth=next.AdventureCreations.Values.Single(x=>x.CharacterId==id);
    np.OrdinarySparring=new(){Enrollment=new(q.RequestId,hash,intent,id,p.CharacterGeneration,OrdinarySparringPolicy.Hash(birth),Guid.NewGuid().ToString("N"),p.Sect,p.Route,p.Hp,p.MaxHp,
     p.StarterTraining!.Completion!.PlayerRevision,a.Revision,p.Revision,now,p.Position)};
   }
   else
   {
    var ledger=np.OrdinarySparring!;int before=ledger.Hits.LastOrDefault()?.TargetHpAfter??50,after=before-Math.Min(10,before),counter=after>0?Math.Min(5,p.Hp-1):0;
    ledger.Hits.Add(new(q.RequestId,hash,intent,ledger.Enrollment.EncounterId,ledger.Hits.Count+1,a.Revision,p.Revision,now,p.Position,before,after,p.Hp,p.Hp-counter,counter));
    np.Hp-=counter;
   }
   np.Revision++;na.Revision++;
   BusinessStore.Validate(next);
   if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(_store.State))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return(false,false,"sparring_snapshot_capacity");
   if(!begin&&OnlineSnapshotCapacity.Bytes(next)-OnlineSnapshotCapacity.Bytes(_store.State)>OrdinarySparringPolicy.HitReserveBytes)return(false,false,"sparring_hit_reserve_exceeded");
   code=SparringCode(peer,begin);if(code!=""||!ReferenceEquals(_store.State.AdventurePlayers[id],p)||!ReferenceEquals(_store.State.Gameplay.Actors[id],a)||p.Revision!=q.ExpectedPlayerRevision||a.Revision!=q.ExpectedActorRevision||_adventureMovement.State(id,peer.Id)!=m)return(false,false,"sparring_commit_fence");
   handed=true;_store.CommitStarterStory(next,()=>
   {
    if(++published!=1){ordinarySparringFaulted=true;return;}
    p.OrdinarySparring=np.OrdinarySparring;p.Hp=np.Hp;p.Revision=np.Revision;a.Revision=na.Revision;
   });
   if(published!=1||ordinarySparringFaulted){ordinarySparringFaulted=true;return(false,false,"sparring_recovery_required");}
   return(true,false,"");
  }
  catch(Exception error)when(error is IOException or UnauthorizedAccessException)
  {if(handed){ordinarySparringFaulted=true;_unpublishedRecoveryRequired=true;_store.LatchWholeTransitionRecoveryRequired();}return(false,false,handed?"sparring_save_unknown":"sparring_read_failed");}
  catch{if(handed){ordinarySparringFaulted=true;_unpublishedRecoveryRequired=true;_store.LatchWholeTransitionRecoveryRequired();}throw;}
 }
}
