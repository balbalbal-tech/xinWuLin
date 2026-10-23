using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
Exception? Failure(Action f){try{f();return null;}catch(Exception e){return e;}}
LuohanMagicAttackSnapshot Snapshot(bool staff)
{
 const uint seed=12345,creation=6789;
 var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
  staff?MobileTumoEquipmentPolicy.StaffTemplate:MobileTumoEquipmentPolicy.GloveTemplate,seed,creation);
 var attrs=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
 var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
 var attack=SourceAttack.Project(new(5,0,attrs,new(true,1,true,staff?8:0,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
 return new(1,1,23456,23456,staff?3:2,1,seed,creation,staff?8:0,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attrs,attack.Physical,attack.Magic);
}
var health=MobileBladeRootEnduranceContract.TargetHealth;
var grant=MobileDachengPassiveContract.Grant;
var defense=new DaxumiTargetDefenseSnapshot(DaxumiRootCombatArithmetic.DefensePolicyId,1,8,28732,1183,4058,new string('a',32),1,1,4,3,3);
BladeRootCombatTrace Old(int id,LuohanMagicAttackSnapshot s,int hp,uint seed,uint ext,DaxumiTargetDefenseSnapshot? d)=>id switch
{
 35=>LegacyType1PrimaryOracle.Resolve(s,hp,seed,ext,health,grant),
 36=>LegacyType1PrimaryOracle.ResolveJiaye(s,hp,seed,ext,health,grant),
 38=>LegacyType1PrimaryOracle.ResolveWeituo(s,hp,seed,ext,health,grant),
 39=>LegacyType1PrimaryOracle.ResolveWenshu(s,hp,seed,ext,health,grant),
 41=>LegacyType1PrimaryOracle.ResolveDaxumi(s,hp,seed,ext,health,grant,d!),
 46=>LegacyType1PrimaryOracle.ResolveFuhu(s,hp,seed,ext,health,grant),
 _=>throw new Exception("oracle domain")
};
foreach(int id in new[]{35,36,38,39,41,46})
{
 var plan=Type1PrimaryExecutionPlan.Require(id,1);var snapshot=Snapshot(id==46);
 Check(ReferenceEquals(plan,Type1PrimaryExecutionPlan.Find(id)),"real dispatcher singleton");
 Check((plan.Snapshot==Type1PrimaryExecutionPlan.SnapshotKind.Staff)==(id==46),"capture weapon strategy");
 Check((plan.Defense==Type1PrimaryExecutionPlan.DefenseKind.ExistingDaxumiWitness)==(id==41),"defense capability");
 DaxumiTargetDefenseSnapshot? d=id==41?defense:null;
 var outcomes=new HashSet<string>();
 foreach(uint seed in Enumerable.Range(0,256).Select(v=>(uint)v).Append(uint.MaxValue))
 foreach(uint ext in new uint[]{0,12345,uint.MaxValue})
 foreach(int hp in new[]{1,health.MaxHp})
 {
  var expected=Old(id,snapshot,hp,seed,ext,d);
  var actual=plan.Resolve(snapshot,hp,seed,ext,health,grant,d);
  Check(JsonSerializer.Serialize(actual)==JsonSerializer.Serialize(expected),"whole old/new trace incl RNG and defense");
  outcomes.Add(actual.Outcome);
  if(actual.Outcome=="hit")
  {
   Check(actual.DrawCount==(id==41?6:5),"41 independent amplifier draw before factor");
   Check(actual.MagicAttack!.ExternalDrawCount==2,"actor and weapon sample order");
   if(id==46)Check(actual.RawFactor==actual.MagicAttack.SampledAttack*70/100+90,"46 X truncation then Z");
  }
 }
 Check(outcomes.Contains("hit")&&outcomes.Contains("miss"),"hit and miss covered");
 foreach(var bad in new[]{snapshot with{Detail=3},snapshot with{SourceInstanceId=99},snapshot with{SourceGeneration=2},snapshot with{Durability=0},snapshot with{PlayerLevel=2},snapshot with{WeaponSerial=1},snapshot with{MagicPacked=snapshot.MagicPacked+1},snapshot with{PlayerRoute=4}})
 {
  var old=Failure(()=>Old(id,bad,1,1,1,d));var next=Failure(()=>plan.Resolve(bad,1,1,1,health,grant,d));
  Check(old is not null&&next?.GetType()==old.GetType()&&next.Message==old.Message,"bad snapshot exact rejection");
 }
 foreach(int hp in new[]{0,health.MaxHp+1})
 {var old=Failure(()=>Old(id,snapshot,hp,1,1,d));var next=Failure(()=>plan.Resolve(snapshot,hp,1,1,health,grant,d));Check(old is not null&&next?.GetType()==old.GetType()&&next.Message==old.Message,"health rejection unchanged");}
 Check(Failure(()=>Type1PrimaryExecutionPlan.Require(id,2)) is NotSupportedException,"no new level admission");
 if(id==41)
 {
  foreach(var bad in new DaxumiTargetDefenseSnapshot?[]{null,defense with{FixedDefense1a=5},defense with{CreationGeneration=0},defense with{Uid=1}})
  {var old=Failure(()=>Old(id,snapshot,1,1,1,bad));var next=Failure(()=>plan.Resolve(snapshot,1,1,1,health,grant,bad));Check(old is not null&&next?.GetType()==old.GetType()&&next.Message==old.Message,"41 witness rejection unchanged");}
 }
 else Check(Failure(()=>plan.Resolve(snapshot,1,1,1,health,grant,defense)) is InvalidDataException,"non41 cannot acquire defense operation");
}
foreach(int id in new[]{0,37,42,51,179,180,99999})Check(Type1PrimaryExecutionPlan.Find(id) is null&&Failure(()=>Type1PrimaryExecutionPlan.Require(id,1)) is NotSupportedException,"unknown and child operations not admitted");
// Read actual compiled Host call sites, not source text or a replacement dispatcher.
var opcodes=typeof(System.Reflection.Emit.OpCodes).GetFields(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static)
 .Where(f=>f.FieldType==typeof(System.Reflection.Emit.OpCode)).Select(f=>(System.Reflection.Emit.OpCode)f.GetValue(null)!)
 .ToDictionary(o=>unchecked((ushort)o.Value));
IEnumerable<System.Reflection.MethodBase> Calls(System.Reflection.MethodBase method)
{
 var il=method.GetMethodBody()?.GetILAsByteArray();if(il is null)yield break;
 for(int i=0;i<il.Length;)
 {
  ushort raw=il[i++];if(raw==0xfe)raw=(ushort)(0xfe00|il[i++]);var op=opcodes[raw];
  int size=op.OperandType switch
  {
   System.Reflection.Emit.OperandType.InlineNone=>0,
   System.Reflection.Emit.OperandType.ShortInlineBrTarget or System.Reflection.Emit.OperandType.ShortInlineI or System.Reflection.Emit.OperandType.ShortInlineVar=>1,
   System.Reflection.Emit.OperandType.InlineVar=>2,
   System.Reflection.Emit.OperandType.InlineI8 or System.Reflection.Emit.OperandType.InlineR=>8,
   System.Reflection.Emit.OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,i),
   _=>4
  };
  if(op.OperandType==System.Reflection.Emit.OperandType.InlineMethod)
  {var target=method.Module.ResolveMethod(BitConverter.ToInt32(il,i),method.DeclaringType?.GetGenericArguments(),method.IsGenericMethod?method.GetGenericArguments():null);if(target is not null)yield return target;}
  i+=size;
 }
}
var storeMethods=new[]{typeof(MobileBladeRootCombatPolicy),typeof(MobileTumoDemoPolicy)}.SelectMany(t=>t.GetMethods(System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic)).ToArray();
bool CallsPlan(System.Reflection.MethodBase m,string name)=>Calls(m).Any(c=>c.DeclaringType==typeof(Type1PrimaryExecutionPlan)&&c.Name==name);
var routes=storeMethods.Where(m=>CallsPlan(m,"Resolve")).ToArray();
Check(routes.Length==1&&CallsPlan(routes[0],"Find")&&CallsPlan(routes[0],"ValidateSnapshot"),"actual compiled Store primary route uses plan lookup, snapshot gate and resolver");
var captures=storeMethods.Where(m=>CallsPlan(m,"Capture")).ToArray();
Check(captures.Length==1&&CallsPlan(captures[0],"Find"),"actual compiled Demo staging uses the same plan capture");
Check(Calls(routes[0]).Any(m=>m.DeclaringType==typeof(WuyingRootCombatArithmetic)&&m.Name=="Resolve")&&
 Calls(routes[0]).Any(m=>m.DeclaringType==typeof(IndraRootCombatArithmetic)&&m.Name=="Resolve"),"42 and51 remain distinct real routes");
var planCapture=typeof(Type1PrimaryExecutionPlan).GetMethod("Capture",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
Check(Calls(planCapture).Any(m=>m.Name=="CaptureFuhu"&&m.DeclaringType==typeof(LuohanRootCombatArithmetic))&&
 Calls(planCapture).Any(m=>m.Name=="Capture"&&m.DeclaringType==typeof(LuohanRootCombatArithmetic)),"plan capture retains real staff and glove owners");
Check(typeof(Type1PrimaryExecutionPlan).GetConstructors(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance).Length==0,"no public plan construction");
Console.WriteLine($"PASS {checks} typed primary dispatcher checks; original resolver oracle; no world/game/network started.");
