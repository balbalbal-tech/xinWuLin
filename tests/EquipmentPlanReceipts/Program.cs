using System.Collections.Immutable;
using Jianxia2.BusinessHost.SourceItems;
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(name);}
string a="1"+new string('0',63),b="2"+new string('0',63);
foreach(int slot in new[]{0,1,2,3,4,20})
{
 var initial=new EquipmentPlanState("owner",7,2,ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(a,new(a,1,slot)).Add(b,new(b,2,slot)),ImmutableDictionary<string,EquipmentPlanLocation>.Empty.Add(a,new EquipmentPlanBag(0)).Add(b,new EquipmentPlanWorn(slot)));
 string unchanged=EquipmentPlanCodec.Digest(initial);
 var equip=new EquipmentPlanCommand(EquipmentPlanAction.Equip,"owner",7,a,1,0,b);
 var r1=EquipmentPlanReceipts.Create(initial,new('a',32),equip);
 var first=EquipmentPlanReceipts.Replay(initial,[r1]);
 var unequip=new EquipmentPlanCommand(EquipmentPlanAction.Unequip,"owner",8,a,1,1,null);
 var r2=EquipmentPlanReceipts.Create(first,new('b',32),unequip);
 var final=EquipmentPlanReceipts.Replay(initial,[r1,r2]);
 Check(final.Revision==9&&final.Locations[a]==new EquipmentPlanBag(1)&&final.Locations[b]==new EquipmentPlanBag(0),"exact_two_operation_replay");
 Check(ReferenceEquals(final.Instances,initial.Instances)&&EquipmentPlanCodec.Digest(initial)==unchanged,"instance_conservation_and_immutable_genesis");
 Check(ReferenceEquals(EquipmentPlanReceipts.Replay(initial,[]),initial),"empty_history");
 foreach(var bad in new[]{r1 with{Version=2},r1 with{OperationId="bad"},r1 with{BeforeSha256=new('0',64)},r1 with{AfterSha256=new('0',64)},r1 with{Command=equip with{Owner="other"}},r1 with{Command=equip with{ExpectedRevision=8}},r1 with{Command=equip with{Generation=2}},r1 with{Command=equip with{ExpectedTarget=null}},r1 with{Command=equip with{InstanceId=new('f',64)}},r1 with{Command=equip with{Action=(EquipmentPlanAction)99}}})
  Reject(()=>EquipmentPlanReceipts.Replay(initial,[bad]),"forged_or_stale_receipt");
 Reject(()=>EquipmentPlanReceipts.Replay(initial,[r2,r1]),"reordered_chain");
 Reject(()=>EquipmentPlanReceipts.Replay(initial,[r1,r2 with{OperationId=r1.OperationId}]),"duplicate_operation_even_with_valid_next_revision");
 Reject(()=>EquipmentPlanReceipts.Replay(initial,[r1,r2 with{Command=unequip with{ExpectedTarget=b}}]),"unequip_extraneous_target");
 Reject(()=>EquipmentPlanReceipts.Replay(initial,Enumerable.Repeat(r1,EquipmentPlanReceipts.MaximumReceipts+1)),"bounded_history");
 Check(EquipmentPlanCodec.Digest(initial)==unchanged,"all_failed_replays_leave_genesis_unchanged");
}
Console.WriteLine($"EQUIPMENT_PLAN_RECEIPTS PASS {checks}");
