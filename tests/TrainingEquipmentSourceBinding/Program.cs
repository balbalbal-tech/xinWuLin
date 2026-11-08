using Jianxia2.BusinessHost.SourceItems;
using XinWuLin.All31Combat;
if(args.Length!=2)throw new ArgumentException("weapon table and equip_shop module");
var table=File.ReadAllBytes(args[0]);var positions=OriginalEquipmentPositions.Read(File.ReadAllBytes(args[1]));
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;}
void Reject(Action action,string name){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(name);}
string owner="actual-policy-fixture-owner",claim=new('a',64);
foreach(uint seed in new uint[]{0,1,17,uint.MaxValue})foreach(uint time in new uint[]{0,1,1700000000,uint.MaxValue})
{
 var item=NewOwnedTrainingWeaponPolicy.Create(owner,claim,seed,time);
 var bound=TrainingEquipmentSourceBinding.Verify(item,owner,claim,table,positions);
 Check(ReferenceEquals(bound.Instance,item)&&bound.Instance.InstanceId.Length==64&&bound.NativePosition==2,"real_instance_identity_preserved_without_numeric_cast");
 Check(bound.Definition.Name=="水火棍"&&bound.Definition.Line==68&&bound.Definition.Detail==5&&bound.Definition.Particular==29&&bound.Definition.PhysicalDamage==new OriginalAttackRange(18,36),"source_definition_join");
 Reject(()=>TrainingEquipmentSourceBinding.Verify(item,"other",claim,table,positions),"foreign_owner");
 Reject(()=>TrainingEquipmentSourceBinding.Verify(item,owner,new string('b',64),table,positions),"foreign_claim");
 foreach(var corrupt in new[]{item with{InstanceId=new string('0',64)},item with{Generation=2},item with{SourceRowSha256=new string('0',64)},item with{PhysicalPacked=item.PhysicalPacked^1},item with{CurrentDurability=0},item with{ConstructionDraws=item.ConstructionDraws+1}})
  Reject(()=>TrainingEquipmentSourceBinding.Verify(corrupt,owner,claim,table,positions),"tampered_real_instance");
}
var valid=NewOwnedTrainingWeaponPolicy.Create(owner,claim,1,1);
var wrong=(byte[])table.Clone();wrong[0]^=1;
Reject(()=>TrainingEquipmentSourceBinding.Verify(valid,owner,claim,wrong,positions),"wrong_table");
Reject(()=>TrainingEquipmentSourceBinding.Verify(valid,owner,claim,table.AsSpan(0,table.Length-1),positions),"truncated_table");
Console.WriteLine($"TRAINING_EQUIPMENT_SOURCE_BINDING PASS {checks}");
