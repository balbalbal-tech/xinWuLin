using Jianxia2.Shared;
using Jianxia2.BusinessHost.OrdinaryPractice;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;
internal sealed partial class OrdinaryRetaliationService
{
 internal OrdinaryRetaliationState? View(RetaliationCaller c,string sessionId,PracticeTargetRef? selected,string admissionToken="")
 {
  if(!Owner(c)||authorize(c,false) is not null)return null;
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var m=movement(c);if(m is null)return null;
  var session=string.IsNullOrEmpty(sessionId)?p.Retaliation?.Sessions.LastOrDefault(s=>s.Close is null):p.Retaliation?.Sessions.SingleOrDefault(s=>s.Birth.SessionId==sessionId);
  var target=session?.Birth.Target??selected;var round=OrdinaryPracticePolicy.Last(p);
  bool live=target is not null&&target.LocalId is >=1 and <=10&&round?.SkillTimeline is not null&&
   target==OrdinaryPracticeSkillPolicy.Reference(p,round,target.LocalId)&&OrdinaryPracticeSkillPolicy.CurrentHealth(round)[target.LocalId-1]>0&&
   OrdinaryRetaliationEvidence.InRange(p.Position,NoviceHunting.NoviceContacts.RabbitPosition(target.LocalId));
  if(session is null&&!live)target=null;
  bool ready=!executing&&!faulted&&saved()&&m.Saved&&!m.Moving&&m.PositionRevision==p.Revision&&safeCut(c);
  bool idle=p.OrdinaryPractice is not null&&Idle(c.CharacterId);bool attack=p.LethalTraining is null&&authorize(c,true) is null&&p.Hp>1&&m.GsMap==100&&live;
  string active=ActiveSession(c);bool open=session is not null&&session.Close is null;
  bool token=AdmissionCurrent(c,admissionToken,p.Revision,a.Revision);
  return new(){Version=1,PolicyId=OrdinaryRetaliationContract.Policy,CharacterId=c.CharacterId,Generation=c.Generation,
   PlayerRevision=p.Revision,ActorRevision=a.Revision,PositionRevision=m.PositionRevision,MovementSession=m.Session,GsMap=m.GsMap,
   Saved=!faulted&&saved(),AdmissionToken=token?admissionToken:"",SessionId=session?.Birth.SessionId??"",ActiveSessionId=active,Target=target,
   Status=session is null?"none":session.Close is not null?"closed":session.Hits.Count>=16?"exhausted":active==session.Birth.SessionId?"active":"paused",
   HitCount=session?.Hits.Count??0,LethalHealth=OrdinaryHealth.OrdinaryHealthHistory.LethalHealthProjection(p),PlayerHp=p.Hp,PlayerMaxHp=p.MaxHp,ControlHighWater=ControlHighWater(c),
   CanStart=ready&&idle&&attack&&token&&p.OrdinarySparring is not null&&session is null&&(p.Retaliation?.Sessions.Count??0)<4&&p.Retaliation?.Sessions.Any(s=>s.Birth.Target.RoundGeneration==target!.RoundGeneration)!=true,
   CanPause=p.LethalTraining is null&&open&&active==session!.Birth.SessionId,CanResume=ready&&idle&&attack&&open&&session!.Hits.Count<16&&active!=session.Birth.SessionId,
   CanClose=p.LethalTraining is null&&p.Hp>0&&ready&&idle&&open&&token&&m.GsMap is 100 or 204,CanReconcile=!executing&&!faulted&&saved(),Code=""};
 }
}
