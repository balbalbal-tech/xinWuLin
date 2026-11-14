using Jianxia2.Client.UI;
static class Checks {
 static void Need(bool v,string code){if(!v)throw new Exception(code);}
 static void Main(){
 var m=new NewQuest1202ConfirmedProgress();var owner=new NewQuest1202ProgressOwner(1,"mode",1,1,"instance");string hash=new('a',64);m.Observe(owner);
 Need(m.RecordAdmitted(owner,10,hash,NewQuest1202ViewPhase.Active,1),"first");var first=m.Current;
 Need(!m.RecordAdmitted(owner,9,hash,NewQuest1202ViewPhase.Active,0)&&m.Current==first,"old root");
 Need(!m.RecordAdmitted(owner,10,hash,NewQuest1202ViewPhase.Active,2)&&m.Current==first,"same root conflict");
 Need(!m.RecordAdmitted(owner,11,hash,NewQuest1202ViewPhase.NotAccepted,0),"phase regression");
 m.Observe(owner);Need(m.Current==first,"window close or player revival does not reset cumulative task fact");
 Need(m.RecordAdmitted(owner,11,new string('b',64),NewQuest1202ViewPhase.Ready,3),"cumulative ready");
 Need(NewQuest1202ConfirmedProgress.Describe(m.Current!).Contains("非实时或本生命击杀数"),"historical label");
 var newer=owner with{ConnectionGeneration=2};m.Observe(newer);Need(m.Current is null&&!m.RecordAdmitted(owner,20,hash,NewQuest1202ViewPhase.Completed,3),"old connection cannot replace new owner");
 Need(m.RecordAdmitted(newer,1,hash,NewQuest1202ViewPhase.Active,0),"new owner independent root");m.Observe(newer with{CombatInstanceId="other"});Need(m.Current is null,"instance retirement");m.Clear();Need(m.Current is null,"reset disposal");
 Console.WriteLine("PASS: cumulative historical record, stale/equivocated root, phase/count regression, connection/instance/reset retirement. Pure local model only.");
 }
}
