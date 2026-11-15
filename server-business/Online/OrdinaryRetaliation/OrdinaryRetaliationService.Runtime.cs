using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryPractice;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;
internal sealed partial class OrdinaryRetaliationService
{
 private sealed record Lease(RetaliationCaller Caller,string SessionId,string MovementSession,AdventurePosition Position,RetaliationDeadline Deadline);
 private readonly Dictionary<long,Lease> leases=[];
 private readonly Dictionary<long,long> controls=[];
 internal void Retire(long ownerToken,uint? characterId=null)
 {
  if(leases.TryGetValue(ownerToken,out var lease)&&(!characterId.HasValue||lease.Caller.CharacterId==characterId.Value))leases.Remove(ownerToken);
  if(admissions.TryGetValue(ownerToken,out var admission)&&(!characterId.HasValue||admission.Caller.CharacterId==characterId.Value))admissions.Remove(ownerToken);
 }
 private void RetireSession(RetaliationCaller c,string sessionId)
 {if(leases.TryGetValue(c.OwnerToken,out var l)&&l.Caller==c&&l.SessionId==sessionId)leases.Remove(c.OwnerToken);}
 // For definitive physical peer removal only, never ordinary move/close-panel.
 internal void ForgetPeer(long ownerToken){leases.Remove(ownerToken);controls.Remove(ownerToken);admissions.Remove(ownerToken);}
 private bool Control(RetaliationCaller c,long sequence)
 {if(sequence<=0||sequence<=controls.GetValueOrDefault(c.OwnerToken)||!controls.ContainsKey(c.OwnerToken)&&controls.Count>=4096)return false;controls[c.OwnerToken]=sequence;return true;}
 internal RetaliationResult Pause(RetaliationCaller c,string sessionId,long controlSequence)
 {
  if(!Owner(c)||authorize(c,false) is not null||!Control(c,controlSequence))return Deny("retaliation_control_stale");
  if(state.AdventurePlayers[c.CharacterId].Retaliation?.Sessions.Any(s=>s.Birth.SessionId==sessionId)!=true)return Deny("retaliation_session_missing");
  RetireSession(c,sessionId);return new(true,!faulted&&saved(),"retaliation_paused",sessionId);
 }
 internal RetaliationResult Resume(RetaliationCaller c,string sessionId,long controlSequence,long playerCut,long actorCut,string movementSession,long monotonicMs)
 {
  if(!Owner(c)||authorize(c,true) is not null||!Control(c,controlSequence))return Deny("retaliation_control_stale");
  if(executing||faulted||!saved())return Deny("retaliation_save_pending");
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var m=movement(c);
  var session=p.Retaliation?.Sessions.SingleOrDefault(s=>s.Birth.SessionId==sessionId);
  if(session is null||session.Close is not null||session.Hits.Count>=16||(!Idle(c.CharacterId)||!safeCut(c))||p.Hp<=1||m is null||m.GsMap!=100||m.Moving||!m.Saved||
   m.PositionRevision!=p.Revision||m.Session!=movementSession||p.Revision!=playerCut||a.Revision!=actorCut)return Deny("retaliation_resume_unavailable");
  var round=OrdinaryPracticePolicy.Last(p);var reference=session.Birth.Target;
  if(round is null||round.SkillTimeline is null||reference!=OrdinaryPracticeSkillPolicy.Reference(p,round,reference.LocalId)||
   OrdinaryPracticeSkillPolicy.CurrentHealth(round)[reference.LocalId-1]<=0||!OrdinaryRetaliationEvidence.InRange(p.Position,NoviceHunting.NoviceContacts.RabbitPosition(reference.LocalId)))return Deny("retaliation_target_unavailable");
  BusinessStore.Validate(state);
  leases[c.OwnerToken]=new(c,sessionId,m.Session,p.Position,OrdinaryRetaliationSchedule.StartFresh(monotonicMs));
  return new(true,true,"retaliation_active",sessionId);
 }
 internal RetaliationResult? Tick(long ownerToken,long monotonicMs)
 {
  if(!leases.TryGetValue(ownerToken,out var lease))return null;
  var c=lease.Caller;
  if(faulted||!Owner(c)||authorize(c,true) is not null){Retire(ownerToken,c.CharacterId);return Deny("retaliation_lease_retired");}
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var m=movement(c);
  var session=p.Retaliation?.Sessions.SingleOrDefault(s=>s.Birth.SessionId==lease.SessionId);
  if(session is null||session.Close is not null||session.Hits.Count>=16||p.Hp<=1||m is null||m.Moving||m.GsMap!=100||m.Session!=lease.MovementSession||p.Position!=lease.Position)
  {Retire(ownerToken,c.CharacterId);return Deny("retaliation_lease_retired");}
  // Ordinary dirty state defers one opportunity; global unknown must retire at Host.
  if(executing||!saved()||!m.Saved||m.PositionRevision!=p.Revision)return null;
  var reference=session.Birth.Target;var round=OrdinaryPracticePolicy.Last(p);
  if(round is null||round.SkillTimeline is null||reference!=OrdinaryPracticeSkillPolicy.Reference(p,round,reference.LocalId)||OrdinaryPracticeSkillPolicy.CurrentHealth(round)[reference.LocalId-1]<=0)
  {Retire(ownerToken,c.CharacterId);return Deny("retaliation_target_retired");}
  if(OrdinaryRetaliationSchedule.Inspect(lease.Deadline,monotonicMs,true,true,true,!Idle(c.CharacterId)||!safeCut(c))!=RetaliationOpportunity.RevalidateOne)return null;
  var targetPosition=NoviceHunting.NoviceContacts.RabbitPosition(reference.LocalId);
  if(!OrdinaryRetaliationEvidence.InRange(p.Position,targetPosition)){Retire(ownerToken,c.CharacterId);return Deny("retaliation_target_range");}
  long now=unixMs(),last=session.Hits.LastOrDefault()?.Cut.UnixMs??session.Birth.Cut.UnixMs;
  if(now<last||now-last<OrdinaryRetaliationStructure.IntervalMs){Retire(ownerToken,c.CharacterId);return Deny("retaliation_clock_not_ready");}
  int damage=Math.Min(5,p.Hp-1);var owner=state.ActiveSkills[c.CharacterId];
  var hit=new RetaliationHit(session.Hits.Count+1,new(p.Revision,a.Revision,now),round.SkillTimeline.Facets[reference.LocalId].Revision,owner.Revision,p.Position,targetPosition,p.Hp,p.Hp-damage,damage);
  var result=Mutate(c,m,true,p,a,session.Birth.SessionId,next=>
  {var np=next.AdventurePlayers[c.CharacterId];np.Retaliation!.Sessions.Single(s=>s.Birth.SessionId==lease.SessionId).Hits.Add(hit);np.Hp=hit.HpAfter;},()=>ReferenceEquals(leases.GetValueOrDefault(ownerToken),lease));
  if(result.Accepted&&ReferenceEquals(leases.GetValueOrDefault(ownerToken),lease))leases[ownerToken]=lease with{Deadline=OrdinaryRetaliationSchedule.AfterCommittedHit(monotonicMs)};
  else if(!result.Accepted&&ReferenceEquals(leases.GetValueOrDefault(ownerToken),lease))Retire(ownerToken,c.CharacterId);
  return result;
 }
}
