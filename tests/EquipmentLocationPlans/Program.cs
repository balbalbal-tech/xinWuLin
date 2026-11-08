using System.Collections.Immutable;
using Jianxia2.BusinessHost.SourceItems;
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;}
void Reject(Action a,string n){try{a();}catch(InvalidDataException){checks++;return;}throw new Exception(n);}
foreach(int slot in new[]{0,1,2,3,4,10,20})foreach(int capacity in new[]{1,2,64})
{
 var items=ImmutableDictionary<long,EquipmentPlanInstance>.Empty.Add(1,new(1,1,slot)).Add(2,new(2,1,slot));
 var places=ImmutableDictionary<long,EquipmentPlanLocation>.Empty.Add(1,new EquipmentPlanBag(0)).Add(2,new EquipmentPlanWorn(slot));
 for(int c=1;c<capacity;c++){long id=c+2;items=items.Add(id,new(id,1,slot));places=places.Add(id,new EquipmentPlanBag(c));}
 var before=new EquipmentPlanState("owner",7,capacity,items,places);
 EquipmentLocationPlanner.Validate(before);
 var plan=EquipmentLocationPlanner.Equip(before,"owner",7,1,1,0,2);
 Check(ReferenceEquals(plan.Before,before)&&ReferenceEquals(plan.After.Instances,before.Instances),"exact_immutable_ownership_preserved");
 Check(before.Locations[1] is EquipmentPlanBag&&before.Locations[2] is EquipmentPlanWorn,"old_state_unchanged");
 Check(plan.After.Locations[1]==new EquipmentPlanWorn(slot)&&plan.After.Locations[2]==new EquipmentPlanBag(0)&&plan.After.Revision==8,"full_bag_atomic_swap_including_zero_slot");
 var reverse=EquipmentLocationPlanner.Equip(plan.After,"owner",8,2,1,0,1);
 Check(reverse.After.Locations.OrderBy(x=>x.Key).SequenceEqual(before.Locations.OrderBy(x=>x.Key)),"reverse_restores_locations");
 Reject(()=>EquipmentLocationPlanner.Unequip(plan.After,"owner",8,1,1,0),"full_bag_unequip_rejected");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"wrong",7,1,1,0,2),"foreign_owner");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"owner",6,1,1,0,2),"stale_revision");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"owner",7,1,2,0,2),"stale_generation");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"owner",7,1,1,0,0),"stale_empty_target");
 Reject(()=>EquipmentLocationPlanner.Equip(before,"owner",7,1,1,1,2),"source_cell_changed");
 var single=before with{Instances=ImmutableDictionary<long,EquipmentPlanInstance>.Empty.Add(1,items[1]),Locations=ImmutableDictionary<long,EquipmentPlanLocation>.Empty.Add(1,new EquipmentPlanBag(0))};
 var equipped=EquipmentLocationPlanner.Equip(single,"owner",7,1,1,0,0).After;
 var removed=EquipmentLocationPlanner.Unequip(equipped,"owner",8,1,1,0).After;
 Check(removed.Locations[1]==new EquipmentPlanBag(0)&&ReferenceEquals(removed.Instances,single.Instances),"empty_slot_equip_unequip_conserves_instance");
 Reject(()=>EquipmentLocationPlanner.Validate(before with{Locations=places.SetItem(1,new EquipmentPlanWorn(slot))}),"duplicate_worn_position");
 Reject(()=>EquipmentLocationPlanner.Validate(before with{Locations=places.SetItem(2,new EquipmentPlanBag(0))}),"duplicate_bag_cell");
 Reject(()=>EquipmentLocationPlanner.Validate(before with{Locations=places.Remove(1)}),"unlocated_owned_instance");
 Reject(()=>EquipmentLocationPlanner.Validate(before with{Locations=places.SetItem(2,new EquipmentPlanWorn(slot+1))}),"wrong_native_position");
 Reject(()=>EquipmentLocationPlanner.Equip(before with{Revision=long.MaxValue},"owner",long.MaxValue,1,1,0,2),"revision_overflow");
}
Console.WriteLine($"EQUIPMENT_LOCATION_PLANS PASS {checks}");
