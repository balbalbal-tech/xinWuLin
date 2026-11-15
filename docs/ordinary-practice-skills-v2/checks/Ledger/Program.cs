using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.Shared;
static class Program
{
 static int n;static void Check(bool v,string message){if(!v)throw new Exception(message);n++;}
 static void Reject(Action action,string message){try{action();}catch(InvalidDataException){n++;return;}throw new Exception(message);}
 static void Main()
 {
  var r=new PracticeTargetRef(1,1,new('a',64),2,new('b',64),1);
  var t=new StoredPracticeSkillTimeline();
  // Real rule helper only: supplied damage is an input here, not a proof of source damage or root transaction.
  t.Impacts.Add(new(r,"35-1-1-1",new('c',64),11,11,1,1000,50,17,0,0,new(1,"35-1-1-1",1,10),null));
  t.Impacts.Add(new(r,"35-1-1-1",new('c',64),12,12,2,1100,17,17,0,0,new(1,"35-1-1-1",3,11),null));
  t.Impacts.Add(new(r,"basic-a",new('d',64),13,13,3,1200,17,7,0,0,null,new(new('e',64),new('f',32),1,1,12)));
  t.Impacts.Add(new(r,"basic-b",new('d',64),14,14,4,1900,7,0,0,100,null,new(new('e',64),new('f',32),1,1,12)));
  int[] Replay()=>OrdinaryPracticeSkillRules.Replay(t,r,10,10,900,15,15,1000000);
  Check(Replay()[0]==0&&t.Impacts[^1].ExperienceAfter==100,"partial HP, MISS, min10 finish and one death award");
  Check(OrdinaryPracticeSkillRules.BasicCompletionCommands([7,0,0,0,0,0,0,0,0,0])==1,"partial life reserves one basic command");
  var final=t.Impacts[^1];t.Impacts[^1]=final with{ExperienceAfter=200};Reject(()=>Replay(),"duplicate death reward rejected");t.Impacts[^1]=final;
  t.Impacts[^1]=final with{UnixMs=1899};Reject(()=>Replay(),"basic cooldown retained");t.Impacts[^1]=final;
  t.Impacts[^1]=final with{Target=r with{RoundGeneration=3}};Reject(()=>Replay(),"same local id next life rejected");t.Impacts[^1]=final;
  var miss=t.Impacts[1];t.Impacts[1]=miss with{SkillSource=miss.SkillSource! with{Slot=1}};Reject(()=>Replay(),"duplicate resolved slot rejected");t.Impacts[1]=miss;
  t.Impacts[^1]=final with{BasicSource=final.BasicSource! with{CombatRevisionBefore=0}};Reject(()=>Replay(),"missing active cut rejected");t.Impacts[^1]=final;
  Check(Replay()[0]==0,"restored exact ledger valid");
  Console.WriteLine($"{n} real finite timeline helper checks; not full-root validation, source damage, Host or Store execution");
 }
}
