using System.Collections.Immutable;
using Jianxia2.BusinessHost.SourceItems;
if(args.Length!=1)throw new ArgumentException("repository");string root=args[0];
var ring=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatTestItems/Resources/original/settings/item/ring.txt"));var prize=File.ReadAllBytes(Path.Combine(root,"server-business/ModernLua/data/player-events/gtask/gtask_prize.txt"));var lua=File.ReadAllBytes(Path.Combine(root,"server-business/ModernLua/data/player-events/equip-shop/script__equip_shop__equip_shop.lua"));
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}void Reject(Action action,string name){try{action();}catch(InvalidDataException){Check(true,name);return;}throw new Exception("unexpected_accept_"+name);}
var bound=StarterPendantSourceBinding.Read(ring,prize,lua);var row=bound.Definition;
Check(row.Line==61&&row.Genre==0&&row.Detail==102&&row.Particular==45&&row.Name=="新手玉佩","exact_original_reward_item_tuple");
Check(row.RequiredLevel==1&&new[]{row.RequiredGender,row.RequiredBody,row.RequiredFaction,row.RequiredSchool}.All(x=>x==""),"source_qualification_fields_empty_level1");
Check(row.Cells.Length==30&&row.Cells[22]=="任务物品"&&row.TradeRule=="0"&&row.DiscardRule=="0","all_original_cells_preserved_not_inferred_permissions");
Check(row.Defense is null&&row.PhysicalDamage is null&&row.MagicalDamage is null,"no_combat_statistics_invented");
Check(OriginalEquipmentPositions.Read(lua).Find(row.Detail)==4,"original_query_slot4_not_slot5");
var sameName=OriginalEquipmentSource.Read(OriginalEquipmentFamily.Ring,ring,22,102,101);Check(sameName.Name==row.Name&&sameName.Particular!=row.Particular,"same_name_row22_is_not_reward_identity");
Check(StarterPendantSourceBinding.Read(ring,prize,lua).IdentitySha256==bound.IdentitySha256&&bound.IdentitySha256.Length==64,"deterministic_source_binding");
for(int i=0;i<3;i++)
{
 var a=(byte[])ring.Clone();var b=(byte[])prize.Clone();var c=(byte[])lua.Clone();var bytes=i==0?a:i==1?b:c;bytes[bytes.Length/2]^=1;
 Reject(()=>StarterPendantSourceBinding.Read(a,b,c),"mutated_pinned_input_"+i);
}
Reject(()=>StarterPendantSourceBinding.Read(ring.AsSpan(1),prize,lua),"truncated_ring");Reject(()=>StarterPendantSourceBinding.Read(ring,prize.AsSpan(1),lua),"truncated_prize");
string weapon=new('a',64),pendant=new('b',64),old=new('c',64);var instances=ImmutableDictionary<string,EquipmentPlanInstance>.Empty.WithComparers(StringComparer.Ordinal).Add(weapon,new(weapon,1,2)).Add(pendant,new(pendant,1,4)).Add(old,new(old,1,4));
var locations=ImmutableDictionary<string,EquipmentPlanLocation>.Empty.WithComparers(StringComparer.Ordinal).Add(weapon,new EquipmentPlanWorn(2)).Add(pendant,new EquipmentPlanBag(0)).Add(old,new EquipmentPlanWorn(4));
var state=new EquipmentPlanState("candidate-owner",7,1,instances,locations);var plan=bound.ProposeCandidateEquip(state,"candidate-owner",7,pendant,1,0,old,1);
Check(ReferenceEquals(plan.Before,state)&&ReferenceEquals(plan.After.Instances,instances)&&plan.After.Instances.Count==3,"candidate_ownership_set_conserved_no_issuance");
Check(plan.After.Revision==8&&plan.After.Locations[pendant]==new EquipmentPlanWorn(4)&&plan.After.Locations[old]==new EquipmentPlanBag(0),"full_bag_candidate_slot4_atomic_exchange");
Check(plan.After.Locations[weapon]==locations[weapon]&&state.Locations[pendant]==new EquipmentPlanBag(0),"weapon_slot2_and_before_unchanged");
Reject(()=>bound.ProposeCandidateEquip(state,"other",7,pendant,1,0,old,1),"wrong_owner");Reject(()=>bound.ProposeCandidateEquip(state,"candidate-owner",6,pendant,1,0,old,1),"stale_revision");Reject(()=>bound.ProposeCandidateEquip(state,"candidate-owner",7,pendant,2,0,old,1),"wrong_generation");Reject(()=>bound.ProposeCandidateEquip(state,"candidate-owner",7,pendant,1,0,null,1),"stale_target");Reject(()=>bound.ProposeCandidateEquip(state,"candidate-owner",7,pendant,1,0,old,0),"level_below_source_minimum");Reject(()=>bound.ProposeCandidateEquip(state,"candidate-owner",7,weapon,1,0,old,1),"weapon_cannot_use_pendant_definition");
Reject(()=>EquipmentLocationPlanner.Unequip(plan.After,"candidate-owner",8,pendant,1,0),"unequip_cannot_overwrite_full_bag");
Check(ReferenceEquals(state.Instances,instances)&&ReferenceEquals(state.Locations,locations),"all_negative_preconditions_leave_input_unchanged");
Console.WriteLine($"STARTER_PENDANT_SOURCE {checks} PASS; source binding and candidate plans only; no grant, quest completion, Store or Host");
