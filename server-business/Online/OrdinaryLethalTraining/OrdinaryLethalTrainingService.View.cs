using Jianxia2.Shared;
using Jianxia2.BusinessHost.OrdinaryPractice;
namespace Jianxia2.BusinessHost.OrdinaryLethalTraining;
internal sealed partial class OrdinaryLethalTrainingService
{
 internal OrdinaryLethalTrainingState? View(LethalCaller c,PracticeTargetRef? proposed=null,string token="")
 {
  if(!Owner(c)||!authority(c,null))return null;
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var m=movement(c);var h=p.LethalTraining;
  if(m is null)return null;
  string encounter=h?.Birth.EncounterId??"",active=ActiveEncounter(c),death=h?.Hits.LastOrDefault()?.DeathId??"";
  bool terminal=h?.End is not null||h?.Revive is not null,ready=!executing&&!faulted&&saved()&&m.Saved&&!m.Moving&&m.PositionRevision==p.Revision&&idle(c);
  string status=h is null?"none":h.Revive is not null?"revived":h.End is not null?"ended":p.Hp==0?"dead":h.Hits.Count>=20?"exhausted":active==encounter?"active":"paused";
  bool admission=token!=""&&admissions.TryGetValue(c.Peer,out var entry)&&entry.Caller==c&&entry.Token==token&&entry.MovementSession==m.Session&&entry.Player==p.Revision&&entry.Actor==a.Revision;
  var target=h?.Birth.Target??proposed;bool targetReady=false;
  if(target is not null)
  {
   var round=OrdinaryPracticePolicy.Last(p);
   targetReady=round?.SkillTimeline is not null&&target.LocalId is>=1 and<=10&&target==OrdinaryPracticeSkillPolicy.Reference(p,round,target.LocalId)&&
    OrdinaryPracticeSkillPolicy.CurrentHealth(round)[target.LocalId-1]>0&&OrdinaryRetaliation.OrdinaryRetaliationEvidence.InRange(p.Position,NoviceHunting.NoviceContacts.RabbitPosition(target.LocalId));
   if(h is null&&!targetReady)target=null;
  }
  bool attack=ready&&authority(c,LethalMutationKind.Begin)&&m.GsMap==100&&targetReady;
  return new(){Version=1,PolicyId=OrdinaryLethalTrainingContract.Policy,CharacterId=c.CharacterId,Generation=c.Generation,
   PlayerRevision=p.Revision,ActorRevision=a.Revision,PositionRevision=m.PositionRevision,MovementSession=m.Session,GsMap=m.GsMap,
   Saved=!faulted&&saved()&&m.Saved,AdmissionToken=admission?token:"",EncounterId=encounter,LifeSequence=h?.Revive is not null?2:1,
   DeathId=death,ActiveEncounterId=active,Target=target,Status=status,HitCount=h?.Hits.Count??0,PlayerHp=p.Hp,PlayerMaxHp=p.MaxHp,ControlHighWater=controls.GetValueOrDefault(c.Peer),
   CanBegin=attack&&admission&&h is null&&p.OrdinarySparring is not null&&p.Retaliation?.Sessions.Any(s=>s.Close is null)!=true,
   CanPause=active!="",CanResume=attack&&h is not null&&!terminal&&h.Hits.Count<20&&active!=encounter,
   CanEnd=ready&&admission&&h is not null&&!terminal&&p.Hp>0,
   CanRevive=ready&&admission&&h is not null&&!terminal&&p.Hp==0&&death!="",CanReconcile=!executing&&!faulted&&saved(),Code=""};
 }
}
