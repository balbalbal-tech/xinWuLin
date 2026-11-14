using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 private readonly CombatTestSkillActionRecord _combatTestSkillRecord=new();
 private string? CombatTestSkillRecordOwner=>CombatTestMapScopeCurrent&&_combatTestState is{Combat:{} combat} s?
  $"{_connectionGeneration}:{_authenticationGeneration}:{s.CharacterId}:{s.Generation}:{_combatTestStateSession}:{_combatTestStateMapEpoch}:{_combatTestStateViewEpoch}:{combat.Epoch}":null;
 private long BeginCombatTestSkillRecord(int skill,int level)
 {
  var learned=FindCombatTestLearnedSkill(skill);var target=_adventure.SelectedCombatTestTarget;
  long token=_combatTestSkillRecord.Begin(CombatTestSkillRecordOwner,skill,level,learned?.Name??("技能#"+skill),target?.EntityId??0,target?.TargetGeneration??0);
  RefreshCombatTestSkillRecord();return token;
 }
 private void LocalCombatTestSkillRecord(long token,string phase,string detail)
 {_combatTestSkillRecord.Local(CombatTestSkillRecordOwner,token,phase,detail);RefreshCombatTestSkillRecord();}
 private void QueueCombatTestSkillRecord(long token)
 {
  if(_combatTestRequest is{} p&&p.Request is CombatTestActionRequest{Action:"cast-skill"} q)
   _combatTestSkillRecord.Queue(CombatTestSkillRecordOwner,token,p.Id,q.OperationId,q.SkillId,q.SkillLevel,q.TargetId,q.TargetGeneration);
  RefreshCombatTestSkillRecord();
 }
 // Called only after the existing pending/current-owner and full reply validation.
 private void ConfirmCombatTestSkillRecord(CombatTestPending p,CombatTestReply reply)
 {
  if(p.Request is CombatTestActionRequest{Action:"cast-skill"} q)
   _combatTestSkillRecord.Confirm(CombatTestSkillRecordOwner,p.Id,q.OperationId,reply.Accepted,reply.Saved,ExplainCombatTestRejection(reply.Code,reply.State));
  RefreshCombatTestSkillRecord();
 }
 private void RejectCombatTestSkillRecord(CombatTestPending p,string code)
 {
  if(p.Request is CombatTestActionRequest{Action:"cast-skill"} q)
   _combatTestSkillRecord.Confirm(CombatTestSkillRecordOwner,p.Id,q.OperationId,false,false,ExplainCombatTestRejection(code,null));
  RefreshCombatTestSkillRecord();
 }
 private void UnknownCombatTestSkillRecord(string request)
 {_combatTestSkillRecord.Unknown(CombatTestSkillRecordOwner,request);RefreshCombatTestSkillRecord();}
 private void RefreshCombatTestSkillRecord()
 {_combatTestSkillRecord.ObserveOwner(CombatTestSkillRecordOwner);if(CombatTestUiAlive)_ui.SetCombatTestSkillRecord(_combatTestSkillRecord.Text);}
 private void ClearCombatTestSkillRecord()
 {_combatTestSkillRecord.ObserveOwner(null);if(CombatTestUiAlive)_ui.SetCombatTestSkillRecord(null);}
}
