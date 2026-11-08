using System.Collections.Immutable;
using Jianxia2.BusinessHost.SourceItems;
string Id(int n)=>n.ToString("x64");
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;}
void Reject(Action a,string n){try{a();}catch(InvalidDataException){checks++;return;}throw new Exception(n);}
foreach(int slot in new[]{0,1,2,3,4,10,20})foreach(int capacity in new[]{1,2,64})
{
 var items=ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(Id(1),new(Id(1),1,slot)).Add(Id(2),new(Id(2),1,slot));
 var places=ImmutableDictionary<string,EquipmentPlanLocation>.Empty.Add(Id(1),new EquipmentPlanBag(0)).Add(Id(2),new EquipmentPlanWorn(slot));
 for(int c=1;c<capacity;c++){string id=Id(c+2);items=items.Add(id,new(id,1,slot));places=places.Add(id,new EquipmentPlanBag(c));}
 var before=new EquipmentPlanState("owner",7,capacity,items,places);
 EquipmentLocationPlanner.Validate(before);
 var plan=EquipmentLocationPlanner.Equip(before,"owner",7,Id(1),1,0,Id(2));
 Check(ReferenceEquals(plan.Before,before)&&ReferenceEquals(plan.After.Instances,before.Instances),"exact_immutable_ownership_preserved");
 Check(before.Locations[Id(1)] is EquipmentPlanBag&&before.Locations[Id(2)] is EquipmentPlanWorn,"old_state_unchanged");
 Check(plan.After.Locations[Id(1)]==new EquipmentPlanWorn(slot)&&plan.After.Locations[Id(2)]==new EquipmentPlanBag(0)&&plan.After.Revision==8,"full_bag_atomic_swap_including_zero_slot");
 var reverse=EquipmentLocationPlanner.Equip(plan.After,"owner",8,Id(2),1,0,Id(1));
 Check(reverse.After.Locations.OrderBy(x=>x.Key).SequenceEqual(before.Locations.OrderBy(x=>x.Key)),"reverse_restores_locations");
 Reject(()=>EquipmentLocationPlanner.Unequip(plan.After,"owner",8,Id(1),1,0),"full_bag_unequip_rejected");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"wrong",7,Id(1),1,0,Id(2)),"foreign_owner");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"owner",6,Id(1),1,0,Id(2)),"stale_revision");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"owner",7,Id(1),2,0,Id(2)),"stale_generation");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"owner",7,Id(1),1,0,null),"stale_empty_target");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"owner",7,Id(1),1,1,Id(2)),"source_cell_changed");
 var single=before with{Instances=ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(Id(1),items[Id(1)]),Locations=ImmutableDictionary<string,EquipmentPlanLocation>.Empty.Add(Id(1),new EquipmentPlanBag(0))};
 var equipped=EquipmentLocationPlanner.Equip(single,"owner",7,Id(1),1,0,null).After;
 var removed=EquipmentLocationPlanner.Unequip(equipped,"owner",8,Id(1),1,0).After;
 Check(removed.Locations[Id(1)]==new EquipmentPlanBag(0)&&ReferenceEquals(removed.Instances,single.Instances),"empty_slot_equip_unequip_conserves_instance");
 Reject(()=>EquipmentLocationPlanner.Validate(before with{Locations=places.SetItem(Id(1),new EquipmentPlanWorn(slot))}),"duplicate_worn_position");
 Reject(()=>EquipmentLocationPlanner.Validate(before with{Locations=places.SetItem(Id(2),new EquipmentPlanBag(0))}),"duplicate_bag_cell");
 Reject(()=>EquipmentLocationPlanner.Validate(before with{Locations=places.Remove(Id(1))}),"unlocated_owned_instance");
 Reject(()=>EquipmentLocationPlanner.Validate(before with{Locations=places.SetItem(Id(2),new EquipmentPlanWorn(slot+1))}),"wrong_native_position");
 Reject(()=>EquipmentLocationPlanner.Equip(before with{Revision=long.MaxValue},"owner",long.MaxValue,Id(1),1,0,Id(2)),"revision_overflow");
}
foreach(string? invalid in new string?[]{null,"","1",new('a',63),new('a',65),new('A',64),new('g',64)," "+new string('a',63)})Check(!EquipmentLocationPlanner.Identity(invalid),"reject_noncanonical_identity");
string first="1"+new string('0',63),second="2"+new string('0',63);
var collision=new EquipmentPlanState("owner",1,1,ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(first,new(first,1,0)).Add(second,new(second,1,0)),ImmutableDictionary<string,EquipmentPlanLocation>.Empty.Add(first,new EquipmentPlanBag(0)).Add(second,new EquipmentPlanWorn(0)));
var swapped=EquipmentLocationPlanner.Equip(collision,"owner",1,first,1,0,second);
Check(swapped.After.Instances.Count==2&&swapped.After.Locations[first]==new EquipmentPlanWorn(0)&&swapped.After.Locations[second]==new EquipmentPlanBag(0),"same_low64_bits_remain_distinct");
Reject(()=>EquipmentLocationPlanner.Validate(collision with{Instances=collision.Instances.WithComparers(StringComparer.OrdinalIgnoreCase)}),"casefold_comparer_not_identity_authority");
Reject(()=>EquipmentLocationPlanner.Equip(collision,"owner",1,first,1,0,"0"),"zero_string_is_not_empty_sentinel");
Console.WriteLine($"EQUIPMENT_LOCATION_PLANS PASS {checks}");
