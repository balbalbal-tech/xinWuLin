using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
static class Program
{
 static int count;static void Check(bool value,string name){if(!value)throw new Exception(name);count++;}
 static void Main()
 {
  string movement=new('a',32),token=new('b',64);
  var oldEvent=new ActiveSkillEvent(1,"36-1-1-1","Completed",36,36,1,11070,1,1,100,1,5,"completed",1000,0,100,100,9,9,0,0,0,ActiveSkillVisualAdapter.OrdinaryContract){TerminalReason="resolved"};
  var combat=new ActiveSkillState{CharacterId=1,Generation=1,Revision=10,PlayerRevision=20,PositionRevision=20,MovementSession=movement,Enabled=true,Saved=true,
   CompatibilityPolicy=ActiveSkillVisualAdapter.OrdinaryContract,Hp=100,MaxHp=100,Gas=9,MaxGas=10,SkillId=35,SkillLevel=2,
   LearnedSkills=[new(35,2,2),new(36,1,1)],NextCastSequence=2,ServerTimeMs=2000,LastEventId=1,Events=[oldEvent],Target=new(100,1,1,10001,100,100,"alive",new(0,0,0),0,0,0)};
  var open=new OrdinaryCombatState{CharacterId=1,Generation=1,ActorRevision=30,PlayerRevision=20,PositionRevision=20,MovementSession=movement,Enabled=true,Saved=true,
   PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,Learned=combat.LearnedSkills!,Combat=combat,
   Upgrade35=new(1,"new-ordinary-gs35-l1-to-l2-paid-lesson-v1",2,2,15,1500,750,true,false,"ordinary35_already_upgraded",10,"",0),
   Upgrade36=new(1,"new-ordinary-gs36-l1-to-l2-paid-lesson-v1",1,2,18,2000,1000,false,true,"",10,token,3000)};
  Check(OrdinaryCombatEnvelope.Valid(open),"open current L1 36");
  var next=combat with{Revision=11,PlayerRevision=21,PositionRevision=21,LearnedSkills=[new(35,2,2),new(36,2,2)]};
  var done=open with{ActorRevision=31,PlayerRevision=21,PositionRevision=21,Learned=next.LearnedSkills!,Combat=next,
   Upgrade36=open.Upgrade36! with{CurrentLevel=2,Completed=true,CanUpgrade=false,LearningToken="",ContactExpiresUnixMs=0,CombatRevision=11,Code="ordinary36_already_upgraded"}};
  Check(OrdinaryCombatEnvelope.Valid(done)&&ActiveSkillEnvelope.Valid(next),"L2 with retained L1 events");
  Check(OrdinaryCombatEnvelope.Follows(done,open,1,1,movement,21)&&ActiveSkillEnvelope.Follows(next,combat,1,1),"forward paid levels");
  Check(!OrdinaryCombatEnvelope.Follows(open,done,1,1,movement,20)&&!ActiveSkillEnvelope.Follows(combat,next,1,1),"no rollback");
  Check(!OrdinaryCombatEnvelope.Valid(done with{Upgrade36=null}),"no unversioned upgrade");
  Check(!OrdinaryCombatEnvelope.Valid(done with{Upgrade36=done.Upgrade36! with{CashCost=999}}),"exact price");
  Check(!OrdinaryCombatEnvelope.Valid(done with{Combat=combat with{PlayerRevision=21,PositionRevision=21}}),"one authoritative learned map");
  Check(!ActiveSkillEnvelope.Valid(combat with{Events=[oldEvent with{SkillLevel=2}]}),"no future level event");
  Check(!ActiveSkillEnvelope.Follows(next with{Revision=10},combat,1,1),"level advance requires active revision");
  Check(!OrdinaryCombatEnvelope.Follows(done with{ActorRevision=30},open,1,1,movement,21),"level advance requires actor revision");
  Console.WriteLine($"PASS {count}: real DTO/envelopes only; no service, Store, engine or network execution");
 }
}
