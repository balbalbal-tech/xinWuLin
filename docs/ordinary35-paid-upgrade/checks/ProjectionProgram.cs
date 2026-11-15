using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
static class Program
{
 static int n;static void Check(bool pass,string name){if(!pass)throw new Exception(name);n++;}
 static void Main()
 {
  string movement=new('a',32),token=new('b',64);
  var oldEvent=new ActiveSkillEvent(1,"35-1-1-1","Completed",35,35,1,11069,1,1,100,1,5,"completed",1000,0,100,100,9,9,0,0,0,ActiveSkillVisualAdapter.OrdinaryContract){TerminalReason="resolved"};
  var combat=new ActiveSkillState{CharacterId=1,Generation=1,Revision=10,PlayerRevision=20,PositionRevision=20,MovementSession=movement,Enabled=true,Saved=true,
   CompatibilityPolicy=ActiveSkillVisualAdapter.OrdinaryContract,Hp=100,MaxHp=100,Gas=9,MaxGas=10,SkillId=35,SkillLevel=1,
   LearnedSkills=[new(35,1,1),new(36,1,1)],NextCastSequence=2,ServerTimeMs=2000,LastEventId=1,Events=[oldEvent],Target=new(100,1,1,10001,100,100,"alive",new(0,0,0),0,0,0)};
  var open=new OrdinaryCombatState{CharacterId=1,Generation=1,ActorRevision=30,PlayerRevision=20,PositionRevision=20,MovementSession=movement,Enabled=true,Saved=true,
   PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,Learned=combat.LearnedSkills!,Combat=combat,
   Upgrade35=new(1,"new-ordinary-gs35-l1-to-l2-paid-lesson-v1",1,2,15,1500,750,false,true,"",10,token,3000)};
  Check(!ActiveSkillEnvelope.Valid(combat with{Events=[oldEvent with{SkillLevel=2}]}),"reject future L2 event in current L1 owner");
  Check(ActiveSkillEnvelope.Valid(combat),"old L1 combat projection");Check(OrdinaryCombatEnvelope.Valid(open),"upgrade open projection");
  var nextCombat=combat with{Revision=11,PlayerRevision=21,PositionRevision=21,SkillLevel=2,LearnedSkills=[new(35,2,2),new(36,1,1)]};
  var done=open with{ActorRevision=31,PlayerRevision=21,PositionRevision=21,Learned=nextCombat.LearnedSkills!,Combat=nextCombat,
    Upgrade35=open.Upgrade35! with{CurrentLevel=2,Completed=true,CanUpgrade=false,CombatRevision=11,LearningToken="",ContactExpiresUnixMs=0,Code="ordinary35_already_upgraded"}};
  Check(ActiveSkillEnvelope.Valid(nextCombat),"L2 combat with historical L1 event");Check(OrdinaryCombatEnvelope.Valid(done),"upgrade committed projection");
  Check(OrdinaryCombatEnvelope.Follows(done,open,1,1,movement,21),"ordinary follow level transition");Check(ActiveSkillEnvelope.Follows(nextCombat,combat,1,1),"active follow level transition");
  Check(OrdinaryCombatEnvelope.Learned(done,35)&&OrdinaryCombatEnvelope.Learned(done,36)&&ActiveSkillEnvelope.Owns(nextCombat,35)&&ActiveSkillEnvelope.Owns(nextCombat,36),"keyboard mouse ownership predicates");
  Check(!OrdinaryCombatEnvelope.Valid(done with{Upgrade35=null}),"reject unversioned L2");
  Check(!OrdinaryCombatEnvelope.Valid(done with{Upgrade35=done.Upgrade35! with{Version=2}}),"reject future upgrade marker");
  Check(!OrdinaryCombatEnvelope.Valid(done with{Combat=nextCombat with{SkillLevel=1}}),"reject projection level mismatch");
  Check(!ActiveSkillEnvelope.Valid(nextCombat with{LearnedSkills=[new(35,2,2),new(36,2,2)]}),"reject 36 level2");
  Check(!OrdinaryCombatEnvelope.Follows(done with{ActorRevision=30},open,1,1,movement,21),"reject unchanged actor transition");
  Check(!OrdinaryCombatEnvelope.Follows(open,done,1,1,movement,20),"reject stale L1 rollback");
  Check(!OrdinaryCombatEnvelope.Valid(open with{ContactExpiresUnixMs=3000}),"reject tokenless legacy expiry");
  Console.WriteLine($"{n} projection checks passed; no UI, Host, Store or Lua execution");
 }
}
