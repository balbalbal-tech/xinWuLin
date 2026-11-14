using Jianxia2.Client.Business;
class Checks {
 static void Main(){void C(bool v){if(!v)throw new Exception("directory-cast");}
 var s=new CombatTestSkillView(35,"test",1,1,1,1,true,"","",ExecutionKind:"test-proxy-single-impact");
 C(CombatTestLearnedDirectory.CanCastAtCurrentTarget(s,1));C(!CombatTestLearnedDirectory.CanCastAtCurrentTarget(s with{Passive=true},1));C(!CombatTestLearnedDirectory.CanCastAtCurrentTarget(s with{Supported=false},1));C(!CombatTestLearnedDirectory.CanCastAtCurrentTarget(s with{ExecutionKind="unknown"},1));C(!CombatTestLearnedDirectory.CanCastAtCurrentTarget(s with{SkillId=2439,ExecutionKind="test-proxy-circle-pulse"},1));C(!CombatTestLearnedDirectory.CanCastAtCurrentTarget(s,2));
 var a=new BusinessMain();var action=a.Prepare();C(action!=null);a._ui.CombatTestSkillsOpen=false;action!();action();C(a.Dispatches==1);
 var b=new BusinessMain();var target=b.Prepare()!;b._ui.CombatTestSkillsOpen=false;b._adventure.SelectedCombatTestTarget=new(2,1);target();C(b.Dispatches==0);
 var c=new BusinessMain();var skill=c.Prepare()!;c._ui.CombatTestSkillsOpen=false;c.Skill=c.Skill! with{};skill();C(c.Dispatches==0);
 var d=new BusinessMain();var gate=d.Prepare()!;d._ui.CombatTestSkillsOpen=false;d.Gate=false;gate();d.Gate=true;gate();C(d.Dispatches==0);
 var e=new BusinessMain();var modal=e.Prepare()!;modal();e._ui.CombatTestSkillsOpen=false;modal();C(e.Dispatches==0);
 var f=new BusinessMain{TargetCurrent=false};C(f.Prepare()==null);var g=new BusinessMain{Gate=false};C(g.Prepare()==null);
 Console.WriteLine("PASS execution eligibility and actual preparation/one-shot callback under explicit outer state doubles");
 }
}
