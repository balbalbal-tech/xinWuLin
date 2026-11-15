using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class Program
{
 static int n;static void Check(bool value,string name){if(!value)throw new Exception(name);n++;}
 static void Main()
 {
  var target=new ActiveSkillTarget(900001,1,6,10025,0,100,"dead",new Vec3(),0,0,0);
  var old=new ActiveSkillState{Enabled=true,SkillId=35,SkillLevel=2,CharacterId=1,Generation=1,CompatibilityPolicy=OrdinaryCombatContract.Policy,
   MovementSession=new('a',32),PositionRevision=20,PlayerRevision=20,Revision=12,ServerTimeMs=10000,NextCastSequence=3,Target=target};
  var receipt=new OrdinaryDummyRenewalView(2,2,15000,30,20,12);
  var next=old with{DummyRenewals=[receipt],Target=target with{Generation=2,Revision=7,Hp=100,Lifecycle="alive"},Revision=13,PlayerRevision=21,PositionRevision=21,ServerTimeMs=15000};
  Check(OrdinaryDummyRenewalEnvelope.Valid(old)&&OrdinaryDummyRenewalEnvelope.Valid(next),"ordinary null and versioned renewal states");
  Check(OrdinaryDummyRenewalEnvelope.Follows(next,old),"reset follows exact old revision boundary");
  Check(!OrdinaryDummyRenewalEnvelope.Follows(old,next),"cannot roll back ledger/life");
  Check(!OrdinaryDummyRenewalEnvelope.Valid(next with{DummyRenewals=[receipt,receipt]}),"duplicate generation/cut denied");
  Check(!OrdinaryDummyRenewalEnvelope.Valid(next with{DummyRenewals=[receipt with{CastSequenceCut=3}]}),"future cast cut denied");
  var advanced=next with{Revision=14,PlayerRevision=22,PositionRevision=22,ServerTimeMs=16000,NextCastSequence=4};
  var evt=new ActiveSkillEvent(1,"35-1-1-2","Death",35,35,2,11069,1,1,900001,1,12,"dead",10000,10,10,0,8,8,0,0,0,OrdinaryCombatContract.Policy);
  Check(OrdinaryDummyRenewalEnvelope.EventMatches(advanced,evt,advanced.Target!),"historical gen1 death remains old life");
  Check(!OrdinaryDummyRenewalEnvelope.EventMatches(advanced,evt with{TargetGeneration=2},advanced.Target!),"current generation cannot rewrite old death");
  Check(OrdinaryDummyRenewalEnvelope.EventMatches(advanced,evt with{CastId="35-1-1-3",TargetGeneration=2},advanced.Target!),"later cast uses new life");
  Check(!OrdinaryDummyRenewalEnvelope.Follows(advanced with{DummyRenewals=[receipt with{ActorRevisionBefore=31}]},next),"existing receipt cannot mutate");
  var json=JsonSerializer.SerializeToElement(old,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase});
  Check(!json.TryGetProperty("dummyRenewals",out _)&&OrdinaryDummyRenewalEnvelope.Shape(json),"inactive field omitted");
  Console.WriteLine($"{n} renewal projection helper checks; no Host/Store/Lua/engine or application executed");
 }
}
