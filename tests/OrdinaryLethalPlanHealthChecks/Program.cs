global using System;
global using System.IO;
global using System.Linq;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.OrdinaryLethalTraining;
internal static class Program
{
 private static void Check(bool value,string name){if(!value)throw new Exception(name);}
 public static void Main()
 {
  Check(OrdinaryLethalTrainingPlan.TryHit(1,1,0,false,out var death)&&death.HpAfter==0&&death.Damage==1&&death.CreatesDeath,"hp1_death");
  Check(OrdinaryLethalTrainingPlan.TryHit(100,1,0,false,out var first)&&first.HpAfter==95&&first.Damage==5&&!first.CreatesDeath,"hp100_hit");
  int hp=100;for(int i=0;i<20;i++){Check(OrdinaryLethalTrainingPlan.TryHit(hp,1,i,false,out var h),"hit_20");hp=h.HpAfter;}
  Check(hp==0&&!OrdinaryLethalTrainingPlan.TryHit(1,1,20,false,out _),"cap20");
  string id=new('a',32),other=new('b',32);
  Check(OrdinaryLethalTrainingPlan.TryRevive(0,1,true,false,id,id,out var revive)&&revive.HpAfter==1&&revive.LifeAfter==2,"revive_exact");
  Check(!OrdinaryLethalTrainingPlan.TryRevive(0,1,true,false,id,other,out _)&&!OrdinaryLethalTrainingPlan.TryRevive(1,2,true,true,id,id,out _),"revive_wrong_or_repeat");
  var dead=new OrdinaryLethalHealthProjection(0,0,0,100,0,1);
  var alive=dead with{RevivedHpTotal=1,LifeSequence=2};
  Check(dead.MatchesHp(0)&&alive.MatchesHp(1)&&alive.Follows(dead),"health_dead_revived");
  Check(!dead.MatchesHp(1)&&!(alive with{LifeSequence=1}).MatchesHp(1)&&!(dead with{RevivedHpTotal=1}).MatchesHp(1)&&!alive.MatchesHp(0),"health_wrong");
  Console.WriteLine("PASS Plan hit/death/cap; exact revive/repeat rejection; grouped health dead/revived/mismatch. Pure values only, no history or authority.");
 }
}
