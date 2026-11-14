namespace Jianxia2.Client.Business;
// Explicit pure outer state double; actual new preparation/one-shot method is compiled unchanged.
internal sealed record Target(int Life,int Revision);
internal sealed class FakeUi {public bool CombatTestSkillsOpen=true;public void SetAdventureNotice(string s,bool error){}}
internal sealed class FakeAdventure {public Target? SelectedCombatTestTarget=new(1,1);}
internal sealed class FakeWindow {public bool Focus=true;public bool HasFocus()=>Focus;}
public partial class BusinessMain {
 internal FakeUi _ui=new();internal FakeAdventure _adventure=new();internal FakeWindow Window=new();
 internal bool CombatTestUiAlive=true,CombatTestSkillApproachUiCurrent=true,Gate=true,TargetCurrent=true;
 internal CombatTestSkillView? Skill=new(35,"test",1,1,1,1,true,"","",ExecutionKind:"test-proxy-single-impact");internal int Dispatches;
 FakeWindow GetWindow()=>Window;CombatTestSkillView? FindCombatTestLearnedSkill(int id)=>Skill?.SkillId==id?Skill:null;
 bool CanCastCombatTestSkill(int id,int level,out string reason){reason="rejected";return Gate;}
 bool CombatTestTargetCurrent(Target t,out object monster){monster=new();return TargetCurrent;}
 void RequestCombatTestSkillApproach(int id,int level){Dispatches++;}
 internal Action? Prepare()=>PrepareCombatTestDirectoryCast(35,1);
}
