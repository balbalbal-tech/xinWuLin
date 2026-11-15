using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.BusinessHost.OrdinaryRetaliation;
namespace Jianxia2.BusinessHost.OrdinaryLethalTraining;
internal sealed partial class OrdinaryLethalTrainingService
{
 private sealed record Lease(LethalCaller Caller,string Encounter,string MovementSession,AdventurePosition Position,RetaliationDeadline Deadline);
 private readonly Dictionary<long,Lease> leases=[];
 private readonly Dictionary<long,long> controls=[];
 internal string ActiveEncounter(LethalCaller c)=>leases.TryGetValue(c.Peer,out var l)&&l.Caller==c?l.Encounter:"";
 internal void Retire(long peer,uint? character=null)
 {
  if(leases.TryGetValue(peer,out var l)&&(!character.HasValue||l.Caller.CharacterId==character.Value))leases.Remove(peer);
  if(admissions.TryGetValue(peer,out var a)&&(!character.HasValue||a.Caller.CharacterId==character.Value))admissions.Remove(peer);
 }
 internal void ForgetPeer(long peer){leases.Remove(peer);admissions.Remove(peer);controls.Remove(peer);}
 private bool Control(LethalCaller c,long sequence)
 {
  if(sequence<=0||sequence<=controls.GetValueOrDefault(c.Peer)||!controls.ContainsKey(c.Peer)&&controls.Count>=4096)return false;
  controls[c.Peer]=sequence;return true;
 }
 private void RetireOwnLease(LethalCaller c)
 {if(leases.TryGetValue(c.Peer,out var l)&&l.Caller==c)leases.Remove(c.Peer);}
 internal LethalResult Pause(LethalCaller c,string encounter,long sequence)
 {
  if(!Owner(c)||!authority(c,null)||!Control(c,sequence))return Deny("lethal_control_stale");
  if(state.AdventurePlayers[c.CharacterId].LethalTraining?.Birth.EncounterId!=encounter)return Deny("lethal_encounter_missing");
  RetireOwnLease(c);return new(true,!faulted&&saved(),"control","paused",encounter);
 }
 internal LethalResult Resume(LethalCaller c,string encounter,long sequence,long playerCut,long actorCut,string session,long monotonicMs)
 {
  if(!Owner(c)||!authority(c,LethalMutationKind.Begin)||!Control(c,sequence))return Deny("lethal_control_stale");
  if(executing||faulted||!saved()||!idle(c))return Deny("lethal_not_ready");
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var m=movement(c);var h=p.LethalTraining;
  if(h is null||h.Birth.EncounterId!=encounter||h.End is not null||h.Revive is not null||h.Hits.Count>=20||p.Hp<=0||
   m is null||m.Moving||!m.Saved||m.GsMap!=100||p.Position.Map!=100||m.Session!=session||m.PositionRevision!=p.Revision||p.Revision!=playerCut||a.Revision!=actorCut||!TargetCurrent(p,h))return Deny("lethal_resume_unavailable");
  BusinessStore.Validate(state);
  leases[c.Peer]=new(c,encounter,session,p.Position,OrdinaryRetaliationSchedule.StartFresh(monotonicMs));
  return new(true,true,"control","active",encounter);
 }
 private static bool TargetCurrent(StoredAdventurePlayer p,StoredLethalTraining h)
 {
  var r=OrdinaryPracticePolicy.Last(p);var target=h.Birth.Target;
  return r?.SkillTimeline is not null&&target.LocalId is>=1 and<=10&&target==OrdinaryPracticeSkillPolicy.Reference(p,r,target.LocalId)&&
   OrdinaryPracticeSkillPolicy.CurrentHealth(r)[target.LocalId-1]>0&&OrdinaryRetaliationEvidence.InRange(p.Position,NoviceHunting.NoviceContacts.RabbitPosition(target.LocalId));
 }
 internal LethalResult? Tick(long peer,long monotonicMs)
 {
  if(!leases.TryGetValue(peer,out var lease))return null;var c=lease.Caller;
  // Host's permanent authority must NOT include dirty/accepted-work idle gates.
  if(faulted||!Owner(c)||!authority(c,LethalMutationKind.Begin)){Retire(c);return Deny("lethal_lease_retired");}
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var h=p.LethalTraining;var m=movement(c);
  if(h is null||h.Birth.EncounterId!=lease.Encounter||h.End is not null||h.Revive is not null||h.Hits.Count>=20||p.Hp<=0||m is null||m.Moving||m.GsMap!=100||m.Session!=lease.MovementSession||p.Position!=lease.Position||!TargetCurrent(p,h))
  {Retire(c);return Deny("lethal_lease_retired");}
  if(executing||!saved()||!m.Saved||m.PositionRevision!=p.Revision)return null;
  if(OrdinaryRetaliationSchedule.Inspect(lease.Deadline,monotonicMs,true,true,true,!idle(c))!=RetaliationOpportunity.RevalidateOne)return null;
  long now=unixMs(),last=h.Hits.LastOrDefault()?.Cut.UnixMs??h.Birth.Cut.UnixMs;
  if(now<last||now-last<OrdinaryLethalTrainingPlan.IntervalMs){Retire(c);return Deny("lethal_clock_not_ready");}
  if(!OrdinaryLethalTrainingPlan.TryHit(p.Hp,1,h.Hits.Count,false,out var plan)){Retire(c);return Deny("lethal_hit_unavailable");}
  var round=OrdinaryPracticePolicy.Last(p)!;var reference=h.Birth.Target;
  var hit=new LethalTrainingHit(h.Hits.Count+1,1,new(p.Revision,a.Revision,now),state.ActiveSkills[c.CharacterId].Revision,
   round.SkillTimeline!.Facets[reference.LocalId].Revision,p.Position,NoviceHunting.NoviceContacts.RabbitPosition(reference.LocalId),p.Hp,plan.HpAfter,plan.Damage,plan.CreatesDeath?Guid.NewGuid().ToString("N"):"");
  var result=CommitChange(c,LethalMutationKind.Begin,m,p,a,h.Birth.EncounterId,np=>{np.LethalTraining!.Hits.Add(hit);np.Hp=hit.HpAfter;},()=>ReferenceEquals(leases.GetValueOrDefault(peer),lease));
  if(result.Accepted&&ReferenceEquals(leases.GetValueOrDefault(peer),lease))
  {
   if(plan.CreatesDeath||h.Hits.Count+1>=20)Retire(c);
   else leases[peer]=lease with{Deadline=OrdinaryRetaliationSchedule.AfterCommittedHit(monotonicMs)};
  }
  else if(!result.Accepted&&ReferenceEquals(leases.GetValueOrDefault(peer),lease))Retire(c);
  return result;
 }
}
