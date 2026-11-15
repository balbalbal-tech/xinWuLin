using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
internal static class Program
{
 static ActiveSkillState S(int gas,long next,long revision=20,long player=30,long time=1000)=>new(){Enabled=true,SkillId=35,SkillLevel=2,CompatibilityPolicy=OrdinaryCombatContract.Policy,MovementSession=new string('a',32),PositionRevision=player,PlayerRevision=player,Revision=revision,ServerTimeMs=time,Gas=gas,MaxGas=10,NextCastSequence=next};
 static OrdinaryGasRecoveryView R(long cut,long time,long active,long player,long actor)=>new(cut,time,actor,player,active,0,10);
 static void Check(string name,bool result){if(!result)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static int Main()
 {
  var old=S(0,11);var credit=S(10,11,21,31,12000) with{GasRecoveries=[R(10,11000,20,30,40)]};
  Check("zero_to_ten",OrdinaryGasRecoveryEnvelope.Valid(credit)&&OrdinaryGasRecoveryEnvelope.Follows(credit,old));
  Check("same_receipt_replay",OrdinaryGasRecoveryEnvelope.Follows(credit,credit));
  Check("following_cost_one",OrdinaryGasRecoveryEnvelope.Follows(credit with{Revision=22,PlayerRevision=32,PositionRevision=32,Gas=9,NextCastSequence=12},credit));
  Check("duplicate_credit_cut_rejected",!OrdinaryGasRecoveryEnvelope.Valid(credit with{GasRecoveries=[R(10,11000,20,30,40),R(10,12000,21,31,41)]}));
  Check("ledger_rollback_rejected",!OrdinaryGasRecoveryEnvelope.Follows(credit with{GasRecoveries=null},credit));
  var three=S(10,31,80,90,60000) with{GasRecoveries=[R(10,11000,20,30,40),R(20,30000,40,50,60),R(30,50000,60,70,80)]};
  Check("missed_two_cycles_reconciled",OrdinaryGasRecoveryEnvelope.Valid(three)&&OrdinaryGasRecoveryEnvelope.Follows(three,old));
  Check("forged_balance_rejected",!OrdinaryGasRecoveryEnvelope.Follows(credit with{Gas=9},old)&&!OrdinaryGasRecoveryEnvelope.Follows(old with{Gas=10,Revision=21,PlayerRevision=31,PositionRevision=31},old));
  Check("terminal_cast_capacity_rejected",!OrdinaryGasRecoveryEnvelope.Valid(S(10,33,100,110,70000) with{GasRecoveries=[R(32,60000,90,100,110)]}));
  Check("ordinary_no_new_field_unchanged",OrdinaryGasRecoveryEnvelope.Valid(S(10,1))&&OrdinaryGasRecoveryEnvelope.Follows(S(9,2,21,31),S(10,1)));
  using var absent=JsonDocument.Parse("{}");using var invalid=JsonDocument.Parse("{\"gasRecoveries\":null}");
  Check("omitted_optional_shape_not_null",OrdinaryGasRecoveryEnvelope.Shape(absent.RootElement)&&!OrdinaryGasRecoveryEnvelope.Shape(invalid.RootElement));
  return 0;
 }
}
