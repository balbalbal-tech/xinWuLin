using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);checks++;}
var selected=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Genre=0,Detail=3,Particular=53,Name="戒刀",Quantity=1,MaximumStack=1,BagCell=0,AllowedEquipmentSlot=2,WeaponType=3,SourceCatalogSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e"};
var worn=selected with{InstanceId=2,BagCell=-1,EquipmentSlot=2,Detail=8,Particular=86,Name="锡杖",WeaponType=8};
var state=new CombatTestState{Enabled=true,CharacterId=1,Generation=1,InventoryFreeCells=63,Items=[selected,worn]};
string Build(CombatTestState? s,CombatTestItemSnapshot i)=>CombatTestEquipmentComparisonText.Build(s,i,x=>x.Name);
string before=JsonSerializer.Serialize(state),text=Build(state,selected);
Check(text.Contains("外功 20～40")&&text.Contains("外功 13～27；内功 22～44"),"both_verified_source_rows");
Check(text.Contains("非角色最终值/强化值")&&text.Contains("不代表装备许可"),"explicit_readonly_not_final_stats");
Check(JsonSerializer.Serialize(state)==before,"no_snapshot_mutation");
Check(!selected.CanEquip&&text.Length>0,"read_only_does_not_require_or_grant_equip");
foreach(var unknown in new[]{selected with{SourceCatalogSha256="bad"},selected with{Name="改名"},selected with{Particular=999},selected with{WeaponType=4},selected with{Quantity=2,MaximumStack=2}})
{
    text=Build(state with{Items=[unknown,worn]},unknown);
    Check(text.Contains("未核验，不推算")&&!text.Contains("外功 20～40")&&text.Contains("外功 13～27"),"unknown_selected_keeps_verified_worn_"+checks);
}
var unknownWorn=worn with{SourceCatalogSha256="bad"};
text=Build(state with{Items=[selected,unknownWorn]},selected);
Check(text.Contains("外功 20～40")&&!text.Contains("外功 13～27")&&text.Contains("未核验，不推算"),"unknown_worn_is_not_zero");
text=Build(state with{Items=[selected]},selected);
Check(text.Contains("未含槽 2")&&text.Contains("外功 20～40"),"empty_slot_is_not_fabricated_equipment");
Check(Build(null,selected)=="","null_state");
Check(Build(state with{Enabled=false},selected)=="","disabled_state");
Check(Build(state with{InventoryFreeCells=64},selected)=="","invalid_capacity");
Check(Build(state,selected with{Generation=2})=="","stale_selected");
Check(Build(state,worn)=="","worn_not_bag_candidate");
Check(Build(state with{Items=[selected,worn,worn with{InstanceId=3}]},selected)=="","duplicate_slot");
var ring=selected with{Detail=102,Particular=10,Name="墨玉玉佩",AllowedEquipmentSlot=5,WeaponType=-1,SourceCatalogSha256="a20dd1585d628da9c5a3eb7ac571a4231221d71338df3e8c821790bba33fd448"};
Check(Build(state with{Items=[ring]},ring).Contains("原表未列基础攻防"),"verified_absent_stats_not_zero");
text=CombatTestEquipmentComparisonText.Build(state,selected,_=>"名称\n"+new string('长',140));
Check(text.Contains("名称摘要")&&!text.Contains("名称\n"),"name_sanitization_preserved");
Console.WriteLine($"COMBAT_TEST_EQUIPMENT_COMPARISON PASS {checks}");
