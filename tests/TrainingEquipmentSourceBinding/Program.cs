using System.Collections.Immutable;
using Jianxia2.Shared.ConfiguredWorld;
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
 var candidate=bound.ToCandidateInstance();
 Check(candidate.Id==item.InstanceId&&candidate.Generation==item.Generation&&candidate.NativePosition==2,"opaque_candidate_preserves_all_identity_characters");
 var isolated=new EquipmentPlanState(owner,1,1,ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(candidate.Id,candidate),ImmutableDictionary<string,EquipmentPlanLocation>.Empty.Add(candidate.Id,new EquipmentPlanBag(0)));
 var equipped=EquipmentLocationPlanner.Equip(isolated,owner,1,candidate.Id,candidate.Generation,0,null).After;
 var removed=EquipmentLocationPlanner.Unequip(equipped,owner,2,candidate.Id,candidate.Generation,0).After;
 Check(ReferenceEquals(removed.Instances,isolated.Instances)&&removed.Locations[candidate.Id]==new EquipmentPlanBag(0),"real_identity_survives_isolated_equip_unequip");
 Check(NewCombinedEquipmentSource.Generation==item.Generation&&NewCombinedEquipmentSource.Name==bound.Definition.Name&&NewCombinedEquipmentSource.PhysicalLine==bound.Definition.Line&&NewCombinedEquipmentSource.Detail==bound.Definition.Detail&&NewCombinedEquipmentSource.Particular==bound.Definition.Particular&&NewCombinedEquipmentSource.NativePosition==bound.NativePosition&&NewCombinedEquipmentSource.TableSha256==bound.Definition.SourceSha256&&NewCombinedEquipmentSource.RowSha256==item.SourceRowSha256&&NewCombinedEquipmentSource.PositionSourceSha256==OriginalEquipmentPositions.SourceSha256,"client_display_contract_matches_actual_original_row_and_slot");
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
